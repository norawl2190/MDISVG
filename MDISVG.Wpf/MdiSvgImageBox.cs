using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Media;
using System.Xml.Linq;

namespace MDISVG.Wpf;

public class MdiSvgImageBox : FrameworkElement, IMdiSvgImageBox<Uri, double>
{
    public static readonly DependencyProperty KindProperty = RegisterIcon<MdiSvg?>(nameof(Kind));
    public static readonly DependencyProperty SourceProperty = RegisterIcon<Uri>(nameof(Source));
    public static readonly DependencyProperty ImageProperty = RegisterIcon<MdiSvgImage>(nameof(Image));

    public static readonly DependencyProperty IconSizeProperty = DependencyProperty.Register(
        nameof(IconSize), typeof(double), typeof(MdiSvgImageBox),
        new FrameworkPropertyMetadata(24d,
            FrameworkPropertyMetadataOptions.AffectsMeasure | FrameworkPropertyMetadataOptions.AffectsRender),
        value => value is double d && double.IsFinite(d) && d >= 0);

    // Inherits the parent's text colour when not set
    public static readonly DependencyProperty ForegroundProperty = TextElement.ForegroundProperty.AddOwner(
        typeof(MdiSvgImageBox),
        new FrameworkPropertyMetadata(Brushes.Black,
            FrameworkPropertyMetadataOptions.AffectsRender | FrameworkPropertyMetadataOptions.Inherits));

    private Drawing? _drawing;

    /// <summary>An icon from the package.</summary>
    public MdiSvg? Kind
    {
        get => (MdiSvg?)GetValue(KindProperty);
        set => SetValue(KindProperty, value);
    }

    /// <summary>An svg file: "/Icons/logo.svg" in the app, or a full path on disk.</summary>
    public Uri? Source
    {
        get => (Uri?)GetValue(SourceProperty);
        set => SetValue(SourceProperty, value);
    }

    /// <summary>An svg already loaded with MdiSvgImage, for example from a stream.</summary>
    public MdiSvgImage? Image
    {
        get => (MdiSvgImage?)GetValue(ImageProperty);
        set => SetValue(ImageProperty, value);
    }

    /// <summary>Width and height together.</summary>
    public double IconSize
    {
        get => (double)GetValue(IconSizeProperty);
        set => SetValue(IconSizeProperty, value);
    }

    public Brush Foreground
    {
        get => (Brush)GetValue(ForegroundProperty);
        set => SetValue(ForegroundProperty, value);
    }

    protected override Size MeasureOverride(Size availableSize) => new(IconSize, IconSize);

    protected override Size ArrangeOverride(Size finalSize) => new(IconSize, IconSize);

    protected override void OnRender(DrawingContext dc)
    {
        if (IconSize > 0) _drawing?.Draw(dc, Foreground, IconSize);
    }

    private static DependencyProperty RegisterIcon<T>(string name) => DependencyProperty.Register(
        name, typeof(T), typeof(MdiSvgImageBox),
        new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.AffectsRender,
            (d, _) => ((MdiSvgImageBox)d).UpdateDrawing()));

    // If more than one is set: Image, then Source, then Kind
    private void UpdateDrawing()
    {
        var image = Image
            ?? (Source is { } uri ? LoadSource(uri) : null)
            ?? (Kind is { } kind ? MdiSvgImage.FromKind(kind) : null);
        _drawing = image is null ? null : Drawing.From(image);
    }

    private static MdiSvgImage LoadSource(Uri uri)
    {
        if (uri is { IsAbsoluteUri: true, IsFile: true }) return MdiSvgImage.FromFile(uri.LocalPath);

        var resource = Application.GetResourceStream(uri)
            ?? throw new FileNotFoundException($"Svg not found: {uri}");
        using var stream = resource.Stream;
        return MdiSvgImage.FromStream(stream);
    }

    /// <summary>The filled paths of an svg, ready to draw.</summary>
    private sealed record Drawing(Geometry[] Shapes, Rect ViewBox)
    {
        // Kept only as long as the MdiSvgImage itself is in use
        private static readonly ConditionalWeakTable<MdiSvgImage, Drawing> Cache = new();

        public static Drawing From(MdiSvgImage image) => Cache.GetValue(image, Load);

        public void Draw(DrawingContext dc, Brush brush, double size)
        {
            var scale = size / Math.Max(ViewBox.Width, ViewBox.Height);
            var matrix = Matrix.Identity;
            matrix.Translate(-ViewBox.X, -ViewBox.Y);
            matrix.Scale(scale, scale);
            matrix.Translate((size - ViewBox.Width * scale) / 2, (size - ViewBox.Height * scale) / 2);

            dc.PushTransform(new MatrixTransform(matrix));
            foreach (var shape in Shapes) dc.DrawGeometry(brush, null, shape);
            dc.Pop();
        }

        private static Drawing Load(MdiSvgImage image)
        {
            using var stream = image.OpenRead();
            var root = XDocument.Load(stream).Root!;
            var shapes = root.Descendants()
                .Where(x => x.Name.LocalName == "path" && IsVisible(x))
                .Select(ToGeometry)
                .ToArray();

            if (shapes.Length == 0)
                throw new NotSupportedException("The svg has no filled <path>. Convert shapes and strokes to paths first.");

            return new Drawing(shapes, ReadViewBox(root));
        }

        private static Geometry ToGeometry(XElement path)
        {
            // F0 = even-odd, F1 = nonzero (the svg default)
            var fillRule = Read(path, "fill-rule") == "evenodd" ? "F0 " : "F1 ";
            var geometry = Geometry.Parse(fillRule + (string?)path.Attribute("d"));
            geometry.Freeze();
            return geometry;
        }

        // Skips fill="none" helpers and shapes that are only definitions
        private static bool IsVisible(XElement path) =>
            Read(path, "fill") != "none" &&
            !path.Ancestors().Any(x => x.Name.LocalName is "defs" or "clipPath" or "mask" or "symbol");

        // Nearest value wins: style="fill:none", then fill="none", then the parent's
        private static string? Read(XElement element, string name) => element.AncestorsAndSelf()
            .Select(x => ((string?)x.Attribute("style"))?.Split(';')
                .Select(s => s.Split(':', 2))
                .FirstOrDefault(s => s.Length == 2 && s[0].Trim() == name)?[1].Trim()
                ?? (string?)x.Attribute(name))
            .FirstOrDefault(x => x is not null);

        private static Rect ReadViewBox(XElement root)
        {
            var box = ((string?)root.Attribute("viewBox"))?
                .Split([' ', ',', '\t', '\r', '\n'], StringSplitOptions.RemoveEmptyEntries)
                .Select(x => double.Parse(x, CultureInfo.InvariantCulture)).ToArray();

            return box is [var x, var y, > 0 and var w, > 0 and var h]
                ? new Rect(x, y, w, h)
                : new Rect(0, 0, ReadLength(root, "width"), ReadLength(root, "height"));
        }

        private static double ReadLength(XElement root, string name) =>
            double.TryParse(((string?)root.Attribute(name))?.Replace("px", ""),
                CultureInfo.InvariantCulture, out var value) && value > 0 ? value : 24;
    }
}

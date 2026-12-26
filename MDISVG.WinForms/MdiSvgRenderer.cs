using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;
using Svg;

namespace MDISVG.WinForms;

public static class MdiSvgRenderer
{
    // Kept only as long as the MdiSvgImage itself is in use
    private static readonly ConditionalWeakTable<MdiSvgImage, Drawing> Cache = new();

    /// <summary>For Button.Image, menus and toolbars. The caller disposes the bitmap.</summary>
    public static Bitmap ToBitmap(MdiSvg kind, int size, Color color) =>
        ToBitmap(MdiSvgImage.FromKind(kind), size, color);

    /// <summary>For Button.Image, menus and toolbars. The caller disposes the bitmap.</summary>
    public static Bitmap ToBitmap(MdiSvgImage image, int size, Color color)
    {
        var bitmap = new Bitmap(size, size);
        using var g = Graphics.FromImage(bitmap);
        Draw(g, image, color, new Rectangle(0, 0, size, size));
        return bitmap;
    }

    /// <summary>Draws the svg centred inside the bounds. Shapes without their own colour use the given colour.</summary>
    internal static void Draw(Graphics g, MdiSvgImage image, Color color, Rectangle bounds)
    {
        var size = Math.Min(bounds.Width, bounds.Height);
        if (size <= 0) return;

        var (document, ink) = Cache.GetValue(image, Load);
        var state = g.Save();
        g.PixelOffsetMode = PixelOffsetMode.Half; // without this, icons are half a pixel off
        g.TranslateTransform(bounds.X + (bounds.Width - size) / 2f, bounds.Y + (bounds.Height - size) / 2f);

        lock (document)
        {
            ink.Colour = color;
            document.Width = document.Height = size;
            document.Draw(g);
        }
        g.Restore(state);
    }

    /// <summary>Reports a broken svg now, not later while drawing.</summary>
    internal static void Check(MdiSvgImage image) => Cache.GetValue(image, Load);

    private static Drawing Load(MdiSvgImage image)
    {
        using var stream = image.OpenRead();
        var document = SvgDocument.Open<SvgDocument>(stream)
            ?? throw new FormatException("The file is not an svg.");

        // SVG.NET keeps the colour object it finds first, so share one and let Draw change its value
        var ink = new SvgColourServer();
        document.Color = ink;
        if (!document.ContainsAttribute("fill")) document.Fill = ink;

        // Without a viewBox the svg would not scale
        if (document.ViewBox.Width <= 0 || document.ViewBox.Height <= 0)
        {
            var size = document.GetDimensions();
            document.ViewBox = new SvgViewBox(0, 0, size.Width, size.Height);
        }
        return new Drawing(document, ink);
    }

    private sealed record Drawing(SvgDocument Document, SvgColourServer Ink);
}

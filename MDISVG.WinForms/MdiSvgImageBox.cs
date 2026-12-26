using System.ComponentModel;

namespace MDISVG.WinForms;

public class MdiSvgImageBox : Control, IMdiSvgImageBox<string, int>
{
    private MdiSvg? _kind;
    private string? _source;
    private MdiSvgImage? _sourceImage;
    private MdiSvgImage? _image;

    public MdiSvgImageBox()
    {
        DoubleBuffered = ResizeRedraw = true;
        SetStyle(ControlStyles.SupportsTransparentBackColor, true);
        SetStyle(ControlStyles.Selectable, false);
        TabStop = false;
    }

    protected override Size DefaultSize => new(24, 24);

    /// <summary>An icon from the package.</summary>
    [Category("Appearance"), DefaultValue(null)]
    public MdiSvg? Kind
    {
        get => _kind;
        set
        {
            if (_kind == value) return;
            _kind = value;
            Invalidate();
        }
    }

    /// <summary>An svg file: "Icons/logo.svg" next to the app's exe, or a full path.</summary>
    [Category("Appearance"), DefaultValue(null)]
    public string? Source
    {
        get => _source;
        set
        {
            if (_source == value) return;
            _sourceImage = string.IsNullOrWhiteSpace(value) ? null : LoadSource(value);
            _source = value;
            Invalidate();
        }
    }

    /// <summary>An svg already loaded with MdiSvgImage, for example from a stream.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public MdiSvgImage? Image
    {
        get => _image;
        set
        {
            if (_image == value) return;
            if (value is not null) MdiSvgRenderer.Check(value);
            _image = value;
            Invalidate();
        }
    }

    /// <summary>Sets width and height together.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int IconSize
    {
        get => Math.Min(Width, Height);
        set => Size = new Size(value, value);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        // If more than one is set: Image, then Source, then Kind
        var image = _image ?? _sourceImage ?? (_kind is { } kind ? MdiSvgImage.FromKind(kind) : null);
        if (image is not null) MdiSvgRenderer.Draw(e.Graphics, image, ForeColor, ClientRectangle);
    }

    private MdiSvgImage? LoadSource(string source)
    {
        var path = Path.GetFullPath(source, AppContext.BaseDirectory);

        // The designer runs from another folder, so a relative file may not be found there
        if (DesignMode && !File.Exists(path)) return null;

        var image = MdiSvgImage.FromFile(path);
        MdiSvgRenderer.Check(image);
        return image;
    }
}

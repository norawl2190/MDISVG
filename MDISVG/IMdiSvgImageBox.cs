namespace MDISVG;

/// <summary>What the WPF and WinForms controls have in common.</summary>
public interface IMdiSvgImageBox
{
    /// <summary>An icon from the package.</summary>
    MdiSvg? Kind { get; set; }

    /// <summary>An svg loaded with MdiSvgImage, for example from a file or stream. Used before Kind.</summary>
    MdiSvgImage? Image { get; set; }
}

/// <summary>The full contract for a control. Each UI chooses its own types.</summary>
public interface IMdiSvgImageBox<TSource, TSize> : IMdiSvgImageBox
    where TSource : class
    where TSize : struct
{
    /// <summary>An svg file. Used before Kind, but after Image.</summary>
    TSource? Source { get; set; }

    /// <summary>Width and height together.</summary>
    TSize IconSize { get; set; }
}

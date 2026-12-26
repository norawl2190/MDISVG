using System.Collections.Concurrent;
using System.Reflection;

namespace MDISVG;

/// <summary>The content of one svg. Load it once and share it.</summary>
public sealed class MdiSvgImage
{
    private const string Prefix = "MDISVG.SvgFiles.";
    private static readonly Assembly Assembly = typeof(MdiSvgImage).Assembly;
    private static readonly ConcurrentDictionary<MdiSvg, MdiSvgImage> KindCache = new();

    // "ab-testing" -> "abtesting", which matches AbTesting when case is ignored
    private static readonly Dictionary<string, string> Resources = Assembly
        .GetManifestResourceNames()
        .Where(x => x.StartsWith(Prefix) && x.EndsWith(".svg"))
        .ToDictionary(x => x[Prefix.Length..^4].Replace("-", ""), StringComparer.OrdinalIgnoreCase);

    private readonly byte[] _content;

    private MdiSvgImage(byte[] content) => _content = content;

    /// <summary>An icon from the package. Cached.</summary>
    public static MdiSvgImage FromKind(MdiSvg kind) => KindCache.GetOrAdd(kind, static k =>
    {
        using var stream = Assembly.GetManifestResourceStream(Resources[k.ToString()])!;
        return FromStream(stream);
    });

    /// <summary>An svg file on disk.</summary>
    public static MdiSvgImage FromFile(string path) => new(File.ReadAllBytes(path));

    /// <summary>Any svg stream. The caller disposes the stream.</summary>
    public static MdiSvgImage FromStream(Stream stream)
    {
        using var memory = new MemoryStream();
        stream.CopyTo(memory);
        return new MdiSvgImage(memory.ToArray());
    }

    /// <summary>Opens the svg text for reading.</summary>
    public Stream OpenRead() => new MemoryStream(_content, writable: false);
}

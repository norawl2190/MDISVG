# MDISVG

[Material Design Icons](https://pictogrammers.com/library/mdi/) for WPF and WinForms. It includes 7,447 icons, and you can use your own SVG files too.

| Package | Use it for |
|---|---|
| [`MDISVG.Wpf`](https://www.nuget.org/packages/MDISVG.Wpf) | WPF apps |
| [`MDISVG.WinForms`](https://www.nuget.org/packages/MDISVG.WinForms) | WinForms apps |
| [`MDISVG`](https://www.nuget.org/packages/MDISVG) | The icons, shared by both. It is installed automatically. |

Requires .NET 8 or later on Windows.

## WPF

Install the package:

```powershell
dotnet add package MDISVG.Wpf
```

Add the namespace to your window, then use an icon:

```xml
<Window ...
        xmlns:mdi="urn:mdisvg">

    <mdi:MdiSvgImageBox Kind="Home" Foreground="Red" IconSize="24" />

</Window>
```

Without `Foreground`, the icon uses the text colour around it, for example in a button:

```xml
<Button Foreground="Blue">
    <mdi:MdiSvgImageBox Kind="ContentSave" />
</Button>
```

## WinForms

Install the package:

```powershell
dotnet add package MDISVG.WinForms
```

Then add an icon in code:

```csharp
using MDISVG;
using MDISVG.WinForms;

Controls.Add(new MdiSvgImageBox
{
    Kind = MdiSvg.Home,
    ForeColor = Color.Red,
    IconSize = 24,
    Location = new Point(20, 20)
});
```

For buttons, menus and toolbars, create a bitmap:

```csharp
button1.Image = MdiSvgRenderer.ToBitmap(MdiSvg.ContentSave, 24, Color.Blue);
```

Dispose the old bitmap if you replace it.

## Properties

| | WPF | WinForms |
|---|---|---|
| Icon from this library | `Kind` | `Kind` |
| Your own SVG file | `Source` | `Source` |
| SVG loaded in code | `Image` | `Image` |
| Width and height, 24 by default | `IconSize` | `IconSize` |
| Colour | `Foreground` | `ForeColor` |

If you set more than one, `Image` is used first, then `Source`, then `Kind`.

Both controls implement `IMdiSvgImageBox`, so shared code can set `Kind` and `Image` on either one.

## Icon names

Browse the icons at [pictogrammers.com](https://pictogrammers.com/library/mdi/). Remove the hyphens and capitalise each word to get the name: `content-save` becomes `MdiSvg.ContentSave`.

## Your own SVG files

### WPF

Add the files to your `.csproj`:

```xml
<ItemGroup>
  <Resource Include="Icons\**\*.svg" />
</ItemGroup>
```

```xml
<mdi:MdiSvgImageBox Source="/Icons/logo.svg" IconSize="48" />
```

### WinForms

Copy the files next to your app:

```xml
<ItemGroup>
  <None Include="Icons\**\*.svg" CopyToOutputDirectory="PreserveNewest" />
</ItemGroup>
```

```csharp
var logo = new MdiSvgImageBox { Source = "Icons/logo.svg", IconSize = 48 };
```

`Source` also accepts a full path on disk in both.

### From a file or stream in code

This works the same in WPF and WinForms:

```csharp
icon.Image = MdiSvgImage.FromFile(path);

using var stream = File.OpenRead(path);
icon.Image = MdiSvgImage.FromStream(stream);
```

To show the same SVG many times, load it once and share the `MdiSvgImage`.

### What is supported

| | WPF | WinForms |
|---|---|---|
| Filled `<path>` shapes | Yes | Yes |
| Circles, rectangles, lines and strokes | No | Yes |
| The SVG's own colours | No, always uses `Foreground` | Yes |

In WinForms, an SVG can load images from the computer or the internet. Only open SVG files that you trust.

## Samples

Run `MDISVG.Wpf.Sample` or `MDISVG.WinForms.Sample`.

## License

- **Code:** [MIT](https://github.com/norawl2190/MDISVG/blob/master/LICENSE.txt). This covers everything except the icons in `MDISVG/SvgFiles`.
- **Icons:** [Material Design Icons](https://pictogrammers.com/library/mdi/) by [Pictogrammers](https://pictogrammers.com/), under the Pictogrammers Free License. Most are under the [Apache License 2.0](https://github.com/norawl2190/MDISVG/blob/master/MDISVG/SvgFiles/LICENSE), and some may have their own license.
- **Brand and logo icons** are [not covered by the icon license](https://pictogrammers.com/docs/general/license/). They belong to their owners, so check that you are allowed to use them.

`MDISVG.WinForms` uses [SVG.NET](https://github.com/svg-net/SVG) (MS-PL), which depends on ExCSS (MIT).

This project is not affiliated with Pictogrammers or Google.

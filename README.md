# MeoRevit: Select Columns & Beams (Revit 2027 add-in)

**Built with Grok Bot.** A small Revit 2027 add-in written in C# on .NET 10. Drag a selection window and only **Structural Columns and Structural Framing (beams)** are selected. Everything else in the window is ignored.

Add-in Revit 2027: quét chọn vùng, chỉ chọn cột kết cấu và dầm.

## Built with Grok

Quyết Trần writes and tests Revit 2027 add-ins with Grok Bot (C#, .NET 10, Revit API). The same Grok Bot agents model, check and document structures in Revit. See [Grok BIM agents](docs/grok-bim-agents.md) and the AI-to-Revit bridge [ARC_2026](https://github.com/quyetmt/ARC_2026).

## Demo

- [AI builds and self-checks a drilled-pier foundation in Revit](https://x.com/quyetmt2806/status/2131962513910861896) (X)
- [Design PDFs to shop drawings, 3-minute recap](https://x.com/quyetmt2806/status/2129820738110558281) (X)
- More Revit + AI workflows: [Grok BIM agents](docs/grok-bim-agents.md)

### Build log (videos show Grok Bot live)

Every video on these channels shows the Grok Bot interface working live in Revit. Each one is a screen recording and a public build log.

- [X](https://x.com/quyetmt2806)
- [Facebook Page: Mẹo Revit & BIM Quyết Trần](https://www.facebook.com/1382418294953686)
- [TikTok](https://www.tiktok.com/@quyetminh77)
- [Instagram](https://www.instagram.com/quyettran9495)
- [LinkedIn](https://www.linkedin.com/in/quyet-tran-078b33158)

<!-- TODO: add a screenshot or GIF of the selection window in Revit 2027 -->

## How it works

- `CotDamFilter` implements `ISelectionFilter` and allows only `OST_StructuralColumns` and `OST_StructuralFraming`.
- `ChonCotDamCommand` (`IExternalCommand`, `TransactionMode.ReadOnly`) calls `Selection.PickObjects` with that filter, sets the picked elements as the current selection and shows the count.
- ESC / Cancel returns `Result.Cancelled`.

## Requirements

- Autodesk Revit 2027 (runs on .NET 10)
- .NET 10 SDK; Visual Studio 2026 or `dotnet build`
- `RevitAPI.dll` and `RevitAPIUI.dll` from the Revit 2027 install folder (Copy Local = false; do not commit Autodesk DLLs)

## Build

The project file `MeoRevit.csproj` targets `net10.0-windows` (x64). By default it references the Revit 2027 API from `C:\Program Files\Autodesk\Revit 2027\` (`RevitDir`). `RevitAPI.dll` and `RevitAPIUI.dll` are referenced with Copy Local off.

```
dotnet build -c Release
```

If Revit 2027 is not in that folder, pass the install directory (with a trailing backslash):

```
dotnet build -c Release -p:RevitDir="C:\Path\To\Revit 2027\"
```

## Install

The manifest `MeoRevit.addin` registers the external command **Chọn Cột & Dầm** (`MeoRevit.ChonCotDamCommand`).

1. Copy `bin/Release/net10.0-windows/MeoRevit.dll` to a folder of your choice.
2. Put `MeoRevit.addin` in `%AppData%\Autodesk\Revit\Addins\2027\` and set `<Assembly>` to the full path of `MeoRevit.dll`.
3. Start Revit 2027 → Add-Ins → External Tools → **Chọn Cột & Dầm**.

## More from me

- [ARC_2026](https://github.com/quyetmt/ARC_2026): ARC MCP Revit, connects Revit to AI apps over MCP
- [WpfControlLibrary202506](https://github.com/quyetmt/WpfControlLibrary202506): drawing, layout and modeling tools, plus a WPF + MVVM template
- [NewAddin-Revit](https://github.com/quyetmt/NewAddin-Revit): an early Revit 2020 WPF exercise
- [X @quyetmt2806](https://x.com/quyetmt2806) · [Facebook Page: Mẹo Revit & BIM Quyết Trần](https://www.facebook.com/1382418294953686)

## License

MIT

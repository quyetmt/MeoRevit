# MeoRevit – Chọn Cột & Dầm (Revit 2027 add-in)

A small Revit 2027 external command: drag a selection window and **only Structural Columns and Structural Framing (beams)** get selected. Everything else in the window is ignored.

Add-in Revit 2027: quét chọn vùng, chỉ cột kết cấu và dầm được chọn.

Source files in this repository:

- `ChonCotDamCommand.cs` — `CotDamFilter` and the `ChonCotDamCommand` external command
- `MeoRevit.csproj` — SDK-style project targeting `net10.0-windows` (x64) for Revit 2027
- `MeoRevit.addin` — Revit 2027 manifest for External Tools

## How it works

- `CotDamFilter` implements `ISelectionFilter` and allows only `OST_StructuralColumns` and `OST_StructuralFraming`.
- `ChonCotDamCommand` (`IExternalCommand`, `TransactionMode.ReadOnly`) calls `Selection.PickObjects` with that filter, then sets the picked elements as the current selection and shows the count.
- ESC / Cancel returns `Result.Cancelled`.

## Requirements

- Autodesk Revit 2027 (runs on .NET 10)
- .NET 10 SDK, C#; Visual Studio 2026 or `dotnet build`
- References: `RevitAPI.dll`, `RevitAPIUI.dll` from the Revit 2027 install folder (Copy Local = false)

## Build

The project targets `net10.0-windows` and, by default, references the Revit 2027 API from `C:\Program Files\Autodesk\Revit 2027\`.

```
dotnet build -c Release
```

If Revit is not in that folder, pass the install directory (including the trailing backslash):

```
dotnet build -c Release -p:RevitDir="C:\Path\To\Revit 2027\"
```

## Install

1. Copy `MeoRevit.dll` to a folder of your choice.
2. Put `MeoRevit.addin` in `%AppData%\Autodesk\Revit\Addins\2027\` and set `<Assembly>` to the full path of `MeoRevit.dll`.
3. Start Revit 2027 → Add-Ins → External Tools → **Chọn Cột & Dầm**.

## Showcase

Public work and Revit tips from Quyết Trần:

- [X profile](https://x.com/quyetmt2806)
- [Grok for Builders application post](https://x.com/quyetmt2806/status/2129567975044727126)
- Revit reels on X:
  - [AI in Revit 2027: Autodesk Assistant](https://x.com/quyetmt2806/status/2129453831947788693)
  - [Building a column schedule with Autodesk Assistant](https://x.com/quyetmt2806/status/2129453819343814990)
  - [Revit 2027 rebar tools for curved structures](https://x.com/quyetmt2806/status/2127037892853711046)
- Facebook Page: [Mẹo Revit & BIM Quyết Trần](https://www.facebook.com/1382418294953686)

## Latest videos

Revit + AI (Grok Bot) demos on a drilled pier and rebar model, English AI voiceover:

- [Presentation: full workflow, from design PDFs to a checked shop sheet](https://x.com/quyetmt2806/status/2129829557079302440) (X, 3:05)
- [Summary: design PDFs to shop drawings in one workflow](https://x.com/quyetmt2806/status/2129820738110558281) (X, 2:57)
- Vietnamese-voice version: [Facebook reel](https://www.facebook.com/reel/4615886878680459/)
- Facebook Page: [Mẹo Revit & BIM Quyết Trần](https://www.facebook.com/1382418294953686)

## More add-ins

- [WpfControlLibrary202506](https://github.com/quyetmt/WpfControlLibrary202506) — Revit 2022–2027 drawing, layout, and modeling tools, plus a modeless WPF + MVVM template.
- [ARC_2026](https://github.com/quyetmt/ARC_2026) — ARC MCP, a Revit 2022–2027 add-in that connects Revit to AI apps over MCP, plus a WPF + MVVM add-in template.

## Earlier work

- [NewAddin-Revit](https://github.com/quyetmt/NewAddin-Revit) — an early Revit 2020 WPF add-in exercise (a source-only public copy).

## What's next

Quyết Trần plans to build more BIM workflows with Grok Bot (Revit 2027 add-ins, model checking, and automation) and to use them for demos on US construction projects. He is applying to Grok for Builders for the usage this work needs.

## About

Made by Quyết Trần (Mẹo Revit & BIM Quyết Trần) for Revit API tutorials. Revit 2027 add-ins are written in C# on .NET 10 with the Revit 2027 API, using Visual Studio 2026 and with help from Grok Bot. Related work includes Revit model checking and Vietnamese Revit tips.

## License

MIT

# Grok BIM agents

**A team of Grok Bot agents that model, check and document structures in Autodesk Revit 2027, driven through the Revit API.**

This page is part of the MeoRevit repository. MeoRevit is the small, complete Revit 2027 add-in in that workflow: window-select only structural columns and beams, written with Grok Bot. The same Grok Bot agents model, check and document structures. The videos below show that work.

Built by [Quyết Trần](https://x.com/quyetmt2806), a BIM/Revit engineer in Vietnam. The repository is MIT licensed.

> From design PDFs to a checked shop-drawing sheet, with the engineer only approving the result.

## Demo

| Video | What it shows |
|---|---|
| [AI builds and self-checks a drilled-pier foundation](https://x.com/quyetmt2806/status/2131962513910861896) (X, 2:38) | 72 drilled piers, 1,921 rebar sets (nearly 10,000 bars) modeled in Revit, then checked against the PDF design |
| [From design PDFs to shop drawings, 3-minute recap](https://x.com/quyetmt2806/status/2129820738110558281) (X, 2:57) | Grok Bot reads the PDFs and the Revit model info, models piers/caps/slab/columns, creates reinforcement, generates shop-drawing views and sheets |
| [Full presentation](https://x.com/quyetmt2806/status/2129829557079302440) (X, 3:05) | The same workflow in full |
| [Vietnamese-voice version](https://www.facebook.com/reel/4615886878680459/) (Facebook) | Same demo, Vietnamese voiceover |

The video files are also attached to the [S07 demo videos release](https://github.com/quyetmt/MeoRevit/releases/tag/s07-demo-videos).

### Build log (videos show Grok Bot live)

Every video on these channels shows the Grok Bot interface working live in Revit. Each one is a screen recording and a public build log.

- [X](https://x.com/quyetmt2806)
- [Facebook Page: Mẹo Revit & BIM Quyết Trần](https://www.facebook.com/1382418294953686)
- [TikTok](https://www.tiktok.com/@quyetminh77)
- [Instagram](https://www.instagram.com/quyettran9495)
- [LinkedIn](https://www.linkedin.com/in/quyet-tran-078b33158)

<!-- TODO: add a 10-second GIF or screenshot of the finished sheet here, e.g. docs/sheet-preview.gif -->

## How it works

```text
 Design PDFs ─┐
 Revit model ─┤        ┌── Structure Modeler ──┐
 (grids,      ├─► BIM Manager ─ Architecture Modeler ─┼─► Revit 2027 model
  levels)     │   (plans,        MEP Modeler           │      │
              │    splits work)  Clash Checker  ◄──────┘      ▼
              └──────────────────────────────────► Drawings & QTO ─► sheets + PDF export
```

Each agent is a Grok Bot with one narrow job and its own instructions:

- **BIM Manager**: reads the task, plans the steps and hands work to the other agents.
- **Structure / Architecture / MEP Modelers**: create elements in Revit through the API.
- **Clash Checker**: reviews the model for conflicts and mismatches.
- **Drawings & QTO**: creates shop-drawing views, sheets and quantity takeoffs, then exports PDF.

Every value the agents write is checked against the design documents before a sheet is exported. The engineer reviews and approves; sheets made by agents are marked "Drawn By AI".

## Related repositories

| Repo | Role |
|---|---|
| [MeoRevit](../README.md) (this repository) | Revit 2027 add-in in C# on .NET 10, written with Grok Bot: window-select only structural columns and beams. |
| [quyetmt/ARC_2026](https://github.com/quyetmt/ARC_2026) | **ARC MCP Revit**: Revit 2022–2027 add-in and MCP server (~290 tools) that lets AI apps such as Grok, Claude and ChatGPT drive Revit. Fork of RevitCortex (MIT, Luigi Dattilo) with per-file ports, an audit log and a one-file installer. |
| [quyetmt/WpfControlLibrary202506](https://github.com/quyetmt/WpfControlLibrary202506) | Revit drawing, layout and modeling tools plus a modeless WPF + MVVM template. |

## Try MeoRevit

This repository is the example you can build here. Requirements: Autodesk Revit 2027, the .NET 10 SDK, and Visual Studio 2026 or `dotnet build`.

From the repository root:

```
dotnet build -c Release
```

`MeoRevit.csproj` targets `net10.0-windows` (x64) and, by default, reads the Revit 2027 API from `C:\Program Files\Autodesk\Revit 2027\`. If Revit is installed elsewhere, pass `-p:RevitDir` as described in the [Build](../README.md#build) section, then follow [Install](../README.md#install). The command appears in Revit 2027 under Add-Ins → External Tools → **Chọn Cột & Dầm**.

## Built with Grok

- Revit 2027 add-ins (C#, .NET 10) are written with Grok Bot.
- Grok Bot agents run the modeling, checking and documentation workflow shown in the videos.
- Every video on the channels in the [build log](#build-log-videos-show-grok-bot-live) shows the Grok Bot interface working live in Revit.
- More demos are posted on [X @quyetmt2806](https://x.com/quyetmt2806).

## Roadmap

- [ ] Screenshots and a short GIF per workflow
- [ ] Prebuilt release of ARC MCP Revit
- [ ] Rebar-check agent with a written pass/fail report
- [ ] Public sample task prompts for each agent

## About

Quyết Trần · BIM/Revit engineer · [X](https://x.com/quyetmt2806) · [LinkedIn](https://www.linkedin.com/in/quyet-tran-078b33158) · [Facebook Page: Mẹo Revit & BIM Quyết Trần](https://www.facebook.com/1382418294953686)

## License

MIT. See [LICENSE](../LICENSE).

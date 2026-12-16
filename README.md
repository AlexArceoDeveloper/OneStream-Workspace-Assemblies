[![Alex Arceo · C#, .NET, AI and OneStream](assets/section-heading.svg)](https://alexarceodeveloper.github.io/portfolio/projects/onestream-workspace-assemblies/)

[Profile](https://github.com/AlexArceoDeveloper)　·　[Portfolio](https://alexarceodeveloper.github.io/portfolio/#projects)　·　[Project 12](https://alexarceodeveloper.github.io/portfolio/projects/onestream-workspace-assemblies/)

# OneStream Workspace Assemblies

[![Q1 2026 · Operating result versus budget · €130,600 actual, €117,000 budget, sample data](assets/financial-preview.svg)](https://alexarceodeveloper.github.io/portfolio/projects/onestream-workspace-assemblies/)

**Monthly and year-to-date operating results, from C# to a dashboard or a dynamic Cube View.**

[Open the sample report](https://alexarceodeveloper.github.io/portfolio/projects/onestream-workspace-assemblies/flash-2026M3.html) · [Install in a test application](docs/deployment.md) · [Portfolio](https://alexarceodeveloper.github.io/portfolio/projects/onestream-workspace-assemblies/) · [Guía en español](docs/es.md)

Why did operating result beat budget by **€6,100** in March? Revenue was €8,500 above plan, but higher expenses absorbed €2,400. The report keeps the sign of a variance separate from its business meaning.

| March 2026 · fictional EUR | Actual | Budget | Δ | Assessment |
| --- | ---: | ---: | ---: | --- |
| Revenue | 120,500 | 112,000 | +8,500 | Favorable |
| Operating expenses | 72,900 | 70,500 | +2,400 | Unfavorable |
| **Operating result** | **47,600** | **41,500** | **+6,100** | **Favorable** |

## Run it locally

Use the .NET 10 SDK from the repository root. No credentials, external packages or OneStream installation are needed for these commands.

```sh
dotnet run --project demo -- 2026M3
dotnet run --project tests/core
dotnet run --project tests/routing
```

Open `flash-2026M3.html` offline. Switch from **Monthly** (+€6,100 in March) to **Year to date** (+€13,600 from January through March). Use Tab to focus the selector and the arrow keys to change the period. Only the selected period prints.

Try `2026M2` for a month with lower sales and lower costs. The console replaces the matching report in the working directory on each run. Input is restricted to the twelve months of 2026.

## Explore the assembly

[WsAssemblyFactory](workspace/WsAssemblyFactory.cs) routes OneStream calls. Each service accepts only its own names. The standalone project and the Workspace Assembly use the same reporting source files. No licensed assemblies are shipped.

| Entry point | Example | What changes |
| --- | --- | --- |
| [XFBR](workspace/ReportingStrings.cs) | `FlashTitle` | Validates the period and builds the caption. |
| [XFBR](workspace/ReportingStrings.cs) | `AccountScope` | Maps an approved selection to an Account filter. |
| [Data Set](workspace/ReportingData.cs) | `FlashVariance` | Three monthly results, with expense direction and zero-budget handling. |
| [Data Set](workspace/ReportingData.cs) | `FlashVarianceYTD` | Same rows and columns, with percentages recalculated from year-to-date totals. |
| [Data Set](workspace/ReportingData.cs) | `FlashTrend` | Monthly operating result and cumulative variance through a period. |
| [Dynamic Cube View](workspace/ReportingViews.cs) | `CV_Flash_Periodic` and `CV_Flash_YTD` | Rebuilds the runtime rows, scenario, view and caption, retaining host columns. |

All three data sets use **synthetic values**. The two Cube Views are designed to evaluate **member expressions in your test cube**. They require account mapping and access to a compatible application. The local HTML renderer is separate from OneStream Report Designer.

### How to use the code

- [Dashboard recipes, trace policy and extension boundaries](docs/recipes.md) — binding strings, adapter settings and operational decisions.
- [Deployment and rollback](docs/deployment.md) — isolate a maintenance unit and integrate with an existing workspace service factory.
- [Native Cube Views](docs/dynamic-views.md) — host requirements, sign convention and refresh tests.
- [Financial model](src/ReportingCore.cs) · [Diagnostic boundary](src/Operation.cs) · [OneStream logging adapter](workspace/WorkspaceRun.cs).

**Verification boundary:** the local suites check arithmetic, input validation, redaction and routing using [handwritten stand-ins](tests/routing/TestDoubles.cs). They cannot prove SDK compatibility or platform behavior. Target: OneStream Platform 9.4.1. Compile and run the [host checks](docs/deployment.md) before any deployment.

Independent educational examples by Alex Arceo. No employer or client code, tenant exports or production financial data.

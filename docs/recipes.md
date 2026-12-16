[![Alex Arceo · C#, .NET, AI and OneStream](../assets/section-heading.svg)](https://alexarceodeveloper.github.io/portfolio/projects/onestream-workspace-assemblies/)

[Perfil](https://github.com/AlexArceoDeveloper)　·　[Portfolio](https://alexarceodeveloper.github.io/portfolio/?lang=es#projects)　·　[Proyecto 12](https://alexarceodeveloper.github.io/portfolio/projects/onestream-workspace-assemblies/?lang=es)　·　[Documentación](../README.md)

# Reporting recipes

## A dashboard a reader can reconcile

Build a test dashboard in `Default / ReportingLab` using [the factory setup](deployment.md). Start with literals. Once the calls resolve, define a monthly parameter named `FlashPeriod` with values `2026M1` through `2026M12`; use the same parameter for header and data.

- Page caption: `XFBR(WSMU,FlashTitle,Period=|!FlashPeriod!|)`
- Monthly variance grid: `{WSMU}{FlashVariance}{Period=|!FlashPeriod!|}`
- Year-to-date variance grid: `{WSMU}{FlashVarianceYTD}{Period=|!FlashPeriod!|}`
- Trend chart: `{WSMU}{FlashTrend}{Period=|!FlashPeriod!|}`
- Account member filter on a separate, ordinary test Cube View: `XFBR(Workspace.Default.ReportingLab.WSMU,AccountScope,Group=Both)`

For each grid/chart adapter choose **Method → BusinessRule**, use the matching Method Query above and give the result the same name as the returned table. Bind both grids to `Metric`, `Actual`, `Budget`, `Variance`, `VariancePct`, `Favorable`. Format the ratio as a percentage **once**.

Chart `Actual` and `Budget` against `Period` in row order, not alphabetical order. Put `CumulativeVariance` on a separate series or KPI. For `2026M3`, its last value should match the year-to-date operating result variance (+€13,600), not March alone (+€6,100). The year-to-date rate is €13,600 / €117,000 ≈ 11.6%, not the sum of monthly rates.

The Account filter uses a shareable workspace and a qualified route. Test `Sales`, `Costs` and `Both` on a separate view because the [dynamic examples](dynamic-views.md) own their runtime rows. Reject arbitrary input; do not concatenate member scripts from a text field.

## Which route should I use?

| Concern | Choose | Why |
| --- | --- | --- |
| Header, label or named scope | XFBR | Returns a string, without building a table. |
| Financial model or typed rows | Data Set | Keeps arithmetic out of display expressions. |
| Output layout controlled entirely in C# | [HTML renderer](../demo/Program.cs) | Reproducible, offline, printable. No OneStream installation. |
| Native paginated report | Data Adapter and Report Designer | Map fields and groups in the designer. A DataTable is not a report layout. |
| Runtime row definitions or POV | Dynamic Cube View | The assembly changes the view definition at runtime; the cube evaluates values. |
| Dimensional facts from a native view | Cube View MD adapter | Dimension columns are useful to pivots. A standard Cube View adapter instead supplies a presentation table. |

## Guardrails for a real deployment

Replace the sample input at the data boundary, not the variance formula. Resolve one authorized entity, currency and period in the calling session. Read the actual/budget pair for **both** accounts at the same grain. Treat missing values as unavailable, never as zero. Convert expense signs once. Call `ReportingCore.Variance(revenue, revenueBudget, expenses, expenseBudget)` with expenses as positive amounts. Do not mix a monthly figure with a year-to-date budget or add a subtotal to its own children.

`VariancePct = (actual - budget) / abs(budget)`. A zero denominator yields database null. A positive expense delta is unfavorable; a reduction in a planned loss is favorable. Compare unrounded decimals, then format for display.

`WorkspaceRun` forwards a safe, fixed-format event to OneStream Error Log on failure. Use the reference in the user-facing exception to match the event. The operation records only a generated ID, an allowlisted route, outcome, error class and elapsed milliseconds. No queries, input values, identities, amounts, stack traces or raw exception messages are forwarded. A failed sink never masks the original outcome; if the sink fails the reference will not be searchable. Success logging is opt-in and off for routine refreshes. The host may produce its own diagnostic events.

The [service API](https://documentation.onestream.com/docs/Content/Developer/API_Reference.html) also exposes hooks for dashboard loading, component actions, data management and dynamic grids. These examples intentionally register **no write-back or workflow actions**. Before adding a write path, design authorization, reconciliation and retry behavior for the target application.

Reference: [OneStream Data Adapters](https://documentation.onestream.com/docs/Content/Presentation/Dashboards/Data%20Adapters.html) · [Service factory routing](https://documentation.onestream.com/docs/Content/Developer/Configure_the_Service_Factory.html) · [XFBR strings](https://documentation.onestream.com/docs/Content/Developer/XFBR_String_Service_Type.html).

using System.Data;
using System.Globalization;
using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using Workspace.__WsNamespacePrefix.__WsAssemblyName;

var period = args.Length == 0 ? "2026M3" : args[0];
if (args.Length > 1 || !Regex.IsMatch(period, @"\A2026M(?:[1-9]|1[0-2])\z"))
{
    Console.Error.WriteLine("Usage: dotnet run --project demo -- 2026M3 (period: 2026M1 to 2026M12)");
    return 2;
}

var title = ReportingCore.FlashTitle(period);
using var data = ReportingCore.DemoVariance(period);
using var cumulative = ReportingCore.DemoVarianceYTD(period);
var monthly = Lines(data);
var ytd = Lines(cumulative);
var month = new DateTime(2026, int.Parse(period.AsSpan(5), CultureInfo.InvariantCulture), 1);
var file = $"flash-{period}.html";
File.WriteAllText(file, Render(WebUtility.HtmlEncode(title), month, monthly, ytd), Encoding.UTF8);
Console.WriteLine($"{title}  /  Fictional data in EUR");
Print("Monthly", monthly);
Print("Year to date", ytd);
Console.WriteLine($"Report: {file}");
return 0;

static Line[] Lines(DataTable table) => table.AsEnumerable().Select(row => new Line(
    row.Field<string>("Metric")!, row.Field<decimal>("Actual"), row.Field<decimal>("Budget"),
    row.Field<decimal>("Variance"), row.Field<decimal?>("VariancePct"), row.Field<bool>("Favorable")
)).ToArray();

static void Print(string scope, Line[] rows)
{
    Console.WriteLine(scope);
    Console.WriteLine($"{"Metric",-20} {"Actual",13} {"Budget",13} {"Variance",13} {"Var. %",9}   Assessment");
    foreach (var row in rows)
        Console.WriteLine($"{row.Name,-20} {Amount(row.Actual),13} {Amount(row.Budget),13} {Delta(row.Variance),13} {row.Percent,9}   {row.Assessment}");
}

static string Amount(decimal value) => value.ToString("#,##0.##", CultureInfo.InvariantCulture);
static string Delta(decimal value) => (value > 0 ? "+" : "") + Amount(value);

static string Render(string title, DateTime month, Line[] monthly, Line[] ytd)
{
    string label = month.ToString("MMMM yyyy", CultureInfo.InvariantCulture);
    string yearRange = month.Month == 1 ? label : "January – " + label;

    return $$"""
        <!doctype html>
        <html lang="en">
        <head>
          <meta charset="utf-8">
          <meta name="viewport" content="width=device-width, initial-scale=1">
          <title>{{title}} · ArceoReporting</title>
          <style>{{Styles()}}</style>
        </head>
        <body>
          <main>
            <header>
              <strong><b>A#</b> ArceoReporting</strong>
              <span>Fictional data · EUR</span>
            </header>
            <div class="toolbar">
              <h1>{{title}}</h1>
              <fieldset>
                <legend class="sr-only">Reporting period</legend>
                <input class="sr-only" type="radio" name="scope" id="monthly" aria-controls="monthly-report" checked>
                <label for="monthly">Monthly</label>
                <input class="sr-only" type="radio" name="scope" id="ytd" aria-controls="ytd-report">
                <label for="ytd">Year to date</label>
              </fieldset>
            </div>
            {{Panel("monthly", "Monthly · " + label, monthly)}}
            {{Panel("ytd", "Year to date · " + yearRange, ytd)}}
            <footer>
              <p><strong>Variance = actual − budget.</strong> Bars left of zero are below budget; bars to the right are above.
              Lower expenses are favorable, as are higher revenue and operating result.</p>
              <p>Operating result = revenue − operating expenses. A dash means the budget is zero, so a percentage is not available.</p>
            </footer>
          </main>
        </body>
        </html>
        """;
}

static string Panel(string id, string range, Line[] rows)
{
    var result = rows.Single(r => r.Metric == "OperatingResult");
    var limit = rows.Max(r => Math.Abs(r.Variance));
    if (limit == 0) limit = 1; // Keep a visible, centred scale for an entirely on-budget period.

    return $$"""
          <section id="{{id}}-report" aria-labelledby="{{id}}-range">
            <div class="summary">
              <div class="result">
                <h2>Operating result <small id="{{id}}-range">{{range}}</small></h2>
                <strong>€{{Amount(result.Actual)}}</strong>
                <p>Budget: €{{Amount(result.Budget)}}</p>
                <span class="{{result.Tone}}">{{result.Percent}} · {{result.Assessment}}</span>
              </div>
              <figure aria-hidden="true">
                <figcaption>Variance from budget <span>EUR</span></figcaption>
                {{string.Join("\n", rows.Select(r => Bar(r, limit)))}}
                <div class="axis"><span>−{{Amount(limit)}}</span><span>0</span><span>+{{Amount(limit)}}</span></div>
              </figure>
            </div>
            <table>
              <caption>Actual vs budget <span>EUR</span></caption>
              <thead><tr>
                <th scope="col">Metric</th><th scope="col">Actual</th><th scope="col">Budget</th>
                <th scope="col">Variance</th><th scope="col">Var. %</th><th scope="col">Assessment</th>
              </tr></thead>
              <tbody>{{string.Join("\n", rows.Select(TableRow))}}</tbody>
            </table>
          </section>
        """;
}

static string Bar(Line row, decimal limit)
{
    var width = (Math.Abs(row.Variance) / limit * 50).ToString("0.####", CultureInfo.InvariantCulture);
    var edge = row.Variance < 0 ? "right" : "left";
    return $$"""
        <div class="bar {{row.Tone}}">
          <span>{{row.Name}}</span>
          <div class="track"><i style="{{edge}}:50%;width:{{width}}%"></i></div>
          <strong>{{Delta(row.Variance)}}</strong>
        </div>
        """;
}

static string TableRow(Line row) => $$"""
    <tr>
      <th scope="row">{{row.Name}}</th>
      <td data-label="Actual">{{Amount(row.Actual)}}</td>
      <td data-label="Budget">{{Amount(row.Budget)}}</td>
      <td data-label="Variance">{{Delta(row.Variance)}}</td>
      <td data-label="Var. %">{{row.Percent}}</td>
      <td class="{{row.Tone}}">{{row.Assessment}}</td>
    </tr>
    """;

static string Styles() => """
    :root {
      --paper:#0e0e0f; --panel:#19191b; --text:#fff7ed; --accent:#f97316;
      --muted:#bcb8b4; --rule:#39393c; --good:#82deb7; --bad:#ffac74;
    }
    * { box-sizing:border-box }
    body {
      margin:0; color:var(--text); background:var(--paper);
      font:16px/1.5 system-ui,sans-serif; font-variant-numeric:tabular-nums;
    }
    main { width:min(1080px,92%); margin:0 auto; padding:32px 0 }
    header,header strong,figcaption,.axis { display:flex; align-items:center; justify-content:space-between }
    header { border-bottom:1px solid var(--rule); padding-bottom:22px; gap:12px; flex-wrap:wrap }
    header strong { gap:10px; font-size:1.08rem }
    header b { background:var(--accent); color:#121212; padding:5px 8px; border-radius:9px }
    header span,h2,figcaption,thead,caption span,td::before {
      font-size:.75rem; letter-spacing:.09em; text-transform:uppercase; color:var(--muted); font-weight:650;
    }
    .toolbar { display:flex; flex-wrap:wrap; gap:20px; align-items:center; justify-content:space-between; margin:34px 0 }
    h1 { font-size:clamp(2rem,4.7vw,3.8rem); line-height:1.1; letter-spacing:-.05em; margin:0 }
    .sr-only { position:absolute; width:1px; height:1px; overflow:hidden; clip-path:inset(50%); white-space:nowrap }
    fieldset {
      display:flex; background:var(--panel); border:1px solid var(--rule); border-radius:14px;
      padding:4px; margin:0; gap:4px; min-width:0;
    }
    label { cursor:pointer; padding:11px 16px; border-radius:10px; font-size:.9rem; font-weight:650; color:var(--muted) }
    label:hover { color:var(--text); background:var(--rule) }
    input:checked + label { background:var(--accent); color:#121212; font-weight:750 }
    input:focus-visible + label { outline:3px solid var(--text); outline-offset:2px }
    main:has(#monthly:checked) #ytd-report,main:has(#ytd:checked) #monthly-report { display:none }
    @supports not selector(:has(*)) {
      fieldset { display:none }
      #ytd-report { margin-top:40px }
    }
    @media (forced-colors:active) {
      input:checked + label { text-decoration:underline; border:2px solid Highlight }
    }
    .summary { display:grid; grid-template-columns:2fr 3fr; background:var(--panel); border:1px solid var(--rule); border-radius:18px }
    .result,figure { padding:clamp(20px,3vw,34px); margin:0; min-width:0 }
    .result { border-right:1px solid var(--rule); align-content:center }
    h2 { color:var(--accent); margin:0 0 6px }
    h2 small { display:block; font-size:.9rem; text-transform:none; letter-spacing:0; font-weight:500; color:var(--muted); margin-top:4px }
    .result strong { font-size:clamp(2rem,4vw,3.4rem); letter-spacing:-.05em; line-height:1.25; overflow-wrap:anywhere }
    .result p { color:var(--muted); margin:4px 0 18px }
    .result span,td:last-child { font-weight:650 }
    .good { color:var(--good) }
    .bad { color:var(--bad) }
    figure { --label:10rem; --value:6rem; font-size:.88rem }
    figcaption { margin-bottom:22px }
    .bar { display:grid; grid-template-columns:var(--label) 1fr var(--value); align-items:center; margin-bottom:12px }
    .bar span { color:var(--text) }
    .bar strong { text-align:right }
    .track { position:relative; height:10px; border-radius:3px; background:var(--rule) }
    .track i { position:absolute; height:100%; background:currentColor; border-radius:2px }
    .track::after { content:""; position:absolute; left:50%; top:-4px; bottom:-4px; width:1px; background:var(--text) }
    .axis { position:relative; margin:0 var(--value) 0 var(--label); font-size:.73rem; color:var(--muted) }
    .axis span:nth-child(2) { position:absolute; left:50%; transform:translateX(-50%) }
    table { width:100%; border-collapse:collapse; text-align:right }
    caption { font-size:1.45rem; font-weight:700; letter-spacing:-.025em; text-align:left; margin:36px 0 10px }
    caption span { margin-left:8px }
    th,td { padding:16px 10px; border-bottom:1px solid var(--rule) }
    th:first-child { text-align:left }
    tbody tr:last-child { background:var(--panel); font-weight:700 }
    footer { margin-top:26px; font-size:.87rem; color:var(--muted) }
    footer strong { color:var(--text) }
    footer p { margin:4px 0 }
    @media screen and (max-width:980px) {
      .summary { grid-template-columns:1fr }
      .result { border:0; border-bottom:1px solid var(--rule) }
      .result p { margin-bottom:6px }
    }
    @media screen and (max-width:760px) {
      table,tbody,caption { display:block }
      thead { position:absolute; width:1px; height:1px; overflow:hidden; clip-path:inset(50%) }
      tbody tr { display:grid; grid-template-columns:repeat(2,minmax(0,1fr)); padding:12px; border-top:1px solid var(--rule); gap:12px }
      th,td { border:0; text-align:left; padding:0 }
      th:first-child,td:last-child { grid-column:1 / -1 }
      td[data-label]::before { content:attr(data-label); display:block }
    }
    @media screen and (max-width:580px) {
      .toolbar { margin:24px 0 }
      fieldset { width:100% }
      label { flex:1; padding-inline:4px; text-align:center }
      .bar { grid-template-columns:1fr auto; gap:9px; margin-bottom:18px }
      .track { grid-area:2 / 1 / 3 / 3 }
      .axis { margin:0 }
    }
    @media print {
      :root { --paper:white; --panel:#f6f6f6; --text:black; --accent:#b94d00; --muted:#444; --rule:#ddd; --good:#086447; --bad:#a43d00 }
      main { width:100%; padding:0 }
      fieldset { display:none }
      .toolbar { margin:22px 0 }
      .result,figure { padding:16px }
      figure { --label:8.5rem; --value:4.5rem; font-size:.77rem }
      th,td { padding:12px 5px; font-size:.85rem }
      .summary,tbody tr { break-inside:avoid }
      .track,header b { print-color-adjust:exact }
    }
    """;

sealed record Line(string Metric, decimal Actual, decimal Budget, decimal Variance, decimal? VariancePct, bool Favorable)
{
    public string Name => Metric switch
    {
        "Revenue" => "Revenue",
        "OperatingExpenses" => "Operating expenses",
        "OperatingResult" => "Operating result",
        _ => throw new InvalidDataException("Unknown report metric.")
    };

    public string Percent => VariancePct?.ToString("+0.0%;-0.0%;0.0%", CultureInfo.InvariantCulture) ?? "—";
    public string Assessment => Variance == 0 ? "On budget" : Favorable ? "Favorable" : "Unfavorable";
    public string Tone => Variance == 0 ? "neutral" : Favorable ? "good" : "bad";
}

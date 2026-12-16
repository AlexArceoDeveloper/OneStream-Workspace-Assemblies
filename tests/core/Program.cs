using System.Data;
using System.Globalization;
using Workspace.__WsNamespacePrefix.__WsAssemblyName;

int checks = 0;
void Check(bool ok, string detail)
{
    if (!ok) throw new InvalidOperationException(detail);
    checks++;
}

void Reject(Action run)
{
    try { run(); }
    catch (ArgumentException) { checks++; return; }
    throw new Exception("Invalid input accepted.");
}

CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("es-ES");
using var zero = ReportingCore.Variance(0, 0, 10, 0);
Check(zero.Rows.Cast<DataRow>().All(row => row.IsNull("VariancePct")), "Undefined denominator");
Check(!zero.Rows[1].Field<bool>("Favorable"), "Over budget expense");
using var negative = ReportingCore.Variance(88, 85, 100, 105);
Check(negative.Rows[1].Field<bool>("Favorable"), "Lower expense");
Check(negative.Rows[2].Field<decimal>("VariancePct") == 0.4m, "Loss reduced from 20 to 12");

using var trend = ReportingCore.DemoTrend("2026M12");
Check(trend.Rows.Count == 12, "Monthly scope");
decimal accumulated = 0;
var actual = new decimal[3];
var budget = new decimal[3];
for (var month = 1; month <= 12; month++)
{
    string key = $"2026M{month}";
    using var report = ReportingCore.DemoVariance(key);
    using var ytd = ReportingCore.DemoVarianceYTD(key);
    decimal Diff(int i) => (decimal)report.Rows[i]["Variance"];
    Check(Diff(2) == Diff(0) - Diff(1), "Variance reconciliation");
    accumulated += Diff(2);
    Check((decimal)trend.Rows[month - 1]["CumulativeVariance"] == accumulated, "Trend reconciliation");
    Check((string)trend.Rows[month - 1]["Period"] == key, "Period sort");
    Check(ytd.Rows.Count == 3 && (decimal)ytd.Rows[2]["Variance"] == accumulated, $"YTD vs trend {key}");
    for (int i = 0; i < 3; i++)
    {
        actual[i] += (decimal)report.Rows[i]["Actual"];
        budget[i] += (decimal)report.Rows[i]["Budget"];
        decimal delta = actual[i] - budget[i];
        DataRow row = ytd.Rows[i];
        Check((decimal)row["Actual"] == actual[i] && (decimal)row["Budget"] == budget[i]
            && (decimal)row["Variance"] == delta, $"YTD totals {key} row {i}");
        Check((decimal)row["VariancePct"] == delta / Math.Abs(budget[i]), $"YTD rate {key} row {i}");
        Check((bool)row["Favorable"] == (i == 1 ? delta <= 0 : delta >= 0), $"YTD direction {key} row {i}");
    }
}
foreach (string period in new[] { "", "2025M1", "2026M0", "2026M01", "2026M13", "2026M1\n", "../2026M2" })
{
    Reject(() => ReportingCore.DemoVariance(period));
    Reject(() => ReportingCore.DemoVarianceYTD(period));
}
Check(ReportingCore.AccountScope("both") == "A#Revenue,A#OperatingExpenses", "Account scope");
Reject(() => ReportingCore.AccountScope("A#Other.Base"));

var events = new List<string>();
Check(Operation.Execute("Demo", () => 1, events.Add) == 1 && events.Count == 0, "Default quiet");
Operation.Execute("Demo", () => 2, events.Add, traceSuccess: true);
Check(events.Single().Contains("result=ok"), "Opt-in trace");
foreach (bool failingSink in new[] { false, true })
{
    events.Clear();
    try
    {
        Operation.Execute<int>("private-name", () => throw new InvalidOperationException("private-data"),
            msg => { events.Add(msg); if (failingSink) throw new Exception("offline"); });
        throw new Exception("Expected a reported fault");
    }
    catch (ReportingFault fault)
    {
        Check(events.Single().Contains(fault.CorrelationId), "Correlation");
        Check(!events[0].Contains("private") && !fault.ToString().Contains("private"), "Redaction");
    }
}
Console.WriteLine($"PASS: {checks} financial, validation and logging checks.");

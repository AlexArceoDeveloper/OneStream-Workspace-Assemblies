using System.Data;
using OneStream.Shared.Common;
using OneStream.Shared.Engine;
using OneStream.Shared.Wcf;
using OneStreamWorkspacesApi;
using Workspace.__WsNamespacePrefix.__WsAssemblyName;

var si = new SessionInfo();
var globals = new BRGlobals();
var workspace = new DashboardWorkspace();
var factory = new WsAssemblyFactory();

IWsAssemblyServiceBase Route(WsAssemblyServiceType type) =>
    factory.CreateWsAssemblyServiceInstance(si, globals, workspace, type, "");

var strings = (ReportingStrings)Route(WsAssemblyServiceType.XFBRString);
var data = (ReportingData)Route(WsAssemblyServiceType.DataSet);
var views = (ReportingViews)Route(WsAssemblyServiceType.DynamicCubeView);
Check(Route(WsAssemblyServiceType.Unsupported) is null, "Unknown service must pass through.");

string Title(string period) => strings.GetXFBRString(si, globals, workspace,
    new DashboardStringFunctionArgs { FunctionName = "FlashTitle", NameValuePairs = { ["Period"] = period } });

DataTable Variance(string period) => (DataTable)data.GetDataSet(si, globals, workspace,
    new DashboardDataSetArgs { DataSetName = "FlashVariance", NameValuePairs = { ["Period"] = period } });

Check(Title("2026M3") == "Operating flash | 2026M3", "Unexpected FlashTitle.");
using var table = Variance("2026M3");
Check(table.Columns.Cast<DataColumn>().Select(c => c.ColumnName).SequenceEqual(
    ["Metric", "Actual", "Budget", "Variance", "VariancePct", "Favorable"]), "Unexpected FlashVariance columns.");
Check(table.Rows.Cast<DataRow>().Select(r => (string)r["Metric"]).SequenceEqual(
    ["Revenue", "OperatingExpenses", "OperatingResult"]), "Unexpected FlashVariance metrics.");
Check(table.TableName == "FlashVariance" && (decimal)table.Rows[2]["Actual"] == 47_600m,
    "Expected March's example operating result.");
using var trend = (DataTable)data.GetDataSet(si, globals, workspace,
    new DashboardDataSetArgs { DataSetName = "FlashTrend", NameValuePairs = { ["Period"] = "2026M3" } });
Check(trend.TableName == "FlashTrend" && trend.Rows.Count == 3 &&
    (decimal)trend.Rows[2]["CumulativeVariance"] == 13_600m, "March cumulative result.");
Check(strings.GetXFBRString(si, globals, workspace,
    new DashboardStringFunctionArgs { FunctionName = "AccountScope", NameValuePairs = { ["Group"] = "Sales" } })
    == "A#Revenue", "Unexpected member filter.");
Check(data.GetDataSet(si, globals, workspace, new DashboardDataSetArgs { DataSetName = "Other" }) is null,
    "Unrelated calls must not get financial sample data.");

foreach (var (member, caption) in new[] { ("YTD", "Year to date"), ("Periodic", "Periodic") })
{
    var item = new CubeViewItem { Name = $"CV_Flash_{member}" };
    item.View.Rows.Add(new CubeViewRow()); // Placeholder supplied by the stored host.
    for (int refresh = 1; refresh <= 3; refresh++)
    {
        var result = views.GetDynamicCubeViewItem(si, null, workspace, item, new DynamicCubeViewArgs());
        Check(result == item && item.Updates == refresh, "Expected one runtime update per refresh.");
        var view = result.View;
        Check(view.CubeViewPovMembers.Scenario.Name == "Actual" && view.CubeViewPovMembers.View.Name == member,
            "Unexpected POV.");
        Check(view.PageCaption == $"Actual flash - {caption}", "Unexpected page caption.");
        Check(view.RowSharingType == CubeViewRowColSharingType.NotUsed, "Shared rows still active.");
        Check(!view.CanModifyData && !view.CanCalculate && !view.CanConsolidate && !view.CanTranslate,
            "Processing or numeric entry still enabled.");
        var rows = view.Rows.Select(r => r.MemberExpansions.Single()).ToArray();
        Check(rows.All(r => r.PrimaryDimTypeName == "Account") && rows.Select(r => r.MemberFilter).SequenceEqual(
            ["A#Revenue", "A#OperatingExpenses", "GetDataCell(A#Revenue - A#OperatingExpenses):Name(Revenue less operating expenses)"]),
            "Unexpected or duplicated row definitions.");
    }
}

var other = new CubeViewItem { Name = "CV_Flash_YTD_Archive" };
other.View.PageCaption = "Original";
Check(views.GetDynamicCubeViewItem(si, null, workspace, other, new DynamicCubeViewArgs()) == other &&
    other.Updates == 0 && other.View.PageCaption == "Original", "An unrelated view changed.");

const string invalid = "invalid-period-marker";
CheckRejected(() => Title(invalid));
CheckRejected(() => Variance(invalid));

Console.WriteLine("PASS: local routing, title, data table, repeated views, pass-through and redaction (test doubles only).");

void CheckRejected(Action run)
{
    BRApi.ErrorLog.Entries.Clear();
    try { run(); }
    catch (XFException fault)
    {
        Check(!fault.ToString().Contains(invalid), "Invalid period leaked into the exception.");
        Check(BRApi.ErrorLog.Entries.Count == 1 && !BRApi.ErrorLog.Entries[0].Contains(invalid),
            "Expected one sanitized log entry.");
        return;
    }
    throw new Exception("Invalid period was not rejected.");
}

static void Check(bool condition, string message)
{
    if (!condition) throw new Exception(message);
}

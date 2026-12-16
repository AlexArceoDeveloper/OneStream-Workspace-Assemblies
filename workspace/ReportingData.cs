using System;
using OneStream.Finance.Database;
using OneStream.Finance.Engine;
using OneStream.Shared.Common;
using OneStream.Shared.Database;
using OneStream.Shared.Engine;
using OneStream.Shared.Wcf;
using OneStreamWorkspacesApi;
using OneStreamWorkspacesApi.V800;

namespace Workspace.__WsNamespacePrefix.__WsAssemblyName
{
    public class ReportingData : IWsasDataSetV800
    {
        public object GetDataSet(SessionInfo si, BRGlobals brGlobals, DashboardWorkspace workspace,
            DashboardDataSetArgs args)
        {
            return WorkspaceRun.Execute<object>(si, "DataSet", () =>
            {
                if (string.Equals(args.DataSetName, "FlashVariance", StringComparison.OrdinalIgnoreCase))
                    return ReportingCore.DemoVariance(args.NameValuePairs.XFGetValue("Period", string.Empty));

                if (string.Equals(args.DataSetName, "FlashVarianceYTD", StringComparison.OrdinalIgnoreCase))
                    return ReportingCore.DemoVarianceYTD(args.NameValuePairs.XFGetValue("Period", string.Empty));

                if (string.Equals(args.DataSetName, "FlashTrend", StringComparison.OrdinalIgnoreCase))
                    return ReportingCore.DemoTrend(args.NameValuePairs.XFGetValue("Period", string.Empty));

                // No fallback to a query or a sample table for unrecognised names.
                return null;
            });
        }
    }
}

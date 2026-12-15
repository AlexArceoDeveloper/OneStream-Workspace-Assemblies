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
    public class ReportingStrings : IWsasXFBRStringV800
    {
        public string GetXFBRString(SessionInfo si, BRGlobals brGlobals, DashboardWorkspace workspace,
            DashboardStringFunctionArgs args)
        {
            return WorkspaceRun.Execute(si, "XFBR", () =>
            {
                if (string.Equals(args.FunctionName, "FlashTitle", StringComparison.OrdinalIgnoreCase))
                    return ReportingCore.FlashTitle(args.NameValuePairs.XFGetValue("Period", string.Empty));

                if (string.Equals(args.FunctionName, "AccountScope", StringComparison.OrdinalIgnoreCase))
                    return ReportingCore.AccountScope(args.NameValuePairs.XFGetValue("Group", string.Empty));

                return null;
            });
        }
    }
}

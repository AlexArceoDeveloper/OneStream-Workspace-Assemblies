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
    internal static class WorkspaceRun
    {
        // Each call captures only its own session. Normal view refreshes do not write to Error Log.
        internal static T Execute<T>(SessionInfo si, string route, Func<T> body)
        {
            try
            {
                return Operation.Execute(route, body,
                    message => BRApi.ErrorLog.LogMessage(si, message));
            }
            catch (ReportingFault fault)
            {
                // Operation already logged a safe diagnostic. Do not log the original exception again.
                throw new XFException(si, fault);
            }
        }
    }
}

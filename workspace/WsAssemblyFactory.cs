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
    public class WsAssemblyFactory : IWsAssemblyServiceFactory
    {
        public IWsAssemblyServiceBase CreateWsAssemblyServiceInstance(
            SessionInfo si,
            BRGlobals brGlobals,
            DashboardWorkspace workspace,
            WsAssemblyServiceType wsAssemblyServiceType,
            string itemName)
        {
            // The individual services own function, dataset and Cube View selection.
            switch (wsAssemblyServiceType)
            {
                case WsAssemblyServiceType.XFBRString:
                    return new ReportingStrings();
                case WsAssemblyServiceType.DataSet:
                    return new ReportingData();
                case WsAssemblyServiceType.DynamicCubeView:
                    return new ReportingViews();
                default:
                    return null;
            }
        }
    }
}

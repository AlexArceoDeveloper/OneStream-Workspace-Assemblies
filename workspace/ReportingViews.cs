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
    public class ReportingViews : IWsasDynamicCubeViewV800
    {
        private const string Revenue = "A#Revenue";
        private const string Expenses = "A#OperatingExpenses";

        public CubeViewItem GetDynamicCubeViewItem(
            SessionInfo si, IWsasDynamicCubeViewApiV800 api, DashboardWorkspace workspace,
            CubeViewItem cubeViewItem, DynamicCubeViewArgs args)
        {
            return WorkspaceRun.Execute(si, "DynamicView", () =>
            {
                bool ytd = string.Equals(cubeViewItem.Name, "CV_Flash_YTD", StringComparison.OrdinalIgnoreCase);
                if (!ytd && !string.Equals(cubeViewItem.Name, "CV_Flash_Periodic", StringComparison.OrdinalIgnoreCase))
                    return cubeViewItem;

                var view = cubeViewItem.GetCubeView(si);
                view.CanModifyData = false;
                view.CanCalculate = false;
                view.CanTranslate = false;
                view.CanConsolidate = false;
                view.CubeViewPovMembers.Scenario.Name = "Actual";
                view.CubeViewPovMembers.View.Name = ytd ? "YTD" : "Periodic";
                view.PageCaption = ytd ? "Actual flash - Year to date" : "Actual flash - Periodic";

                // The host supplies columns. This service owns the entire runtime row axis.
                view.RowSharingType = CubeViewRowColSharingType.NotUsed;
                view.Rows.Clear();
                view.Rows.Add(AccountRow(Revenue));
                view.Rows.Add(AccountRow(Expenses));
                // Expenses are positive amounts in this example.
                view.Rows.Add(AccountRow($"GetDataCell({Revenue} - {Expenses}):Name(Revenue less operating expenses)"));

                cubeViewItem.SetCubeView(si, view);
                return cubeViewItem;
            });
        }

        private static CubeViewRow AccountRow(string filter)
        {
            var row = new CubeViewRow();
            row.MemberExpansions.Add(new CubeViewMemberExpansion
            {
                PrimaryDimTypeName = "Account",
                MemberFilter = filter
            });
            return row;
        }
    }
}

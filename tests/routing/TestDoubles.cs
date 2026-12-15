// Handwritten test doubles only. These stand-ins exercise our routing, not SDK
// compatibility, OneStream factory resolution, cube evaluation or rendering.
// Do not deploy this file or reference it in the application assembly.
using OneStream.Shared.Common;
using OneStream.Shared.Wcf;
using OneStreamWorkspacesApi;

// Empty imports used by the linked service sources.
namespace OneStream.Finance.Database { }
namespace OneStream.Finance.Engine { }
namespace OneStream.Shared.Database { }

namespace OneStream.Shared.Common
{
    public sealed class SessionInfo { }
    public sealed class BRGlobals { }
    public sealed class XFException : Exception
    {
        public XFException(SessionInfo si, Exception cause) : base(cause.Message, cause) { }
    }

    public sealed class Arguments : Dictionary<string, string>
    {
        public string XFGetValue(string key, string fallback) => this.GetValueOrDefault(key, fallback);
    }
}

namespace OneStream.Shared.Engine
{
    public static class BRApi
    {
        public static class ErrorLog
        {
            public static List<string> Entries { get; } = new();
            public static void LogMessage(SessionInfo si, string message) => Entries.Add(message);
        }
    }
}

namespace OneStream.Shared.Wcf
{
    public sealed class DashboardWorkspace { }
    public sealed class DynamicCubeViewArgs { }
    public sealed class DashboardStringFunctionArgs
    {
        public string FunctionName { get; init; }
        public Arguments NameValuePairs { get; } = new();
    }
    public sealed class DashboardDataSetArgs
    {
        public string DataSetName { get; init; }
        public Arguments NameValuePairs { get; } = new();
    }

    public sealed class CubeViewItem
    {
        public string Name { get; init; }
        public CubeView View { get; private set; } = new();
        public int Updates { get; private set; }
        public CubeView GetCubeView(SessionInfo si) => View;
        public void SetCubeView(SessionInfo si, CubeView view) { View = view; Updates++; }
    }
    public enum CubeViewRowColSharingType { Shared, NotUsed }
    public sealed class CubeView
    {
        public string PageCaption { get; set; }
        public bool CanModifyData = true, CanCalculate = true, CanTranslate = true, CanConsolidate = true;
        public CubeViewRowColSharingType RowSharingType { get; set; }
        public TestPov CubeViewPovMembers { get; } = new();
        public List<CubeViewRow> Rows { get; } = new();
    }
    public sealed class TestPov
    {
        public TestMember Scenario { get; } = new();
        public TestMember View { get; } = new();
    }
    public sealed class TestMember { public string Name { get; set; } }
    public sealed class CubeViewRow
    {
        public List<CubeViewMemberExpansion> MemberExpansions { get; } = new();
    }
    public sealed class CubeViewMemberExpansion
    {
        public string PrimaryDimTypeName { get; set; }
        public string MemberFilter { get; set; }
    }
}

namespace OneStreamWorkspacesApi
{
    public enum WsAssemblyServiceType { Unsupported, DynamicCubeView, DataSet, XFBRString }
    public interface IWsAssemblyServiceBase { }
    public interface IWsAssemblyServiceFactory
    {
        IWsAssemblyServiceBase CreateWsAssemblyServiceInstance(
            SessionInfo si, BRGlobals globals, DashboardWorkspace workspace, WsAssemblyServiceType type, string itemName);
    }
}
namespace OneStreamWorkspacesApi.V800
{
    public interface IWsasDynamicCubeViewApiV800 { }
    public interface IWsasDynamicCubeViewV800 : IWsAssemblyServiceBase
    {
        CubeViewItem GetDynamicCubeViewItem(SessionInfo si, IWsasDynamicCubeViewApiV800 api,
            DashboardWorkspace workspace, CubeViewItem item, DynamicCubeViewArgs args);
    }
    public interface IWsasDataSetV800 : IWsAssemblyServiceBase
    {
        object GetDataSet(SessionInfo si, BRGlobals globals, DashboardWorkspace workspace, DashboardDataSetArgs args);
    }
    public interface IWsasXFBRStringV800 : IWsAssemblyServiceBase
    {
        string GetXFBRString(SessionInfo si, BRGlobals globals, DashboardWorkspace workspace, DashboardStringFunctionArgs args);
    }
}

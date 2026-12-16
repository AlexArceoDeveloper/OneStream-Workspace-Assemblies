[![Alex Arceo · C#, .NET, AI and OneStream](../assets/section-heading.svg)](https://alexarceodeveloper.github.io/portfolio/projects/onestream-workspace-assemblies/)

[Profile](https://github.com/AlexArceoDeveloper)　·　[Portfolio](https://alexarceodeveloper.github.io/portfolio/#projects)　·　[Project 12](https://alexarceodeveloper.github.io/portfolio/projects/onestream-workspace-assemblies/)　·　[README](../README.md)

# Deploy ArceoReporting in OneStream

Use a non-production application. Start with `Default > ReportingLab` for the
dashboard tests. Enabling dynamic Cube Views can affect other views in the
workspace, so check the existing factory before changing workspace properties.

**Compatibility.** This guide targets OneStream Platform
[9.4.1](https://documentation.onestream.com/docs/Content/Release%20Notes/941/9%204%201%20Release%20Notes%20OneStream.html)
and the native C# Workspace Assembly editor. Dynamic Cube Views are a
[9.0 feature (PF6-6983)](https://documentation.onestream.com/docs/Content/Release%20Notes/906/9%200%206%20Release%20Notes%20OneStream.html).
`V800` is part of the API names; it does not mean this three-service package
runs on 8.x. On a different release, compare the generated service signatures
with these files and compile against that installation before rollout.

**Verification scope.** Service routing and call formats were checked against
the [API reference](https://documentation.onestream.com/docs/Content/Developer/API_Reference.html)
and [C# service examples](https://dev.onestream.com/docs/solution-exchange/solution-build-package-document/dev-standards/patterns/assembly-services).
An isolated C# check with substitute types verified that the factory returns
the three intended services and returns `null` for an unsupported request.
Compilation in OneStream, factory resolution and rendering with actual metadata
remain unverified. The checks below are expected outcomes, not a deployment log.

## 1. Create and compile the assembly

1. In **Application > Presentation > Workspaces**, open `Default`. Create a
   maintenance unit called `ReportingLab`. If it already exists, confirm that it
   is safe to use and record any existing **Workspace Assembly Service** values
   on both the unit and the workspace. Do not select the
   [system maintenance unit named Default](https://documentation.onestream.com/docs/Content/Developer/Create_an_Assembly.html);
   it has no Assemblies node.
2. In **ReportingLab > Assemblies**, create `ArceoReporting` with **Compiler
   Language = C#**. If an assembly of that name already exists, review it and
   export a backup before updating any files.
3. In **Assembly Files > Files > Add File**, create each file below. Enter the
   base name without `.cs`, choose the indicated **Source Code Type** and leave
   **Compiler Action** at **(Use Default)**. Replace each generated file's
   contents with the full matching source. Keep
   `Workspace.__WsNamespacePrefix.__WsAssemblyName` intact wherever it appears.

| Repository file | Source Code Type |
| --- | --- |
| [ReportingCore.cs](../src/ReportingCore.cs) | Standard Class |
| [Operation.cs](../src/Operation.cs) | Standard Class |
| [WorkspaceRun.cs](../workspace/WorkspaceRun.cs) | Standard Class |
| [WsAssemblyFactory.cs](../workspace/WsAssemblyFactory.cs) | Service Factory |
| [ReportingStrings.cs](../workspace/ReportingStrings.cs) | XFBR String Service |
| [ReportingData.cs](../workspace/ReportingData.cs) | Data Set Service |
| [ReportingViews.cs](../workspace/ReportingViews.cs) | Dynamic Cube View Service |

Save and **Compile** the entire assembly. Resolve all errors before registration.
Do not paste test doubles, project files or test programs into OneStream.

## 2. Choose a factory scope

Set **Assemblies > Workspace Assembly Service** on the selected object to
`ArceoReporting.WsAssemblyFactory` (no file extension), then save. Do not
overwrite a competing registration. An existing factory must retain its routes;
have its owner integrate any new routes before continuing at that scope.

| Scope | Property owner | Dashboard Page Caption | Data adapter Method Query |
| --- | --- | --- | --- |
| Local (start here) | Maintenance unit `ReportingLab` | `XFBR(WSMU,FlashTitle,Period=2026M3)` | `{WSMU}{FlashVariance}{Period=2026M3}` |
| Workspace (optional, no competing factory) | Workspace `Default` | `XFBR(WS,FlashTitle,Period=2026M3)` | `{WS}{FlashVariance}{Period=2026M3}` |

`WSMU` resolves the calling unit first and can fall back to its workspace;
`WS` goes directly to the workspace. A successful `WSMU` test alone does not
prove the local property was set. Check the property itself. See
[factory lookup rules](https://documentation.onestream.com/docs/Content/Developer/Configure_the_Service_Factory.html).

## 3. Run the dashboard checks

1. In `ReportingLab`, create a test dashboard. Paste the selected
   [XFBR call](https://documentation.onestream.com/docs/Content/Developer/XFBR_String_Service_Type.html)
   into **Page Caption**, save and open the dashboard. Expect
   `Operating flash | 2026M3`.
2. In the same unit, create a [data adapter](https://documentation.onestream.com/docs/Content/Presentation/Dashboards/Data%20Adapters.html).
   Set **Command Type = Method**, **Method Type = BusinessRule** and use the
   matching [Method Query](https://documentation.onestream.com/docs/Content/Developer/Data_Set_Service_Type.html)
   from the table. Save and select **Test Data Adapter**. Look for three
   metrics (`Revenue`, `OperatingExpenses`, `OperatingResult`) and six columns:
   `Metric`, `Actual`, `Budget`, `Variance`, `VariancePct`, `Favorable`.
3. For `2026M3`, expect an `OperatingResult` variance of +€6,100. Replace
   `FlashVariance` with `FlashVarianceYTD` in the same query and test again.
   Expect the same rows and columns, with +€13,600 for January through March.
   This should match the final `CumulativeVariance` in `FlashTrend`.
4. If both registrations are in use, repeat with the `WS` calls. A failure only
   on that route points to the workspace property. Check names and compilation
   before changing any existing routing.

## 4. Check the two dynamic Cube Views

OneStream's [Dynamic Cube Views procedure](https://documentation.onestream.com/docs/Content/Developer/Dynamic_Cube_Views.html)
places the assembly in the same unit as the views and registers the factory on
the **workspace**. Do not assume dashboard tests prove that the local property
alone activates this hook. If workspace registration conflicts with an existing
factory, stop here until its owner has integrated the route.

Follow the [host view setup](dynamic-views.md) in `ReportingLab`. Set **Advanced >
Cube View Properties > Dynamic > Is Dynamic = True** on the two test views.
Open both for the same valid entity and a period after month one. Expect
`CV_Flash_YTD` to use Actual / YTD and `CV_Flash_Periodic` to use Actual /
Periodic. Check that numeric input is disabled, that revenue, expenses and
their difference appear once after refresh, and that unrelated views retain
their layout. These views read cube intersections; the dashboard sample is not
a control total for the cube.

## Rollback

Turn **Is Dynamic** off for the new test views and detach the test dashboard
expressions and adapter calls. Restore only the registration properties changed
during this exercise. If updating an existing assembly, restore its backup
and recompile it. Verify the previous routes before removing any test objects.

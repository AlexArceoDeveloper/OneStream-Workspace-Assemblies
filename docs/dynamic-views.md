[![Alex Arceo · C#, .NET, AI and OneStream](../assets/section-heading.svg)](https://alexarceodeveloper.github.io/portfolio/projects/onestream-workspace-assemblies/)

[Profile](https://github.com/AlexArceoDeveloper)　·　[Portfolio](https://alexarceodeveloper.github.io/portfolio/#projects)　·　[Project 12](https://alexarceodeveloper.github.io/portfolio/projects/onestream-workspace-assemblies/)　·　[README](../README.md)

# Native flash Cube Views

[ReportingViews.cs](../workspace/ReportingViews.cs) builds three account rows at run time on two stored Cube Views. Both use the native OneStream cube, not a dashboard data set. They retain the host's columns, entity, time and other POV selections.

| Stored Cube View | Scenario / View | Page caption |
| --- | --- | --- |
| `CV_Flash_YTD` | `S#Actual:V#YTD` | Actual flash - Year to date |
| `CV_Flash_Periodic` | `S#Actual:V#Periodic` | Actual flash - Periodic |

## Set up in OneStream 9.4.1

1. Follow [deployment](deployment.md) to compile the C# assembly `ArceoReporting` in maintenance unit `ReportingLab`. For dynamic Cube Views, set **Workspace Assembly Service** on the **workspace** `Default` to `ArceoReporting.WsAssemblyFactory`. A local `WSMU` dashboard test does not verify this hook. If the workspace already has a factory, have its owner integrate the route instead of overwriting it.
2. In the same unit, create a Cube View with the first name above. Choose a valid cube and POV, a Time column with filter `T#POV`, and a placeholder Account row. Leave row sharing off. Do not override Account, Scenario or View in the columns. Set **Can Modify Data**, **Can Calculate**, **Can Translate** and **Can Consolidate** to False on the stored view too.
3. Set **Advanced → Cube View Properties → Dynamic → Is Dynamic** to True. Save and copy the view under the second name. Confirm both have the flag enabled.

The sample requires `Actual`, `A#Revenue` and `A#OperatingExpenses`. Map the two account constants and scenario to your application before deployment. The third row uses `GetDataCell(A#Revenue - A#OperatingExpenses)` and assumes positive expenses. If expenses are stored as negative values, change the subtraction to addition. This row calculates a difference for display; it does not post a value.

## Verify

Open both views for the same entity and a period after the first in the year. For example, with periodic revenue and expenses of 120 and 45, the last row should show 75. If the year-to-date values are 300 and 110, it should show 190. Refresh twice: the service replaces the runtime rows on each call, so there should still be three rows. Other view names pass through unchanged.

The service does not save design changes. Disabling **Is Dynamic** exposes the stored layout. Numeric entry and processing commands are disabled, but **Can Modify Data** does not prevent annotations. Keep application permissions in force.

OneStream references: [Dynamic Cube Views](https://documentation.onestream.com/docs/Content/Developer/Dynamic_Cube_Views.html), [service API](https://documentation.onestream.com/docs/Content/Developer/API_Reference.html), [GetDataCell expressions](https://documentation.onestream.com/docs/Content/Design%20and%20Reference/Cube%20Views/GetDataCell%20Types.html), [read-only settings](https://documentation.onestream.com/docs/Content/PDFs/Presentation_Guide.pdf#page=181).

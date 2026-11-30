# Weather Forecast: .NET MAUI Use Case Sample

## Demo GIF

![Weather Forecast Demo](WeatherForecastDemo.gif)

The bundled animation illustrates the interface, not verified API availability or platform execution.

## Overview

Weather Forecast demonstrates an online weather dashboard built with .NET MAUI and Syncfusion controls. A city name is resolved through Open-Meteo geocoding, followed by a forecast request for current, hourly, and daily conditions. The interface combines condition summaries, forecast collections, and charts with explicit loading, refresh, and error state.

Separate desktop and mobile pages share WeatherViewModel. This network-dependent demonstration is not an offline product or severe-weather warning system.

## Features

- London is the initial selected city. Fifteen popular city names seed suggestions; these are local suggestions rather than live geocoding autocomplete results.
- City search retrieves the first matching geocoding result and displays its name with country code when available. Selecting an autocomplete suggestion triggers the search command.
- Current conditions include temperature, apparent temperature, humidity, wind speed, description, and an icon-derived emoji. Daily arrays provide the current day's high and low when available.
- The hourly service mapper selects up to eight entries whose parsed timestamps are not before the device's current time. If none qualify, it falls back to the first eight parseable entries; upcoming-only output is therefore not guaranteed.
- Daily mapping produces date labels, high, low, average temperature, condition descriptions, and emoji, marking the day with the highest maximum temperature.
- Pull-to-refresh reloads weather without the full-page loading overlay. The refresh command resets its indicator in a finally block, while errors become view-model messages.
- Windows and Mac Catalyst use the desktop page; other compiled targets use the mobile page. This choice is a compilation condition, not runtime window-width detection.

## Controls Used

Actual dashboard XAML includes the following controls:

| Control | Role |
|---|---|
| `SfAutocomplete` | City entry and seeded suggestions |
| `SfCartesianChart` | Hourly and daily chart presentations |
| `SfListView` | Forecast collection presentation |
| `SfLinearProgressBar` | Temperature and metric presentation |
| `SfPullToRefresh` | Refresh gesture and command binding |
| `SfBadgeView` | Badge presentation |
| `SfBusyIndicator` | Loading feedback |
| `SfTabView`, `SfTabItem` | Mobile tabbed content |

Chart declarations include SplineSeries, SplineAreaSeries, and ColumnSeries with category and numerical axes. Native MAUI layouts, labels, and borders compose the surrounding interface. Cards and Gauges packages are referenced in the project, but neither SfCardView nor a gauge control is instantiated in these dashboard XAML files. Package presence alone is not evidence of a displayed control.

## Platforms

`WeatherForecast.csproj` specifies the following frameworks and minimum operating-system versions:

| Platform | Target framework | Minimum OS |
|---|---|---|
| Android | `net10.0-android` | 21.0 |
| iOS | `net10.0-ios` | 15.0 |
| Mac Catalyst | `net10.0-maccatalyst` | 15.0 |
| Windows | `net10.0-windows10.0.19041.0` | 10.0.17763.0 |

Android is always declared. iOS and Mac Catalyst are appended on non-Linux hosts, and Windows only on Windows hosts. Apple builds still need suitable Apple tooling and signing arrangements. Windows is configured as unpackaged. These are project declarations, not a tested support matrix.

## Setup

Prepare the .NET 10 SDK, matching MAUI workloads, and a MAUI-capable IDE supporting the selected target. Install the platform SDKs and configure an emulator, simulator, or physical device. Apple targets require the appropriate Apple build environment and signing configuration. Internet access is necessary for dependency restoration and weather retrieval.

Open `WeatherForecast.sln` in the IDE and choose the WeatherForecast application as the startup project. Allow NuGet restoration and review diagnostics. Syncfusion package references use floating versions; record the versions resolved in your environment when investigating dependency behavior.

Review the license placeholder in MauiProgram through your approved licensing process without committing a real key. The weather service sends no API key; no forecast credential needs configuration. Choose an available target and device, build through the IDE, and launch with its debugger after resolving workload or signing issues.

Allow London's initial request to finish, search for another city, and inspect conditions and forecasts. On mobile, explore the tabs. Pull to refresh; inspect displayed errors before retrying.

## Architecture

MauiProgram configures Syncfusion Core, fonts, a typed HttpClient registration for WeatherService, and transient view models, pages, and AppShell. App creates a window containing the injected shell. AppShell chooses its dashboard with WINDOWS or MACCATALYST compilation symbols.

Both pages call InitializeAsync from OnAppearing rather than starting a network operation in the view-model constructor. Initialization skips loading when data already exists or a load is active. WeatherViewModel implements INotifyPropertyChanged manually and exposes search, city-load, and refresh commands; result application is dispatched to the main thread.

WeatherService applies a twenty-second HttpClient timeout, geocodes with a result count of one, and requests seven forecast days with automatic API timezone selection. It maps JSON response models to WeatherResult, HourlyForecast, and DailyForecast objects, translating WMO codes into descriptions and icons. The view model replaces observable forecast collections and exposes formatted display properties. No database or persistent cache participates in this flow.

## Project Structure

- `WeatherForecast.sln`: solution beside this README and the demo GIF.
- `WeatherForecast/Views/`: desktop and mobile dashboard XAML with lifecycle and selection handlers.
- `WeatherForecast/ViewModels/WeatherViewModel.cs`: commands, loading flags, errors, and display state.
- `WeatherForecast/Services/WeatherService.cs`: geocoding, forecast requests, mapping, and condition helpers.
- `WeatherForecast/Models/`: API response and presentation result types.
- `WeatherForecast/Converters/`: PercentToRectConverter for presentation binding.
- `WeatherForecast/Resources/` and `Platforms/`: styles, fonts, assets, and native configuration.

## Licensing

MauiProgram contains a placeholder Syncfusion registration call inside a broad exception handler. That handler does not prove licensing success. Obtain the appropriate entitlement and follow official registration guidance without exposing keys. Open-Meteo usage remains subject to its applicable service terms; this README does not grant vendor or sample redistribution rights.

## Limitations

There is no persistent forecast cache, offline fallback, or location-disambiguation picker. Daily precipitation probability is requested but not mapped into daily presentation objects. Wind is labeled m/s in the view model without an explicit API wind-unit parameter or conversion; do not assume unit correctness. Hourly filtering compares API-local timestamps against device time without explicit timezone reconciliation. Runtime and deployment validation remain pending because dotnet is absent from this workspace.

## Troubleshooting

For an unknown city, check spelling or choose a more distinctive name; geocoding uses only one result. For request failures, inspect connectivity, service availability, and the displayed error. If initial loading stalls, inspect OnAppearing initialization and main-thread dispatch rather than adding constructor network calls. For evaluation warnings, review license registration. For XAML or build errors, inspect restored package versions, platform workloads, and IDE diagnostics.

## Documentation

- [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/)
- [Open-Meteo documentation](https://open-meteo.com/en/docs)
- [Syncfusion MAUI documentation](https://help.syncfusion.com/maui/overview)
- [Syncfusion license registration](https://help.syncfusion.com/maui/licensing/overview)

# Weather Forecast: .NET MAUI Use Case Sample

## Demo GIF

![Weather Forecast Demo](WeatherForecastDemo.gif)

The animation illustrates the interface, not verified API availability or platform execution.

## Overview

Weather Forecast is an online .NET MAUI dashboard that uses Syncfusion controls to display conditions, forecasts, and charts. Open-Meteo geocoding resolves a city before requests for current, hourly, and daily forecasts; the interface shows loading, refresh, and error states.

## Features

- Start with London or choose from fifteen locally seeded city suggestions. Suggestions are not live geocoding autocomplete results.
- Search using the first geocoding match, displaying its country code when available. Selecting a suggestion triggers search.
- Review temperature, apparent temperature, humidity, wind speed, description, and an icon-derived emoji. Daily arrays supply today's high and low when available.
- View up to eight hourly entries at or after device time. If none qualify, mapping falls back to the first eight parseable entries, so results are not always upcoming.
- Compare daily dates, highs, lows, averages, descriptions, and emoji. The highest daily maximum is marked.
- Pull to refresh without a full-page overlay. Errors become view-model messages; a finally block resets the refresh indicator.
- Use desktop pages on Windows and Mac Catalyst, mobile pages on other compiled targets. Compilation conditions, not runtime width, select the page.

## Controls Used

Dashboard XAML includes these controls:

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

- Chart declarations include SplineSeries, SplineAreaSeries, and ColumnSeries with category and numerical axes.
- Native MAUI layouts, labels, and borders compose surrounding UI.
- Cards and Gauges packages are referenced, but these dashboards do not instantiate SfCardView or a gauge. A package reference alone does not establish control use.

## Platforms

`WeatherForecast.csproj` specifies these frameworks and minimum OS versions:

| Platform | Target framework | Minimum OS |
|---|---|---|
| Android | `net10.0-android` | 21.0 |
| iOS | `net10.0-ios` | 15.0 |
| Mac Catalyst | `net10.0-maccatalyst` | 15.0 |
| Windows | `net10.0-windows10.0.19041.0` | 10.0.17763.0 |

- Android is always declared. iOS and Mac Catalyst are appended on non-Linux hosts, and Windows only on Windows hosts. Apple builds still need suitable Apple tooling and signing arrangements. Windows is configured as unpackaged.
- These declarations are not a tested support matrix.

## Setup

### Requirements

- Prepare the .NET 10 SDK, matching MAUI workloads, and a MAUI-capable IDE supporting your target. Install the platform SDKs and configure an emulator, simulator, or physical device.
- Apple targets require an appropriate Apple build environment and signing configuration. Internet access is necessary for dependency restoration and weather retrieval.

### Project and configuration

- Open `WeatherForecast.sln` in IDE tooling; select WeatherForecast as startup project. Allow NuGet restoration and review diagnostics.
- Syncfusion package references use floating versions; record resolved versions when investigating dependencies.
- Review the license placeholder in MauiProgram through approved licensing processes without committing a real key. The weather service sends no API key; no forecast credential needs configuration.
- Choose an available target and device, build through the IDE, and launch with its debugger after resolving workload or signing issues.

### Try the sample

- Allow London's initial request to finish, search for another city, and inspect conditions and forecasts. On mobile, explore the tabs. Pull to refresh; inspect displayed errors before retrying.

## Architecture

1. MauiProgram configures Syncfusion Core, fonts, a typed HttpClient for WeatherService, and transient view models, pages, and AppShell. App creates a window with the injected shell; WINDOWS or MACCATALYST symbols select its desktop dashboard.
2. Desktop and mobile pages share WeatherViewModel. Both call InitializeAsync from OnAppearing, not the view-model constructor. Initialization skips loading if data exists or another load is active.
3. WeatherService uses a twenty-second timeout, geocodes one result, and requests seven forecast days with automatic API timezone selection. It maps JSON to WeatherResult, HourlyForecast, and DailyForecast, translating WMO codes into descriptions and icons.
4. WeatherViewModel manually implements INotifyPropertyChanged and provides search, city-load, and refresh commands. It applies results on the main thread, replaces observable forecast collections, and exposes formatted properties. There is no database or persistent cache.

## Project Structure

- `WeatherForecast.sln`: solution beside this README and the demo GIF.
- `WeatherForecast/Views/`: desktop and mobile dashboard XAML with lifecycle and selection handlers.
- `WeatherForecast/ViewModels/WeatherViewModel.cs`: commands, loading flags, errors, and display state.
- `WeatherForecast/Services/WeatherService.cs`: geocoding, forecast requests, mapping, and condition helpers.
- `WeatherForecast/Models/`: API response and presentation result types.
- `WeatherForecast/Converters/`: PercentToRectConverter for presentation binding.
- `WeatherForecast/Resources/` and `Platforms/`: styles, fonts, assets, and native configuration.

## Licensing

- MauiProgram contains a placeholder Syncfusion registration call inside a broad exception handler. That handler does not prove licensing success. Obtain appropriate entitlement and follow official registration guidance without exposing keys.
- Open-Meteo usage remains subject to its applicable service terms; this README does not grant vendor or sample redistribution rights.

## Limitations

- Weather retrieval needs a network connection. This is not an offline product or severe-weather warning system.
- There is no persistent forecast cache, offline fallback, or location-disambiguation picker.
- Daily precipitation probability is requested but not mapped into daily presentation objects.
- Wind is labeled m/s without an explicit API wind-unit parameter or conversion. Do not assume the displayed unit is correct.
- Hourly filtering compares API-local timestamps with device time without explicit timezone reconciliation.
- Runtime and deployment validation remain pending because this workspace lacks dotnet.

## Troubleshooting

- **Unknown city:** check spelling or use a more distinctive name; geocoding uses only one result.
- **Request failures:** check connectivity, service availability, and the displayed error before retrying.
- **Initial loading stalls:** check OnAppearing initialization and main-thread dispatch rather than adding constructor network calls.
- **Evaluation warnings:** check license registration.
- **XAML or build errors:** check restored package versions, platform workloads, and IDE diagnostics.

## Documentation

- [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/)
- [Open-Meteo documentation](https://open-meteo.com/en/docs)
- [Syncfusion MAUI documentation](https://help.syncfusion.com/maui/overview)
- [Syncfusion license registration](https://help.syncfusion.com/maui/licensing/overview)

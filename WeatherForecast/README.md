# Weather Forecast: .NET MAUI Use Case Sample

![Weather Forecast Demo](WeatherForecastDemo.gif)

## Overview

Use Weather Forecast to compare current conditions and short-term forecasts for a city. The .NET MAUI dashboard retrieves weather from Open-Meteo and presents it with Syncfusion controls. It is a learning sample, not a severe-weather alert or safety service.

## Features

- Start with London or choose from fifteen locally seeded city suggestions. Suggestions are not live geocoding autocomplete results.
- Search using the first geocoding match, displaying its country code when available. Selecting a suggestion triggers search.
- Review temperature, apparent temperature, humidity, wind speed, description, and an icon-derived emoji. Daily arrays supply today's high and low when available.
- View up to eight hourly entries at or after device time. If none qualify, mapping falls back to the first eight parseable entries, so results are not always upcoming.
- Compare daily dates, highs, lows, averages, descriptions, and emoji. The highest daily maximum is marked.
- Pull to refresh without a full-page overlay. Errors become view-model messages; a finally block resets the refresh indicator.
- Use desktop pages on Windows and Mac Catalyst, mobile pages on other compiled targets. Compilation conditions, not runtime width, select the page.

To try it, launch the app, search for a city or choose one of the suggestions, review the current and forecast views, then pull to refresh. The service needs internet access but no forecast API key.

## Controls Used

Dashboard XAML includes these controls:

| Control | Role |
|---|---|
| `SfAutocomplete` | City input with the fifteen local suggestions |
| `SfCartesianChart` | Hourly temperature trend and daily high/low comparison |
| `SfListView` | Hourly forecast rows |
| `SfLinearProgressBar` | Shows current temperature within the day's low-to-high range |
| `SfPullToRefresh` | Re-fetches weather for the selected city |
| `SfBadgeView` | Marks the warmest day in the forecast |
| `SfBusyIndicator` | Shows initial and full-page loading |
| `SfTabView`, `SfTabItem` | Separates today's and following-days content on mobile |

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

## Quick Start and Setup

### Requirements

- Prepare the .NET 10 SDK, matching MAUI workloads, and a MAUI-capable IDE supporting your target. Install the platform SDKs and configure an emulator, simulator, or physical device.
- Apple targets require an appropriate Apple build environment and signing configuration. Internet access is necessary for dependency restoration and weather retrieval.

### Project and configuration

1. Install the .NET 10 SDK and the MAUI workload for your target. Prepare platform tools and a device, emulator, or simulator.
2. Open `WeatherForecast.sln`, select the `WeatherForecast` app project, and restore packages in your IDE. Some Syncfusion package versions are floating.
3. Review the license placeholder in `MauiProgram.cs`; configure licensing securely. No Open-Meteo forecast credential is needed.
4. Select a target and launch from the IDE. Search a city, inspect the dashboard, and use pull-to-refresh to request updated data.

## Architecture

1. `MauiProgram.cs` configures Syncfusion, fonts, the weather HTTP service, and pages. The app opens a Shell dashboard; build symbols choose the desktop page on Windows and Mac Catalyst, and the mobile page elsewhere.
2. Both pages use `WeatherViewModel` for search, loading, errors, and refresh. The first request starts when the page appears.
3. `WeatherService.cs` asks Open-Meteo to find one city and return current conditions plus seven forecast days. It converts the response into the app's display models.
4. Forecasts are held in memory and replaced after a successful request. There is no database or saved forecast history.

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
## Troubleshooting

- **Unknown city:** check spelling or use a more distinctive name; geocoding uses only one result.
- **Request failures:** check connectivity, service availability, and the displayed error before retrying.
- **Initial loading stalls:** check OnAppearing initialization and main-thread dispatch rather than adding constructor network calls.
- **Evaluation warnings:** check license registration.
- **XAML or build errors:** check restored package versions, platform workloads, and IDE diagnostics.

## Documentation

- [.NET MAUI installation guide](https://learn.microsoft.com/dotnet/maui/get-started/installation)
- [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/)
- [Open-Meteo documentation](https://open-meteo.com/en/docs)
- [Syncfusion MAUI documentation](https://help.syncfusion.com/maui/overview)
- [Syncfusion license registration](https://help.syncfusion.com/maui/licensing/overview)

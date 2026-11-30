# Stock Chart: .NET MAUI Use Case Sample

## Demo GIF

![Stock Chart Demo](stock-chart-demo.gif)

The bundled animation previews the sample interface. It does not establish successful deployment or runtime validation on all configured platforms.

## Overview

Stock Chart is a .NET MAUI financial-visualization demonstration using Syncfusion charting and supporting controls. It combines packaged stock data, watchlist workflows, chart-type selection, date ranges, trendlines, and settings in desktop and compact layouts.

The application reads seven bundled JSON files rather than subscribing to market prices. Its charts are intended for interface exploration and software learning, not investment decisions. There is no brokerage connection, order execution, or live quote service. Presentation state is coordinated by a partial view model and page code-behind rather than a remotely hosted application backend.

## Features

- **Stock selection:** loads Apple, Facebook, Google, Microsoft, Nestle, Netflix, and Tesla datasets from application assets, then exposes stock and watchlist selection workflows.
- **Chart types:** constructs candle, hollow candle, OHLC/HiLo, line, area, column, step-line, step-area, and range-column series. Value-series variants bind closing prices; financial variants use the appropriate OHLC fields.
- **Trendlines:** offers linear, exponential, logarithmic, polynomial, power, and moving-average overlays. Overlay visibility can be toggled and overlays removed. Polynomial order and moving-average period are fixed in the series-construction code.
- **Ranges:** supports preset and custom date selection, range-selector interaction, zoom synchronization, committed range restoration, and zoom reset.
- **Watchlists:** supplies create, edit, delete, favorite, stock-addition, and stock-removal workflows with confirmation or selection popups.
- **Settings:** uses a draft model for tooltip, logarithmic-axis, inverted-axis, opposed-axis, and range-control choices before applying changes.
- **Responsive presentation:** an 800-unit page-width breakpoint coordinates compact presentation, including mobile picker and stock-drawer behavior. Popup presentation also considers page lifecycle and window activation.

## Controls Used

The following controls are referenced in `MainPage.xaml` or its associated implementation:

| Control | Demonstrated role |
|---|---|
| `SfCartesianChart` | Price series and trendline overlays |
| `SfRangeSelector` | Visible-range selection |
| `SfPopup` | Settings, information, disclaimer, and watchlist workflows |
| `SfComboBox` | Selection inputs |
| `SfCalendar` | Custom date-range selection |
| `SfTabView`, `SfTabItem` | Tabbed presentation |
| `SfChipGroup` | Grouped choices |
| `SfRadioButton` | Exclusive settings choices |
| `SfTextInputLayout` | Labeled input presentation |
| `SfButton` | Chart and workflow actions |
| `SfBusyIndicator` | Loading presentation |

The project references the sliders package, but the page does not instantiate `SfSlider`. A package dependency is not itself evidence of a rendered control.

## Platforms

`StockChart.csproj` declares these target frameworks and minimum OS values:

| Platform | Target framework | Minimum OS |
|---|---|---|
| Android | `net10.0-android` | 21.0 |
| iOS | `net10.0-ios` | 15.0 |
| Mac Catalyst | `net10.0-maccatalyst` | 15.0 |
| Windows | `net10.0-windows10.0.19041.0` | 10.0.17763.0 |

Android is unconditional. Apple targets are added on non-Linux hosts, while Windows is added only on Windows. Apple builds and deployment still need an appropriate Mac toolchain and signing setup. Target declarations are not a record of tested device support.

## Setup

1. Prepare an IDE with .NET MAUI support, the .NET 10 SDK, platform-specific MAUI workloads, and the required native SDKs. Select a suitable emulator, simulator, or device. Confirm the IDE supports the framework and `.slnx` solution format rather than assuming a particular IDE release.
2. Open `StockChart.slnx`, select the application project, and allow NuGet restore in the IDE. CommunityToolkit.Mvvm is referenced at 8.4.2; Syncfusion packages use floating versions, so resolved dependencies can change between restores.
3. Review the license-registration placeholder in `MauiProgram.cs` and arrange valid registration under applicable Syncfusion terms without committing a real key. No external market-data account, endpoint, or quote credential is required.
4. Select the target framework and deployment device through the IDE, build, and investigate restore or platform diagnostics before starting the application.
5. Review the disclaimer, choose a stock, compare chart types and date ranges, add a trendline, and open settings. Explore watchlist workflows and compact layout on suitable devices. Changes affect the demonstration, not a trading account.

## Architecture

`MauiProgram` configures Syncfusion and fonts. Unlike applications that register all presentation dependencies in the service container, `MainPage` directly constructs `StockChartViewModel` with a new `StockDataService`. The same view model becomes the binding context for the page and workflow popups.

`StockDataService.LoadAsync` opens packaged `Stocks/` JSON assets, deserializes case-insensitively, validates required stock identity and candle fields, rejects duplicate dates, sorts candles by date, and returns stocks ordered by company. Candle models include volume, but this does not imply a separate volume-indicator series is displayed.

View-model partial files divide chart construction, stock selection, watchlists, ranges, mobile pickers, and workflows. Page partial files handle native chart surfaces, responsive layout, and popup interactions. Collection and property-change events connect presentation state to the controls. `PopupPresentation` centralizes popup styling; lifecycle checks and cleanup protect interactions during navigation and window teardown.

## Project Structure

- `StockChart.slnx`: solution beside this README and the demo GIF.
- `StockChart/MainPage.xaml` and `.xaml.cs`: primary interface, construction, and lifecycle wiring.
- `StockChart/MainPage.ChartSurface.cs`: chart interaction implementation.
- `StockChart/MainPage.MobileLayout.cs`: compact layout and drawer behavior.
- `StockChart/MainPage.PopupWorkflows.cs`: popup orchestration.
- `StockChart/ViewModels/`: partial coordinator, settings draft, picker items, and trendline state.
- `StockChart/Services/` and `Models/`: packaged-data loader and stock/candle/watchlist types.
- `StockChart/Helpers/` and `Converters/`: popup presentation and stock equality conversion.
- `StockChart/Resources/` and `Platforms/`: JSON datasets, visual assets, styles, and native configuration.

## Licensing

Syncfusion components require an appropriate license under Syncfusion's terms, including any applicable trial or community eligibility. The checked-in registration value is a placeholder, not a usable license. Keep real keys out of shared documentation and source history. Review applicable repository terms separately before redistributing sample content.

## Limitations

Packaged prices are static examples, not current or guaranteed market information. Watchlist and settings workflows do not provide durable portfolio storage or synchronization. There is no brokerage integration or order system. Fixed trendline parameters and supported chart choices demonstrate selected capabilities rather than a complete technical-analysis product. No investment advice is provided.

## Troubleshooting

For an empty chart, inspect loading diagnostics and the selected stock and date range. Missing or invalid packaged JSON can fail validation before chart construction. Confirm assets retain their `Stocks/` logical paths. For unexpected range changes, inspect custom dates and zoom state before changing datasets. For popup problems, consider page activation and sizing. Evaluation warnings require valid license registration; build failures require compatible restored packages and platform tooling.

## Documentation

See [Microsoft .NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/), [Syncfusion Cartesian Charts](https://help.syncfusion.com/maui/cartesian-charts/overview), and [Syncfusion license registration](https://help.syncfusion.com/maui/licensing/overview). Static inspection supports this description; package restore, builds, range interactions, popup behavior, and device rendering remain pending because `dotnet` is unavailable in the audit environment.

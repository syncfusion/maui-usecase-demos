# Stock Chart: .NET MAUI Use Case Sample

## Demo GIF

![Stock Chart Demo](stock-chart-demo.gif)

The animation previews the sample interface. It does not prove successful deployment or runtime validation on all configured platforms.

## Overview

Stock Chart lets you explore packaged stock prices with .NET MAUI and Syncfusion charts. Desktop and compact layouts offer watchlists, chart types, date ranges, trendlines, and settings without a market-data account.

## Features

- Select Apple, Facebook, Google, Microsoft, Nestle, Netflix, or Tesla from bundled JSON datasets, or choose stocks through watchlists.
- Compare candle, hollow candle, OHLC/HiLo, line, area, column, step-line, step-area, and range-column charts. Value series use closing prices; financial series use the relevant OHLC fields.
- Add linear, exponential, logarithmic, polynomial, power, or moving-average trendlines. Toggle or remove overlays; polynomial order and moving-average period are fixed in construction code.
- Use preset or custom dates, range selection, synchronized zoom, committed range restoration, and zoom reset.
- Create, edit, delete, or favorite watchlists. Add or remove stocks with selection or confirmation popups.
- Review draft settings before applying tooltip, logarithmic-axis, inverted-axis, opposed-axis, or range-control changes.
- Explore compact pickers and the stock drawer at the 800-unit page-width breakpoint. Popup presentation also considers page lifecycle and window activation.

## Controls Used

These controls appear in `MainPage.xaml` or its implementation:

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

The sliders package is referenced, but the page does not instantiate `SfSlider`. A package dependency alone does not establish control use.

## Platforms

`StockChart.csproj` declares these frameworks and minimum OS values:

| Platform | Target framework | Minimum OS |
|---|---|---|
| Android | `net10.0-android` | 21.0 |
| iOS | `net10.0-ios` | 15.0 |
| Mac Catalyst | `net10.0-maccatalyst` | 15.0 |
| Windows | `net10.0-windows10.0.19041.0` | 10.0.17763.0 |

- Android is unconditional. Apple targets are added on non-Linux hosts, while Windows is added only on Windows. Apple builds and deployment still need an appropriate Mac toolchain and signing setup.
- Target declarations are not a record of tested device support.

## Setup

### Requirements

- Prepare an IDE with .NET MAUI support, the .NET 10 SDK, platform-specific MAUI workloads, and the required native SDKs. Select an emulator, simulator, or device.
- Confirm the IDE supports the framework and `.slnx` solution format without assuming an IDE release.

### Project and configuration

- Open `StockChart.slnx`, select the application project, and allow NuGet restore in the IDE. CommunityToolkit.Mvvm is referenced at 8.4.2; Syncfusion packages use floating versions, so resolved dependencies can change between restores.
- Review the license-registration placeholder in `MauiProgram.cs` and arrange valid registration under applicable Syncfusion terms without committing a real key. No external market-data account, endpoint, or quote credential is required.
- Select the target framework and deployment device through the IDE, build, and investigate restore or platform diagnostics before starting the application.

### Try the sample

- Review the disclaimer, choose a stock, compare chart types and date ranges, add a trendline, and open settings. Explore watchlist workflows and compact layout on suitable devices. Changes affect the demonstration, not a trading account.

## Architecture

1. `MauiProgram` configures Syncfusion and fonts. `MainPage` directly creates `StockChartViewModel` with a new `StockDataService`, rather than resolving all presentation dependencies from a service container. Page and workflow popups share that binding context.
2. `StockDataService.LoadAsync` opens packaged `Stocks/` JSON, deserializes case-insensitively, and validates required stock identity and candle fields. It rejects duplicate dates, sorts candles by date, and returns stocks ordered by company. Candle models contain volume; this does not imply a displayed volume-indicator series.
3. View-model partial files divide chart construction, stock selection, watchlists, ranges, mobile pickers, and workflows. Page partial files handle chart surfaces, responsive layout, and popup interactions.
4. Collection and property-change events update controls. `PopupPresentation` centralizes popup styling; lifecycle checks and cleanup protect navigation and window teardown.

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

- Syncfusion components require an appropriate license under Syncfusion's terms, including any applicable trial or community eligibility. The checked-in registration value is a placeholder, not a usable license.
- Keep real keys out of shared documentation and source history. Review applicable repository terms separately before redistributing sample content.

## Limitations

- Seven bundled JSON files supply static prices, not current or guaranteed market information. Use charts for interface exploration and learning, not investment decisions.
- There is no live quote subscription, brokerage connection, or order execution. The sample provides no investment advice.
- Watchlists and settings do not provide durable portfolio storage or synchronization.
- Fixed trendline parameters and selected chart types are not a complete technical-analysis product.
- A partial view model and page code-behind coordinate presentation, not a remote backend.

## Troubleshooting

- **Empty chart:** check loading diagnostics, selected stock, and date range. Invalid or missing JSON can fail validation before chart construction; assets must retain their `Stocks/` logical paths.
- **Unexpected range changes:** check custom dates and zoom state before changing datasets.
- **Popup problems:** check page activation and sizing.
- **Evaluation warnings:** check valid license registration.
- **Build failures:** check restored package compatibility and platform tooling.

## Documentation

See [Microsoft .NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/), [Syncfusion Cartesian Charts](https://help.syncfusion.com/maui/cartesian-charts/overview), and [Syncfusion license registration](https://help.syncfusion.com/maui/licensing/overview). Static inspection supports this description; package restore, builds, range interactions, popup behavior, and device rendering remain pending because `dotnet` is unavailable in the audit environment.

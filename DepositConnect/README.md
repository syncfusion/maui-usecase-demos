# Deposit Connect: .NET MAUI Use Case Sample

![Deposit Connect Demo](deposit-connect-demo.gif)

## Overview

Deposit Connect shows a deposit-opening workflow in .NET MAUI. A customer reviews existing deposits, explores and compares Fixed and Recurring products, plans a new deposit, reviews the projected maturity, and creates the deposit in memory. It uses Syncfusion .NET MAUI controls, MVVM, and light and dark `ResourceDictionary` themes.

The sample uses synthetic data only. It does not call a bank, payment or account service, and it does not use AI. The calculations and validation are deterministic.

## Features

- **My Deposits**: a ledger of Savings, Fixed and Recurring deposits. Expand a deposit to see its details and its three most recent activities.
- **Deposit actions**: View Activity filters by date range and activity type. Download Statement exports the activity rows as a CSV file. Rename Deposit accepts up to 40 characters and shows a live counter. Close Account and Request Early Closure ask for an acknowledgement first. Closure is simulated.
- **Explore Products**: Fixed and Recurring products, product details, and comparison. Select two or three products to compare them.
- **Open New Deposit**: choose a product, then enter the deposit name, funding account, amount or monthly contribution, tenure and start date. A certificate preview shows the entered values, and a review step shows the result before the deposit is created.
- **Calculations**: quarterly compounding with the Indian standard bank method, rounded to two decimal places. Early-closure estimates use the product's reduction rate.
- **Theme and balance masking**: Light (default) or Dark theme, and a toggle that hides balances. The choices are saved between launches.
- **Reduced motion**: follows the operating system preference. The sample has no in-app switch for it.
- **Responsive layout**: the desktop command bar appears at 768 dp and wider. Below 768 dp the app shows a mobile top bar and a floating add button that opens Open New Deposit.

## Controls Used

| Control | Sample responsibility |
|---|---|
| `SfTabView`, `SfTabItem` | My Deposits and Explore Products tabs on the hub page |
| `SfExpander` | Expandable deposit rows in the ledger, and collapsible sections in the review sheet |
| `SfListView` | Deposit ledger and product list on the hub page |
| `SfSegmentedControl` | Fixed and Recurring category switch on Explore Products, and the product type switch in Open New Deposit |
| `SfCheckBox` | Product selection for comparison, and the acknowledgements in the closure and review sheets |
| `SfRadioButton` | Single product choice in Open New Deposit |
| `SfComboBox` | Funding account and tenure in the planner |
| `SfNumericEntry` | Amount in the planner |
| `SfDatePicker` | Start date selection |
| `SfStepProgressBar` | Step indicator for the Open New Deposit flow |
| `SfPopup` | Desktop dialogs for actions, comparison, details and the planner |
| `SfBottomSheet` | Mobile sheets for the same actions |
| `SfShimmer` | Loading placeholder on the hub page |
| `SfButton` | Actions across the pages and sheets |

- The sample mixes the `Syncfusion.Maui.Toolkit` controls (for example `SfSegmentedControl`, `SfExpander`, `SfShimmer`, `SfBottomSheet`) with standalone packages (Buttons, Inputs, ListView, Picker, ProgressBar) for the controls the Toolkit does not provide.

## Calculation notes

- Fixed deposits use quarterly compounding. Recurring deposits use a standard bank formula that assumes whole quarters (3-month steps); other month counts are a fractional-quarter approximation, which is fine for a demo.
- Early-closure adjustments apply the rate reduction over the full contracted tenure, not the months completed. This is a deliberate simplification for the demo.
- Statement CSV fields that start with `=`, `+`, `-` or `@` (other than signed amounts) are prefixed with `'` so spreadsheets do not run them as formulas.

## Platforms

`DepositConnect/DepositConnect.csproj` declares these targets and minimum operating-system values:

| Platform | Target framework | Minimum OS |
|---|---|---|
| Android | `net10.0-android` | 21.0 |
| iOS | `net10.0-ios` | 15.0 |
| Mac Catalyst | `net10.0-maccatalyst` | 15.0 |
| Windows | `net10.0-windows10.0.19041.0` | 10.0.17763.0 |

The Windows target is added only on a Windows host.

## Quick Start and Setup

### Requirements

- .NET 10 SDK with the .NET MAUI workload
- Android SDK and JDK for Android builds, Xcode for iOS and Mac Catalyst builds, and the Windows App SDK for Windows builds
- Syncfusion .NET MAUI packages, restored from NuGet. The project uses `Version="*"`, so restores pick the latest release.

### Project and configuration

1. Open `DepositConnect.slnx` in this sample folder. The application project is `DepositConnect/DepositConnect.csproj`.
2. Restore NuGet packages in your IDE. Check the restore diagnostics if restore fails.
3. Optional: set the `SYNCFUSION_LICENSE_KEY` environment variable to your Syncfusion license key. `MauiProgram.cs` registers the key at startup when the variable has a value. Without it the app runs with the Syncfusion evaluation behaviour. Do not put a real key in source control.
4. Choose a target and launch the app. No account, backend or payment credential is needed.

### Try the sample

1. On My Deposits, expand a deposit. Open View Activity, change the filters, and use Download Statement.
2. On Explore Products, select two or three products and open the comparison.
3. Choose Open New Deposit, pick a product, enter the details in the planner, review the result, and create the deposit. The new deposit is stored in memory and listed first in My Deposits for the current run.

## Architecture

1. `MauiProgram.cs` registers Syncfusion, the fonts and the services. Settings, theme, navigation, data, calculation, validation, session and statement export are singletons behind interfaces. The hub, explore and planner view models are singletons. The `OpenDepositViewModel` and the four page types are transient.
2. `DepositDataService` loads the JSON files in `Data/`, which are embedded in the app. `DepositSessionService` keeps the deposits, activities and new deposits in memory for the running process.
3. `DemoTimeProvider` fixes "today" at 01 Dec 2026, so the figures and validation are the same on every run.
4. `NavigationService` defines the route names for the pages: `hub`, `open/choose`, `open/plan` and `open/created`.
5. Layout switches at 768 dp. Desktop shows dialogs in `SfPopup`, and mobile shows the same content in `SfBottomSheet`. The modal content is shared between the two.
6. `ThemeService` applies the Light or Dark resource dictionary. `SettingsService` saves the theme and balance masking with `Preferences`.
7. Calculations are in `DepositCalculationService` and checks are in `DepositValidationService`. Code-behind only handles presentation.

## Project Structure

The sample folder contains the README, the solution file, the demo GIF, and this project's specification and design records. The application lives in `DepositConnect/`:

- `Views/`: pages (`DepositHubPage`, `OpenChoosePage`, `OpenPlanPage`, `OpenCreatedPage`), shared controls and modal content.
- `ViewModels/`: hub, explore, planner and open-deposit state and commands.
- `Models/`: deposit, product, activity and account types.
- `Services/`: data loading, calculation, validation, session, navigation, theme, settings, time and statement export.
- `Data/`: synthetic `Products.json`, `Deposits.json`, `Activities.json` and `Accounts.json`.
- `Controls/` and `Converters/`: icon and step definitions, and value converters.
- `Resources/`: styles, themes, fonts, application icon and splash assets.
- `Platforms/`: Android, iOS, Mac Catalyst and Windows startup code.

`docs/` holds the specification (`spec.md`) and the task list (`tasks.md`). `design/` holds the design references and `design-validation.md`, which records the layout checks and the accepted differences.

## Licensing

- Syncfusion components require a license under Syncfusion's terms, including any applicable trial or community eligibility. Follow the registration guidance below.
- Keep real license keys out of source control. Set `SYNCFUSION_LICENSE_KEY` in the environment of the process that runs the app.

## Limitations

- Data is synthetic and held in memory. Changes are lost when the app restarts.
- "Today" is fixed at 01 Dec 2026. Dates in the sample do not follow the device clock.
- Closure is simulated. No money moves, and no settlement is sent to a bank.
- The Explore Products list has Fixed and Recurring products only. Savings appears only as an existing deposit type.
- The statement download is a CSV file, not a PDF.
- The sample has no Settings or Profile page. The theme and balance toggles are in the top bar.
- The sample does not use AI and does not call an AI service.

## Troubleshooting

- **Restore or build errors:** check the .NET 10 SDK, the MAUI workload, the platform SDKs and the IDE restore diagnostics. Syncfusion versions float, so a new release can change restore results.
- **Syncfusion license or trial message:** check that `SYNCFUSION_LICENSE_KEY` is set in the environment of the running process.
- **Dates differ from the device date:** this is expected. The sample fixes "today" at 01 Dec 2026.
- **Changes disappeared after a restart:** this is expected. The data is in memory only.
- **The statement file opens as CSV:** this is expected. The export writes CSV.

## Documentation

See the [.NET MAUI installation guide](https://learn.microsoft.com/dotnet/maui/get-started/installation), [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/), [Syncfusion MAUI documentation](https://help.syncfusion.com/maui/overview), and [Syncfusion license registration](https://help.syncfusion.com/maui/licensing/overview). The project file and the source code define the configured behaviour of this sample.

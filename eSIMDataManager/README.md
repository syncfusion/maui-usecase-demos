# eSIM Data Manager: Travel eSIM Lifecycle with .NET MAUI

![eSIM Data Manager Demo](esimdatamanagement.gif)

## Overview

eSIM Data Manager walks through a travel eSIM lifecycle with .NET MAUI and Syncfusion controls: browse plans, buy, install, activate, top up, and monitor data usage. Fictional plans and profiles are seeded into an in-memory store at startup. Nothing is sent to a network, carrier, or payment processor.

## Features

- Monitor the active profile on the dashboard: data balance, validity countdown, usage percentage, and a seven-day usage chart with a daily average overlay.
- Manage profiles in Active, Ready to Install, and Expired tabs. Install, activate, top up, renew, and copy the ICCID, SM-DP+ address, or activation code.
- Browse the store with search, destination chips, a coverage filter, network, quota, and duration selectors, and sorting. Plan cards open a purchase popup.
- Top up an active profile from a popup with selectable packs and a price summary.
- Show the activation QR code in a popup.
- "Export Roaming Log" shows a local alert only. No file is written.
- Android and iOS use a phone layout (`MobileHostPage` and `MobilePage`, built in C#). Windows and Mac Catalyst use a `Shell` with three pages.
- A `DEMO ONLY` notice appears on the Dashboard and Store pages.

## Controls Used

- Controls appear in XAML and C#-built interfaces; a package reference alone does not prove use.
- `SfRadialGauge`: usage percentage on the dashboard.
- `SfLinearProgressBar`: usage progress on the dashboard and profile cards.
- `SfCartesianChart`: seven-day usage trend and daily average.
- `SfTabView` and `SfListView`: profile groups on the Profiles page.
- `SfComboBox` and `SfSegmentedControl`: store filters and sorting.
- `SfChip`: destination shortcuts.
- `SfBarcodeGenerator`: activation QR code.
- `SfPopup`: purchase, top-up, and QR dialogs, hosted by `DemoPage`.
- `SfButton`: commands and button styles across the pages.
- CommunityToolkit.Mvvm supports observable state and commands; it is not a visual control library.

## Platforms

`eSIMDataManager.csproj` declares these targets and minimum operating-system values:

| Platform | Target framework | Minimum OS |
|---|---|---|
| Android | `net10.0-android` | 21.0 |
| iOS | `net10.0-ios` | 15.0 |
| Mac Catalyst | `net10.0-maccatalyst` | 15.0 |
| Windows | `net10.0-windows10.0.19041.0` | 10.0.17763.0 |

The project file omits iOS and Mac Catalyst on Linux and adds Windows only on Windows.

## Quick Start and Setup

### Requirements

- Use the .NET 10 SDK, the MAUI workloads needed for your chosen target (`dotnet workload install maui`), and an IDE whose installed MAUI tooling supports that SDK and target.
- Prepare the platform SDK and a device, emulator, simulator, or desktop target. Confirm Apple tooling and signing requirements before selecting an Apple target.
- No account, API key, or service endpoint is required.

### Project and configuration

1. Open `eSIMDataManager.slnx` from this sample folder and select `eSIMDataManager/eSIMDataManager.csproj`.
2. Restore NuGet packages in your IDE. The Syncfusion packages are pinned to version 34.2.6 in the project file.
3. Select a supported target and device, then build and launch from the IDE, or from the command line, for example on Windows:

   ```bash
   dotnet build eSIMDataManager.slnx -t:Run -f net10.0-windows10.0.19041.0
   ```

   Use `-f net10.0-android`, `-f net10.0-ios`, or `-f net10.0-maccatalyst` for other targets.
4. Open the Store, choose a plan, and run the simulated purchase. Then open Profiles to install and activate it, view the QR code, or top it up. The dashboard reflects the result.
5. The sample code does not register a Syncfusion license key. See Licensing before distributing a build.

## Architecture

1. `MauiProgram` calls `ConfigureSyncfusionCore()` and registers `EsimStore`, the dialog and navigation services, and all view models as singletons. Pages and `AppShell` are registered separately; pages are transient.
2. `MainViewModel` aggregates `DashboardViewModel`, `ProfilesViewModel`, `StoreViewModel`, and `TopUpViewModel`, forwards their property changes, and is the binding root of the pages.
3. View model commands call `EsimStore`, which mutates the in-memory profiles and raises `Changed`. The view models refresh and the bound views update.
4. `IDialogService` and `INavigationService` keep alerts and navigation out of the view models. Popup presentation is handled in the view layer by `DemoPage` and the content classes under `Controls/`.
5. `App.CreateWindow` selects `MobileHostPage` on Android and iOS and `AppShell` on the other targets.

## Project Structure

Paths below are relative to `eSIMDataManager/` (the project directory). The solution file, this README, and the demo GIF are in the sample root.

- `AppShell.xaml`: shell hosting the Dashboard, Profiles, and Store pages.
- `Views/`: the three XAML pages, the phone host and page, and `DemoPage` (popup hosting).
- `Controls/`: popup content (QR, top-up, purchase) and bottom-sheet chrome.
- `ViewModels/`: presentation state and commands.
- `Models/`: plan, profile, usage, and top-up types plus enums.
- `Services/`: in-memory store, dialog service, and navigation service with their interfaces.
- `Platforms/`: platform entry points and manifests.
- `Resources/`: fonts, app icon, splash, and styles (`Styles/Colors.xaml`, `Styles/Styles.xaml`).
- `Properties/`: launch settings.

## Licensing

- Syncfusion components require an appropriate license under Syncfusion's terms, including evaluation or Community License eligibility where applicable.
- This sample does not register a license key in code. Without one, the controls run as an evaluation and may show a license notice. Register your own key through a private mechanism such as an environment variable or user secrets; do not commit it.
- Consult the official registration guidance below.

## Limitations

- All data is fictional, held in memory, and resets when the app restarts. There is no backend, account, or persistence.
- Purchase, top-up, renew, and export only update in-memory state and show an alert. No payment is taken and no carrier is contacted.
- The copied SM-DP+ address and activation code, and the QR value on the Profiles page, are fixed sample values and are not tied to the selected profile.
- The pages bind to `MainViewModel`, which forwards members from the child view models. Popup state is managed in `DemoPage`, not in the view models.
- `ProfilesViewModel` calls `Clipboard.Default` directly, not through a service.
- `MobilePage` builds the phone interface in C# and is large; it does not use XAML bindings.
- There is no test project. The Windows target was built; the Android, iOS, and Mac Catalyst targets were not built or run.

## Troubleshooting

- **`workload 'maui-...' not found`:** install the MAUI workload for your SDK with `dotnet workload install maui`, then rebuild.
- **Evaluation notice on Syncfusion controls:** register a valid license key for the installed Syncfusion version, supplied outside source control.
- **Controls render incorrectly or not at all:** confirm `.ConfigureSyncfusionCore()` is called in `MauiProgram.cs`, run a restore, then clean and rebuild.
- **Restore or target errors:** check IDE diagnostics, installed workloads, and package versions. Declaring a target does not install its tools.
- **Phone layout appears instead of the shell (or the reverse):** the layout is chosen at compile time by target in `App.CreateWindow`: Android and iOS use the phone host, other targets use `AppShell`.

## Documentation

- [.NET MAUI installation guide](https://learn.microsoft.com/dotnet/maui/get-started/installation)
- [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/)
- [MAUI MVVM guidance](https://learn.microsoft.com/dotnet/architecture/maui/mvvm)
- [Syncfusion .NET MAUI documentation](https://help.syncfusion.com/maui/introduction/overview)
- [Syncfusion MAUI license registration](https://help.syncfusion.com/maui/licensing/overview)

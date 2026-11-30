# Visitor Pass Management: .NET MAUI Use Case Sample

## Demo GIF

![Visitor Pass Management Demo](VisitorPassManagementDemo.gif)

The animation illustrates the sample interface; it is not evidence of a successful build on every declared platform.

## Overview

Visitor Pass Management lets you explore a receptionist workflow with .NET MAUI and Syncfusion controls. Dashboard analytics, a searchable directory, registration, and digital passes share seeded visitors in memory, without an external account, database, or server.

## Features

- Review status totals, a status doughnut chart, and purpose columns that refresh after store changes.
- Inspect today's activity in visit-time order. The list shows up to eight records; its count includes all matching visitors.
- Search names, hosts, or pass identifiers without case sensitivity. Combine search with status selection or reset filters.
- Register name, host, purpose, contact number, optional vehicle number, visit date, time, and duration.
- Validate ten contact digits, a date that is not past, and an available duration preset.
- Create an Expected visitor with a local pass code. Open details for its barcode and status-based journey.
- Check in Expected or Overdue visitors, check out CheckedIn visitors, or cancel Expected or Overdue visits. These view-model guards differ from the store's broader cancellation rule.
- Apply Light, Dark, or System through ThemeService and UserAppTheme. Theme state lasts across navigation, not restarts.

## Controls Used

The XAML uses these controls:

- `SfDataGrid` renders dashboard activity and directory tables; `SfListView` supplies collection presentations in the pages.
- `SfCartesianChart` with `ColumnSeries` presents visit purposes; `SfCircularChart` with `DoughnutSeries` presents status distribution.
- `SfAvatarView` and `SfBadgeView` appear through reusable visitor avatar and status controls.
- `SfChipGroup` and `SfChip` provide directory status selection; `SfButton` supplies page actions.
- `SfPopup` hosts registration from the dashboard. `SfTextInputLayout`, `SfDatePicker`, and `SfTimePicker` support registration fields and schedule selection.
- `SfBarcodeGenerator` uses QRCode in the directory and Code128 in details. `SfStepProgressBar` renders the visitor journey.
- The custom `SfEntry` class belongs to this project.
- CommunityToolkit.Mvvm supplies observable properties and relay commands; it is separate from the Syncfusion MAUI Toolkit configured during startup.

## Platforms

`VisitorPass.csproj` declares these targets and minimum operating-system versions:

| Platform | Target framework | Minimum OS |
|---|---|---|
| Android | `net10.0-android` | 21.0 |
| iOS | `net10.0-ios` | 15.0 |
| Mac Catalyst | `net10.0-maccatalyst` | 15.0 |
| Windows | `net10.0-windows10.0.19041.0` | 10.0.17763.0 |

- Android is unconditional. iOS and Mac Catalyst are added on non-Linux hosts; Windows is added only on Windows. These declarations do not remove Apple toolchain and signing requirements or prove deployment compatibility.
- Windows uses unpackaged application configuration.

## Setup

### Requirements

- Use the .NET 10 SDK, matching MAUI workloads, and a MAUI-capable IDE that supports the declared targets and solution format. Install your platform's SDKs and prepare an emulator, simulator, or physical device.
- Apple targets require an appropriate Apple build environment and signing configuration.

### Project and configuration

- Open `VisitorPass.slnx` in the IDE and select `VisitorPass` as the startup project. Allow package restoration and inspect dependency diagnostics before building. Syncfusion references use floating versions, so the resolved package set matters when investigating compatibility.
- Review licensing configuration through your organization's approved process without committing credentials. No external API account is required.
- Choose an available target and device, build through the IDE, resolve workload or signing errors, and launch with its debugger.

### Try the sample

- **Initial use:** inspect the seeded dashboard, search the directory, and open a visitor's pass. Use dashboard registration to enter valid visitor and schedule details, then inspect the created pass.
- Exercise only actions available for its current status. Changes are temporary and disappear when the process restarts.

## Architecture

1. `MauiProgram.CreateMauiApp()` configures Syncfusion Core and Toolkit, fonts, and dependency injection. `App.CreateWindow()` resolves DashboardPage within a NavigationPage; AppShell is not the active root.
2. Singleton `IVisitorStore` resolves to VisitorStore. VisitorData seeds its ObservableCollection. Mutations and visitor property changes raise VisitorsChanged, refreshing subscribed dashboard, directory, and details view models.
3. Dashboard registration creates RegisterVisitorView in an SfPopup. A transient registration view model validates input and uses PassCodeGenerator before adding to the store, then navigation opens details. RegisterVisitorPage is a wrapper, not evidence of a wired phone-only route.
4. Details loads the selected pass in OnAppearing. ThemeService applies app theme state without saving preferences.

## Project Structure

- `VisitorPass.slnx`: solution entry point beside this README and the GIF.
- `VisitorPass/Views/`: dashboard, directory, details, registration view, and registration page wrapper.
- `VisitorPass/ViewModels/`: observable page state, registration validation, filtering, and commands.
- `VisitorPass/Models/`: visitors, statuses, hosts, purposes, and analytics data.
- `VisitorPass/Services/`: store interface, seed records, pass generation, and theme state.
- `VisitorPass/Controls/` and `Converters/`: reusable presentation components and binding transformations.
- `VisitorPass/Resources/` and `Platforms/`: styles, fonts, images, and native platform configuration.

## Licensing

- Syncfusion controls require appropriate licensing. No license registration call appears in this project's MauiProgram. Arrange valid registration according to the official guidance and your entitlement; never commit real keys.
- This README does not grant redistribution rights or replace applicable repository and vendor terms.

## Limitations

- Records and theme choices are not persisted. Restarting recreates seed data.
- This is a presentation and state-management sample, not a facility security system. Pass identifiers are local demonstration values, not secure credentials.
- Clearance, sensor, NFC, parking, and synchronization labels do not establish hardware or external-service integration.
- The store has RecomputeOverdue, but automatic scheduling is not established.
- Details uses reflection to set step status, which may be sensitive to Syncfusion package changes.
- Runtime behavior and deployment remain unvalidated because this workspace lacks dotnet.

## Troubleshooting

- **Records disappeared:** restarting recreates the seed collection; changes are temporary.
- **Search looks empty:** clear both search text and status filters.
- **Check-in unavailable:** inspect the visitor's status; both Expected and Overdue visitors can qualify.
- **Missing journey steps or XAML errors:** check resolved package versions and startup handler configuration.
- **Evaluation warnings:** check license registration.
- **Build failures:** check target availability, workloads, and signing in the IDE.

## Documentation

- [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/)
- [Syncfusion MAUI documentation](https://help.syncfusion.com/maui/overview)
- [Syncfusion license registration](https://help.syncfusion.com/maui/licensing/overview)

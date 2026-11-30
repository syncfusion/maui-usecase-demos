# Visitor Pass Management: .NET MAUI Use Case Sample

## Demo GIF

![Visitor Pass Management Demo](VisitorPassManagementDemo.gif)

The animation illustrates the sample interface; it is not evidence of a successful build on every declared platform.

## Overview

Visitor Pass Management demonstrates a receptionist-style visitor workflow using .NET MAUI and Syncfusion controls. Dashboard analytics, a searchable directory, registration, and a digital pass share an in-memory visitor collection. Seed records make the interface useful without an external account, database, or visitor-management server.

This is a presentation and state-management sample, not a facility security system. Labels describing clearance, sensors, NFC, parking, and synchronization are demonstration content. They do not prove communication with access-control hardware or external services.

## Features

- Dashboard status totals, a status doughnut chart, and purpose columns are recalculated when the store reports changes. Today's activity is ordered by visit time and capped at eight records, while its count includes all matching visitors.
- Directory search matches visitor name, host, or pass identifier without case sensitivity. Status selection combines with the search; resetting filters restores the complete collection.
- Registration collects name, host, purpose, contact number, optional vehicle number, visit date, time, and duration. Validation requires ten contact digits, a date that is not in the past, and an available duration preset.
- Successful submission creates an Expected visitor and a locally generated pass code. Selecting a visitor opens details with a barcode and a status-dependent journey display.
- Details exposes check-in for Expected or Overdue visitors, check-out for CheckedIn visitors, and cancellation for Expected or Overdue visitors. These are view-model action guards, distinct from the store's broader cancellation rule.
- ThemeService can apply Light, Dark, or System settings through UserAppTheme. Its singleton lifetime retains state across navigation, not across application restarts.

## Controls Used

These names come from XAML declarations, not package references alone:

- `SfDataGrid` renders dashboard activity and directory tables; `SfListView` supplies collection presentations in the pages.
- `SfCartesianChart` with `ColumnSeries` presents visit purposes; `SfCircularChart` with `DoughnutSeries` presents status distribution.
- `SfAvatarView` and `SfBadgeView` appear through reusable visitor avatar and status controls.
- `SfChipGroup` and `SfChip` provide directory status selection; `SfButton` supplies page actions.
- `SfPopup` hosts registration from the dashboard. `SfTextInputLayout`, `SfDatePicker`, and `SfTimePicker` support registration fields and schedule selection.
- `SfBarcodeGenerator` uses QRCode in the directory and Code128 in details. `SfStepProgressBar` renders the visitor journey.

- The custom `SfEntry` class belongs to this project.
- **CommunityToolkit.Mvvm** supplies observable properties and relay commands; it is separate from the Syncfusion MAUI Toolkit configured during startup.

## Platforms

`VisitorPass.csproj` declares these targets and minimum operating-system versions:

| Platform | Target framework | Minimum OS |
|---|---|---|
| Android | `net10.0-android` | 21.0 |
| iOS | `net10.0-ios` | 15.0 |
| Mac Catalyst | `net10.0-maccatalyst` | 15.0 |
| Windows | `net10.0-windows10.0.19041.0` | 10.0.17763.0 |

- **Android** is unconditional. iOS and Mac Catalyst are added on non-Linux hosts; Windows is added only on Windows. These declarations do not remove Apple toolchain and signing requirements or prove deployment compatibility.
- **Windows** uses unpackaged application configuration.

## Setup

- Use the .NET 10 SDK, matching MAUI workloads, and a MAUI-capable IDE that supports the declared targets and solution format. Install your platform's SDKs and prepare an emulator, simulator, or physical device.
- **Apple targets** require an appropriate Apple build environment and signing configuration.

- Open `VisitorPass.slnx` in the IDE and select `VisitorPass` as the startup project. Allow package restoration and inspect dependency diagnostics before building. Syncfusion references use floating versions, so the resolved package set matters when investigating compatibility.

- Review licensing configuration through your organization's approved process without committing credentials. No external API account is required.
- Choose an available target and device, build through the IDE, resolve workload or signing errors, and launch with its debugger.

- **Initial use:** inspect the seeded dashboard, search the directory, and open a visitor's pass. Use dashboard registration to enter valid visitor and schedule details, then inspect the created pass.
- Exercise only actions available for its current status. Changes are temporary and disappear when the process restarts.

## Architecture

- `MauiProgram.CreateMauiApp()` configures Syncfusion Core and Toolkit, fonts, and dependency injection. `App.CreateWindow()` resolves DashboardPage inside a NavigationPage; AppShell is not the active application root.

- **`IVisitorStore`** resolves to a singleton VisitorStore, which seeds an ObservableCollection through VisitorData. Mutation methods and visitor property changes raise VisitorsChanged. Dashboard, directory, and details view models subscribe and update derived presentation state.
- Registration uses a transient view model and the registered PassCodeGenerator before adding a visitor to the shared store.

- Dashboard registration explicitly creates RegisterVisitorView inside an SfPopup and navigates to details after submission. A RegisterVisitorPage wrapper also exists, but its presence does not demonstrate a wired phone-only registration route.
- Details loads the selected pass in OnAppearing. ThemeService applies application theme state without persistent preference storage.

## Project Structure

- `VisitorPass.slnx`: solution entry point beside this README and the GIF.
- `VisitorPass/Views/`: dashboard, directory, details, registration view, and registration page wrapper.
- `VisitorPass/ViewModels/`: observable page state, registration validation, filtering, and commands.
- `VisitorPass/Models/`: visitors, statuses, hosts, purposes, and analytics data.
- `VisitorPass/Services/`: store interface, seed records, pass generation, and theme state.
- `VisitorPass/Controls/` and `Converters/`: reusable presentation components and binding transformations.
- `VisitorPass/Resources/` and `Platforms/`: styles, fonts, images, and native platform configuration.

## Licensing

- **Syncfusion controls** require appropriate licensing. No license registration call appears in this project's MauiProgram. Arrange valid registration according to the official guidance and your entitlement; never commit real keys.
- This README does not grant redistribution rights or replace applicable repository and vendor terms.

## Limitations

- **Records and theme choices** are not persisted. Pass identifiers are local demonstration values, not secure credentials. RecomputeOverdue exists in the store, but no automatic scheduling should be assumed.
- Details uses reflection to set step status, which may be sensitive to Syncfusion package changes. Runtime behavior and platform deployment remain unvalidated here because the workspace lacks dotnet.

## Troubleshooting

- **Records disappear:** remember that restarting recreates seed data.
- **Search looks empty:** clear both text and status filters.
- **Check-in is unavailable:** inspect the visitor's status rather than assuming only Expected visitors qualify.
- **Missing journey steps or XAML errors:** inspect resolved package versions and startup handler configuration.
- **Evaluation warnings:** review license registration.
- **Build failures:** check target availability, workloads, and signing in the IDE first.

## Documentation

- [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/)
- [Syncfusion MAUI documentation](https://help.syncfusion.com/maui/overview)
- [Syncfusion license registration](https://help.syncfusion.com/maui/licensing/overview)

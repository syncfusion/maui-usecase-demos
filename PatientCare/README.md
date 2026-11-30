# Patient Care: .NET MAUI Use Case Sample

## Demo GIF

![Patient Care Demo](patient-care-demo.gif)

The animation illustrates the sample interface, not a record of validation on every declared platform.

## Overview

Patient Care is a clinician-facing .NET MAUI sample for exploring dashboards, patient profiles, appointments, and care plans. Syncfusion controls display local clinical sample data; this is not a working hospital information system.

## Features

- Review dashboard summaries, charts, progress, patient lists, and a notification popup. Badges reflect seeded care alerts, not push messages.
- Search patients by name or identifier, with autocomplete suggestions.
- Filter All Patients, High Priority, or Follow-up Due, then open a profile and recent activities.
- Inspect appointments in a scheduler. `AppointmentsViewModel` coordinates the selected view and visible date.
- Review patient tasks on a Kanban surface and stage progress derived from care-plan progress.
- Open a matching profile through patient query parameters. Notification actions on other pages can return to the dashboard notification view.
- Read templated care-plan summaries assembled from patient records and tasks, not AI-generated responses.

## Controls Used

The page XAML uses these controls:

| Control | Demonstrated role |
|---|---|
| `SfScheduler` | Appointment schedule presentation |
| `SfAutocomplete` | Patient search suggestions |
| `SfListView` | Dashboard and patient collections |
| `SfCartesianChart`, `SfCircularChart` | Dashboard visualizations |
| `SfCircularProgressBar`, `SfLinearProgressBar` | Dashboard, patient, and splash progress |
| `SfKanban`, `SfStepProgressBar` | Care-plan task and stage presentation |
| `SfPopup` | Dashboard overlay presentation |
| `SfAvatarView`, `SfBadgeView` | Identity and notification decoration |
| `SfChip`, `SfChipGroup`, `SfSegmentedControl` | Filters and schedule choices |
| `SfButton` | Page actions |

- The care-plan XAML references `SfKanban`, but the project has no explicit `Syncfusion.Maui.Kanban` package reference.
- Treat dependency resolution as a build check, not as proven compatibility.
- The missing explicit reference is not repaired here.

## Platforms

`PatientCare.csproj` declares these targets and minimum operating-system values:

| Platform | Target framework | Minimum OS |
|---|---|---|
| Android | `net10.0-android` | 21.0 |
| iOS | `net10.0-ios` | 15.0 |
| Mac Catalyst | `net10.0-maccatalyst` | 15.0 |
| Windows | `net10.0-windows10.0.19041.0` | 10.0.17763.0 |

- Android is unconditional. iOS and Mac Catalyst are appended on non-Linux hosts; Windows is appended only on Windows. These conditions describe project evaluation, not permission to build Apple applications without Apple's tooling.
- Apple targets require an appropriate Mac toolchain and deployment configuration.

## Setup

### Requirements

- Use an IDE with .NET MAUI support, the .NET 10 SDK, and workloads appropriate to your target. Install the platform SDKs and prepare an emulator, simulator, or device.
- Confirm IDE compatibility with this project's framework and solution format without assuming an IDE release.

### Project and configuration

- Open `PatientCare.slnx` and select the `PatientCare` application project. Restore NuGet dependencies through the IDE. Syncfusion package versions are floating, so inspect restore results when diagnosing compatibility differences.
- Review licensing configuration before building. `MauiProgram.cs` initializes Syncfusion but does not register a license. No clinical backend endpoint or service credential is needed for the seeded demonstration.
- Choose an available target and deployment device in the IDE, build the application, and resolve workload or package errors before starting a debug session.

### Try the sample

- After launch, explore the dashboard, search and filter patients, open a profile, inspect Schedule, and select a patient in Care Plans. Compare desktop navigation with phone presentation where suitable devices are available.

## Architecture

1. `MauiProgram.CreateMauiApp` configures Syncfusion, fonts, and singleton dashboard, notification, patient, schedule, and care-plan services. Pages receive services and create page-specific view models; `CarePlansPage` is one example. Not every view model is registered separately.
2. View models expose observable state through property-change notifications. `PatientsViewModel` updates appointment dates from schedule data before searching or filtering patients.
3. `CarePlanDataService` derives stages and task summaries locally. Shared service lifetimes share sample state within the process, not durable storage.
4. Shell opens a splash destination before Dashboard, Patients, Schedule, and Care Plans. Custom sidebar and bottom-navigation controls replace the hidden native tab bar. These reusable views and page code-behind handle presentation interactions.

## Project Structure

- `PatientCare.slnx`: solution entry point beside this README and demo GIF.
- `PatientCare/Views/`: splash and four workspace pages, with code-behind.
- `PatientCare/Controls/`: sidebar and bottom-navigation views.
- `PatientCare/ViewModels/`: dashboard, patients, appointments, and care-plan state.
- `PatientCare/Models/` and `Services/`: clinical sample types and local providers.
- `PatientCare/Converters/`: clinician highlighting and status colors.
- `PatientCare/Resources/`: images, fonts, styles, splash, and icon assets.
- `PatientCare/Platforms/`: platform-specific application entry points and metadata.

## Licensing

- Syncfusion components require appropriate licensing under Syncfusion's terms, including any applicable trial or community eligibility. Follow the registration guidance below and keep real keys outside committed documentation.
- Component licensing does not prove a separate license grant for all repository content; review applicable repository terms before redistribution.

## Limitations

- Data is fictional and process-local. There is no durable clinical database or authenticated care-team workflow.
- Local services do not connect to an EHR or remote notification provider. There is no push delivery or AI inference.
- Do not enter real patient information or use this sample for clinical decisions.
- Declared targets and visible controls are source evidence, not successful deployment results.

## Troubleshooting

- **No matching patients:** clear search and return to All Patients before investigating data loading.
- **State reset:** local providers are not persistence services; do not expect durable changes.
- **Missing icons:** check Material Icons font packaging and registration.
- **XAML type errors:** compare control names with restored packages, especially Kanban.
- **Evaluation warnings:** check license registration and package compatibility.
- **Target errors:** check matching workloads and host tooling.

## Documentation

Consult [Microsoft .NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/), [Syncfusion MAUI documentation](https://help.syncfusion.com/maui/overview), and [Syncfusion license registration](https://help.syncfusion.com/maui/licensing/overview). This README reflects static inspection only. Restore, build, device interaction, and runtime layout validation remain pending; `dotnet` is unavailable in the audit environment.

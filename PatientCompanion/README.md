# Patient Companion: .NET MAUI Use Case Sample

## Demo GIF

![Patient Companion Demo](PatientCompanion.gif)

The bundled animation previews the interface. It is not evidence that every declared target has been built or exercised.

## Overview

Patient Companion, titled MediFlow Patient Companion in its project configuration, demonstrates patient-facing healthcare interfaces with .NET MAUI and Syncfusion controls. Home, Visits, Health, Medications, Records, and a multi-step appointment flow use fictional patient and doctor information.

The application combines reusable cards, chart surfaces, custom navigation, and locally managed appointments. It does not connect to an appointment provider or healthcare records system. Importantly, appointment records are serialized into device preferences: the sample is not entirely process-local, even though its medical content and providers are mock implementations.

## Features

- **Home:** presents patient information, health summaries, upcoming appointment cards, quick actions, a carousel, and progress presentation.
- **Booking:** moves through specialty, doctor selection, date/time selection, and review. The review displays doctor details, a location preview, and a fixed sample purpose of visit. Confirmation rejects a scheduled time earlier than the current time.
- **Visits:** separates upcoming and past appointments. Upcoming visits sort chronologically; past visits sort newest first. Commands cancel appointments or reopen the booking flow for rescheduling.
- **Medications and health:** present medication groups, status, health metrics, vital summaries, and chart data. These are demonstration values, not measurements from a connected device.
- **Records:** presents local medical-record cards and a list. The Shell destination is labeled HELP even though its content is `RecordsPage`.
- **Location preview:** loads packaged world-map geometry for appointment review rather than requesting a live map service.

## Controls Used

These controls are referenced by the supplied XAML or associated code-behind:

| Control | Demonstrated role |
|---|---|
| `SfCardView` | Appointment, doctor, medication, metric, visit, and record cards |
| `SfAvatarView` | Patient or doctor identity presentation |
| `SfButton` | Booking and card actions |
| `SfCarousel` | Home carousel |
| `SfCartesianChart` | Reusable health chart card |
| `SfSegmentedControl` | Health chart choices |
| `SfChipGroup` | Booking choices and medication filters |
| `SfListView` | Records collection |
| `SfMaps` | Appointment-review location preview |
| `SfCircularProgressBar`, `SfLinearProgressBar` | Medication and home progress |

`CircularProgressDrawable` is a custom drawing implementation, not `SfCircularChart`. Package references alone should not be interpreted as proof that a particular control is rendered on a page.

## Platforms

`PatientCompanion.csproj` declares the following framework and minimum OS values:

| Platform | Target framework | Minimum OS |
|---|---|---|
| Android | `net10.0-android` | 21.0 |
| iOS | `net10.0-ios` | 15.0 |
| Mac Catalyst | `net10.0-maccatalyst` | 15.0 |
| Windows | `net10.0-windows10.0.19041.0` | 10.0.17763.0 |

Android is always included; Apple targets are appended on non-Linux hosts, and Windows only on Windows hosts. Apple development still requires the appropriate Mac tooling and signing configuration. These declarations do not constitute a tested platform matrix.

## Setup

1. Prepare an IDE that supports .NET MAUI, the .NET 10 SDK, suitable MAUI workloads, and the selected platform's SDK and deployment tools. Prepare a simulator, emulator, or device. Check IDE support for the target framework and `.slnx` solution format without assuming a specific IDE version.
2. Open `PatientCompanion.slnx`, select the application project, and allow NuGet restore through the IDE. The project references CommunityToolkit.Maui 15.0.1 and CommunityToolkit.Mvvm 8.4.2; Syncfusion package references use floating versions.
3. Review Syncfusion licensing before deployment. The startup file configures Syncfusion but does not contain a license-registration call. No remote medical service configuration or map API credential is required for the bundled demonstrations.
4. Select the intended target and deployment device, build in the IDE, and address restore or workload diagnostics before launching a debug session.
5. Explore Home and the custom navigation, then book a future appointment and inspect Visits. Try rescheduling or cancelling a fictional booking. Inspect Health, Medications, and Records separately; their sample values are not a shared clinical record system.

## Architecture

`MauiProgram` initializes the MAUI Community Toolkit, Syncfusion, and bundled fonts. Dependency injection registers singleton `MockDataService`, `AppointmentService`, and `WorldMapAssetService` instances, plus transient primary view models and pages. CommunityToolkit.Mvvm supplies observable properties and relay commands.

`AppShell` declares main destinations and registers the appointment route. Its code-behind hides the native tab bar because `AppPageLayout` supplies custom bottom navigation. Doctor selection is an appointment view, not a separately declared Doctors page or main Shell destination.

`AppointmentService` maintains booking state, persists selected fields as JSON in `Preferences.Default`, and raises appointment-change notifications. Home and Visits subscribe to refresh their presentation. On initialization, defaults are added when no upcoming appointment exists. `WorldMapAssetService` caches asset bytes and returns fresh readable memory streams; failed loading produces an empty location preview rather than a remote fallback.

## Project Structure

- `PatientCompanion.slnx`: solution beside this README and the preserved GIF.
- `PatientCompanion/Views/`: main pages and appointment-step views.
- `PatientCompanion/Controls/`: shared page layout, navigation, reusable cards, and custom progress drawing.
- `PatientCompanion/ViewModels/`: primary page state, doctor selection, and appointment-step logic.
- `PatientCompanion/Models/`: bookings, doctors, medications, records, metrics, and chart points.
- `PatientCompanion/Services/`: mock data, appointment preferences, and map asset loading.
- `PatientCompanion/Resources/`: styles, fonts, portraits, and `Raw/world-map.json`.
- `PatientCompanion/Platforms/` and `Converters/`: native configuration and binding transformations.

## Licensing

Use Syncfusion components under the applicable Syncfusion license terms, checking trial or community eligibility where appropriate. Follow the registration documentation rather than placing real keys in shared files. Component licensing does not independently establish licensing for the entire repository; review applicable repository terms before redistribution.

## Limitations

Preferences persistence is local to the application installation, not a backend, secure clinical database, or multi-device synchronization mechanism. Reinstallation or clearing application data can remove bookings. Mock medical values, availability, and visit details are not authoritative. The sample provides no real provider confirmation, medical-device integration, or clinical decision support. Do not supply real patient data.

## Troubleshooting

If bookings appear after restarting, that is consistent with preferences persistence; it is not evidence of server synchronization. If default visits reappear, check the initialization rule for missing upcoming appointments. For an empty map, inspect packaging of `world-map.json` and asset-loading diagnostics. For missing icons, compare the Material Icons font filename and registered alias. For package or target errors, review restored versions, workloads, and host tooling. Evaluation warnings require appropriate Syncfusion registration.

## Documentation

See [Microsoft .NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/), [Syncfusion MAUI documentation](https://help.syncfusion.com/maui/overview), and [Syncfusion license registration](https://help.syncfusion.com/maui/licensing/overview). This description is based on static inspection. Restore, builds, booking persistence across launches, map rendering, and device layouts remain unvalidated because `dotnet` is absent from the audit environment.

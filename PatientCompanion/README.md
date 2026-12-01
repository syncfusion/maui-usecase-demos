# Patient Companion: .NET MAUI Use Case Sample

![Patient Companion Demo](PatientCompanion.gif)

## Overview

Patient Companion demonstrates a patient-side flow for reviewing appointments and sample health details, then booking a visit by specialty, doctor, date, and time. It uses fictional information and local services; it is not connected to a clinic or a source of medical advice.

## Features

- Review patient information, health summaries, upcoming visits, quick actions, a carousel, and progress on Home.
- Book through specialty, doctor, date/time, and review steps. Review includes doctor details, a location preview, and a fixed sample visit purpose.
- Confirm an appointment; confirmation rejects a scheduled time earlier than the current time.
- View upcoming appointments chronologically and past appointments newest first. Cancel visits or reopen booking to reschedule.
- Inspect medication groups, status, health metrics, vitals, and charts. Values are examples, not connected-device measurements.
- Browse local medical-record cards and a list. The Shell destination says HELP although it displays `RecordsPage`.
- Preview appointment location using packaged world-map geometry, not a live map service.

## Controls Used

These controls appear in XAML or associated code-behind:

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

- `CircularProgressDrawable` is a custom drawing implementation, not `SfCircularChart`.
- Package references alone do not prove that a particular control is rendered on a page.

## Platforms

`PatientCompanion.csproj` declares these framework and minimum OS values:

| Platform | Target framework | Minimum OS |
|---|---|---|
| Android | `net10.0-android` | 21.0 |
| iOS | `net10.0-ios` | 15.0 |
| Mac Catalyst | `net10.0-maccatalyst` | 15.0 |
| Windows | `net10.0-windows10.0.19041.0` | 10.0.17763.0 |

## Quick Start and Setup

### Requirements

- Prepare an IDE that supports .NET MAUI, the .NET 10 SDK, suitable MAUI workloads, and your platform's SDK and deployment tools. Prepare a simulator, emulator, or device.
- Check IDE support for the target framework and `.slnx` solution format without assuming a specific IDE version.

### Project and configuration

1. Install the .NET 10 SDK and the MAUI workload for your target. Prepare the platform tools and a device, emulator, or simulator.
2. Open `PatientCompanion.slnx`, select the app project, and restore packages in your IDE. The project pins CommunityToolkit.Maui 15.0.1 and CommunityToolkit.Mvvm 8.4.2; Syncfusion versions are floating.
3. Review Syncfusion licensing; startup configures controls but does not register a license. No remote health service or map API key is needed.
4. Select a target, then build and launch from the IDE. On Home, open booking, choose specialty, doctor, date and time, and review the sample appointment before confirming.

## Architecture

1. `MauiProgram` initializes the MAUI Community Toolkit, Syncfusion, and fonts. It registers singleton `MockDataService`, `AppointmentService`, and `WorldMapAssetService` instances, with transient primary view models and pages. CommunityToolkit.Mvvm provides observable properties and relay commands.
2. `AppShell` declares main destinations and the appointment route. Code-behind hides the native tab bar; `AppPageLayout` supplies custom bottom navigation. Doctor selection is an appointment view, not a separate Doctors page or main destination.
3. `AppointmentService` manages booking state, saves selected fields as JSON in `Preferences.Default`, and raises change notifications. Home and Visits subscribe to refresh. Initialization adds defaults when no upcoming appointment exists.
4. `WorldMapAssetService` caches asset bytes and returns fresh readable memory streams. Loading failure leaves an empty preview, with no remote fallback.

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

- Use Syncfusion components under applicable Syncfusion license terms, checking trial or community eligibility where appropriate. Follow the registration documentation rather than placing real keys in shared files.
- Component licensing does not independently establish licensing for the entire repository; review applicable repository terms before redistribution.

## Limitations

- Reusable cards, charts, and custom navigation use mock medical data and providers. There is no appointment-provider or healthcare-records connection.
- Appointment records persist in device preferences, so the sample is not entirely process-local. Storage belongs to the application installation, not a backend or secure clinical database.
- There is no multi-device synchronization. Reinstallation or clearing app data can remove bookings.
- Medical values, availability, and visit details are not authoritative. There is no real provider confirmation, medical-device integration, or clinical decision support.
- Do not supply real patient data.

## Troubleshooting

- **Bookings remain after restart:** device preferences retain them; this is not server synchronization.
- **Default visits reappear:** check the initialization rule for missing upcoming appointments.
- **Empty map:** check `world-map.json` packaging and asset-loading diagnostics.
- **Missing icons:** compare the Material Icons font filename with its registered alias.
- **Package or target errors:** check restored versions, workloads, and host tooling.
- **Evaluation warnings:** check Syncfusion license registration.

## Documentation

See the [.NET MAUI installation guide](https://learn.microsoft.com/dotnet/maui/get-started/installation), [Microsoft .NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/), [Syncfusion MAUI documentation](https://help.syncfusion.com/maui/overview), and [Syncfusion license registration](https://help.syncfusion.com/maui/licensing/overview). Consult the project and restored packages for the exact target and control versions used by your build.

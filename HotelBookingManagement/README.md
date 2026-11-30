# Hotel Booking Management: .NET MAUI Use Case Sample

## Demo GIF

![Hotel Booking Management Demo](HotelBookingManagementDemo.gif)

The animation illustrates the sample interface; it is not evidence of a successful build on every configured platform.

## Overview

Hotel Booking Management provides a local front-office workspace with Dashboard, Rooms, and Bookings sections. Explore reservations, room inventory, and summary charts using Syncfusion .NET MAUI controls with fifteen seeded rooms and demonstration reservations.

## Features

- Review dashboard summaries, room-status charts, and reservation lists. Desktop revenue charts offer reporting-range choices.
- Filter rooms by floor and status, then inspect room details in the layout's inventory view.
- Search and inspect bookings. Desktop reservation tables use paging.
- Enter bookings in a desktop popup or a mobile page with expandable form sections.
- Enter guest and stay details, then choose an available room on the selected floor. A floor with no available rooms shows a warning.
- Add a reservation and mark its room Reserved. Shared-store notifications refresh related pages.

These interactions do not provide complete check-in, billing, housekeeping dispatch, or payment workflows. Room status is not a live availability feed.

## Controls Used

The XAML uses these controls:

| Control | Sample responsibility |
|---|---|
| `SfDataGrid`, `SfDataPager` | Desktop reservation tables, room table, and reservation paging |
| `SfListView` | Room cards and dashboard/mobile collections |
| `SfCartesianChart`, `SfCircularChart` | Desktop revenue and room-status visualization |
| `SfChipGroup`, `SfChip` | Floor, status, and booking filter choices |
| `SfPopup` | Desktop booking-entry overlay |
| `SfCalendar`, `SfComboBox` | Desktop stay selection and booking choices |
| `SfTextInputLayout`, `SfExpander` | Mobile booking fields and collapsible sections |
| `SfTabView`, `SfTabItem` | Mobile section navigation |
| `SfButton`, `SfBusyIndicator` | Mobile actions and busy overlay |

- `Controls/SfEntry.cs` is the application's own entry component, not a separate Syncfusion control.
- The project references both Syncfusion core-suite packages and the MAUI Toolkit.

## Platforms

- The project declares Android as `net10.0-android`, adds `net10.0-ios` and `net10.0-maccatalyst` on non-Linux hosts, and adds `net10.0-windows10.0.19041.0` on Windows hosts. These declarations describe build targets, not a tested compatibility matrix.
- Project minimum versions are Android API 21, iOS 15.0, Mac Catalyst 15.0, and Windows 10.0.17763.0. Apple builds require appropriate Apple toolchain and Mac build environment; Windows builds require Windows tooling.
- Conditional target inclusion alone does not supply those prerequisites.

## Setup

### Requirements

- Use the .NET 10 SDK with matching .NET MAUI workloads and an IDE supporting this project's target frameworks and solution format. Install your platform's SDKs, emulator or simulator support, and required signing tools.

### Project and configuration

- Open `HotelManagerSample.slnx` from this directory and select `HotelManagerSample` as the application project. Restore NuGet dependencies through the IDE and review any restore diagnostics.
- Review Syncfusion license registration before launch. No hotel API endpoint, database connection, or payment credentials are needed for this local scenario.
- Choose an available target framework and deployment device in the IDE. Build the application, resolve platform or package diagnostics, then start it with the IDE's run action.

### Try the sample

- Explore Dashboard, Rooms, and Bookings. Change floor/status filters, inspect reservations, and enter a sample booking using an available room. Compare the resulting reservation and room status without expecting persistence after restart.

## Architecture

1. `MauiProgram.cs` configures Syncfusion hosting, fonts, Windows lifecycle customization, and dependency injection. Singleton `IHotelStore`, implemented by `HotelStore`, shares observable room and reservation collections with dashboard, room, and booking view models. New-booking view models are transient.
2. `App.IsMobileRuntime()` selects mobile presentation for any Phone idiom and for all Android or iOS devices. Other cases open a `NavigationPage` rooted at the desktop dashboard. Android and iOS tablets therefore do not automatically use the desktop sidebar.
3. Page models derive filtered collections and indicators from the store. `HotelStore.AddBooking` appends a reservation, changes room status, and raises notifications. This coordinates in-process state, not a database transaction.
4. XAML bindings, converters, and code-behind connect state to the interface and handle control events.

## Project Structure

- `HotelManagerSample.slnx`: solution entry point.
- `HotelManagerSample/Models/`: hotel models, seed configuration, navigation types, and shared store.
- `HotelManagerSample/ViewModels/`: desktop dashboard, rooms, bookings, and booking-entry state.
- `HotelManagerSample/Views/DesktopUI/`: desktop pages.
- `HotelManagerSample/Views/MobileUI/`: mobile shell, pages, page models, and busy overlay.
- `HotelManagerSample/Controls/`: sidebar, popup content, entry, and interaction helpers.
- `HotelManagerSample/Converters/`, `Resources/`, and `Platforms/`: presentation conversion, assets/styles, and platform startup files.

## Licensing

- Syncfusion components require appropriate licensing under Syncfusion's terms. Configure valid registration through the documented application startup mechanism for your deployment. Keep license material outside committed documentation and source changes.
- This README does not grant a separate license for sample code or bundled assets; consult applicable repository and vendor terms.

## Limitations

- Desktop and mobile pages share an injected store but keep their own page state. Restarting recreates seed data; changes belong only to the running process.
- There is no persistent database, authentication, payment integration, or network property-management service.
- Seed analytics use `HotelConfig.ReferenceToday`: September 10, 2026. Booking defaults also use the device date, so date-dependent behavior does not follow one clock.
- Floating Syncfusion package versions can change restore results.

## Troubleshooting

- **Missing targets or build failures:** check the host, .NET 10 workloads, platform SDKs, and IDE restore diagnostics.
- **Unexpected layout:** check the platform and device-idiom rule in Architecture.
- **Dashboard dates differ from today:** seed analytics use a fixed reference date.
- **No available room:** check whether the selected floor has any Available rooms.
- **Changes disappeared:** restart restores seed data, not saved reservations.
- **Stale page state:** check shared-store registration and notification subscriptions.
- **License warnings:** check registration and package compatibility.

## Documentation

Consult [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/), [Syncfusion MAUI documentation](https://help.syncfusion.com/maui/overview), and [Syncfusion license registration](https://help.syncfusion.com/maui/licensing/overview). The project file, startup code, XAML pages, and store implementation remain the authoritative references for this sample's configured behavior.

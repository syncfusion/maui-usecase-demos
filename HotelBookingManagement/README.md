# Hotel Booking Management: .NET MAUI Use Case Sample

## Demo GIF

![Hotel Booking Management Demo](HotelBookingManagementDemo.gif)

The bundled animation illustrates the sample interface; it is not evidence of a successful build on every configured platform.

## Overview

Hotel Booking Management demonstrates a local hotel front-office workspace with Dashboard, Rooms, and Bookings sections. It combines reservation entry, inventory presentation, and summary charts using Syncfusion .NET MAUI controls. The sample seeds fifteen rooms and demonstration reservations rather than connecting to an operational property-management service.

Desktop and mobile presentations share an injected hotel store while keeping their own page state. This makes the project useful for studying coordinated lists, forms, and analytics without configuring a server. Data changes belong to the running application process and are recreated from seed data after restart.

## Features

- Dashboard pages present hotel summary indicators, room-status visualization, and reservation lists. Desktop revenue charts support selectable reporting ranges.
- Rooms pages expose floor and status filters, room details, and inventory presentations appropriate to their layout.
- Bookings pages support searching reservation records and inspecting booking information. Desktop tables use paging rather than displaying every record at once.
- Desktop booking entry uses popup content; mobile booking entry has a dedicated page with expandable form sections.
- Booking forms collect guest and stay information and project available rooms from the selected floor. A floor without available rooms produces a warning instead of a usable room choice.
- Adding a booking appends a reservation and marks the assigned room Reserved. Store notifications allow dependent page models to rebuild their displayed information.

These are demonstration interactions, not a complete check-in, billing, housekeeping dispatch, or payment workflow. Inventory status should not be interpreted as a live availability feed.

## Controls Used

The following controls are instantiated in the project's XAML, rather than inferred solely from package references:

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

`Controls/SfEntry.cs` defines the application's own entry component. Its name should not be mistaken for a separately supplied Syncfusion control. The project references both Syncfusion core-suite packages and the MAUI Toolkit.

## Platforms

The project declares Android as `net10.0-android`, adds `net10.0-ios` and `net10.0-maccatalyst` on non-Linux hosts, and adds `net10.0-windows10.0.19041.0` on Windows hosts. These declarations describe build targets, not a tested compatibility matrix.

Project minimum versions are Android API 21, iOS 15.0, Mac Catalyst 15.0, and Windows 10.0.17763.0. Apple builds require the appropriate Apple toolchain and Mac build environment; Windows builds require Windows tooling. Conditional target inclusion alone does not supply those prerequisites.

## Setup

1. Use the .NET 10 SDK with matching .NET MAUI workloads and an IDE supporting this project's target frameworks and solution format. Install the selected platform's SDKs, emulator or simulator support, and required signing tools.
2. Open `HotelManagerSample.slnx` from this directory and select `HotelManagerSample` as the application project. Let the IDE restore its NuGet dependencies and review any restore diagnostics.
3. Review Syncfusion license registration before launch. No hotel API endpoint, database connection, or payment credentials are needed for the supplied local scenario.
4. Choose an available target framework and deployment device in the IDE. Build the application, resolve platform or package diagnostics, then start it with the IDE's run action.
5. Explore Dashboard, Rooms, and Bookings. Change floor/status filters, inspect reservations, and enter a sample booking using an available room. Compare the resulting reservation and room status without expecting persistence after restart.

## Architecture

`MauiProgram.cs` configures Syncfusion hosting, fonts, Windows lifecycle customization, and dependency injection. `IHotelStore` is registered as a singleton implemented by `HotelStore`; dashboard, room, and booking view models share its observable room and reservation collections. New-booking view models are transient.

`App.IsMobileRuntime()` selects the mobile presentation for any Phone idiom and for Android or iOS regardless of idiom. Other cases use a `NavigationPage` rooted at the desktop dashboard. Consequently, Android and iOS tablets do not automatically receive the desktop sidebar experience.

Page models derive filtered collections and indicators from store state. `HotelStore.AddBooking` appends the booking, changes the room status, and raises notifications; this is in-process coordination, not a database transaction. XAML bindings, converters, and code-behind handle presentation and control events.

## Project Structure

- `HotelManagerSample.slnx`: solution entry point.
- `HotelManagerSample/Models/`: hotel models, seed configuration, navigation types, and shared store.
- `HotelManagerSample/ViewModels/`: desktop dashboard, rooms, bookings, and booking-entry state.
- `HotelManagerSample/Views/DesktopUI/`: desktop pages.
- `HotelManagerSample/Views/MobileUI/`: mobile shell, pages, page models, and busy overlay.
- `HotelManagerSample/Controls/`: sidebar, popup content, entry, and interaction helpers.
- `HotelManagerSample/Converters/`, `Resources/`, and `Platforms/`: presentation conversion, assets/styles, and platform startup files.

## Licensing

Syncfusion components require appropriate licensing under Syncfusion's terms. Configure valid registration through the documented application startup mechanism for your deployment. Keep license material outside committed documentation and source changes. This README does not grant a separate license for sample code or bundled assets; consult applicable repository and vendor terms.

## Limitations

There is no persistent database, authentication system, payment integration, or network hotel service in this sample. Seed analytics use `HotelConfig.ReferenceToday`, September 10, 2026, while booking-entry defaults also use the device date. Do not assume all date-dependent behavior follows one clock. Floating Syncfusion package versions can change restore results over time.

## Troubleshooting

For missing targets or build failures, check the selected host, .NET 10 workloads, platform SDKs, and IDE restore diagnostics. For unexpected layouts, inspect the platform and idiom rule above. Fixed-date dashboard content need not match today's calendar. Empty availability can mean the selected floor has no Available rooms. Lost changes after restart are expected. For stale cross-page state, inspect the shared store registration and notification subscriptions. License warnings require checking registration and package compatibility.

## Documentation

Consult [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/), [Syncfusion MAUI documentation](https://help.syncfusion.com/maui/overview), and [Syncfusion license registration](https://help.syncfusion.com/maui/licensing/overview). The project file, startup code, XAML pages, and store implementation remain the authoritative references for this sample's configured behavior.

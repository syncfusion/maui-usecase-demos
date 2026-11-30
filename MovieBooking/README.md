# Movie Booking: .NET MAUI Use Case Sample

## Demo GIF

![Movie Booking Demo](TicketBookingDemo.gif)

The bundled animation presents the booking interface. It does not establish successful deployment or rendering on every configured target.

## Overview

Movie Booking is a local movie-discovery and ticket-selection sample using .NET MAUI, Syncfusion controls, and CommunityToolkit.Mvvm. It demonstrates browsing fictional catalog entries, choosing a theater and showtime, selecting seats, and displaying a simulated booking confirmation with a barcode.

The application is not connected to a cinema reservation system. Catalog services, showtimes, seat layouts, and booking storage are local implementations. The movie assistant also uses local data: its service returns highly rated catalog suggestions rather than contacting an AI provider. No payment account or AI credential is needed for these supplied behaviors.

## Features

- Browse movie collections and featured content, then continue into theater selection for a chosen movie.
- Choose a theater, date, and generated showtime before opening the seat-selection surface.
- Inspect a generated layout with Premium, Executive, and Normal tiers. Occupied positions and aisle entries are distinct from selectable available seats.
- Track selected seats and calculate a subtotal plus a convenience fee through the shared booking session.
- Simulate processing, create a booking record, and present its identifier, total, and barcode without charging a card.
- Review bookings retained by the in-memory repository during the current process.
- Open the assistant surface for suggestions drawn from the three highest-rated local movies. Prompt-like interface wording should not be read as proof of natural-language understanding.

Booking confirmation resets the active selection session after saving the local booking. This separates an in-progress selection from the repository's confirmed records, but it does not establish a durable seat reservation with an external theater.

## Controls Used

The control inventory below is based on instantiated XAML elements, not every package referenced by the project:

| Control | Sample responsibility |
|---|---|
| `SfRotator` | Featured content on the movie home view |
| `SfListView` | Home, theater, booking, and assistant collections |
| `SfCardView` | Theater, booking, assistant, seat, and confirmation panels |
| `SfPopup` | Seat-selection overlays |
| `SfBarcodeGenerator` | Seat, confirmation, and booking ticket displays |
| `SfButton` | Assistant, seat, and confirmation actions |

Although packages for other components are referenced, their presence alone does not mean those components implement the assistant or navigation. In particular, the assistant view uses list, card, and button elements; the local suggestion service is the relevant behavior boundary.

## Platforms

`MovieBooking.csproj` targets `net10.0-android`. It adds `net10.0-ios` and `net10.0-maccatalyst` on non-Linux hosts, plus `net10.0-windows10.0.19041.0` on Windows. These are declared targets rather than a runtime validation claim.

The project specifies Android API 21, iOS 15.0, Mac Catalyst 15.0, and Windows 10.0.17763.0 as minimum versions. Apple deployment needs a suitable Mac build environment and Apple tooling. Windows deployment requires Windows tooling. Install platform-specific prerequisites for the target you intend to use rather than assuming every declared framework is buildable on one host.

## Setup

1. Prepare the .NET 10 SDK, matching .NET MAUI workloads, and an IDE supporting the target frameworks and solution format. Configure the platform SDKs, deployment device or emulator, and signing requirements appropriate to your host.
2. Open `MovieBooking/MovieBooking.slnx` relative to this README. The application project is `MovieBooking/MovieBooking/MovieBooking.csproj` relative to this directory. Allow the IDE to restore NuGet packages and review restore diagnostics.
3. Review licensing before running. Startup reads `SYNCFUSION_LICENSE_KEY` from the application's process environment when present; arrange that value securely for the selected deployment environment. The sample needs no remote booking, payment, or AI configuration.
4. Select the application project, target framework, and deployment device in the IDE. Build, address any package or platform errors, and launch using the IDE run action.
5. Browse a movie, choose its theater/date/showtime, select available seats, and inspect the simulated confirmation. Open Bookings to review the local result and the assistant to inspect catalog suggestions.

## Architecture

`MauiProgram.cs` registers Syncfusion core and toolkit hosting, fonts, and dependency-injected services. Movie, theater, showtime, seat-layout, booking-repository, session, and assistant services are singletons. Views and their view models are transient. Shell and view code coordinate navigation while CommunityToolkit.Mvvm supplies observable properties and commands.

`AppSeed` supplies the catalog. `BookingSession` holds the selected movie, theater, date, showtime, and seats. Its subtotal sums seat prices; a nonempty selection adds a 2.50 convenience fee. `SeatLayoutFactory` generates eight rows and fourteen column positions, using column eight as an aisle.

`PaymentConfirmationViewModel` simulates processing with a delay, builds a booking, adds it to the repository, and resets the session. Its identifier uses a random number, not a remote ticket issuer. `AiCopilotService.SuggestAsync` ranks catalog ratings and returns formatted suggestion lines; it does not implement contextual AI inference.

## Project Structure

- `TicketBookingDemo.gif`: bundled demonstration media.
- `MovieBooking/MovieBooking.slnx`: solution entry point.
- `MovieBooking/MovieBooking/Views/`: home, theaters, seats, confirmation, bookings, assistant, and sidebar surfaces.
- `MovieBooking/MovieBooking/ViewModels/`: page state and commands.
- `MovieBooking/MovieBooking/Models/`: movie, theater, showtime, seat, and booking types.
- `MovieBooking/MovieBooking/Services/`: catalog access, generated showtimes/layouts, selection session, repository, and suggestions.
- `MovieBooking/MovieBooking/AppSeed.cs`: fictional seed content.
- `MovieBooking/MovieBooking/Behaviors/`, `Converters/`, `Resources/`, and `Platforms/`: interaction helpers, binding conversion, assets, and platform startup support.

## Licensing

Use Syncfusion components under the applicable vendor license terms. The existing startup environment hook registers a supplied license value without requiring a key in this README. Do not commit license material. Confirm that the deployed application's process receives the intended configuration; desktop IDE environment settings should not be assumed to propagate automatically to mobile devices. Consult repository terms separately for sample code and assets.

## Limitations

Bookings disappear when the process ends. Payments are simulated, barcodes represent local records, and generated seats do not establish shared inventory. Seat generation depends on a process-derived hash seed, so identical layouts across separate launches are not guaranteed. Floating Syncfusion package references also mean restores are not pinned to one component release.

## Troubleshooting

If restore or deployment fails, inspect IDE diagnostics, workload availability, and platform tooling first. Unselectable positions may be occupied seats or aisles. A new selection after confirmation is expected because the session resets. Missing historical bookings after restart reflect in-memory storage. Repeated assistant suggestions reflect rating-based local behavior, not a connectivity failure. For licensing warnings, check the environment visible to the deployed process and the applicable registration requirements.

## Documentation

See [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/), [MAUI Shell](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/), [Syncfusion MAUI documentation](https://help.syncfusion.com/maui/overview), and [Syncfusion license registration](https://help.syncfusion.com/maui/licensing/overview). Refer to the project file and local services for the exact configured implementation.

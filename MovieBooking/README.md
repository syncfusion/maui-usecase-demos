# Movie Booking: .NET MAUI Use Case Sample

## Demo GIF

![Movie Booking Demo](TicketBookingDemo.gif)

The animation presents the booking interface. It does not prove successful deployment or rendering on every configured target.

## Overview

Movie Booking lets you browse fictional movies, choose a theater and showtime, select seats, and view a simulated confirmation with a barcode. It uses .NET MAUI, Syncfusion controls, and CommunityToolkit.Mvvm with local data rather than a cinema reservation system.

## Features

- Browse movie collections and featured content, then choose a theater.
- Choose a date and generated showtime before opening seat selection.
- Inspect Premium, Executive, and Normal seat tiers. Occupied seats and aisle positions cannot be selected as available seats.
- Track selected seats, subtotal, and convenience fee in a shared booking session.
- Simulate processing and view a booking identifier, total, and barcode without charging a card.
- Review confirmed bookings held in memory during the current process.
- Open the assistant for suggestions from the three highest-rated local movies. Prompt-like wording does not mean it understands natural language.

Confirmation saves the local booking and resets the active selection session. It does not reserve seats with an external theater.

## Controls Used

The XAML uses these controls:

| Control | Sample responsibility |
|---|---|
| `SfRotator` | Featured content on the movie home view |
| `SfListView` | Home, theater, booking, and assistant collections |
| `SfCardView` | Theater, booking, assistant, seat, and confirmation panels |
| `SfPopup` | Seat-selection overlays |
| `SfBarcodeGenerator` | Seat, confirmation, and booking ticket displays |
| `SfButton` | Assistant, seat, and confirmation actions |

- Other component packages are referenced, but that does not establish their use in the assistant or navigation.
- The assistant uses list, card, and button elements with a local suggestion service.

## Platforms

- `MovieBooking.csproj` targets `net10.0-android`. It adds `net10.0-ios` and `net10.0-maccatalyst` on non-Linux hosts, plus `net10.0-windows10.0.19041.0` on Windows. These are declared targets rather than a runtime validation claim.
- The project specifies Android API 21, iOS 15.0, Mac Catalyst 15.0, and Windows 10.0.17763.0 as minimum versions. Apple deployment needs a Mac build environment and Apple tooling. Windows deployment requires Windows tooling.
- Install the prerequisites for your chosen target. One host cannot necessarily build every framework.

## Setup

### Requirements

- Prepare the .NET 10 SDK, matching .NET MAUI workloads, and an IDE supporting the target frameworks and solution format. Configure the platform SDKs, deployment device or emulator, and signing requirements appropriate to your host.

### Project and configuration

- Open `MovieBooking/MovieBooking.slnx` relative to this README. The project is `MovieBooking/MovieBooking/MovieBooking.csproj` relative to this directory. Restore NuGet packages through the IDE and review restore diagnostics.
- Review licensing before running. Startup reads `SYNCFUSION_LICENSE_KEY` from the application's process environment when present; arrange that value securely for your deployment environment. The sample needs no remote booking, payment, or AI configuration.
- Select the application project, target framework, and deployment device in the IDE. Build, address any package or platform errors, and launch using the IDE.

### Try the sample

- Browse a movie, choose its theater/date/showtime, select available seats, and inspect the simulated confirmation. Open Bookings to review the local result and the assistant to inspect catalog suggestions.

## Architecture

1. `MauiProgram.cs` configures Syncfusion Core and Toolkit, fonts, and dependency injection. Movie, theater, showtime, seat-layout, booking-repository, session, and assistant services are singletons; views and view models are transient.
2. Shell and view code handle navigation. CommunityToolkit.Mvvm supplies observable properties and commands, while `AppSeed` supplies fictional catalog data.
3. `BookingSession` holds the movie, theater, date, showtime, and seats. It sums seat prices and adds a 2.50 convenience fee for a nonempty selection. `SeatLayoutFactory` generates eight rows and fourteen column positions, with column eight as an aisle.
4. `PaymentConfirmationViewModel` delays to simulate processing, builds a booking with a random-number identifier, saves it to the repository, and resets the session.
5. `AiCopilotService.SuggestAsync` ranks catalog ratings and returns formatted suggestions, not contextual AI responses.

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

- Use Syncfusion components under applicable vendor license terms. The existing startup environment hook registers a supplied license value without requiring a key in this README. Do not commit license material.
- Confirm that the deployed application's process receives the intended configuration; desktop IDE environment settings should not be assumed to propagate automatically to mobile devices. Consult repository terms separately for sample code and assets.

## Limitations

- Catalog services, showtimes, seat layouts, and booking storage are local implementations. No payment account or AI credential is needed.
- The assistant uses local catalog ratings, not an AI provider.
- Bookings disappear when the process ends. Barcodes represent local records, not tickets from a remote issuer.
- Payments are simulated and generated seats do not prove shared inventory.
- Seat generation uses a process-derived hash seed. Layouts can differ between launches.
- Floating Syncfusion package references mean restores are not pinned to one release.

## Troubleshooting

- **Restore or deployment fails:** check IDE diagnostics, workloads, and platform tools first.
- **Position cannot be selected:** it may be occupied or an aisle.
- **Selection cleared after confirmation:** saving resets the active booking session.
- **Booking history missing:** restarting clears the in-memory repository.
- **Assistant repeats suggestions:** results follow local ratings, not network connectivity.
- **Licensing warnings:** check the environment visible to the deployed process and the registration requirements.

## Documentation

See [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/), [MAUI Shell](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/), [Syncfusion MAUI documentation](https://help.syncfusion.com/maui/overview), and [Syncfusion license registration](https://help.syncfusion.com/maui/licensing/overview). Refer to the project file and local services for the exact configured implementation.

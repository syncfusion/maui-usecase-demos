# Movie Booking: .NET MAUI Use Case Sample

![Movie Booking Demo](TicketBookingDemo.gif)

## Overview

Movie Booking demonstrates a cinema-ticket selection journey: browse fictional movies, choose a theater and showtime, select seats, and review a confirmation with a barcode. It uses local sample data and does not reserve real seats or charge a card.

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

`MovieBooking.csproj` declares these targets and minimum operating-system values:

| Platform | Target framework | Minimum OS |
|---|---|---|
| Android | `net10.0-android` | 21.0 |
| iOS | `net10.0-ios` | 15.0 |
| Mac Catalyst | `net10.0-maccatalyst` | 15.0 |
| Windows | `net10.0-windows10.0.19041.0` | 10.0.17763.0 |

## Quick Start and Setup

### Requirements

- Prepare the .NET 10 SDK, matching .NET MAUI workloads, and an IDE supporting the target frameworks and solution format. Configure the platform SDKs, deployment device or emulator, and signing requirements appropriate to your host.

### Project and configuration

1. Open `MovieBooking/MovieBooking.slnx` in this sample folder. Select `MovieBooking/MovieBooking/MovieBooking.csproj` as the application project.
2. Restore packages in your IDE and check its diagnostics if restore fails. The sample uses floating Syncfusion package versions.
3. Choose a supported platform and device, then build and launch from the IDE. No cinema, payment, or AI account is needed.
4. To try the flow, choose a movie, theater, date, and showtime; select available seats; then confirm and open Bookings to review the in-memory result.

Startup reads `SYNCFUSION_LICENSE_KEY` from the application's environment when present. Configure it securely for your target; do not put a real key in source control.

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

See the [.NET MAUI installation guide](https://learn.microsoft.com/dotnet/maui/get-started/installation), [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/), [MAUI Shell](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/), [Syncfusion MAUI documentation](https://help.syncfusion.com/maui/overview), and [Syncfusion license registration](https://help.syncfusion.com/maui/licensing/overview). Refer to the project file and local services for the exact configured implementation.

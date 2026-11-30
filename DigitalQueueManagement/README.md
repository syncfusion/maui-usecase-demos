# Digital Queue Management: Service Counter Workflows with .NET MAUI

## Demo GIF

![Digital Queue Management Demo](DigitalQueueManagement.gif)

The animation previews the queue interface. It does not confirm that every interaction works on every platform.

## Overview

Digital Queue Management lets you explore customer-service counter operations with .NET MAUI and Syncfusion controls. Overview, Tokens, and Counters show different views of the same queue during the running session.

## Features

- Review queue summaries, counter status, completion progress, and activity charts.
- Filter tokens and inspect their service, priority, status, and assigned counter.
- Call the next waiting token at an online counter with no current serving token.
- Complete or skip the current token. Skipping advances the queue; recalling a skipped token returns it to waiting.
- Transfer a serving token to another online counter. The store moves it to the destination queue and updates progression.
- Edit a token's service, priority, or counter assignment, or delete it.
- Add counters for supported services. Edit their service or online status, or remove one by selecting an online destination.
- Use desktop popups or mobile bottom sheets in layouts that adjust to available space.

## Controls Used

These controls appear in the interface:

- `SfCardView`: summary and counter cards.
- `SfChip`: compact status/count presentation.
- `SfListView`: token, counter, and overview collections.
- `SfSegmentedControl`: main section selection and priority filtering.
- `SfLinearProgressBar`: queue progress presentation.
- `SfCircularChart` with `DoughnutSeries`: activity visualizations created in `OverviewPage.xaml.cs`.
- `SfPopup`: desktop popup and mobile bottom-sheet hosts.
- `SfButton`: counter actions.
- Custom controls include a borderless entry, summary-card presentation, and a priority filter.
- Standard MAUI layouts compose the pages, while CommunityToolkit.Mvvm provides observable properties and commands behind them.

## Platforms

- The project always declares `net10.0-android`. On non-Linux build hosts it also declares `net10.0-ios` and `net10.0-maccatalyst`. The `net10.0-windows10.0.19041.0` target is added only on Windows hosts.
- Project minimum OS settings are Android API 21, iOS 15.0, Mac Catalyst 17.0, and Windows 10.0.17763.0. These intended targets are not a tested support matrix.
- Apple builds require the relevant Apple development tools and signing setup; simply satisfying the project's non-Linux condition is insufficient. Platform-specific resources and entry points live under `Platforms/`.

## Setup

### Requirements

- Prepare the .NET 10 SDK, target-specific .NET MAUI workloads, and the platform SDKs required by your selected target. Use an IDE with MAUI tooling supporting these project settings.
- A suitable device, emulator, simulator, or desktop target must be available; Apple targets also need appropriate Apple build environment.

### Project and configuration

- Open `DigitalQueueManagement.slnx` beside this README. The project is `DigitalQueueManagement/DigitalQueueManagement.csproj`. Restore NuGet references through the IDE.
- The project specifies individual Syncfusion package versions, so investigate package-source or version-resolution errors rather than assuming an arbitrary replacement version is equivalent.
- No backend settings are required. Configure licensing privately as described below, select the application and target in the IDE, build, and use the IDE's launch/debug action.

### Try the sample

- Basic usage starts with Overview for context, Tokens for individual operations, and Counters for service assignments and availability. Existing serving tokens must be completed or skipped before another token can be called at that counter.
- Builds and runtime interactions remain unvalidated here because the .NET SDK is absent.

## Architecture

1. `MauiProgram` registers singleton `QueueStore` and `QueueSessionViewModel` instances. Page-facing view models and the main page are transient, but share the same session store.
2. `QueueStore` owns token and counter lists. It validates service names and counter availability, applies changes, and raises `Changed`.
3. Session and page view models coordinate operations and expose summaries for binding. Serving start times are tracked separately from token records; queue rules stay in the store rather than button handlers.
4. After changes, the store recalculates waiting labels. Estimated wait equals queue position multiplied by four minutes, not a prediction from live service measurements.

## Project Structure

Paths below are relative to `DigitalQueueManagement/`, the project directory:

- `Views/`: MainPage, OverviewPage, TokensPage, and CountersPage with their code-behind files.
- `Controls/`: desktop popup host, mobile bottom-sheet host, priority filter, summary-card components, and borderless entry.
- `ViewModel/`: application navigation, queue session, overview, token management, and counter operations state.
- `Model/`: queue records, enumerations, service definitions, and the in-memory `QueueStore`.
- `Resources/`: fonts, styles, application icon, and splash assets.
- `Platforms/`: Android, iOS, Mac Catalyst, and Windows startup resources.

The solution file and demo GIF sit beside this README, outside the project directory.

## Licensing

- Syncfusion controls require an appropriate Syncfusion license under applicable terms. Evaluation and Community License options have their own conditions; licensing is not limited to production deployments.
- `MauiProgram` reads `SYNCFUSION_LICENSE_KEY` from the app environment and registers it when nonempty. Arrange private environment configuration through your development tooling and confirm that it reaches the actual application process.
- Never put a real key into this README or source control. Use the official licensing guidance linked below for registration and compatibility questions.

## Limitations

- The sample starts with three counters and sixty tokens in waiting, serving, completed, and skipped states. It manages an existing queue, not customer ticket issuance.
- Tokens and counters stay in memory and reset after restart. Changes affect only this application instance, not other devices.
- There is no server, shared office database, durable history, distributed synchronization, authentication workflow, or customer notification delivery.
- Removing a counter must leave at least one counter and requires a different online destination.
- Taking a counter offline returns its serving token to waiting.
- Priority labels do not control scheduling. The store promotes the first waiting token in list order.
- Analytics and wait labels are sample information, not service-level guarantees.

## Troubleshooting

- **Changes disappeared:** restart reconstructs seed data; persistence is not implemented.
- **Cannot call next:** check that the counter is online, has waiting tokens, and is not already serving someone.
- **Cannot remove a counter:** retain another counter and choose a different online destination.
- **Transfer unavailable:** select a serving token and another online counter as the destination.
- **Evaluation notice:** check license registration and the environment visible to the application.
- **Build or restore errors:** check IDE diagnostics, target workloads, and availability of the exact referenced packages.

## Documentation

- [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/)
- [MAUI MVVM guidance](https://learn.microsoft.com/dotnet/architecture/maui/mvvm)
- [Syncfusion MAUI controls](https://help.syncfusion.com/maui/overview)
- [Syncfusion MAUI license registration](https://help.syncfusion.com/maui/licensing/overview)

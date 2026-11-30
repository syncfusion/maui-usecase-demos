# Digital Queue Management: Service Counter Workflows with .NET MAUI

## Demo GIF

![Digital Queue Management Demo](DigitalQueueManagement.gif)

The bundled animation previews the queue interface. It illustrates the sample experience without establishing that every interaction has been tested on every platform.

## Overview

Digital Queue Management demonstrates customer-service counter operations with .NET MAUI and Syncfusion controls. Overview, Tokens, and Counters surfaces present different views of the same process-local queue state.

The application starts with three service counters and sixty seeded tokens covering waiting, serving, completed, and skipped states. It is a demonstration of managing an existing queue, not a complete customer ticket-issuance system. There is no server connection, shared office database, or customer notification integration to configure. Changes affect this application instance rather than other devices.

## Features

- Review queue summaries, counter status, completion progress, and activity visualizations.
- Filter token lists and inspect service, priority, status, and assigned counter information.
- Call the next waiting token at an online counter that is not already serving another token.
- Complete or skip the current token and recall a skipped token. Skipping advances the queue; recalling restores a token to waiting state.
- Transfer a serving token to another online counter. The store moves it into the destination queue and updates queue progression.
- Edit a token's service, priority, or counter assignment, or delete a token.
- Add counters for supported services, edit service and online status, and remove a counter by selecting an online destination.
- Present desktop popup dialogs and mobile bottom-sheet interfaces, with layouts that adjust to available space.

## Controls Used

These controls are instantiated in the application, rather than merely listed as dependencies:

- `SfCardView`: summary and counter cards.
- `SfChip`: compact status/count presentation.
- `SfListView`: token, counter, and overview collections.
- `SfSegmentedControl`: main section selection and priority filtering.
- `SfLinearProgressBar`: queue progress presentation.
- `SfCircularChart` with `DoughnutSeries`: activity visualizations created in `OverviewPage.xaml.cs`.
- `SfPopup`: desktop popup and mobile bottom-sheet hosts.
- `SfButton`: counter actions.

Custom controls include a borderless entry, summary-card presentation, and a priority filter. Standard MAUI layouts compose the pages, while CommunityToolkit.Mvvm provides observable properties and commands behind them.

## Platforms

The project always declares `net10.0-android`. On non-Linux build hosts it also declares `net10.0-ios` and `net10.0-maccatalyst`. The `net10.0-windows10.0.19041.0` target is added only on Windows hosts.

Project minimum OS settings are Android API 21, iOS 15.0, Mac Catalyst 17.0, and Windows 10.0.17763.0. These settings describe intended targets, not a tested support matrix. Apple builds require the relevant Apple development tools and signing setup; simply satisfying the project's non-Linux condition is insufficient. Platform-specific resources and entry points live under `Platforms/`.

## Setup

Prepare the .NET 10 SDK, target-specific .NET MAUI workloads, and the platform SDKs required by your selected target. Use an IDE installation with MAUI tooling that supports these project settings. A suitable device, emulator, simulator, or desktop target must be available; Apple targets also need the appropriate Apple build environment.

Open `DigitalQueueManagement.slnx` beside this README. The application project is `DigitalQueueManagement/DigitalQueueManagement.csproj`. Allow the IDE to restore its NuGet references. The project specifies individual Syncfusion package versions, so investigate package-source or version-resolution errors rather than assuming an arbitrary replacement version is equivalent.

No backend settings are required. Configure licensing privately as described below, select the application and target in the IDE, build, and use the IDE's launch/debug action. Basic usage starts with Overview for context, Tokens for individual operations, and Counters for service assignments and availability. Existing serving tokens must be completed or skipped before another token can be called at that counter. Builds and runtime interactions remain unvalidated here because the .NET SDK is absent.

## Architecture

`MauiProgram` registers a singleton `QueueStore` and `QueueSessionViewModel`. Page-facing view models and the main page are transient registrations. The singleton store gives these separate presentation objects a common source of truth during the application session.

`QueueStore` owns token and counter lists, validates service names and counter availability, performs mutations, and raises its `Changed` event. Session and page view models coordinate operations and expose summaries for binding. Serving start times are tracked separately from token records. Keeping queue rules in the store makes their effect easier to follow than embedding all operations in button handlers.

The store also recalculates waiting labels after changes. Its estimated wait is based on position multiplied by four minutes, not a prediction from live service measurements.

## Project Structure

Paths below are relative to `DigitalQueueManagement/`, the application project directory:

- `Views/`: MainPage, OverviewPage, TokensPage, and CountersPage with their code-behind files.
- `Controls/`: desktop popup host, mobile bottom-sheet host, priority filter, summary-card components, and borderless entry.
- `ViewModel/`: application navigation, queue session, overview, token management, and counter operations state.
- `Model/`: queue records, enumerations, service definitions, and the in-memory `QueueStore`.
- `Resources/`: fonts, styles, application icon, and splash assets.
- `Platforms/`: Android, iOS, Mac Catalyst, and Windows startup resources.

The solution file and demo GIF sit beside this README, outside the application directory.

## Licensing

Syncfusion controls require an appropriate Syncfusion license according to the applicable terms. Evaluation and Community License options have their own conditions; licensing is not limited to production deployments.

`MauiProgram` reads `SYNCFUSION_LICENSE_KEY` from the application environment and registers it when nonempty. Arrange private environment configuration through your development tooling and confirm that it reaches the actual application process. Never put a real key into this README or source control. Use the official licensing guidance linked below for registration and compatibility questions.

## Limitations

Queue changes and counters are held in memory and reset when the application restarts. There is no durable history, distributed synchronization, authentication workflow, or notification delivery.

Counter removal preserves at least one counter and requires a different online destination. Taking a counter offline returns its serving token to waiting. Priority labels do not establish a priority-based scheduler: the store promotes the first waiting token in list order. Analytics and wait labels should be read as sample information, not operational service-level guarantees.

## Troubleshooting

- **Changes disappeared:** restarting reconstructs the seeded store; persistence is not implemented.
- **Cannot call next:** confirm the counter is online, has waiting tokens, and is not already serving someone.
- **Cannot remove a counter:** retain another counter and choose a different online destination.
- **Transfer unavailable:** the source token must be serving and the destination must be another online counter.
- **Evaluation notice:** verify license registration and application environment visibility.
- **Build or restore errors:** review IDE diagnostics, installed target workloads, and availability of the exact referenced packages.

## Documentation

- [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/)
- [MAUI MVVM guidance](https://learn.microsoft.com/dotnet/architecture/maui/mvvm)
- [Syncfusion MAUI controls](https://help.syncfusion.com/maui/overview)
- [Syncfusion MAUI license registration](https://help.syncfusion.com/maui/licensing/overview)

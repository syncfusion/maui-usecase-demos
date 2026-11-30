# Home Inventory Manager: Household Assets and Warranties with .NET MAUI

## Demo GIF

![Home Inventory Manager Demo](HomeInventoryManagerDemo.gif)

The animation previews the interface; it does not prove platform validation.

## Overview

Home Inventory Manager lets you browse household assets, track warranties, and review lifecycle summaries with .NET MAUI and Syncfusion controls. Dashboard, Inventory, Scan, and Warranty pages use seeded household items.

## Features

- Review item counts, asset value, categories, warranty summaries, and upcoming actions.
- Search inventory by name, brand, or category, and combine searches with category filters.
- Open item details or see an empty state when nothing matches.
- Capture a photo on a supported device, select an image, or attach an invoice PDF.
- Confirm the capture, retake it, or cancel before reviewing details.
- Enter product name, brand, category, price, purchase date, warranty details, and an image.
- Validate required fields before adding an item to the shared session inventory.
- Explore warranty and health filters, age distributions, and replacement charts based on local calculations.

## Controls Used

The pages use these controls:

- `SfListView`: dashboard collections, inventory rows, and warranty collections.
- `SfCircularChart`: dashboard category summaries and warranty visualizations.
- `SfCartesianChart`: warranty analytics.
- `SfChipGroup`: inventory and warranty/health filters.
- `SfTextInputLayout`: inventory input presentation and scan form fields.
- `SfNumericEntry` and `SfMaskedEntry`: numeric and formatted scan inputs.
- `SfAvatarView`: profile and item visuals.
- `SfButton`: page actions.
- `SfShimmer`: warranty loading placeholders.

MAUI layouts, converters, and styles arrange these controls; CommunityToolkit.Mvvm supports presentation state.

## Platforms

- `HomeInventoryManager.csproj` declares `net10.0-android` for every host, adds `net10.0-ios` and `net10.0-maccatalyst` on non-Linux hosts, and adds `net10.0-windows10.0.19041.0` only on Windows.
- Declared minimum OS versions are Android API 21, iOS 15.0, Mac Catalyst 15.0, and Windows 10.0.17763.0. These settings do not prove successful builds or device compatibility.
- Apple development requires appropriate Apple tooling and signing configuration, regardless of the non-Linux target condition. Camera availability and picker behavior also depend on the selected device, permissions, and platform integration.

## Setup

### Requirements

- Prepare the .NET 10 SDK, the MAUI workloads for your target, and its platform SDKs. Use an IDE with MAUI tooling supporting the project's SDK and target settings.
- Arrange a device, simulator, emulator, or desktop target; Apple targets require their corresponding Apple development environment.

### Project and configuration

- Open `HomeInventoryManager.slnx` beside this README. The project is `HomeInventoryManager/HomeInventoryManager.csproj`. Let the IDE restore NuGet packages and inspect any restore diagnostics.
- Several references use wildcard versions, so resolved package versions can vary with the configured package source.
- No AI endpoint or database connection needs configuration. Review licensing and the platform camera configuration before using capture. Select the project and target in the IDE, build, and launch with its debugger.

### Try the sample

- Basic usage consists of browsing Inventory, checking Warranty, and using Scan to attach an image and review manually supplied details. Attachments do not fill the form automatically.
- Builds and device behavior have not been tested here because the .NET SDK is absent.

## Architecture

1. Views bind to Dashboard, Inventory, Scan, and Warranty view models. `MauiProgram` configures Syncfusion Core and Toolkit and registers transient pages.
2. `InventoryViewModel` seeds a static shared item list once per process. Separate view-model instances use the same session inventory.
3. `ScanViewModel` manages capture stages, validates the form, and adds items through an inventory view model. It raises `ItemSaved` so the page can navigate after saving.
4. `IAIService` defines recommendation and analysis operations. View-model constructors create default `MockAIService` instances rather than relying on fully centralized service injection.
5. Category rules and lifespan estimates feed health calculations. Dates affect warranty and age summaries, so results are deterministic for the same inputs and date, not permanently fixed.

## Project Structure

Paths below are relative to the `HomeInventoryManager/` application directory:

- `Views/`: Dashboard, Inventory, Scan, Warranty, and sidebar presentation.
- `ViewModel/`: page state, seeded inventory, filtering, and scan validation.
- `Model/`: inventory, warranty, scan, recommendation, and chart-summary types.
- `Services/`: the AI service contract and local mock implementation.
- `Behaviors/` and `Converters/`: tap animations and binding transformations.
- `Style/` and `Resources/`: shared styles, images, fonts, icon, and splash assets.
- `Platforms/`: native entry points, manifests, and platform resources.

`AppShell` and `MainPage` provide application navigation and hosting files. The solution and GIF remain outside the project directory.

## Licensing

- Syncfusion controls require an appropriate license under Syncfusion's terms, including applicable evaluation or Community License conditions. Consult the official registration documentation before distributing or using the components beyond your entitlement.
- The current `MauiProgram` configures the controls but does not register a Syncfusion license or read a license environment variable. Setting an environment variable alone therefore does not enable registration in this sample.
- Apply official startup registration guidance in your own licensed application configuration, keep keys private, and never commit real keys to source control.

## Limitations

- Inventory stays in memory and additions disappear after restart. The referenced `sqlite-net-pcl` package does not provide storage for this workflow.
- `MockAIService` gives deterministic, rule-based recommendations, not remote model responses or appliance diagnostics. No external AI subscription or backend account is needed.
- Scan accepts attachments and opens an editable form. It does not recognize invoice text, product labels, or warranty documents, use OCR, or upload files to AI.
- Mock health scores and replacement suggestions are not professional maintenance advice.
- The save mapping copies only some form fields into `InventoryItem`. Do not assume every field or attachment becomes a durable record.
- There is no household database synchronization.

## Troubleshooting

- **Camera unavailable:** Android lacks a manifest camera permission; Apple Info.plist files lack camera usage descriptions. Validate platform configuration or select an image instead.
- **No extracted details:** enter fields manually. The scan status describes a simulation.
- **Save rejected:** reach review and supply product name, brand, category, a positive price, and an image.
- **Items disappeared:** restarting discards session additions.
- **Evaluation warning:** configuring controls does not register a license. Follow the official startup guidance.
- **Restore or build errors:** check IDE diagnostics, platform workloads, and resolved dependencies before investigating the interface.

## Documentation

- [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/)
- [.NET MAUI Shell](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/)
- [MAUI MVVM guidance](https://learn.microsoft.com/dotnet/architecture/maui/mvvm)
- [Syncfusion MAUI controls](https://help.syncfusion.com/maui/overview)
- [Syncfusion MAUI license registration](https://help.syncfusion.com/maui/licensing/overview)

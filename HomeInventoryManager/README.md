# Home Inventory Manager: Household Assets and Warranties with .NET MAUI

![Home Inventory Manager Demo](HomeInventoryManagerDemo.gif)

## Overview

Use Home Inventory Manager to explore how a household can organize belongings, prices, and warranty dates. The sample provides Dashboard, Inventory, Scan, and Warranty pages with fictional starter items. It demonstrates an interface; it is not a permanent household records system.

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

`HomeInventoryManager.csproj` declares these targets and minimum operating-system values:

| Platform | Target framework | Minimum OS |
|---|---|---|
| Android | `net10.0-android` | 21.0 |
| iOS | `net10.0-ios` | 15.0 |
| Mac Catalyst | `net10.0-maccatalyst` | 15.0 |
| Windows | `net10.0-windows10.0.19041.0` | 10.0.17763.0 |

## Quick Start and Setup

### Requirements

- Prepare the .NET 10 SDK, the MAUI workloads for your target, and its platform SDKs. Use an IDE with MAUI tooling supporting the project's SDK and target settings.
- Arrange a device, simulator, emulator, or desktop target; Apple targets require their corresponding Apple development environment.

### Project and configuration

1. Open `HomeInventoryManager.slnx` beside this README and select `HomeInventoryManager/HomeInventoryManager.csproj`.
2. Let your IDE restore packages. Check its diagnostics if restoration fails; some Syncfusion package versions are floating and can change between restores.
3. Select a platform and device, then build and launch with the IDE. No AI endpoint or database connection is required.
4. Browse the seeded items, filter the inventory, or open Scan to add an item. Camera capture needs platform permission; selecting an image is another option.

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

- [.NET MAUI installation guide](https://learn.microsoft.com/dotnet/maui/get-started/installation)
- [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/)
- [.NET MAUI Shell](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/)
- [MAUI MVVM guidance](https://learn.microsoft.com/dotnet/architecture/maui/mvvm)
- [Syncfusion MAUI controls](https://help.syncfusion.com/maui/overview)
- [Syncfusion MAUI license registration](https://help.syncfusion.com/maui/licensing/overview)

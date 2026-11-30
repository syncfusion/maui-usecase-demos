# Home Inventory Manager: Household Assets and Warranties with .NET MAUI

## Demo GIF

![Home Inventory Manager Demo](HomeInventoryManagerDemo.gif)

The bundled animation previews the interface; it does not establish platform validation.

## Overview

Home Inventory Manager demonstrates household asset browsing, warranty tracking, and lifecycle summaries using .NET MAUI and Syncfusion controls. Dashboard, Inventory, Scan, and Warranty pages organize the experience around seeded household items.

The application uses local in-memory data and a deterministic `MockAIService`. Its AI-themed recommendations are rule-based demonstrations, not remote model responses or appliance diagnostics. Likewise, the scan interface accepts attachments and presents an editable form, but does not recognize invoice text, product labels, or warranty documents. No external AI subscription or backend account is needed.

## Features

- Review inventory counts, asset value, category breakdowns, warranty summaries, and upcoming actions on the dashboard.
- Browse seeded items, search by name, brand, or category, and combine browsing with category filters.
- Open item details and show an empty state when no items match.
- Capture a photo when the device supports it, select an image, or attach an invoice PDF through the implemented picker interfaces.
- Move through capture confirmation and review stages, with options to retake or cancel.
- Enter product name, brand, category, purchase price, purchase date, warranty information, and an image in the review workflow.
- Validate required fields before adding an item to the shared inventory for the current session.
- Explore warranty and health filters, age distributions, and replacement-related visualizations based on local calculations.

## Controls Used

The following controls are present in page XAML:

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

`HomeInventoryManager.csproj` declares `net10.0-android` for every host, adds `net10.0-ios` and `net10.0-maccatalyst` on non-Linux hosts, and adds `net10.0-windows10.0.19041.0` only on Windows.

Declared minimum OS versions are Android API 21, iOS 15.0, Mac Catalyst 15.0, and Windows 10.0.17763.0. These settings do not prove successful builds or device compatibility. Apple development requires the appropriate Apple tooling and signing configuration, regardless of the non-Linux target condition. Camera availability and picker behavior also depend on the selected device, permissions, and platform integration.

## Setup

Prepare the .NET 10 SDK, the MAUI workloads for your target, and its platform SDKs. Use an IDE installation with MAUI tooling that supports the project's SDK and target settings. Arrange a suitable device, simulator, emulator, or desktop target; Apple targets require their corresponding Apple development environment.

Open `HomeInventoryManager.slnx` beside this README. The application project is `HomeInventoryManager/HomeInventoryManager.csproj`. Let the IDE restore NuGet packages and inspect any restore diagnostics. Several references use wildcard versions, so resolved package versions can vary with the configured package source.

There is no AI endpoint or database connection to configure. Review licensing and the platform camera configuration before using capture. Conceptually, select the application project and target, build in the IDE, and use its launch/debug action. Basic usage consists of browsing Inventory, checking Warranty, and using Scan to attach an image and review manually supplied details. Do not expect attachment content to fill the form automatically. Builds and device behavior have not been tested here because the .NET SDK is absent.

## Architecture

Views bind to Dashboard, Inventory, Scan, and Warranty view models. `MauiProgram` configures Syncfusion Core and Toolkit and registers pages as transient objects. View-model constructors also create default `MockAIService` instances; the sample should not be understood as a fully centralized service-injection implementation.

`InventoryViewModel` keeps a static shared item list and seeds it once per process. Separate view-model instances can therefore access the same session inventory. `ScanViewModel` manages capture stages, form validation, and addition through an inventory view model. After saving, it raises `ItemSaved`, allowing the page to handle navigation.

`IAIService` defines local recommendation and analysis operations implemented by `MockAIService`. Category rules and lifespan estimates feed health calculations; dates influence warranty and age summaries. Results are deterministic for the same inputs and date, not permanently fixed values.

## Project Structure

Paths below are relative to the `HomeInventoryManager/` application directory:

- `Views/`: Dashboard, Inventory, Scan, Warranty, and sidebar presentation.
- `ViewModel/`: page state, seeded inventory, filtering, and scan validation.
- `Model/`: inventory, warranty, scan, recommendation, and chart-summary types.
- `Services/`: the AI service contract and local mock implementation.
- `Behaviors/` and `Converters/`: tap animations and binding transformations.
- `Style/` and `Resources/`: shared styles, images, fonts, icon, and splash assets.
- `Platforms/`: native entry points, manifests, and platform resources.

`AppShell` and `MainPage` provide application navigation and hosting files. The solution and GIF remain outside the application directory.

## Licensing

Syncfusion controls require an appropriate license under Syncfusion's terms, including applicable evaluation or Community License conditions. Consult the official registration documentation before distributing or using the components beyond your entitlement.

The current `MauiProgram` configures the controls but does not register a Syncfusion license or read a license environment variable. Setting an environment variable alone therefore does not enable registration in this sample. Apply official startup registration guidance in your own licensed application configuration, keep keys private, and never commit real keys to source control.

## Limitations

Inventory additions are not persisted across restarts. Although `sqlite-net-pcl` is referenced, the current inventory workflow uses the shared in-memory list rather than SQLite storage.

Attachments are not processed with OCR or uploaded to an AI service. Mock health scores and replacement suggestions are demonstrations, not professional maintenance advice. The scan form exposes more information than the save mapping copies into `InventoryItem`; do not assume every entered field or attachment becomes a durable asset record. There is no household database synchronization.

## Troubleshooting

- **Camera unavailable:** Android's manifest lacks a camera permission declaration, and Apple Info.plist files lack camera usage descriptions. Capture needs platform configuration validation; consider image selection instead.
- **No extracted details:** enter the fields manually; the scan status text describes a simulation.
- **Save rejected:** reach the review stage and provide product name, brand, category, a positive price, and an image.
- **Items disappear:** restarting discards session-only additions.
- **Evaluation warning:** control configuration is not license registration; follow the official startup guidance.
- **Restore or build errors:** inspect IDE diagnostics, platform workloads, and resolved dependency versions before investigating UI behavior.

## Documentation

- [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/)
- [.NET MAUI Shell](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/)
- [MAUI MVVM guidance](https://learn.microsoft.com/dotnet/architecture/maui/mvvm)
- [Syncfusion MAUI controls](https://help.syncfusion.com/maui/overview)
- [Syncfusion MAUI license registration](https://help.syncfusion.com/maui/licensing/overview)

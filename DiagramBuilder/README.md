# Diagram Builder: Visual Diagram Editing with .NET MAUI

![Diagram Builder Demo](Diagram-Builder-sample-demo.gif)

## Overview

Diagram Builder lets you create flow charts, mind maps, and organization charts with .NET MAUI and Syncfusion controls. Choose a template, then edit with the canvas, stencil, toolbar, menus, property panel, and zoom controls.

## Features

- Start a blank flow chart, mind map, or organization chart.
- Choose a credit-card processing, product-planning, or company-hierarchy template.
- Load packaged JSON templates, with built-in C# templates as a fallback.
- Add shapes and connectors from the stencil. Change selected elements in property editors.
- Select, arrange, group, copy, paste, undo, redo, and zoom with workspace commands.
- Open compatible JSON, save the document, or save a copy. New paths use numbered names when a filename already exists.
- Request PNG, JPEG, PDF, or SVG export, or configure printing. Cross-platform output still needs validation.
- Use workspace panels that adjust to narrower application widths.

## Controls Used

- Controls appear in XAML and C#-built interfaces; a package reference alone does not prove use.
- `SfDiagram` and `SymbolPalette`: editing canvas and shape stencil in `DiagramWorkspaceControl`.
- `SfButton` and `SfPopup`: commands, category selection, and flyouts/dialogs. Standard MAUI layouts display template choices.
- `SfComboBox`, `SfNumericEntry`, and `SfColorPicker`: options, numeric properties, and colors.
- `SfExpander`, `SfSegmentedControl`, and `SfSwitch`: property sections, discrete choices, and toggles built by `PropertyPanelControl`.
- Standard MAUI layout elements organize these controls.
- CommunityToolkit.Mvvm supports observable state and commands; it is not a visual control library.

## Platforms

`DiagramBuilder.csproj` declares these targets and minimum operating-system values:

| Platform | Target framework | Minimum OS |
|---|---|---|
| Android | `net10.0-android` | 21.0 |
| iOS | `net10.0-ios` | 15.0 |
| Mac Catalyst | `net10.0-maccatalyst` | 17.0 |
| Windows | `net10.0-windows10.0.19041.0` | 10.0.17763.0 |

## Quick Start and Setup

### Requirements

- Use the .NET 10 SDK, the MAUI workloads needed for your chosen target, and an IDE whose installed MAUI tooling supports that SDK and target.
- Prepare the platform SDK and a device, emulator, simulator, or desktop target. Confirm Apple tooling and signing requirements before selecting an Apple target.

### Project and configuration

1. Open `DiagramBuilder/DiagramBuilder.slnx` from this sample folder and select `DiagramBuilder/DiagramBuilder/DiagramBuilder.csproj`.
2. Restore NuGet packages in your IDE. Some Syncfusion package versions are floating, so use the resolved versions shown in restore diagnostics when troubleshooting.
3. Select a supported target and device, then build and launch from the IDE. No service endpoint or account is required.
4. Choose a diagram type or template, select an element, edit its properties, and save the document. Export creates an image or PDF; it does not replace the editable JSON document.

## Architecture

1. `MauiProgram` registers singleton document, template, file, selection, page-settings, property, and dialog services with the main view models. Pages and dialog views are transient. Views, view models, models, and services have separate roles.
2. `CreateDiagramViewModel` handles the initial choice. `DiagramDesignerViewModel` coordinates editing and its child view models.
3. `DiagramModelAdapter` translates between sample documents and Syncfusion diagram elements. Surface behavior connects commands to the control.
4. `DiagramFileService` validates JSON and writes local files. Application document state stays separate from control-specific drawing objects.

## Project Structure

Paths below are relative to the project directory:

- `Views/`: creation and designer pages, plus Save, Export, and Print dialogs.
- `Controls/`: workspace, toolbar, menus, property panel, and zoom indicator.
- `ViewModels/` and `Models/`: presentation state and document/settings types.
- `Services/`: document coordination, template loading, file handling, mapping, and PDF writing.
- `Behaviors/`, `Converters/`, and `Templates/`: interaction adapters and reusable editor presentation.
- `Resources/Raw/Templates/`: the three bundled JSON templates.
- `Platforms/`: platform entry points and Windows keyboard integration.

## Licensing

- Syncfusion components require an appropriate license under Syncfusion's terms, including evaluation or Community License eligibility where applicable.
- Startup reads `SYNCFUSION_LICENSE_KEY` from the app environment and registers a nonempty value unless it equals the placeholder variable name. Configure this privately through development tooling; do not commit a key.
- An unset value skips registration, not licensing obligations. Consult the official registration guidance below.

## Limitations

- Documents use the sample's own JSON model. Opening requires Items and Connectors arrays, a valid Category, and valid element enum values.
- Templates are packaged assets; document operations use local files. There is no backend account, remote repository, or collaboration service.
- Saving is explicit. There is no cloud synchronization.
- Windows output uses the user's Downloads directory when available, otherwise an app-data Downloads directory. Other targets use the app-data location.
- Printing and export rendering need target-device validation; declared frameworks do not guarantee output.

## Troubleshooting

- **JSON rejected:** open a document saved by this sample, not unrelated JSON or an exported image.
- **Template missing:** check asset packaging. Built-in fallback templates can hide an asset-loading failure.
- **Output missing:** check the platform-dependent destination above and any file-access errors.
- **Evaluation notice:** check that the application receives the license environment value and that it matches the packages.
- **Restore or target errors:** check IDE diagnostics, installed workloads, and resolved package versions. Declaring a target does not install its tools.

## Documentation

- [.NET MAUI installation guide](https://learn.microsoft.com/dotnet/maui/get-started/installation)
- [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/)
- [MAUI MVVM guidance](https://learn.microsoft.com/dotnet/architecture/maui/mvvm)
- [Syncfusion Diagram overview](https://help.syncfusion.com/maui/diagram/overview)
- [Syncfusion MAUI license registration](https://help.syncfusion.com/maui/licensing/overview)

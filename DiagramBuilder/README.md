# Diagram Builder: Visual Diagram Editing with .NET MAUI

## Demo GIF

![Diagram Builder Demo](Diagram-Builder-sample-demo.gif)

The bundled recording illustrates the diagram workspace. It is an example of the interface, not confirmation that every operation works on every target.

## Overview

Diagram Builder is a .NET MAUI sample for creating flow charts, mind maps, and organization charts with Syncfusion controls. It combines a template chooser with a canvas, stencil, toolbar, menus, property panel, and zoom controls.

Documents use the sample's own JSON model. Templates come from packaged assets, and document operations use local files. There is no backend account, remote diagram repository, or collaboration service to configure. This makes the sample useful for studying how an editing surface connects to application state without introducing server infrastructure.

## Features

- Create a blank diagram in one of three categories, or choose a credit-card processing, product-planning, or company-hierarchy template.
- Load packaged JSON templates, with built-in C# templates as a fallback when loading fails.
- Add shapes and connectors through the stencil and edit selected elements through property editors.
- Access selection, arrangement, grouping, copy, paste, undo, redo, and zoom operations through the workspace commands.
- Open compatible JSON documents, save the current document, or save a separate copy. New document paths receive numbered names when a filename already exists.
- Request PNG, JPEG, PDF, or SVG export and configure print options. These are implemented workflows, not verified cross-platform output guarantees.
- Adapt the workspace panels to narrower application widths.

## Controls Used

The controls appear in XAML and dynamically constructed C# interfaces; package references alone are not treated as proof of use.

- `SfDiagram` and `SymbolPalette`: editing canvas and shape stencil in `DiagramWorkspaceControl`.
- `SfButton` and `SfPopup`: commands, category selection, and flyouts/dialogs. Standard MAUI layouts display template choices.
- `SfComboBox`, `SfNumericEntry`, and `SfColorPicker`: options, numeric properties, and colors.
- `SfExpander`, `SfSegmentedControl`, and `SfSwitch`: property sections, discrete choices, and toggles built by `PropertyPanelControl`.

Standard MAUI layout elements organize these controls. CommunityToolkit.Mvvm supports observable state and commands; it is not a visual control library.

## Platforms

The project declares `net10.0-android` unconditionally. It adds `net10.0-ios` and `net10.0-maccatalyst` when the build host is not Linux, and `net10.0-windows10.0.19041.0` only on Windows.

Declared minimum OS versions are Android API 21, iOS 15.0, Mac Catalyst 17.0, and Windows 10.0.17763.0. These are project settings, not evidence of device testing. Apple targets still require the appropriate Apple tooling and signing arrangements; the non-Linux condition does not establish that any non-Linux host can build them independently. Windows keyboard integration has a platform-specific implementation.

## Setup

Use the .NET 10 SDK, the MAUI workloads needed for your chosen target, and an IDE whose installed MAUI tooling supports that SDK and target. Prepare the corresponding platform SDK and a suitable device, emulator, simulator, or desktop target. Confirm Apple tooling and signing requirements before selecting an Apple target.

Open `DiagramBuilder/DiagramBuilder.slnx` relative to this README's directory. The application project is `DiagramBuilder/DiagramBuilder/DiagramBuilder.csproj` from the same directory. Let the IDE restore NuGet dependencies, and review restore errors before building. Several package references use wildcard versions, so the versions resolved by your package source matter.

No service endpoint configuration is needed. Review the licensing section and the packaged templates before building. Conceptually, select the application project and available target in the IDE, build, then use its launch/debug action. For basic use, choose a template, select an element, inspect its properties, and use Save to retain an editable document. Export creates an output artifact rather than replacing the JSON document. Builds and runtime behavior have not been validated here because the .NET SDK is absent.

## Architecture

The sample separates views, view models, models, and services. `MauiProgram` registers singleton document, template, file, selection, page-settings, property, and dialog services alongside the main view models. Pages and dialog views are registered as transient objects.

`CreateDiagramViewModel` handles the initial choice; `DiagramDesignerViewModel` coordinates editing and its child view models. `DiagramModelAdapter` translates between sample document types and Syncfusion diagram elements. Surface behavior bridges commands to the diagram control, while `DiagramFileService` validates JSON and writes local files. This separation helps distinguish application document state from control-specific drawing objects.

## Project Structure

Paths below are relative to the application project directory:

- `Views/`: creation and designer pages, plus Save, Export, and Print dialogs.
- `Controls/`: workspace, toolbar, menus, property panel, and zoom indicator.
- `ViewModels/` and `Models/`: presentation state and document/settings types.
- `Services/`: document coordination, template loading, file handling, mapping, and PDF writing.
- `Behaviors/`, `Converters/`, and `Templates/`: interaction adapters and reusable editor presentation.
- `Resources/Raw/Templates/`: the three bundled JSON templates.
- `Platforms/`: platform entry points and Windows keyboard integration.

## Licensing

Syncfusion components require an appropriate license under Syncfusion's terms, including evaluation or Community License eligibility where applicable. Startup reads `SYNCFUSION_LICENSE_KEY` from the application environment and registers a nonempty value unless it equals the placeholder variable name. Configure this privately through your development environment; do not commit a key. An unset value skips registration, not licensing obligations. Consult the official registration guidance below.

## Limitations

Only the implemented JSON document structure is accepted for opening. Files must contain Items and Connectors arrays and a valid Category; element enum values are also checked. Saving is explicit, with no cloud synchronization or collaborative editing.

Windows output uses the user's Downloads directory when available; otherwise output uses an app-data Downloads directory. Other targets use that app-data location. Print availability and export rendering need target-device validation rather than being inferred from the target frameworks.

## Troubleshooting

- **JSON rejected:** use a document saved by this sample, not an unrelated JSON file or exported image.
- **Template asset missing:** inspect asset packaging; fallback templates can conceal a loading problem.
- **Output not found:** check the platform-dependent destination described above and file-access errors.
- **Evaluation notice:** check environment visibility to the application and license/package compatibility.
- **Restore or target errors:** inspect the IDE diagnostics, installed workloads, and resolved package versions. A declared target does not install its tooling.

## Documentation

- [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/)
- [MAUI MVVM guidance](https://learn.microsoft.com/dotnet/architecture/maui/mvvm)
- [Syncfusion Diagram overview](https://help.syncfusion.com/maui/diagram/overview)
- [Syncfusion MAUI license registration](https://help.syncfusion.com/maui/licensing/overview)

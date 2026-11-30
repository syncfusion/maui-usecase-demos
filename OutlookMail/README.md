# Fluent Mail: .NET MAUI Use Case Sample

## Demo GIF

![Fluent Mail Demo](OutlookSampleDemo.gif)

The bundled animation illustrates the interface, not platform validation.

## Overview

Fluent Mail is an Outlook-style productivity interface built with .NET MAUI, Syncfusion controls, and CommunityToolkit.Mvvm. It demonstrates mailbox navigation, message operations, composition, search, and calendar entries using local mock collections. Desktop/tablet and phone presentations share application state while offering different layouts and interaction patterns.

The sample is not an email client connected to a provider. There is no account authentication, server synchronization, or message transmission. Sending creates an in-memory Sent Items record and a confirmation alert. The project is useful for studying adaptive mail workflows and MVVM coordination without configuring an email service or supplying account credentials.

## Features

- Desktop/tablet layouts combine folder navigation, message lists, reading or composition surfaces, and a calendar flyout.
- Phone layouts provide focused/other mail views, grouped messages, folder selection, custom bottom navigation, and full-screen reading/composition.
- Mail actions include read-state changes, flagging, archiving, and deletion. Phone swipe events forward right-swipe deletion and left-swipe archiving to view-model commands.
- Desktop search and filters operate on the selected folder; mobile search provides broader mailbox search with filters, top contacts, and recent searches.
- Recipient suggestions support composition on both layouts. Desktop composition binds a rich-text editor, while phones use a standard MAUI `Editor`.
- Calendar interfaces display selected-date agendas and markers. Calendar commands add events or reminders and delete entries from local shared state.

Composition requires a resolvable To recipient. Selected contacts or a valid typed address satisfy that requirement; arbitrary text is not equivalent to an accepted recipient. Calendar entry creation similarly requires a nonblank title.

## Controls Used

These controls appear in XAML. Package references alone are not treated as evidence of a displayed control.

| Control | Sample responsibility |
|---|---|
| `SfListView` | Folder/message collections and calendar flyout agenda |
| `SfCalendar` | Calendar page and desktop calendar flyout |
| `SfPopup` | Phone folder selector in the mobile header |
| `SfAutocomplete` | To and Cc contact suggestions |
| `SfRichTextEditor` | Desktop/tablet message composition |
| `SfComboBox` | Workspace filtering and sorting selections |
| `SfButton` | Workspace composition and mail actions |

Native MAUI layout elements, input controls, and reusable application views complement these components. For example, a custom mobile tab bar provides navigation rather than the built-in Shell tab bar. Although the project references TreeView, that reference is not proof of an instantiated tree in these mail surfaces.

## Platforms

`FluentMail.csproj` declares `net10.0-android`, adds `net10.0-windows10.0.19041.0` on Windows hosts, and adds `net10.0-ios` and `net10.0-maccatalyst` on non-Linux hosts. This describes project configuration, not verified runtime support.

Minimum versions in the project are Android API 21, iOS 15.0, Mac Catalyst 15.0, and Windows 10.0.17763.0. Apple targets need the appropriate Mac build environment and Apple tools; Windows targets need Windows tooling. Layout choice is based on device idiom, not simply the operating-system target: non-phone devices use desktop/tablet behavior.

## Setup

1. Prepare the .NET 10 SDK, matching .NET MAUI workloads, and an IDE supporting the project's target frameworks. Install the chosen platform's SDKs, deployment tools, emulator or simulator support, and signing prerequisites.
2. Open `FluentMail.sln` in this directory and select the `FluentMail` application project. Allow the IDE to restore NuGet dependencies, including its configured MAUI and Syncfusion packages, and inspect any restore diagnostics.
3. Review the license registration placeholder in `FluentMail/App.xaml.cs` and arrange valid registration securely for your environment. Do not commit a real key. No mail-server address, account password, or external calendar configuration is required for the supplied mock workflow.
4. Choose the target framework and deployment device in the IDE. Build the project, resolve platform/package errors, and launch it with the IDE run action.
5. Select a folder, open a message, try filters or search, and compose to a suggested contact. Inspect Sent Items after the local Send action. Open the calendar, select a date, and add a titled entry to explore in-memory scheduling.

## Architecture

`MauiProgram.cs` configures Syncfusion core/toolkit hosting, fonts, and custom entry handler mappings. Dependency injection registers the mock mailbox, alert service, and compose view model as singletons. Workspace, search, and calendar view models and pages are transient.

`Mailbox` supplies shared observable collections, with count refreshes after message operations. Workspace view models build the collections used by desktop and phone layouts. Thin code-behind handlers bridge list gestures to commands and manage recipient dropdown behavior. `MailWorkspacePage.xaml.cs` binds the rich-text editor only outside the Phone idiom.

`ComposeViewModel` resolves recipients, flattens editor content to plain text for the local record, inserts a message into Sent Items, refreshes counts, resets fields, and requests an alert. Its HTML stripping is a demonstration conversion, not a production sanitizer. `CalendarViewModel` operates on shared `CalendarData.Entries`, refreshing agenda groups and markers after local changes. Shell provides MailPage, SearchPage, and CalendarPage routes while the custom phone tab bar supplies visible navigation.

## Project Structure

- `FluentMail.sln`: solution entry point.
- `OutlookSampleDemo.gif`: bundled demonstration media.
- `FluentMail/Views/`: workspace, search, and calendar pages.
- `FluentMail/Views/Controls/`: reusable mail, mobile navigation, header, and calendar surfaces.
- `FluentMail/ViewModels/`: workspace, composition, search, and calendar state/commands.
- `FluentMail/Models/`: mail, contact, folder, account, and calendar presentation types.
- `FluentMail/Data/`: mock mailbox content and calendar collections.
- `FluentMail/Services/`: alert abstraction and implementation.
- `FluentMail/Converters/`, `Resources/`, and `Platforms/`: binding helpers, assets/styles, and platform startup files.

## Licensing

Syncfusion components require appropriate licensing under vendor terms. The existing App constructor contains placeholder registration rather than a usable license. Follow the vendor's registration guidance and keep actual license material out of committed files. This README does not assign a separate license to sample code or images; review the applicable repository and asset terms independently.

## Limitations

Mailbox, calendar, and recent-search state are not durable. Restarting recreates mock content. Attachment names and file items do not establish external file storage integration. Sending never transmits email, and rich-text composition is not provided on phones. Floating Syncfusion package versions can change restore results; the project separately specifies Microsoft.Maui.Controls 10.0.110 and CommunityToolkit.Mvvm 8.4.0.

## Troubleshooting

For build failures, review IDE restore diagnostics, .NET 10 workload installation, and platform SDK availability. For evaluation warnings, inspect startup registration. A missing phone rich-text toolbar is intentional. Disabled Send can indicate no selected contact or valid typed To address. Data disappearing after restart is expected. Unexpected unread counts warrant checking mailbox count refreshes and workspace collection rebuilding. Repeated recipient dropdown closing is managed by delayed code-behind cleanup when composition state changes.

## Documentation

Consult [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/), [MAUI Shell](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/), [Syncfusion MAUI documentation](https://help.syncfusion.com/maui/overview), and [Syncfusion license registration](https://help.syncfusion.com/maui/licensing/overview). Use project files, XAML, and view-model implementations as the final reference for sample behavior.

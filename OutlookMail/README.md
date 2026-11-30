# Fluent Mail: .NET MAUI Use Case Sample

## Demo GIF

![Fluent Mail Demo](OutlookSampleDemo.gif)

The animation illustrates the interface, not platform validation.

## Overview

Fluent Mail is an Outlook-style .NET MAUI sample for browsing mail, composing messages, searching, and managing calendar entries. Syncfusion controls and CommunityToolkit.Mvvm support desktop/tablet and phone layouts that share local mock collections.

## Features

- Browse folders, messages, reading or composition views, and a calendar flyout on desktop/tablet.
- Use focused/other mail views, grouped messages, folder selection, custom bottom navigation, and full-screen reading/composition on phones.
- Mark messages read or unread, flag, archive, or delete them. Phone right-swipes delete; left-swipes archive through view-model commands.
- Search and filter the selected folder on desktop. Mobile search spans the mailbox and includes filters, top contacts, and recent searches.
- Choose suggested recipients. Desktop composition uses a rich-text editor; phones use a standard MAUI `Editor`.
- View selected-date agendas and calendar markers. Add events or reminders, or delete entries from shared local state.

Sending requires a selected To contact or valid typed address, not arbitrary text. Calendar entries require a nonblank title.

## Controls Used

These controls appear in XAML. Package references alone do not prove a displayed control.

| Control | Sample responsibility |
|---|---|
| `SfListView` | Folder/message collections and calendar flyout agenda |
| `SfCalendar` | Calendar page and desktop calendar flyout |
| `SfPopup` | Phone folder selector in the mobile header |
| `SfAutocomplete` | To and Cc contact suggestions |
| `SfRichTextEditor` | Desktop/tablet message composition |
| `SfComboBox` | Workspace filtering and sorting selections |
| `SfButton` | Workspace composition and mail actions |

- Native MAUI layout elements, input controls, and reusable application views complement these components.
- A custom mobile tab bar provides navigation instead of the built-in Shell tab bar.
- The TreeView package reference does not prove an instantiated tree in these mail surfaces.

## Platforms

- `FluentMail.csproj` declares `net10.0-android`, adds `net10.0-windows10.0.19041.0` on Windows hosts, and adds `net10.0-ios` and `net10.0-maccatalyst` on non-Linux hosts. This describes project configuration, not verified runtime support.
- Minimum versions in the project are Android API 21, iOS 15.0, Mac Catalyst 15.0, and Windows 10.0.17763.0. Apple targets need an appropriate Mac build environment and Apple tools; Windows targets need Windows tooling.
- Layout choice is based on device idiom, not simply the operating-system target: non-phone devices use desktop/tablet behavior.

## Setup

### Requirements

- Prepare the .NET 10 SDK, matching .NET MAUI workloads, and an IDE supporting the project's target frameworks. Install your platform's SDKs, deployment tools, emulator or simulator support, and signing prerequisites.

### Project and configuration

- Open `FluentMail.sln` in this directory and select the `FluentMail` application project. Restore NuGet dependencies through the IDE, including configured MAUI and Syncfusion packages, and inspect restore diagnostics.
- Review the license registration placeholder in `FluentMail/App.xaml.cs` and arrange valid registration securely for your environment. Do not commit a real key.
- No mail-server address, account password, or external calendar configuration is required for this mock workflow.
- Choose target framework and deployment device in IDE tooling. Build the project, resolve platform/package errors, and launch it with the IDE.

### Try the sample

- Select a folder, open a message, try filters or search, and compose to a suggested contact. Inspect Sent Items after the local Send action.
- Open the calendar, select a date, and add a titled entry to explore in-memory scheduling.

## Architecture

1. `MauiProgram.cs` configures Syncfusion Core and Toolkit, fonts, and custom entry handlers. The mock mailbox, alert service, and compose view model are singletons. Workspace, search, and calendar view models and pages are transient.
2. `Mailbox` supplies shared observable collections. Mail operations refresh counts; workspace view models build desktop and phone collections. Code-behind forwards gestures to commands and manages recipient dropdowns. `MailWorkspacePage.xaml.cs` binds rich text only outside the Phone idiom.
3. `ComposeViewModel` resolves recipients, converts editor content to plain text, adds a Sent Items record, refreshes counts, resets fields, and requests an alert. Its HTML stripping is not a production sanitizer.
4. `CalendarViewModel` updates shared `CalendarData.Entries`, then refreshes agenda groups and markers. Shell provides MailPage, SearchPage, and CalendarPage routes; the custom phone tab bar provides visible navigation.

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

- Syncfusion components require appropriate licensing under vendor terms. The App constructor contains placeholder registration rather than a usable license. Follow the vendor's registration guidance and keep actual license material out of committed files.
- This README does not assign a separate license to sample code or images; review repository and asset terms independently.

## Limitations

- This is not a provider-connected email client. There is no account authentication, server synchronization, or message transmission; no email service credentials are needed.
- Sending creates only an in-memory Sent Items record and confirmation alert.
- Mailbox, calendar, and recent searches are not durable. Restarting recreates mock content.
- Attachment names and file items do not establish external file storage integration.
- Phones do not offer rich-text composition.
- Syncfusion versions float. Microsoft.Maui.Controls is specified at 10.0.110 and CommunityToolkit.Mvvm at 8.4.0.

## Troubleshooting

- **Build failures:** check IDE restore diagnostics, .NET 10 workloads, and platform SDKs.
- **Evaluation warnings:** check startup license registration.
- **No phone rich-text toolbar:** phones intentionally use the standard editor.
- **Send disabled:** select a contact or enter a valid To address.
- **Data disappeared:** restart restores mock content.
- **Unexpected unread counts:** check mailbox count refreshes and workspace collection rebuilding.
- **Recipient dropdown closes repeatedly:** check the delayed code-behind cleanup triggered by composition-state changes.

## Documentation

Consult [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/), [MAUI Shell](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/), [Syncfusion MAUI documentation](https://help.syncfusion.com/maui/overview), and [Syncfusion license registration](https://help.syncfusion.com/maui/licensing/overview). Use project files, XAML, and view-model implementations as the final reference for sample behavior.

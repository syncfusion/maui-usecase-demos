# Fluent Mail: .NET MAUI Use Case Sample

![Fluent Mail Demo](OutlookSampleDemo.gif)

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

`FluentMail.csproj` declares these targets and minimum operating-system values:

| Platform | Target framework | Minimum OS |
|---|---|---|
| Android | `net10.0-android` | 21.0 |
| iOS | `net10.0-ios` | 15.0 |
| Mac Catalyst | `net10.0-maccatalyst` | 15.0 |
| Windows | `net10.0-windows10.0.19041.0` | 10.0.17763.0 |

## Quick Start and Setup

### Requirements

- Prepare the .NET 10 SDK, matching .NET MAUI workloads, and an IDE supporting the project's target frameworks. Install your platform's SDKs, deployment tools, emulator or simulator support, and signing prerequisites.

### Project and configuration

1. Install the .NET 10 SDK and the MAUI workload for your target. Prepare the required platform tools and a device, emulator, or simulator.
2. Open `FluentMail.sln`, select the `FluentMail` app project, and restore packages in your IDE.
3. Review the license-registration placeholder in `FluentMail/App.xaml.cs`; configure your license securely. No mail account, server, or calendar service is required.
4. Choose a target and device, then build and launch from the IDE. Start in Mail, open a message, or choose Compose to try the local workflow.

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

Consult the [.NET MAUI installation guide](https://learn.microsoft.com/dotnet/maui/get-started/installation), [.NET MAUI documentation](https://learn.microsoft.com/dotnet/maui/), [MAUI Shell](https://learn.microsoft.com/dotnet/maui/fundamentals/shell/), [Syncfusion MAUI documentation](https://help.syncfusion.com/maui/overview), and [Syncfusion license registration](https://help.syncfusion.com/maui/licensing/overview). Use project files, XAML, and view-model implementations as the final reference for sample behavior.

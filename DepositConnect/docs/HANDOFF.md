# Deposit Connect: implementation handoff

Read this file first, then `docs/spec.md` (the approved specification, complete) and `docs/tasks.md` (the step list with ticks). The design references are in `design/reference/Digital-Deposit-Hub.zip`: 47 folders, each with `code.html` (Tailwind) and `image.png`, plus the design system document in the zip.

Everything needed to finish is in this repository. Do not ask for the original task files.

## 1. Where the work stands

- Project, themes, models, seed data, calculation, validation, session, settings and navigation services exist.
- Hub (My Deposits and Explore Products tabs), activity, rename, closure modals, Open New Deposit steps 1 and 2, review popup, Deposit Created, Settings and Profile pages exist as first versions.
- Ticked in `docs/tasks.md`: steps 1–8, 10, 16–18, 26. Several of these have documented gaps (section 4).
- Not started or incomplete: steps 9, 11–15, 19–25, 27–34 (see `docs/tasks.md`).
- Sandbox build attempt (later session): the .NET 10 SDK could not be installed in the Linux sandbox. `dotnet-install.sh` download was truncated, `builds.dotnet.microsoft.com` is unreachable, and the Microsoft apt index for amd64 was repeatedly ignored (`dotnet-sdk-10.0` not available). NuGet (`api.nuget.org`) is reachable. Changes made in that session were not compiled; build them first on a host with the SDK.
- The code has **never compiled cleanly**. Windows builds were run by the customer and each reported batch of errors was fixed. The last reported Windows build had XAML parse errors fixed, and the C# and XAML compile was not confirmed clean. The Android device launch crashed with `Android.Runtime.JavaProxyThrowable` (inner exception not yet captured).
- Pull request: draft #186 in `syncfusion/maui-usecase-demos` on branch `bc/48478577-implement-task-0003`.

## 2. Environment and commands

The sample must be built on a machine with the .NET 10 SDK and the MAUI workloads. The Linux sandbox used in earlier work can build Android only, and only with the Android SDK installed, which it was not (the download was throttled). Build on the customer's Windows machine when possible.

```
dotnet workload install maui-android          # or maui-windows / maui-maccatalyst / maui-ios on their hosts
cd DepositConnect
dotnet build -f net10.0-android
dotnet build -f net10.0-windows10.0.19041.0    # Windows host only
```

Set the license (never commit it): `SYNCFUSION_LICENSE_KEY` environment variable. `MauiProgram.cs` registers it only when the variable is set.

Android device crash: capture the inner exception with `adb logcat -d | findstr /i "Caused by Exception DepositConnect"` after the crash, and fix from there. The top-level `JavaProxyThrowable` does not show the cause.

## 3. Packages (csproj, all `Version="*"` except CommunityToolkit.Mvvm 8.4.0 and Microsoft.Maui.Controls 10.0.110)

| Package | Used for |
|---|---|
| Syncfusion.Maui.Core | `ConfigureSyncfusionCore()`, base types |
| Syncfusion.Maui.Toolkit | `SfTabView`, `SfExpander`, `SfPopup`, `SfShimmer`, `SfSegmentedControl`, `SfNumericEntry`, `SfBottomSheet`, theme dictionary `Syncfusion.Maui.Toolkit.Themes.SyncfusionThemeResourceDictionary` |
| Syncfusion.Maui.Buttons | `SfButton`, `SfRadioButton`, `SfRadioGroupKey`, `SfCheckBox`, `SfSwitch` (namespace `Syncfusion.Maui.Buttons`) |
| Syncfusion.Maui.ListView | `SfListView` |
| Syncfusion.Maui.DataGrid | `SfDataGrid` (comparison; not yet used) |
| Syncfusion.Maui.DataForm | `SfDataForm` (planner; not yet used) |
| Syncfusion.Maui.Inputs | `SfComboBox` (namespace `Syncfusion.Maui.Inputs`; declared in planner XAML, not yet used in a view) |
| Syncfusion.Maui.Sliders | `SfSlider` (property `StepSize`) |
| Syncfusion.Maui.Picker | `SfDatePicker` (property `SelectedDate`, `MinimumDate`, `MaximumDate`) |
| Syncfusion.Maui.ProgressBar | `SfStepProgressBar` (`ItemsSource`, `ActiveStepIndex`) |
| Syncfusion.Licensing | license registration |
| CommunityToolkit.Mvvm 8.4.0 | view models (classic `[ObservableProperty]` fields, see section 5) |

Property names come from the plugin skills in `/workspace/.boldcreate/plugins/syncfusion-maui/1.0.2/skills/` (one per control). Read the matching `SKILL.md` and `references/*.md` before using a control. The skills of record:
`syncfusion-maui-button`, `-dataform`, `-step-progressbar`, `-radio-button`, `-datagrid`, `-checkbox`, `-popup`, `-picker`, `-slider`, `-combobox`, `-numeric-entry`, `-segmented-control`, `-switch`, `-tab-view`, `-expander`, `-listview`, `-shimmer`, `-theming`, `-getting-started`, `-licensing`. There is no bottom-sheet skill: use the Toolkit documentation for `SfBottomSheet` (`Syncfusion.Maui.Toolkit.BottomSheet`).

## 4. Known gaps and deviations (decisions and open items)

These are recorded so the next agent does not rediscover them.

| # | Item | Spec says | Current code | What to do |
|---|---|---|---|---|
| G1 | Icon font | Material Symbols | Material Icons (`MaterialIconsOutlined-Regular.otf`), font family `MaterialIcons` | Accepted by the customer ("use the MAUI materialIcons"). Keep. Glyph codepoints are in `Controls/Icons.cs`, verified from the font file (`calendar_month` is `EBCC`) |
| G2 | Root README | Add sample to repository root README list | No root README exists; customer said no repository README is needed | Keep the sample README only (`DepositConnect/README.md`). Do not create a root README |
| G3 | Planner form | `SfDataForm` with custom editors | Individual controls in `Views/OpenPlanPage.xaml` | Rebuild with `SfDataForm` (skill `syncfusion-maui-dataform`). Move planner state into a data-object class so validation messages come from `DepositValidationService` |
| G4 | Date picker | Popup (desktop) / bottom sheet (mobile) with Cancel and Apply Date | Inline `SfDatePicker` | Wrap in `SfPopup`/`SfBottomSheet` with footer buttons; apply value only on Apply |
| G5 | Radio list | `SfRadioButton` per product with one group | `SfRadioButton` + `SfRadioGroupKey` (`Views/OpenChoosePage.xaml`); view model reacts to `IsSelected` | Verify the group and the Selected state in the build |
| G6 | Comparison | `SfDataGrid` in popup (desktop) and bottom sheet (mobile) | Not built | Build with the datagrid skill; frozen Feature column; header tap selects |
| G7 | Mobile bottom sheets | `SfBottomSheet` for details, review, comparison, rename, closure, activity | Done for the hub modals, comparison, planner review and start date: `SfBottomSheet` (Toolkit, `Syncfusion.Maui.Toolkit.BottomSheet`) below 768 dp, popups at 768 dp and wider. Bodies are shared views in `Views/Modals` |
| G8 | Mobile deposit details page | Full page with header, values, sections, actions | Not built | Build as a page or sheet from the mobile screen spec |
| G9 | Five-column desktop ledger | Grid per Screen specifications | Header shows name, value and rate | Implement the five-column band grid |
| G10 | Activity and rename inputs | Syncfusion controls where they improve the scenario | `Picker` and `Entry` | Replace with `SfComboBox` / a text input; keep the 40-character limit and counter |
| G11 | Buttons | `SfButton` everywhere | `SfButton` in all views and shared styles | Done (verify the `Background`/`Stroke` setters compile) |
| G12 | Shimmer | `SfShimmer` band placeholders | `SfShimmer` used in the hub; band-shaped placeholders not matched | Match the five-band shape |
| G13 | Syncfusion primary override | Syncfusion theme with overridden primary color | `SyncfusionThemeResourceDictionary` with `VisualTheme` only | Set the primary colour override per the theming skill |
| G14 | OS reduce motion | Read at launch and on resume (Android `AnimatorDurationScale`, Windows `UISettings`, iOS/Mac `UIAccessibility`) | Only the Settings switch is read | Implement the platform reads in a service behind an interface |
| G15 | Android back | Modal first, then previous page; Review ignored while busy | Done for the hub and planner pages (`OnBackButtonPressed`); Esc and focus return still open | Handle `Shell` back and `SfPopup`/sheet close order |
| G16 | Avatar menu | Small `SfPopup` anchored below the avatar, Profile and Settings | Popup flag `IsAvatarMenuOpen` in the command bar; the popup is not wired to anchor | Confirm the popup renders and dismisses on Esc and outside tap |
| G17 | Validation location | Review and closure enable rules in `DepositValidationService` | Done: `CanCreateDeposit` and `CanSubmitClosure` live in the service; the view models call them | Move the rule functions into the service and call them from view models |
| G18 | Screenshots | README Screenshots section | Not present | Add screenshots from a device run; the sandbox cannot produce them |
| G19 | Design validation | `design/design-validation.md` per screen, light and dark, desktop and mobile | Status file exists but is incomplete | Redo after the views are finished (step 32) |
| G20 | Tab icons | Tab icon and text (`account_balance`, `explore`) | Text only | Add icons per the spec |
| G21 | Recurring product details | Rate range rows and details per product type | Basic rows | Implement the Fixed and Recurring detail fields per R5.3 |

Behaviour that is already correct and was checked against the spec: the calculation formulas and every worked example; the seed data values for products and deposits (compared with the spec tables); validation messages in `DepositValidationService`; deposit creation with ID sequence from 6842 and the debit; closure amounts and statuses; the default settings.

## 5. Code conventions in this repository

- View models use classic fields: `[ObservableProperty] private bool _isLoading;` generates `IsLoading`. Do not use `public partial` property syntax: it did not compile in this project.
- Generated change hooks are `partial void OnIsLoadingChanged(bool value)`.
- XAML must not combine two `StaticResource` values in one attribute (for example `Padding="{StaticResource A},{StaticResource B}"`). Use named `Thickness` resources (`Inset_*` in `Resources/Styles/Spacing.xaml`).
- Every `DataTemplate` in a compiled-binding page declares `x:DataType`.
- `SfSegmentedControl` items are set with `SfSegmentedControl.ItemsSource` (an `x:Array` of `x:String`), not `SfSegmentItem` children.
- `SfCheckBox` has no `Command`; react to `IsChecked` in the view model.
- `SfSlider` uses `StepSize`; there is no `ShowTooltip` property.
- `AppShell.xaml.cs` must be in namespace `DepositConnect` to match `x:Class`.
- Platform folders (`Platforms/Android`, `iOS`, `MacCatalyst`, `Windows`) came from ExpenseTracker with names replaced. Do not change `Package.appxmanifest` placeholders: the MAUI build fills them.

## 6. File map

| Area | Files |
|---|---|
| Project | `DepositConnect.csproj`, `DepositConnect.slnx`, `MauiProgram.cs`, `App.xaml(.cs)`, `Platforms/` |
| Models | `Models/Models.cs` |
| Data | `Data/Accounts.json`, `Products.json`, `Deposits.json`, `Activities.json` (embedded resources) |
| Services | `Services/DemoTimeProvider.cs`, `DepositDataService.cs`, `DepositCalculationService.cs`, `DepositValidationService.cs`, `DepositSessionService.cs`, `SettingsService.cs`, `ThemeService.cs`, `NavigationService.cs` |
| View models | `ViewModels/DepositHubViewModel.cs` (includes `DepositRowViewModel`, `ActivityRowViewModel`, `SummaryRow`), `ExploreProductsViewModel.cs` (includes `ProductRowViewModel`), `OpenDepositViewModel.cs`, `DepositPlannerViewModel.cs`, `SettingsViewModel.cs`, `ProfileViewModel.cs` |
| Views | `Views/AppShell.xaml(.cs)`, `DepositHubPage`, `OpenChoosePage`, `OpenPlanPage`, `OpenCreatedPage`, `SettingsPage`, `ProfilePage` (each `.xaml` and `.xaml.cs`) |
| Shared controls | `Views/Controls/CommandBar`, `LabelValue`, `StatusBadge`; `Controls/Icons.cs`, `Controls/FlowSteps.cs` |
| Converters | `Converters/InverseBoolConverter.cs`, `ExpandIconConverter.cs`, `RadioIconConverter.cs` |
| Resources | `Resources/Themes/LightTheme.xaml`, `DarkTheme.xaml`; `Resources/Styles/Spacing.xaml`, `Typography.xaml`, `Controls.xaml`; `Resources/Fonts/` (Inter x3, Material Icons); app icon and splash SVGs |
| Design | `design/design-validation.md`, `design/reference/Digital-Deposit-Hub.zip` |
| Docs | `README.md`, `docs/spec.md`, `docs/tasks.md`, `docs/HANDOFF.md` |

## 7. Calculation and validation (already implemented; keep in sync with the spec)

- `DepositCalculationService`: `Fixed(principal, annualRate, tenureMonths)`, `Recurring(monthly, annualRate, tenureMonths)`, `FixedClosure(...)`, `RecurringClosure(...)`, `CompletedMonths(opening, today)`. Decimal output rounded `MidpointRounding.AwayFromZero` to 2 dp. Verified against the spec examples.
- `DepositValidationService`: `FundingAccount`, `Amount`, `Contribution`, `StartDate`, `Tenure`, `DepositName`, `RequiredName`, `Comparison`. Messages match the spec Validation rules table.

## 8. Seed data reference

Customer Alex Rivera (AR), reference "Customer •••• 2048", USD, United States. Funding accounts: Everyday Savings •••• 1042 ($42,850.65), Reserve Checking •••• 8814 ($12,400.00). Deposits: Everyday Savings (Savings, •••• 1042), Education Reserve (Fixed, •••• 4829), Income Builder (Fixed, •••• 2716), Home Goal (Recurring, •••• 9104), Travel Builder (Recurring, •••• 5528). Products: Secure 12, Growth 24, Income Payout (Fixed); Steady Saver, Goal Builder, Flexi Recurring (Recurring). Full tables are in `docs/spec.md` (Data section).

## 9. Remaining work, in order

1. Capture the Android crash cause and fix it; confirm `dotnet build -f net10.0-android` is clean.
2. Confirm the Windows build (`net10.0-windows10.0.19041.0`) and fix any errors.
3. Finish the Design sections the spec lists under the steps in `docs/tasks.md` in order: 9, 11, 12, 13, 14, 15, 19, 20, 21, 22, 23, 24, 25, 27, 28. Gaps G3–G21 above map to these steps.
4. Responsive, accessibility, code-behind audit (steps 29–31).
5. Design validation (step 32) and README screenshots and index (step 33).
6. Final build check on every host-available target (step 34), then tick the step list.

After each step: build, fix, update `docs/tasks.md` with a tick and a note on what remains, and commit to this branch.

## 10. Rules for the next agent

- Follow `docs/spec.md`. Do not reword requirements. If the spec conflicts with the code, the spec wins, unless a decision in its Notes section says otherwise.
- Do not add a root README or any secret or license key to the repository.
- Do not add automated tests (customer decision: none in this task).
- Use `SfButton`, Syncfusion controls and the plugin skills for every control listed in the spec.
- No business logic in code-behind. Navigation only through `INavigationService`.

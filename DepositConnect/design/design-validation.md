# Design Validation: Deposit Connect

Status: **code-level review done, device review pending**. The hub, Explore, planner, Settings and details screens were compared with their reference HTML tokens and images, and the layout, colour, spacing and text were fixed in code. The modal screens (activity, rename, closure, comparison, review) were built from the spec text and have not been compared with their reference images. No screen has been run on a device or emulator, and the project has not been compiled in the environment that produced this record. The columns below say what was checked and what a device reviewer still has to confirm.

## Screen status

| Screen | Code-level result | Notes |
|---|---|---|
| Command bar (desktop) and mobile top bar | Match, one deviation | Navy bar with `OnDeepNavy` text in both themes. Balance-visibility and theme icon buttons, 44 × 44, 8 gap, on both widths, then a static 44 × 44 "AR" initials circle. The avatar is not a button and opens no menu (customer decision); the reference avatar was a menu button. |
| Deposit Hub: My Deposits | Match, hover added | `SfTabView` (48 dp bar, 2 px teal indicator, 1 px divider), `SfListView` ledger, `SfExpander` bands (220 ms), shimmer, empty and error states. Band hover uses the `SurfaceHover` token (SurfaceSecondary at 60%) through the `PointerOver` visual state. |
| Deposit details (expanded band and mobile page) | Match, one deviation | Per-type detail rows, three recent activities, three actions. The 3 px teal expanded edge was removed on customer request; the 4 px category edge stays (R2.5). Spec R4.3 is updated to match. |
| View Activity, Rename, Close / Early Closure | Match | Popups on desktop, bottom sheets on mobile. Rename error uses the shared error row (icon and message). Activity uses `Picker`, not the reference filter control. |
| Explore Products | Match | `SfSegmentedControl` in the shared teal style, checkbox selection (up to three), band columns, comparison, mobile sheet and sticky bar. The floating "+" is hidden on this tab (see deviations). |
| Comparison (desktop popup, mobile sheet) | Partial | `SfDataGrid` with frozen Feature column. Feature column is equal width, not 28%. |
| Open New Deposit step 1 | Match | `SfStepProgressBar`, `SfSegmentedControl`, `SfRadioButton` rows, selected-product panel. |
| Deposit Planner (step 2) | Match | `SfDataForm` groups with custom editors. Field errors show an error icon and the message. Validation messages come from the planner view model, not the DataForm validation pipeline (see deviations). Certificate preview follows the reference (status, identity, rows, 28 px gold maturity value). |
| Review & Create | Match | One body for popup and sheet, Calculation Details expander (200 ms). |
| Deposit Created | Match | Announced to screen readers when the page appears. |
| Settings | Removed (customer decision) | The Settings page and its reference are not shown in the sample. Theme and balance masking are set from the command bar. |
| Profile | Removed (customer decision) | No reference screen exists. The Profile page and its avatar menu entry were removed. |

## Accepted deviations

- Settings and Profile are removed from the sample (customer decision). The reference Settings screen's System theme option was dropped earlier; the theme is Light or Dark only, Light by default.
- Reduce Motion has no in-app switch now. It follows the operating system preference only.
- Icons use the Material Icons font bundled with the sample, not Material Symbols.
- Inter is bundled from the Uno.Fonts.Inter NuGet package (OFL).
- Calculated values follow the Indian-standard method in the specification, so they differ from the reference screens by design.
- Floating "+" is hidden on the Explore tab on mobile, because the sticky action bar uses that space (R3.2).
- The tab indicator uses the library animation time. `SfTabView` has no indicator duration property, so only the content transition is 180 ms.
- Comparison Feature column is equal width (`ColumnWidthMode="Fill"`), not 28%.
- Planner validation messages come from the view model (`DepositValidationService`), not from `SfDataForm` validation. The messages and the disabled Review & Create button behave as the spec describes.

- View Activity lists its rows with a `BindableLayout`, not a `CollectionView`, and the view model fills the rows before the popup opens. An auto-height popup measures its content once when it opens, and a `CollectionView` realizes its rows after layout, so the first open was short. The body has a 320 dp minimum height so a filter that leaves few rows does not shrink the popup.
- The amount slider was removed by customer decision. The amount is a numeric entry with helper text and the error line; the spec amount rules are updated to match.
- `SfDataForm` measures a custom editor once (`Measure(width, ∞)`) and sizes the row from that, and a hidden `FieldError` that later appears is not re-measured. Planner rows therefore have no fixed height: `PlannerForm.xaml.cs` sets a row's `EditorHeight` to its measured height only while that row's error shows, and back to the content height (NaN) when it clears, so there is no empty space under a field without an error. Needs a device check.
- The funding account box (and the tenure box) is pick-only: `IsEditable="False"`, `IsClearButtonVisible="False"` (public on `SfDropdownEntry`, checked in the assembly; the clear button was visible in the screenshot). The planner restores the account if the control writes a null while the account is still in the list, and no longer clears and refills the account list when it has not changed.
- The Start Date field is an `InputBorder` with a tap gesture, not an `SfButton`, so it matches the other inputs and left-aligns the date as in the design.
- Keyboard and focus behaviour (Esc, focus move and return, focus ring, Tab order) is out of scope for this sample, so R10.1 (focus ring), R10.3 and R10.4 are not built.

## Contrast check (R10.2)

Computed from the token values in `Resources/Themes/*.xaml` (WCAG 2.x ratio):

| Pair | Light | Dark | Result |
|---|---|---|---|
| TextPrimary on Surface | 14.10 | 14.33 | Pass |
| TextSecondary on Surface | 6.46 | 8.47 | Pass |
| Primary on Surface | 4.92 | 6.39 | Pass |
| OnPrimary on Primary | 4.92 | 7.77 | Pass |
| OnDeepNavy on DeepNavy | 14.64 | 17.45 | Pass |
| Error on Surface | 5.09 | 5.47 | Pass |
| Success on Surface | 5.18 | 6.67 | Pass |
| **Warning on Surface** | **4.45** | 7.22 | Light is 0.05 below 4.5 (13 px status text) |
| **TextMuted on Surface** | **3.66** | 5.11 | Light fails for text (Closed status text). Passes 3:1 for icons. |
| **Primary on SurfaceSelected** | **4.34** | 4.88 | Light is 0.16 below 4.5 (selected rows) |
| **WarmGold on Surface** | **2.70** | 8.14 | Light fails the 3:1 large-text minimum (28 px maturity value) |

The failing pairs use the token values given in the specification (R2.1), so they were not changed. A decision is needed: darken the light values for Warning, TextMuted (text uses), WarmGold and the selected surface, or accept them as deviations from the token table.

## Screen-reader announcements (R10.5)

Announced with `SemanticScreenReader.Announce`: field errors (planner, rename, compare limit), the comparison selection count, the closure confirmation banner, and Deposit Created.

## Planner, preview and review (design: fixed_deposit_planner, recurring_deposit_planner, fixed_deposit_review_create)

- Choose cards: tighter padding (12,8) and gaps (8), the name and rate at 16 pt and the tenure as caption text, so names such as "Income Payout" are not cut off at 1280 dp.
- Planner field row: one row of equal fields (`FlexLayout`, Grow 1 from a 0% basis, invisible fields skipped). Fixed: Fixed Tenure (read-only, "Fixed" badge) and Start Date. Recurring: Contribution Frequency, Fixed Tenure, Start Date. A product with a tenure range shows the tenure drop-down labelled "Tenure".
- Preview: navy header (title, "Status: Draft", name, reference, identity), label-left and value-right rows (`DetailRow`) with the rate in Primary, a maturity band with the value in WarmGold, then the balance rows. Recurring adds Contribution Frequency and Total Principal, and labels the balances "Funding Balance Before" and "Funding Balance After First Contribution".
- Review popup: summary strip (name, scheme, type, "Ready to Create" badge) wrapping on a narrow sheet; plan rows as `DetailRow` in a wrapping `FlexLayout` (two columns on desktop, one on mobile, set by a style trigger on `IsDesktop`); funding block ending in an emphasised "Funding Balance After"; Calculation Details in a bordered bar; a rule above the footer.
- Not checked on a device: whether `FlexLayout.Basis` set from a style trigger is applied when the layout switches between desktop and mobile; the 48% two-column width; the equal-width planner row.

## Remaining for a device reviewer

- Build and run on Android and on the other targets where tooling exists.
- Compare each screen at 1280 dp and 390 dp in light and dark themes with the reference images, and capture the README screenshots.
- Check that all open pages and Syncfusion controls repaint when the theme changes.
- Check text scale at 200% (form inputs and the mobile bar now use minimum heights) and screen reader labels.
- Check the mobile sheet height (`FullExpandedRatio="0.9"`) and the band hover on a mouse.
- Check the OS reduce-motion read on each platform (read at launch and on resume; the hub applies it when it appears).

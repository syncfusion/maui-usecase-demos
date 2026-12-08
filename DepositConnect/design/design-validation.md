# Design Validation: Deposit Connect

Status: **in progress**. No screen has been checked against the reference screens on a device or emulator, and the Android build has not been compiled (the Android SDK and JDK are not installed in the sandbox).

## Screen status

| Screen | Status | Notes |
|---|---|---|
| Command bar (desktop and mobile) | Implemented | Desktop bar at 768 dp and wider; mobile top bar below. Avatar menu with Profile and Settings. |
| Deposit Hub: My Deposits | Implemented | `SfTabView`, `SfListView`, `SfExpander` bands, shimmer, empty and error states. Desktop five-column grid not yet built: the header shows name, value and rate only. |
| Deposit details (Savings, Fixed, Recurring) | Partly | Expanded band shows details, three recent activities and the three action buttons. Category edge and selected tint not yet matched. |
| View Activity modal | Implemented (popup) | Date range and activity type pickers, empty-filter message, disabled Download Statement. Uses `Picker`, not the reference filter control. |
| Rename modal | Implemented (popup) | 40-character limit, counter, required message, Save Name enable rule. |
| Close Account / Request Early Closure modal | Implemented (popup) | Summary rows, acknowledgment, settlement from the calculation service, status update and banner. |
| Explore Products | Partly | Segmented control, checkbox selection (max three), expansion, status line, action button. Comparison popup and mobile sheet not built. |
| Open New Deposit step 1 | Partly | Segmented type control, selectable product list, selected-product panel, Back and Continue. Step header is a custom control, not `SfStepProgressBar`; product rows use icons, not `SfRadioButton`. |
| Deposit Planner (step 2) | Partly | Funding `SfComboBox`, `SfNumericEntry` with `SfSlider`, tenure, `SfDatePicker`, live preview, Review & Create. Not `SfDataForm`; date picker is inline, not in a popup. |
| Review & Create | Partly | Popup with summary, confirmation checkbox and Create enable rule. Calculation Details expander not built. |
| Deposit Created | Implemented | Created deposit details, Open Another Deposit, View My Deposits. |
| Settings | Implemented | Theme, balance masking, reduced motion. |
| Profile | Implemented | Summary and back action. |
| Mobile deposit details page, mobile product sheet, mobile comparison sheet, mobile review sheet | Not built | Mobile currently uses the same popups as desktop. |

## Accepted deviations (so far)

- Settings theme has Light and Dark only. The reference Settings screen also shows System, which the sample no longer offers (customer decision: no device-following theme; Light is the default).
- Icons use the Material Icons font bundled with the sample, not Material Symbols.
- Inter is bundled from the Uno.Fonts.Inter NuGet package (OFL).
- Calculated values follow the Indian-standard method in the specification, so they differ from the reference screens by design.

## Remaining for a device reviewer

- Build and run on Android (and on the other targets where tooling exists).
- Compare each screen at 1280 dp and 390 dp in light and dark themes with the reference images.
- Check text scale at 200 % and screen reader labels. Keyboard and focus checks are out of scope for this sample.

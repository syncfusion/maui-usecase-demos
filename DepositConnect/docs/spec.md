# TASK-0003 Implement Deposit Connect .NET MAUI Banking Sample

> Copied from the approved task specification so the sample can be implemented from this repository alone. Design assets: `design/reference/Digital-Deposit-Hub.zip` (47 reference folders, each with `code.html` and `image.png`, plus the design system).

## Goal

Implement the Deposit Connect use case sample by analyzing the attached requirement, design and UI reference screens. Deposit Connect is a local-only, cross-platform .NET MAUI banking sample in which a customer reviews existing deposits, explores and compares deposit products, configures a deposit plan, reviews projected maturity, and creates a synthetic deposit. It uses Syncfusion .NET MAUI controls, MVVM, and ResourceDictionary theming with light and dark themes.

User story: As a banking customer evaluating deposits, I want to see my deposits, compare products, configure a plan and review its projected maturity before confirming, so that I stay in control and understand exactly what I am opening.

Product facts that apply everywhere:

| Property | Value |
|---|---|
| App name | Deposit Connect |
| Location | Repository `maui-usecase-demos` (not `maui-ai-usecase-demos`), folder `DepositConnect/` at the repository root next to `ExpenseTracker/`, `MovieBooking/` etc. Same layout as the other samples: the sample folder holds `README.md`, the solution `DepositConnect/DepositConnect.slnx`, the demo GIF and the docs, and the application project is in the inner folder `DepositConnect/DepositConnect/DepositConnect.csproj`. net10.0, CommunityToolkit.Mvvm, Syncfusion MAUI packages referenced with `Version="*"` (always the latest) |
| Architecture | MVVM, DI, no business logic in code-behind |
| Data | Local JSON in `Data/` plus in-memory collections. Synthetic data only. No real names, logos or customer data |
| Platforms | All MAUI targets: `net10.0-android`, `net10.0-ios`, `net10.0-maccatalyst`, `net10.0-windows10.0.19041.0` (conditional TargetFrameworks per host OS). The Linux sandbox can build only Android; the other targets are configured and code-reviewed but not built here |
| Excluded | Authentication, real banking access, backend services, payments, transfers, investments, loans, credit cards, production deposit creation, financial advice, AI features |
| Prohibited visuals | KPI dashboards, bento grids, card-heavy layouts, spending summaries, recommendations, promo banners, chatbots, decorative gradients, glass effects, 3D carousels, confetti, real bank names |
| Reference "today" | The mockups assume today is **01 Dec 2026**. The sample uses a fixed demo date `DemoToday = 2026-12-01` (injected `TimeProvider`) so data, validation and screenshots are deterministic |

Experience goals: trustworthy, contemporary, calm, financially precise, user-controlled, strong information hierarchy. Every screen has one visually dominant action (emerald teal). The UI never implies the app automatically chooses, opens, edits or closes a deposit.

## Requirements

### R1 Analyze the assets and match the provided design screens
From the request: "Analyze all attached specifications and design assets before implementation." and "Match the provided design screens as closely as possible."
1. THE SYSTEM SHALL implement every screen and state in the Screen inventory and "Screen specifications" (Design section) with the layout, dimensions, text, icons, colors and states stated there.
2. WHEN the sample is complete THE SYSTEM SHALL have a design-validation record in `design/design-validation.md` listing each screen in the Screen inventory with its result (match, or accepted deviation with reason) for light and dark themes at desktop and mobile widths.
3. IF a reference screen contradicts the written rules THEN THE SYSTEM SHALL follow the resolution recorded in Notes (Decisions) and note the deviation in `design/design-validation.md`.
4. THE SYSTEM SHALL reproduce each reference screen with exact tokens (every color hex, font size and weight, spacing, radius, border width, icon, label text and number format taken from the screen) and layout dimensions measured from the reference HTML (Tailwind classes converted to dp: 1 rem = 16 dp, p-4 = 16, gap-6 = 24, `max-w-*` to dp), accepting only platform rendering differences of up to 2 dp in position and font anti-aliasing. See "Fidelity method" in Design for what "pixel perfect" means for MAUI and what cannot be matched exactly.
5. THE SYSTEM SHALL be implementable from this specification alone: every screen, state, rule and value of the attached requirement, design system and 47 reference screens is written in Requirements, Screen inventory, Screen specifications, Design tokens and Data, so no further analysis of the attachments is needed.

### R2 Design system, theme colors, typography, spacing (ResourceDictionary theming)
From the request: "Follow the provided design system, theme colors, typography, spacing, and responsive behavior." and "Use ResourceDictionary-based theming and shared styles."
1. THE SYSTEM SHALL define every color, font size, spacing value and radius listed in "Design tokens" (Design section) as keys in `Resources/Themes/LightTheme.xaml`, `Resources/Themes/DarkTheme.xaml` (identical key sets) and `Resources/Styles/*.xaml`, with no hex color, font size or margin literal in any view XAML.
2. WHEN the theme setting is Light or Dark THE SYSTEM SHALL swap the merged theme dictionary at runtime, set `Application.UserAppTheme` accordingly, apply the matching Syncfusion theme (`SyncfusionThemeResourceDictionary` Material light/dark with overridden primary color), and update all open pages without restart.
3. WHEN the user taps the theme icon in the command bar THE SYSTEM SHALL toggle between Light and Dark.
4. THE SYSTEM SHALL use font family Inter (fallback Segoe UI, then system sans-serif) and render financial values (balances, principal, contributions, rates, dates, tenures, maturity values) with tabular numerals where the platform supports them.
5. THE SYSTEM SHALL use category colors (Savings #2B6CB0, Fixed #087F6D, Recurring #6B5B95) only as a 4 px left edge marker of a band, never as a full-surface background.
6. THE SYSTEM SHALL render annual interest rates in emerald teal semibold with no underline, dot, icon or pill, and projected maturity values in warm gold semibold.
7. THE SYSTEM SHALL use no gradients, glass effects, bounce, rotation or continuous animation.

### R3 Application shell and navigation
From the request: "Implement the UI using specified Syncfusion .NET MAUI controls and MVVM architecture." and "Match the provided design screens as closely as possible."
1. WHILE the window is desktop width (at least 768 dp) THE SYSTEM SHALL show a compact deep-navy command bar (no navigation drawer): left "Deposit Connect" wordmark with a bank glyph and the current page title; right "Open New Deposit" primary button, balance-visibility toggle and theme toggle, then a static 44 × 44 "AR" initials circle. The initials are not a button and open no menu; there is no Profile page or Settings page (customer decision).
2. WHILE the window is mobile width (below 768 dp) THE SYSTEM SHALL show only a navy top bar (wordmark, balance-visibility toggle, theme toggle and the static 44 × 44 "AR" initials circle, not interactive) and no bottom navigation, with Open New Deposit as a floating primary "+" action at the bottom right of the My Deposits and Explore Products workspaces (not a navigation destination). On the Open Deposit steps the top bar shows a back arrow and the page title.
3. WHILE the user is in the Open Deposit flow THE SYSTEM SHALL replace "Open New Deposit" in the desktop command bar with a non-interactive "Deposit Setup in Progress" status indicator and show the `SfStepProgressBar` with steps "Choose Product", "Configure Deposit", "Review & Create" (mobile labels "Choose", "Configure", "Review").
4. THE SYSTEM SHALL implement navigation only through `INavigationService` called from view models.
5. WHEN the user activates the balance-visibility toggle THE SYSTEM SHALL mask or reveal monetary values only (R8.3).

### R4 My Deposits
From the request: "Implement the UI using specified Syncfusion .NET MAUI controls and MVVM architecture." (Deposit Hub: SfTabView, SfListView, SfExpander)
1. THE SYSTEM SHALL show the Deposit Hub as an `SfTabView` with two full-width workspaces, "My Deposits" and "Explore Products", fixed header, emerald-teal selected indicator, muted unselected text, selected text high contrast, no pill fill, 180 ms switch, and per-tab selection preserved when switching.
2. THE SYSTEM SHALL list existing deposits in an `SfListView` as one connected ledger of full-width bands separated by 1 px divider lines, each band containing: category edge marker, icon, deposit name, status text with icon, masked reference ("Fixed Deposit •••• 4829"), main value with label, annual interest rate, a date with label, and one trailing expand indicator. Value labels per type are in "Data".
3. WHEN the user taps anywhere on a band header THE SYSTEM SHALL expand it with an `SfExpander` (220 ms vertical unfold, indicator flips) and collapse any other expanded band so at most one is open; below 768 dp the tap opens the Deposit Details sheet instead and the band does not expand; the expanded band keeps the selected surface tint and no extra left edge (the 3 px teal edge of R4.3 was removed on customer request; the 4 px category edge stays), and other bands stay visible.
4. WHEN a Savings band is expanded THE SYSTEM SHALL show "Account Details" (Opening Date, Interest-Credit Frequency, Ownership Mode), "Recent Activity" (latest 3 rows: Activity, Date, Amount) and buttons View Activity, Rename Deposit, Close Account.
5. WHEN a Fixed band is expanded THE SYSTEM SHALL show "Deposit Details" (Opening Date, Tenure, Interest Payout), Recent Activity (3 rows) and buttons View Activity, Rename Deposit, Request Early Closure.
6. WHEN a Recurring band is expanded THE SYSTEM SHALL show "Deposit Details" (Start Date, Tenure, Installments "12 of 24 Paid"), Recent Activity (3 rows) and buttons View Activity, Rename Deposit, Request Early Closure.
7. WHEN the user activates View Activity THE SYSTEM SHALL open a modal (desktop `SfPopup`, mobile bottom sheet) titled "Activity" with the deposit name and masked reference, a Date Range selector (Last 30 Days, Last 90 Days, Year to Date, All Time), an Activity Type selector (All Activity, Interest Credited, Funds Added, plus types present such as Monthly Contribution), a list of Activity, Date, Amount, Status ("Completed" with icon) and a Close button. "Download Statement" is enabled when the filtered list has rows and exports the rows shown as a CSV statement (Date, Description, Amount, Status; real signed amounts even when balances are masked) through the platform share sheet. It is disabled when no rows match the filters.
8. WHEN the user activates Rename Deposit THE SYSTEM SHALL open a modal with a name field (max 40 characters, live counter "16 / 40"), helper "This name is visible only in Deposit Connect.", Cancel and Save Name.
9. IF the rename field is empty or whitespace THEN THE SYSTEM SHALL show "Deposit name is required." beneath the field and keep Save Name disabled.
10. WHEN the user activates Request Early Closure on a Fixed or Recurring deposit THE SYSTEM SHALL open a modal "Request Early Closure" showing the closure summary (Principal, Accrued Interest, Early-Closure Adjustment, Credit To, Estimated Settlement Amount, calculated as in Data → Calculations) and a checkbox "I reviewed the settlement estimate and want to request early closure."; Request Early Closure stays disabled until the box is checked.
11. WHEN the user activates Close Account on the savings account THE SYSTEM SHALL open a modal "Close Savings Account" with Available Balance, Pending Interest, Estimated Settlement Amount, Credit To (External Account •••• 3807) and the checkbox "I understand that closing this account will end access to this savings relationship."; Close Account stays disabled until checked.
12. WHEN the user confirms early closure or account closure THE SYSTEM SHALL set the in-memory deposit status to "Closure Requested" (Fixed/Recurring) or "Closed" (Savings), show a dismissible confirmation message, and keep the deposit listed with that status text. No money moves.
13. WHILE data loads THE SYSTEM SHALL show `SfShimmer` band placeholders; IF there are no deposits THEN THE SYSTEM SHALL show an empty state "You have no deposits yet" with the Open New Deposit action; IF the JSON fails to load THEN THE SYSTEM SHALL show an inline error "Deposits could not be loaded." with a Retry action.
14. WHEN a deposit is created or renamed THE SYSTEM SHALL reflect it in My Deposits without restart (in-memory session).

### R5 Explore Products and comparison
From the request: "Implement the UI using specified Syncfusion .NET MAUI controls and MVVM architecture." (Explore Products: product bands; Product Category SfSegmentedControl; Product Comparison SfDataGrid)
1. THE SYSTEM SHALL show an `SfSegmentedControl` with "Fixed Deposit" and "Recurring Deposit" (the reference screens show exactly these two; Savings has no products), default Fixed Deposit, and an instruction line: Fixed "Select one product to open, or two or more to compare."; Recurring "Select one product to start, or two or more to compare."
2. THE SYSTEM SHALL list the category's products as wide bands (checkbox, icon, name, purpose, Annual Interest Rate, Tenure, minimum amount with its label, trailing expansion indicator). Mobile bands use the stacked layout of the mobile reference (name and purpose on top, rate left, tenure right, minimum amount row below).
3. WHEN the user taps a band's checkbox THE SYSTEM SHALL toggle selection (thin teal outline plus selected tint) without expanding; WHEN the user taps the band elsewhere THE SYSTEM SHALL expand it (200 ms) and show Fixed details: Rate Range, Contribution Method (the contribution pattern), Liquidity, Interest Payout, Early-Closure Adjustment (the withdrawal terms), Automatic Renewal; Recurring details: Rate Range, Contribution Frequency (the contribution pattern), Contribution Flexibility, Liquidity, Early-Closure Adjustment (the withdrawal terms), Auto-Debit. Rate Range shows "RateMin – RateMax p.a." and a single value ("4.65% p.a.") when both are equal. On mobile the details open in a bottom sheet titled with the product name and rate (for example "Secure 12 · 4.65% p.a.") with a Close button and "Open Fixed Deposit" / "Start Recurring Deposit".
4. THE SYSTEM SHALL show a stable action area below the bands (sticky at the bottom on mobile): secondary "Compare Products" and primary "Open Fixed Deposit" / "Start Recurring Deposit", with a status line "Select one more product to compare.", "2 products selected for comparison." or "3 products selected for comparison.".
5. IF fewer than two products are selected THEN THE SYSTEM SHALL disable Compare Products; IF exactly one is selected THEN THE SYSTEM SHALL enable the open action; IF zero or two or more are selected THEN THE SYSTEM SHALL disable the open action in the bands list (a comparison selection is made inside the comparison).
6. WHEN the user attempts to select a fourth product THE SYSTEM SHALL ignore it and show "You can compare up to 3 products.".
7. WHEN the user switches category THE SYSTEM SHALL clear the selection (comparison only within one category).
8. WHEN the user activates Compare Products THE SYSTEM SHALL open a comparison (desktop centered `SfPopup`; mobile large bottom sheet) titled "Compare Fixed Deposit Products" or "Compare Recurring Deposit Products", subtitle "Review key differences and select one product to continue.", containing an `SfDataGrid` with a fixed "Feature" column and one column per product; criteria rows are listed in "Comparison rows". Cells that differ across products use semibold text and a subtle tint. Footer: Close (secondary) and, on mobile, "Continue with Selected Product". Mobile layout (design `mobile_product_comparison`): product chips (the two products on screen are filled Surface Selected) with a "1–2 of 3" page switch; a radio tile per visible product (tap selects); then each criterion as a caption over tinted value tiles; the footer is Close on the left and Continue filling the rest, grey until a product is selected. Desktop keeps the table. Action labels wrap onto a second line rather than clip.
9. THE SYSTEM SHALL let the user select one compared product by tapping its column header; the selected column gets a teal outline; WHEN a product is selected THE SYSTEM SHALL enable the continue action ("Open Fixed Deposit"/"Start Recurring Deposit" on desktop footer), WHEN the user continues THE SYSTEM SHALL close the comparison and start the Open Deposit flow with that product.
10. WHILE on mobile THE SYSTEM SHALL show the comparison two product columns at a time with a "1–2 of 3" pager and chevrons; the Feature column is frozen. IF only two products are compared THEN no pager is shown.
11. THE SYSTEM SHALL not show customer-specific maturity values on Explore Products or in the comparison.

### R6 Open New Deposit and Deposit Planner
From the request: "Implement the UI using specified Syncfusion .NET MAUI controls and MVVM architecture." (Open New Deposit: SfSegmentedControl, SfRadioButton, SfStepProgressBar; Deposit Planner: SfDataForm, SfComboBox, SfNumericEntry, SfSlider, SfDatePicker)
1. WHEN the user activates Open New Deposit, Open Fixed Deposit, Start Recurring Deposit or a compared product's continue action THE SYSTEM SHALL start the flow at step 1 (Choose Product), preselecting the type and product when they were chosen.
2. THE SYSTEM SHALL on step 1 show title "Choose Your Deposit" with "Choose a product to configure." (mobile: heading "Open New Deposit", a "DEPOSIT TYPE" label and "Select a Deposit Scheme" with the product count, per the mobile design; the mobile top bar is the navy wordmark, theme toggle and AR initials; Back and Continue sit in a sticky bottom bar; the selected product is a light card with its tenure and minimum), an `SfSegmentedControl` (Fixed Deposit, Recurring Deposit), one `SfRadioButton` row per product in that type (name, rate, tenure; mobile adds the minimum, for example "Min: $1,000"), and a "Selected Product" summary (name, type, rate, tenure, minimum, plus the product detail rows from R5.3) with a "Selected" check state.
3. IF no product is selected THEN THE SYSTEM SHALL keep "Continue to Deposit Planner" (mobile "Continue") disabled; Back to Deposit Hub (mobile "Back") returns to the hub with the previous tab and selection preserved.
4. WHEN the user continues THE SYSTEM SHALL mark step 1 complete (check icon) and show the planner (step 2).
5. THE SYSTEM SHALL lay the planner out on desktop as two columns (form left "Deposit Instruction", live "Deposit Certificate Preview" right), and on mobile as one column with a collapsed bottom summary bar "Deposit Certificate Preview · Projected Maturity: $10,473.17" (for the default $10,000 Secure 12 plan) that expands to the full preview, and sticky Back and Review & Create buttons.
6. THE SYSTEM SHALL build the form as one plain layout (`PlannerForm`; no `SfDataForm`, because each field sized by its own content and nothing needs measuring) in these groups: Product (read-only summary with a "Change Product" / "Change" text action, rate, fixed tenure, minimum), Deposit Name (optional; helper "Used to identify this deposit in My Deposits."; placeholder is the product name, " - ", and the month and year of the start date, for example "Secure 12 - Dec 2026"), Funding (Funding Account `SfComboBox`, helper "Available Balance: $42,850.65"), Deposit Setup, and tenure/date fields.
7. THE SYSTEM SHALL for Fixed products show Deposit Amount as an `SfNumericEntry` only (currency $, 2 decimals, right aligned; no slider) with helper "Enter an exact amount from $1,000 up to $42,850.65." (values from the selected account). The entry updates the planner as the user types; validation reports the minimum and the available balance.
8. THE SYSTEM SHALL for Recurring products show Monthly Contribution as an `SfNumericEntry` only (no slider), with helper "Enter a monthly contribution between $100 and $5,000.", and read-only Contribution Frequency "Monthly".
9. THE SYSTEM SHALL show Fixed Tenure as a read-only field with badge "Fixed" when the product has a single tenure, and as an `SfComboBox` of the available terms (Income Payout: 12, 24, 36 months; Flexi Recurring: 12, 24, 36 months) when the product has a range.
10. THE SYSTEM SHALL show Start Date as a field with a calendar icon that opens an `SfDatePicker` (desktop relative dialog; mobile full-width dialog) with Day, Month, Year wheels, title "Select Start Date", helper "Minimum date: 01 Dec 2026", Cancel and Apply Date; default 01 Dec 2026.
11. WHEN the amount, contribution, tenure, start date or account changes and all inputs are valid THE SYSTEM SHALL recompute the preview within the same frame; IF an input is invalid THEN THE SYSTEM SHALL keep the last valid preview visible.
12. THE SYSTEM SHALL show the preview for Fixed as: header "Deposit Certificate Preview", "Status: Draft", the deposit name (or the default name, for example "Secure 12 - Dec 2026"), the type and product (for example "Fixed Deposit · Secure 12"), "•••• NEW", then Principal, Annual Interest Rate, Fixed Tenure, Start Date, Maturity Date, Estimated Interest, Projected Maturity Value (gold, largest), Available Before, Remaining After Opening. For Recurring the rows are Monthly Contribution, Annual Interest Rate, Contribution Frequency, Fixed Tenure, Start Date, Maturity Date, Total Principal, Estimated Interest, Projected Maturity Value, Funding Balance Before, Funding Balance After First Contribution.
13. THE SYSTEM SHALL keep "Review & Create" disabled until the plan is valid (R10 validation rules), and "Back to Choose Product" (mobile "Back") returns to step 1 with values preserved.

### R7 Review, Create and Deposit Created
From the request: "Implement the UI using specified Syncfusion .NET MAUI controls and MVVM architecture." (Review: SfPopup desktop, SfBottomSheet mobile; Workflow SfStepProgressBar)
1. WHEN the user activates Review & Create THE SYSTEM SHALL open "Review & Create Fixed Deposit" or "Review & Create Recurring Deposit" with subtitle "Verify the final details before creating this synthetic deposit." as a centered `SfPopup` (desktop, planner visible but inactive behind) or a large bottom sheet with a drag handle (mobile, no nested sheets).
2. THE SYSTEM SHALL show: a summary strip (Deposit Name, Scheme, Deposit Type, Status "Ready to Create"); the plan values (Funding Account, Principal or Monthly Contribution, Annual Interest Rate, Fixed Tenure, Start Date, Maturity Date, Estimated Interest, Projected Maturity Value in gold, plus for Recurring Contribution Frequency and Total Principal); a funding block (Funding Balance Before, Deposit Debit "−$10,000.00" or First Contribution Debit, Funding Balance After, bold); a collapsed "Calculation Details" expander (Fixed: Principal, Annual Rate, Calculation Period, Estimated Interest, Projected Maturity Value; Recurring: Monthly Contribution, Contribution Frequency, Number of Contributions, Total Principal, Annual Rate, Estimated Interest, Projected Maturity Value); and the checkbox "I reviewed the deposit details and confirm creation of this synthetic deposit."
3. IF the confirmation box is unchecked OR the plan is invalid THEN THE SYSTEM SHALL keep "Create Fixed Deposit"/"Create Recurring Deposit" (mobile "Create Deposit") disabled and visibly disabled.
4. WHEN the user activates "Back to Planner" or the close icon THE SYSTEM SHALL close the review and keep all planner values.
5. WHEN the user creates the deposit THE SYSTEM SHALL generate a unique masked ID (e.g. "•••• 6842", never a full number), add an Active deposit to the session, debit the funding account balance in memory by the deposit amount (Fixed) or first contribution (Recurring), complete all three steps, and show "Deposit Created".
6. THE SYSTEM SHALL on "Fixed Deposit Created"/"Recurring Deposit Created" show a success icon, the text "The synthetic deposit was created and added to My Deposits.", Deposit Name, Scheme, Deposit Type, Generated Deposit ID, Status Active, the opening Principal or Monthly Contribution, Annual Interest Rate, Fixed Tenure, Start Date, Maturity Date, Projected Maturity Value, with actions "Open Another Deposit" (secondary) and "View My Deposits" (primary). Recurring also shows Contribution Frequency and Total Principal.
7. WHEN the user activates View My Deposits THE SYSTEM SHALL show My Deposits with the new deposit at the top of its list, collapsed. WHEN the user activates Open Another Deposit THE SYSTEM SHALL restart the flow at step 1 with a clean plan.
8. THE SYSTEM SHALL use a 200 ms fade-and-scale for the popup and a 250 ms fade for the success state, and no confetti or promotional text.

### R8 Balance masking, theme and motion (Settings and Profile removed)
From the request: "Implement the UI using specified Syncfusion .NET MAUI controls and MVVM architecture." The Settings page and Profile page were removed (customer decision). Theme and balance masking are set from the command bar. Reduce Motion has no in-app control; it follows the operating system.
1. THE SYSTEM SHALL offer the theme (Light or Dark, Light by default) through the theme toggle and balance masking through the visibility toggle, both in the command bar on every width.
2. WHEN a setting changes THE SYSTEM SHALL apply it immediately and persist it locally via `Preferences` (keys `theme`, `maskBalances`), and restore them at next launch. Reduce Motion is not persisted; it is read from the operating system.
3. WHILE balances are masked THE SYSTEM SHALL replace monetary values (balances, principal, contributions, interest, maturity values, activity amounts, settlement amounts) with "$••••••" and keep labels, names, rates, dates, statuses and masked references visible. Masking applies to the deposit bands, deposit details, activity amounts, closure and settlement modals and funding-account balances. It does not apply to what the customer is actively configuring: the planner's numeric entry, slider labels, product minimums, the Deposit Certificate Preview, the Review & Create popup and the Deposit Created screen.
4. WHILE Reduce Motion is on (operating system preference) THE SYSTEM SHALL set all animation durations to 0 (tab switch, expansion, popup, progress, chart) and avoid movement (instant open/close).
5. THE SYSTEM SHALL NOT provide a Profile page, an avatar menu or a customer profile summary (customer decision).

### R9 Responsive desktop and mobile layouts
From the request: "Support desktop and mobile layouts as defined in the specifications." and "Follow the provided design system, ... and responsive behavior."
1. THE SYSTEM SHALL switch layouts by window width: below 768 dp mobile single-column, 768 dp and above desktop. On desktop the workspace content is centered, max width 1280 dp, outer margin 40 dp (24 dp at constrained width, 16 dp on mobile), vertical scroll only.
2. THE SYSTEM SHALL on desktop show the planner as a two-column form plus preview split, the comparison and review in centered popups (max width 720 dp comparison, 560 dp review), and band metrics in columns: [icon+name+reference] [value] [rate] [date] [chevron] (value/rate/date columns right aligned).
3. THE SYSTEM SHALL on mobile show bands as stacked cards-less rows: name and chevron on the first line, "Type · •••• ref" and status on the second, value and date in a two-column row; a tap opens a full-screen "details" page or bottom sheet (reference: Everyday Savings with Available Balance, Annual Interest Rate, Next Interest Credit, Account Details, Recent Activity, Rename Deposit, Close Account) instead of in-place expansion; modals use bottom sheets; sticky bottom actions; floating "+" action.
4. WHEN the window is resized across the threshold THE SYSTEM SHALL switch layout without losing state (expanded deposit, selections, form values).
5. WHILE the text scale is increased up to 200% THE SYSTEM SHALL wrap or reflow without clipping labels, values or actions.

### R10 Accessibility and validation
From the request: "Preserve accessibility, validation, and responsive requirements."
1. THE SYSTEM SHALL give every interactive element a minimum 44 × 44 dp hit target, a visible 2 px focus ring (#2EB7A0 light, #57D3BD dark), and `SemanticProperties` (Description, Hint, HeadingLevel) with logical tab order.
2. THE SYSTEM SHALL ensure text and control contrast of at least 4.5:1 (3:1 for large text and boundaries) in both themes, and never communicate status by color alone (status always has text, and an icon where listed).
3. WHEN the user uses the keyboard on desktop THE SYSTEM SHALL support Tab/Shift+Tab traversal, Enter/Space to expand bands, toggle checkboxes and press buttons, arrow keys for the segmented control, tabs and slider, and Esc to close popups.
4. WHEN a popup or sheet opens THE SYSTEM SHALL move focus into it and WHEN it closes THE SYSTEM SHALL return focus to the control that opened it; the content behind is inactive.
5. WHEN data changes announce-worthy states (comparison count, validation errors, deposit created) THE SYSTEM SHALL expose them with `SemanticScreenReader.Announce`.
6. IF a field is invalid THEN THE SYSTEM SHALL show a specific message directly under it with an error icon (messages in "Validation rules"), keep valid values, and keep the dependent primary action disabled.
7. THE SYSTEM SHALL apply the validation rules in "Validation rules" in `DepositValidationService` (not in code-behind), including: exactly one product to open, 2 to 3 products of the same category to compare, planner rules, and review rules.
8. WHEN Reduce Motion is on or the OS reduce-motion preference is on THE SYSTEM SHALL disable nonessential animation (R8.4).

### R11 MVVM, no business logic in code-behind
From the request: "No business logic in code-behind."
1. THE SYSTEM SHALL implement state, commands, validation, calculation, navigation and settings in view models and services using CommunityToolkit.Mvvm (`ObservableObject`, `[ObservableProperty]`, `[RelayCommand]`), resolved by constructor injection.
2. THE SYSTEM SHALL restrict code-behind to `InitializeComponent`, setting `BindingContext` through DI and platform glue that cannot be bound (for example Syncfusion popup `Show/Dismiss` driven by a view-model flag via a behavior or trigger).
3. THE SYSTEM SHALL use the ViewModels, Services and Models listed in "Components and interfaces".
4. THE SYSTEM SHALL keep calculations deterministic: the same inputs and `DemoToday` always yield the same outputs, using `decimal` and `MidpointRounding.AwayFromZero` to 2 decimals.

### R12 Deliverables, build and design validation
From the request: "Complete UI implementation", "Shared styles and themes", "Responsive desktop and mobile layouts", "MVVM-compliant structure", "Design validation against provided screens".
1. WHEN the work is finished THE SYSTEM SHALL declare all four platform targets and build with 0 errors on every target the host can build (`dotnet build -f net10.0-android` here; iOS, Mac Catalyst and Windows on their host OS). No automated tests are part of this task.
2. THE SYSTEM SHALL include a README with Overview, Features, AI Workflow (stating the sample has no AI feature and why), Getting Started, Screenshots and Requirements, matching the repository convention, and add the sample to the repository root README list.
3. THE SYSTEM SHALL include `design/design-validation.md` with, for each reference screen, a side-by-side result (match / accepted deviation + reason) for light and dark themes on desktop and mobile widths.
4. THE SYSTEM SHALL provide loading (shimmer), empty and error states on My Deposits, Explore Products and the planner's account list.
5. THE SYSTEM SHALL keep license keys out of source: Syncfusion license read from environment variable `SYNCFUSION_LICENSE_KEY` (no secrets committed).

### Out of scope
- Authentication, real banking access, backend services, payments, transfers, investments, loans, credit cards, production deposit creation and financial advice: excluded by the requirement.
- AI features, recommendations, financial-health scoring, dashboards and KPI tiles: excluded by the requirement and design system.
- Deposit Growth Analyzer and its `SfCartesianChart`: the design system mentions them but no reference screen or requirement exists, so no analyzer screen is built (the chart is omitted).
- Real settlement and real balance movement: simulated in memory only. Statement download is real: it writes a CSV file and shares it (see the Activity modal).
- A Savings tab or category in Explore Products: the customer asked for no savings tab. Savings still appears as the existing Everyday Savings deposit in My Deposits.
- Mobile bottom navigation: the customer asked for the top bar only.

## Design

### Overview
A .NET MAUI app with a shell that adapts to width. Views bind to view models; services own data, calculation, validation, session state and navigation. All colors/sizes come from two theme dictionaries and shared style dictionaries. Syncfusion controls: `SfTabView`, `SfListView`, `SfExpander`, `SfSegmentedControl`, `SfRadioButton`, `SfCheckBox`, `SfStepProgressBar`, `SfDataForm`, `SfComboBox`, `SfNumericEntry`, `SfSlider`, `SfDatePicker`, `SfPopup`, bottom sheet (`SfBottomSheet`), `SfDataGrid`, `SfSwitch`, `SfShimmer`, `SfButton`.

### Architecture

```mermaid
flowchart LR
  subgraph Views
    Shell[Responsive shell] --> Hub[DepositHubPage: SfTabView]
    Hub --> MyD[My Deposits: SfListView + SfExpander]
    Hub --> Exp[Explore: SfSegmentedControl + product bands]
    Exp --> Cmp[Comparison: SfPopup/Sheet + SfDataGrid]
    Shell --> Open[OpenDepositPage: SfStepProgressBar + SfRadioButton]
    Open --> Plan[PlannerPage: plain form layout + SfNumericEntry + SfDatePicker]
    Plan --> Rev[Review: SfPopup / Sheet]
    Rev --> Done[Deposit Created]
  end
  subgraph ViewModels
    HubVM[DepositHubViewModel]
    MgmtVM[DepositManagementViewModel]
    OpenVM[OpenDepositViewModel]
    PlanVM[DepositPlannerViewModel]
  end
  subgraph Services
    Data[DepositDataService]
    Calc[DepositCalculationService]
    Val[DepositValidationService]
    Sess[DepositSessionService]
    Nav[NavigationService]
    Theme[ThemeService]
  end
  Views --> ViewModels --> Services
  Data --> JSON[(Deposits/Products/Activities.json)]
```

### Design tokens

Colors (keys identical in both dictionaries):

| Token | Light | Dark |
|---|---|---|
| Primary (emerald teal) | #087F6D | #35B9A1 |
| PrimaryHover | #066B5C | #4CC9B3 |
| PrimaryPressed | #05584D | #2A9C87 |
| OnPrimary | #FFFFFF | #07111D |
| DeepNavy (command bar) | #102A43 | #07111D |
| DeepNavyHover | #173F5F | #0D1D2E |
| WarmGold | #C89520 | #E0B64B |
| Background (canvas) | #F4F7F9 | #091522 |
| Surface | #FFFFFF | #122538 |
| SurfaceSecondary | #EAF1F5 | #183149 |
| SurfaceSelected | #E4F4F0 | #173D3A |
| TextPrimary | #172B4D | #F2F6F8 |
| TextSecondary | #52606D | #B3C1CC |
| TextMuted | #7B8794 | #8496A5 |
| Border | #D7E0E7 | #294257 |
| StrongDivider | #C4D0D9 | #38546A |
| Success | #167C57 | #46BE8A |
| Warning | #A96916 | #E0A64B |
| Error | #C43D4E | #F0717E |
| FocusRing | #2EB7A0 | #57D3BD |
| CategorySavings / Fixed / Recurring | #2B6CB0 / #087F6D / #6B5B95 | same |

Typography (Inter; sizes in dp; weights Regular 400, Medium 500, SemiBold 600): App name 20 SemiBold; Page title 28 SemiBold (mobile 20 in bar, 28 in page); Section heading 20 SemiBold; Product/deposit name 16–18 SemiBold; Tab header 16 SemiBold; Body 15 Regular; Body small 14; Field label 13 Medium; Button 15 SemiBold; Caption 12 Regular. Financial: Balance 28, Principal 24, Interest rate 16, Maturity value 34 (28 on mobile), all SemiBold tabular.

Spacing: XS 4, SM 8, MDSM 12, MD 16, LG 24, XL 32, XXL 40, MAX 48. Radius: Small 6, Standard 10, Large 14, Popup 16; fully rounded only for compact status indicators. Inputs 44–48 high; buttons min 44 high. Elevation: level 0 canvas, level 1 bands (1 px border, minimal shadow), level 2 sticky action areas, level 3 popups/sheets.

Motion (ms): tab 180, deposit expansion 220, product expansion 200, popup 200, success 250, chart (unused) 300; easing ease-out or cubic-bezier(0.2,0,0,1); all 0 under Reduce Motion.

### Screen inventory (reference screens → sample views)

Desktop references (47 folders; each has image.png and code.html) and mobile references map to these views/states:

| Reference screens | View / state |
|---|---|
| deposit_hub_my_deposits, mobile_deposit_hub_my_deposits | My Deposits, all collapsed (5 bands) |
| everyday_savings_expanded, education_reserve_expanded, home_goal_expanded, mobile_deposit_details | Expanded Savings / Fixed / Recurring band; mobile details page |
| view_activity_popup, mobile_view_activity | Activity modal |
| rename_deposit_popup, mobile_rename_deposit | Rename modal |
| close_savings_account_popup, mobile_close_account_early_closure | Close savings modal |
| fixed_deposit_early_closure_popup, recurring_deposit_early_closure_popup | Early-closure modal (Fixed / Recurring) |
| explore_fixed_deposit_products, explore_recurring_deposit_products, mobile_deposit_hub_explore_products | Explore tab |
| secure_12_expanded, mobile_product_details | Expanded product / mobile product sheet |
| secure_12_selected, steady_saver_selected | One product selected ("Select one more product to compare.") |
| fixed_/recurring_deposit_comparison_selection, three_fixed_/three_recurring_deposit_products_selected | Two / three selected |
| compare_fixed_deposit_products, compare_recurring_deposit_products, compare_three_fixed_/recurring_deposit_products, mobile_product_comparison | Comparison modal |
| open_new_deposit_choose_product, mobile_open_new_deposit_choose_product | Step 1 |
| fixed_deposit_planner, recurring_deposit_planner, mobile_deposit_planner | Step 2 |
| start_date_picker_open, mobile_start_date_picker | Date picker |
| fixed_/recurring_deposit_review_create, mobile_review_create | Review modal |
| fixed_/recurring_deposit_created, mobile_deposit_created | Deposit Created |
| my_deposits_after_creation, mobile_my_deposits_after_creation | My Deposits with new deposit |

### Screen specifications

Measurements are in dp (1 rem = 16, Tailwind spacing tokens: xs 4, sm 8, md-sm 12, md 16, lg 24, xl 32, 2xl 40). "Max content width" = 1280 dp (max-w-7xl) centered. Icons are Material Symbols names. Light theme colors are given; dark uses the dark token of the same name.

**Command bar (desktop, all hub and flow screens).** The avatar at the end of the right group is a static 44 × 44 circle with the initials "AR" (Primary background, OnPrimary text, label-md). It is not a button and opens no menu (customer decision); the rest of this paragraph still applies. Sticky, background DeepNavy, bottom border StrongDivider at 20%. Inner row max width 1280, horizontal padding 40, vertical padding 12, items space-between, wraps if narrow, gap 16. Left: icon `account_balance` (20, teal dark-theme primary color #35B9A1) + "Deposit Connect" (title-lg 20 SemiBold, white), gap 8. Right group gap 8: primary button "+ Open New Deposit" (icon `add`, label-lg 15 SemiBold, min height 44, horizontal padding 24, vertical 8, radius 10, Primary background, OnPrimary text, hover PrimaryHover, pressed PrimaryPressed, 2 dp FocusRing with 2 dp offset); icon button 44 × 44 `dark_mode` (toggles to `light_mode`), 1 px border white at 20%, radius 10; avatar button min height 44, left padding 4, right 8, 1 px border white at 20%, containing a 32 × 32 circle Primary background with "AR" (label-md, OnPrimary) and `expand_more` (16). The balance-visibility button (`visibility` / `visibility_off`) is a 44 × 44 icon button identical to the theme button, placed before it. During the Open Deposit flow the primary button is replaced by the text "Deposit Setup in Progress" (label-md, white at 80%, icon `pending` ).

**Hub workspace.** Content: max width 1280, horizontal padding 40, vertical padding 32. Tab header row: border-bottom 1 px Border, gap between tabs 32, bottom margin 24. Each tab: min height 44, vertical padding 12, horizontal padding 4, border-bottom 2 px (Primary when selected, transparent otherwise), icon 20 + title-sm 16 SemiBold label, gap 8; selected text TextPrimary with Primary-colored icon, unselected TextSecondary. Tab icons: My Deposits `account_balance`, Explore Products `explore`.

**Deposit ledger (My Deposits).** One container: Surface, 1 px Border, radius 10, clipped, dividers between bands 1 px StrongDivider, shadow level 1. Each band: left border 4 px in category color; header is one full-width button, padding 24 horizontal and vertical; desktop grid with columns `minmax(260,1.4fr) minmax(190,1fr) minmax(140,0.7fr) minmax(170,0.9fr) auto`, column gap 24, vertically centered, columns 2–4 right aligned. Column 1: 40 × 40 icon tile (radius 6, SurfaceSecondary, icon 20 in category color), gap 16, top margin 4; to its right the name (title-md 18 SemiBold, TextPrimary) followed by the status (icon 14 + label-md 13 Medium; Active uses Success with `check_circle`, Locked Term uses Primary with `lock`, Income Payout `payments`, Auto-Debit Active `event_repeat`), gap 8; below it the masked reference (body-sm 14, tabular, TextSecondary), gap 4. Column 2: label (label-md, TextSecondary) above value (display-sm 28 SemiBold tabular, TextPrimary), gap 4. Column 3: label above "3.45% p.a." (title-md 18 SemiBold, Primary). Column 4: label above date (body-md 15 tabular TextPrimary). Column 5: expand icon `expand_more`/`expand_less` size 28, TextMuted collapsed and PrimaryPressed expanded. Hover: SurfaceSecondary at 60%. Band icons: Savings `savings`, Fixed `lock_clock`, Recurring `autorenew`. Expanded band: rate and icon switch to PrimaryPressed; below the header a body region with 1 px Border top, SurfaceSelected at 40% background, padding 24, gap 24, containing: (1) a section "Account Details"/"Deposit Details" (title-sm 16 SemiBold, bottom margin 16) with a 3-column grid (widths 48% / 27% / 25%, gap 16; the third column right aligned), each cell label-md TextSecondary above body-md value; a 1 px Border (70%) rule below with 24 bottom padding; (2) "Recent Activity" (title-sm, bottom margin 8) as a 3-column table (Activity 48%, Date 27%, Amount 25% right aligned), header row label-md TextSecondary, each row vertical padding 8, divider 1 px at 70%, Activity body-md, Date body-sm TextSecondary tabular, Amount title-sm SemiBold tabular PrimaryPressed with "+" prefix; (3) an action row (gap 16, wraps): secondary buttons "View Activity", "Rename Deposit" and the third action "Close Account" or "Request Early Closure" (min height 44, padding 24 × 8, radius 10, Surface background, 1 px DeepNavy border, DeepNavy label-lg).

**Explore Products.** Under the tab row (same container). Row 1: segmented control, inline grid of 2 equal cells, padding 4, radius 10, 1 px Border, background SurfaceSecondary; each cell min height 40, horizontal padding 24, vertical 4, radius 6, label-lg; selected cell Primary background with OnPrimary text and small shadow, unselected TextSecondary. Row 2 (bottom margin 16): instruction (body-sm TextSecondary) or selection status. Ledger container as above. Product band padding 24, grid columns `auto minmax(240,1.4fr) minmax(160,0.9fr) minmax(140,0.8fr) minmax(180,0.9fr) auto`, gap 24: checkbox 20 × 20 radius 6; 40 × 40 icon tile + name (title-md) over purpose (body-sm TextSecondary); right-aligned columns: "Annual Interest Rate" label over value in display-sm 28 SemiBold tabular Primary; "Tenure" label over body-md; minimum amount label over title-md; chevron button 44 × 44. Selected band: 1 px Primary outline (inset) and SurfaceSelected background. Expanded details use a 2-column label/value grid, gap 16, body padding 24, background SurfaceSelected at 40%. Action row below the ledger: right aligned, gap 16, top margin 24: secondary "Compare Products" and primary "Open Fixed Deposit" / "Start Recurring Deposit".

**Comparison popup (desktop).** Centered `SfPopup`, width up to 720, radius 16, Surface, 1 px Border, level-3 shadow; overlay black at 40% with the page behind inactive. Header: padding 32 horizontal, 16 vertical, bottom border; title (headline-sm 20 SemiBold) over subtitle (body-sm TextSecondary); 44 × 44 close icon button. Body: `SfDataGrid`, first column "Feature" (width 28%, frozen, label-md TextSecondary left aligned), one equal-width column per product with the product name in the header (title-sm SemiBold); rows height 48, 1 px Border row dividers, no vertical gridlines, body-md values tabular; differing rows semibold with SurfaceSecondary tint; rate row values in Primary. Footer: right aligned, "Close" secondary.

**Open New Deposit step 1.** Step bar: max width 672 centered, three equal columns; each shows a 32 × 32 circle with a 2 px connector lines left and right (flex) and the label below (label-md; current step title-sm). Circle states: completed = Primary fill with `check` icon (OnPrimary); current = Surface fill, 2 px Primary ring, step number (label-md tabular) in Primary; upcoming = 2 px Border outline, number in TextMuted. Connector colors: completed Primary, others Border. Page title "Choose Your Deposit" (headline-lg 28 SemiBold) with subtitle "Choose a product to configure." (body-sm TextSecondary), segmented control as above, radio list (each row min height 56, radio 20, name title-sm, rate Primary, tenure TextSecondary, 1 px Border bottom divider; selected row SurfaceSelected with Primary outline), then the "Selected Product" panel (Surface, 1 px Border, radius 10, padding 24): icon tile + name (title-md) + "Fixed Deposit" (body-sm) + a "Selected" status (icon `check_circle`, label-md, Success) on the right; below, a 3-column label/value grid of the product details. Footer actions (gap 16, right aligned): text/secondary "Back to Deposit Hub", primary "Continue to Deposit Planner".

**Planner (desktop).** Main: max width 1280, horizontal padding 40, vertical 24, gap 24. Step bar at the top (as above, Choose Product completed, Configure Deposit current). Then a two-column grid `3fr 2fr`, gap 24, top aligned. Left section: Surface, 1 px Border, radius 10, padding 24, gap 24; header row "Deposit Instruction" (headline-sm 20 SemiBold) with bottom border and 16 bottom padding. Form (gap 24), four fieldsets, each with a legend (label-md 13 Medium, letter spacing 0.5, text "Product", "Funding", "Deposit Setup"): Product: a bordered box (radius 10, padding 16, gap 8) with an icon tile 36 × 36, product name (title-md) and type (body-sm), "Change Product" text action on the right (label-md, Primary), and below a top border and a 3-column grid with label-sm (12) over title-sm (16 SemiBold tabular): rate, tenure, minimum; then the optional Deposit Name field (label above, input min height 48, horizontal padding 16, radius 10, 1 px Border, focus 2 dp FocusRing, placeholder "Secure 12 - Dec 2026", maxlength 40) and helper (body-sm). Funding: Funding Account combo (min height 48, tabular text), helper "Available Balance: $42,850.65" (body-sm, tabular), error line (icon `error` + label-sm Error) when none selected. Deposit Setup: amount field with `$` prefix (right aligned numeral, tabular), slider (track height 4, thumb 20, min/max/intermediate labels label-sm below, tooltip while dragging), helper text; Fixed Tenure read-only field with "Fixed" badge; Start Date field with `calendar_month` icon button. Right section ("Deposit Certificate Preview", aside): Surface with 1 px Border, radius 10, level 2 shadow. Header band (padding 24 × 16, SurfaceSecondary): title-sm "Deposit Certificate Preview" and "Status: Draft" (label-sm). Identity block: "Secure 12 - Dec 2026" (title-md), "Fixed Deposit · Secure 12" (body-sm), "•••• NEW" (body-sm tabular). Rows: label-sm/body-sm left and tabular value right, vertical padding 8, 1 px Border dividers (Principal, Annual Interest Rate in Primary, Fixed Tenure, Start Date, Maturity Date, Estimated Interest). Highlight block: "Projected Maturity Value" label over value display-sm 28 (desktop) SemiBold WarmGold. Bottom rows (padding 24 × 12, top border): "Available Before" (body-md) and "Remaining After Opening" (title-sm). Actions below both columns: right aligned, gap 16: secondary "Back to Choose Product", primary "Review & Create" (disabled state: Border background, TextMuted label).

**Date picker.** `SfDatePicker` in a popup under the field (desktop, width 320, radius 16, level 3) or a bottom sheet (mobile). Title "Select Start Date" (title-sm), current value and helper "Minimum date: 01 Dec 2026" (body-sm), three wheels Day, Month (Nov, Dec, Jan), Year (2025, 2026, 2027) with the selected row highlighted in SurfaceSelected, row height 40; dates before the minimum are disabled. Footer: "Cancel" (text) and "Apply Date" (primary).

**Review & Create popup.** Overlay black at 40% (with 1 px blur not required). Dialog max width 672, radius 14, 1 px Border, level-3 shadow. Header: horizontal padding 32, vertical 16, bottom border; headline-sm title and body-sm subtitle; 44 × 44 close button. Body: padding 32 × 16, gap 16: (1) identity strip (radius 10, 1 px Border, padding 16 × 8): Deposit Name (label-sm over title-md) on the left; Scheme, Deposit Type, Status (label-sm over body-md; status shown as a compact rounded-6 indicator "Ready to Create", Success-tinted background with text) on the right; (2) details block (radius 10, 1 px Border, padding 16 × 8): 2-column grid, column gap 32, row gap 8; each cell is label (body-sm) left and value (body-md tabular) right with a 1 px bottom divider; order Funding Account, Principal, Annual Interest Rate (Primary), Fixed Tenure, Start Date, Maturity Date, Estimated Interest, Projected Maturity Value (WarmGold, title-md); (3) funding block: Funding Balance Before, Deposit Debit (negative, "−$10,000.00"), Funding Balance After (title-sm); (4) "Calculation Details" expander (header min height 44, `expand_more`, content a two-column label/value list); (5) confirmation checkbox (20 × 20) with body-sm text. Footer: padding 32 × 16, top border, right aligned, gap 16: secondary "Back to Planner", primary "Create Fixed Deposit" (disabled until checkbox checked).

**Deposit Created.** Same page frame with all three steps completed (check icons) and the planner dimmed behind a centered panel (max width 672, radius 14, padding 32, level 3). Content: 56 × 56 `check_circle` icon in Success, title (headline-sm "Fixed Deposit Created"), body-sm line "The synthetic deposit was created and added to My Deposits.", a bordered details grid (2 columns: Deposit Name, Scheme, Deposit Type, Generated Deposit ID "•••• 6842", Status "Active" with `check_circle` Success, Opening Principal, Annual Interest Rate, Fixed Tenure, Start Date, Maturity Date, Projected Maturity Value in WarmGold title-md), actions right aligned: secondary "Open Another Deposit", primary "View My Deposits".

**Servicing modals (Activity, Rename, Close Savings Account, Request Early Closure).** Centered popup max width 560 (activity 640), radius 16, header with title (headline-sm) and subtitle lines: the deposit name, then the type and masked reference, for example "Everyday Savings" over "Savings Account · •••• 1042" (body-sm TextSecondary), close button 44 × 44. Activity body: Date Range and Activity Type filters as two `SfSegmentedControl`/combo rows (gap 16), table Activity / Date / Amount / Status (Status "Completed" with `check_circle` Success), row height 48, dividers; footer "Close" secondary and "Download Statement" primary (enabled while rows match the filters). Rename body: label "Deposit Name", text field (min height 48) with counter "16 / 40" right aligned (label-sm TextMuted), error line below when empty, helper "This name is visible only in Deposit Connect."; footer "Cancel" and primary "Save Name". Closure bodies: bordered summary block with label/value rows (value tabular; Estimated Settlement Amount title-md SemiBold), an info row (`info` icon + body-sm: "Closing this deposit before maturity changes the expected return and applies the displayed adjustment."), then a checkbox row; footer "Cancel" and primary "Request Early Closure" or "Close Account", disabled until checked.

**Settings (removed, customer decision).** The Settings page is no longer part of the sample. Its layout is kept here for reference only: page max width 720 centered, padding 32 × 40; title "Settings" (headline-lg 28) with subtitle (body-sm). Three groups (Appearance, Privacy, Accessibility): group heading (title-sm), then full-width rows with a 1 px Border bottom divider, padding 16: left title (title-sm) with description (body-sm TextSecondary, max width 480), right control (segmented control for Theme with 2 equal segments, switch for the other two; switch track 52 × 32). Mobile: description stacks under the title, control full width below.

**Profile (removed, customer decision).** Not in the sample. Its frame is kept for reference only: page max width 720 centered, padding 32 × 40, no reference screen exists so it follows the Settings page frame. Header block: 64 × 64 circle Primary with "AR" (title-lg, OnPrimary), name "Alex Rivera" (headline-lg 28 SemiBold) and "Customer •••• 2048" (body-sm TextSecondary tabular). Then one bordered group (Surface, 1 px Border, radius 10) of label/value rows (padding 16, 1 px Border dividers, label body-sm TextSecondary left, value body-md right): Preferred Currency "USD", Region "United States". A second group "Deposits" lists "Savings" 1, "Fixed Deposit" 2, "Recurring Deposit" 2 (counts of deposits in the session by type, including created ones, excluding Closed). Mobile: the same stacked, full width. A "Back" action returns to the previous page.

**Mobile screens (width below 768, reference 390).** Top bar: height 56, DeepNavy, horizontal padding 16: left wordmark (`account_balance` 20 + "Deposit Connect" title-md 18 SemiBold white), right balance-visibility and theme icon buttons, 44 × 44 each, 8 gap, then a static 44 × 44 "AR" initials circle (not interactive). Hub: tab bar full width, each tab half width, label centered, 2 px indicator. My Deposits: heading "My Deposits" (title-lg 20) with "5 active deposits" (body-sm), connected ledger with bands (padding 16, 4 px category edge, icon tile, name title-md with `chevron_right` at the top right, "Savings Account · •••• 1042" (body-sm) + status, then a 2-column row of label over value: "Available Balance" / "Next Interest Credit" (value title-sm 16 tabular)); tap opens the Deposit Details bottom sheet over My Deposits (90% height, drag handle; header: icon tile, name, reference, status, close; body: Available Balance (display-sm 28), rate, next date, Account Details, Recent Activity with "View Activity"; footer: "Rename Deposit" and "Close Account" side by side). Floating action: 56 × 56 Primary circle `add` at bottom right, 16 margin. Explore on mobile: segmented control full width, instruction, product bands (padding 16: checkbox, name over purpose, `chevron_right`, 3 stacked label/value pairs: rate, tenure, minimum), sticky bottom action bar (Surface, top border, padding 16, level 2): "Compare Products" secondary and primary action side by side, each min height 44 and half width. Product details sheet: large bottom sheet, drag handle 4 × 32 centered, title "Secure 12 · 4.65% p.a.", detail rows (label above value), full-width "Open Fixed Deposit". Comparison sheet: title "Compare Fixed Deposits", hint "Swipe or switch columns to compare all 3 products.", header row with the two visible product names and a "1–2 of 3" pager with chevrons, rows with feature label then two values, sticky footer "Close" and "Continue with Selected Product". Step bar (compact): three small circles with labels "Choose", "Configure", "Review". Planner mobile: sections stacked (product summary with "Change", name, funding, amount with slider labels $1,000 / $20,000 / $42,000, tenure, start date), a collapsible "Deposit Certificate Preview · Projected Maturity: …" bar with `expand_more` above the sticky footer "Back" and "Review & Create". Review is a full-height bottom sheet; its title bar shows `arrow_back`, "Configure Deposit", name and "$10,000.00 · 4.65% p.a." for context; footer "Back to Planner" and "Create Deposit". Created screen is the same sheet content with "Open Another Deposit" and "View My Deposits" stacked full width. The rename/activity/close modals appear as bottom sheets with the same content as desktop, stacked buttons.

### Navigation map

The app uses `AppShell` with the flyout and nav bar disabled; every page hosts the shared `CommandBar` control (desktop command bar, or mobile top bar when width is below 768 dp). Pages are registered routes. `INavigationService` is the only navigation entry point.

| Route | Page | Entered from | Back / exit behavior | State kept |
|---|---|---|---|---|
| `hub` | Deposit Hub (tabs My Deposits / Explore Products) | App launch (My Deposits tab); View My Deposits; Back to Deposit Hub | Exits the app (Android back) | Active tab, expanded deposit, Explore category and selection survive navigating to Open Deposit and back; Explore selection is cleared when a deposit is created |
| `open/choose` | Open New Deposit, step 1 | Open New Deposit button or "+" ; Open Fixed/Recurring action; comparison continue; Open Another Deposit; Change Product | Back to Deposit Hub: returns to `hub` with the previous tab; plan discarded | Type, product, and any plan already entered while moving between steps 1 and 2 |
| `open/plan` | Deposit Planner, step 2 | Continue to Deposit Planner | Back to Choose Product returns to `open/choose` keeping the plan | Plan values |
| Review (modal on `open/plan`) | Review & Create popup/sheet | Review & Create | Back to Planner, close icon, Esc or Android back closes it | Plan values and the confirmation box (box is cleared on close) |
| `open/created` | Deposit Created | Create succeeds | No back to the planner; actions go to `hub` (My Deposits) or `open/choose` (clean plan); Android back goes to `hub` | None |

Modals (activity, rename, close, early closure, comparison, product details sheet, date picker) are not routes: they are opened by view-model flags and closed by their buttons, the close icon, Esc (desktop) or Android back, which closes the topmost modal first. Only one modal is open at a time except the date picker over the planner.

### Workflows

1. **Launch.** Load persisted settings → apply theme and Reduce Motion → show the hub on My Deposits with shimmer bands for about 600 ms while `IDepositDataService` loads deposits, products, accounts and activities from the JSON files → show bands, or the empty or error state.
2. **Review deposits.** The customer scans the ledger (five bands), taps a band header to expand it (only one open), reads details and recent activity, and uses View Activity, Rename Deposit and Close Account / Request Early Closure.
3. **Explore and compare.** The customer opens Explore Products (Fixed Deposit by default), optionally expands products to read terms, selects products with the checkboxes, then either opens one product (exactly one selected) or compares two or three of the same category, selects one product in the comparison and continues.
4. **Open a deposit.** Choose type and product (step 1) → configure the plan with live preview (step 2) → Review & Create modal with the confirmation box → Create → Deposit Created → View My Deposits (new deposit shown first) or Open Another Deposit.
5. **Theme and masking.** Change theme and balance masking from the command bar; each applies immediately and persists. Reduce Motion follows the operating system.

### Planner behavior rules

Entering the planner sets these defaults, then the preview is computed.

| Field | Default | Rule |
|---|---|---|
| Funding Account | Everyday Savings •••• 1042 | `SfComboBox`, non-editable, no clear button (the account cannot be emptied, so "Funding account is required." appears only when no account exists); "Select a funding account" placeholder is kept as a fallback |
| Fixed amount | $10,000, clamped to [product minimum, available balance] | Entry allows 0.00 to 1,000,000.00 (2 decimals); validation rules decide validity |
| Recurring contribution | $700, clamped to [product minimum, $5,000] | Entry allows 0.00 to 10,000.00 |
| Tenure | Product's single tenure, or 12 months for range products | Single tenure: read-only field with "Fixed" badge. Range: `SfComboBox` of 12, 24, 36 months |
| Start Date | 01 Dec 2026 (DemoToday) | Allowed range DemoToday to DemoToday + 90 days; later date shows "Start date cannot be later than 01 Mar 2027." |
| Deposit Name | Empty (placeholder, for example "Secure 12 - Dec 2026") | Trimmed; empty means the placeholder text is used at creation; month and year come from the start date |

Amount entry rules (the slider was removed by customer decision; the numeric entry is the only input):
- Typing sets the amount as typed (two decimals) and the planner recalculates at once. The entry allows 0.00 to 1,000,000.00 (Fixed) or 0.00 to 10,000.00 (Recurring); product rules are shown as validation messages.
- An empty entry is treated as 0 and shows the minimum-amount message; the last valid preview stays.
- Changing the funding account recomputes the helper text, the "Available Balance" helper, "Available Before" and "Remaining After Opening". If the amount now exceeds the new balance the balance error appears and the last valid preview stays.
- Changing the start date or tenure recomputes Maturity Date and the projected values. Maturity Date = Start Date + tenure months (`AddMonths`).
- Preview rows hold the last valid value while any input is invalid; the preview header shows no extra error text (errors are under the fields).
- "Change Product" (and mobile "Change") returns to step 1 with the plan kept. If the product type changes the amount resets to the new defaults; otherwise the amount, account, name and start date are kept and revalidated against the new product.
- If the selected account's balance is below the product minimum, the amount field shows "Amount must be at least $X." and Review & Create stays disabled.

### Deposit created mapping

When the customer creates a deposit, `IDepositSessionService.CreateDeposit` adds an `ExistingDeposit` at the top of the list (collapsed, newest first) and debits the funding account.

| Field | Fixed | Recurring |
|---|---|---|
| Name | Name entered, else product name + " - " + start month and year (for example "Secure 12 - Dec 2026") | same |
| Masked reference | "•••• " + 4-digit generated id (sequence starting 6842, skipping ids already used) | same |
| Status text | Active | Auto-Debit Active |
| Main value (label) | Principal (label "Principal") | First contribution (label "Principal Paid") |
| Rate | product rate | product rate |
| Key date (label) | Maturity Date | Next Contribution = Start Date + 1 month |
| Detail fields | Opening Date = Start Date, Tenure, Interest Payout "At Maturity" | Start Date, Tenure, Installments "1 of N Paid" |
| Opening activity row | "Deposit Opened" · start date · +principal | "Monthly Contribution" · start date · +contribution |
| Funding debit | principal | first contribution |

The debit happens at creation even when the start date is later (simulated). Rename and Request Early Closure work on the created deposit like on seeded deposits.

### Activity modal behavior

Date Range default "Last 30 Days"; filters are relative to DemoToday (Last 30 Days from 02 Nov 2026, Last 90 Days from 02 Sep 2026, Year to Date from 01 Jan 2026, All Time). Activity Type default "All Activity"; the type list is "All Activity" plus the distinct activity types of that deposit. Rows are sorted newest first, each with Activity, Date, Amount (credits "+$x", debits "−$x") and Status "Completed". If no rows match, show "No activity for the selected filters." in the table area. Filters apply immediately.

### Closed and closure-requested deposits

After closure the band stays in the list; the status text becomes "Closure Requested" (icon `schedule`, Warning color) or "Closed" (icon `cancel`, TextMuted). The expanded details still show; Rename stays enabled; the closure action button is replaced by a disabled "Closure Requested" / "Closed" button. A dismissible confirmation message (`SfPopup` toast-style banner under the command bar, auto-hides after 5 s, Close button) reads, with the deposit's name inserted, "Early closure requested for Education Reserve. Simulated in this sample." or "Everyday Savings was closed. Simulated in this sample."

### Control configuration

Property names are confirmed from each control's user guide when it is added; the behavior below is what must result.

| Control | Where | Required behavior |
|---|---|---|
| `SfTabView` | Hub | Two tabs with icon and text, header at top, fixed (non-scrolling) header, indicator 2 px Primary under the selected tab, swipe between tabs disabled on desktop and enabled on mobile, 180 ms indicator animation, tab content fills the page |
| `SfListView` | My Deposits, Explore bands, radio list, activity table | `ItemTemplate` is the band; no built-in selection highlight (selection is expansion); item spacing 0 with the ledger divider drawn by the template; auto-fit item height so expanded content re-measures; vertical scroll is the page scroll (list is not nested in another vertical scroll view) |
| `SfExpander` | Deposit band, Explore band, Calculation Details | `Header` is the band header, `Content` is the details; `IsExpanded` bound to the view model; animation 220 ms (200 ms Explore, 200 ms Calculation Details); icon hidden from the control and replaced by the band's own trailing indicator (one indicator only); the view model collapses the other deposit when one opens |
| `SfSegmentedControl` | Explore category, Open step 1 type | Equal-width segments, selected segment Primary background and OnPrimary text, unselected TextSecondary on SurfaceSecondary, height 40 (Settings 44), radius 10 outer / 6 inner, no animation under Reduce Motion |
| `SfRadioButton` | Step 1 product list | One group per type; one row per product; row tap selects; checked color Primary; 20 dp glyph in a 44 dp hit area |
| `SfCheckBox` | Product bands, confirmations | 20 dp glyph in a 44 dp hit area; checked color Primary; label text beside it is part of the hit area |
| `SfStepProgressBar` | Planner flow header | Horizontal, 3 steps with the labels given; step status Completed / InProgress / NotStarted driven by the flow state; completed shows a check, current shows the number with a 2 px Primary ring, upcoming shows the number with a Border outline; completed connector Primary, others Border; no animation under Reduce Motion |
| Plain layout (no `SfDataForm`) | Planner | Groups Product, Funding, Deposit Setup; labels above fields; `SfComboBox` (funding account, tenure), `SfNumericEntry` (amount or contribution), a date field that opens `SfDatePicker` (start date) and a text entry (deposit name). Tenure, frequency and start date sit side by side on wide forms and stack one per row below 440 dp. Validation messages come from `DepositValidationService`, shown under the field with the error icon, not from data annotations |
| `SfComboBox` | Funding account, tenure | Non-editable, drop-down, item text "Everyday Savings · •••• 1042", min height 48 |
| `SfNumericEntry` | Amount, contribution | Currency format `$#,##0.00` (en-US), 2 decimals, `ShowClearButton` off, spin buttons hidden, right-aligned text, `ValueChangeMode` `OnKeyFocus` so the planner recalculates while typing, `AllowNull` on so an empty entry is reported as below the minimum, `Minimum` 0 and `Maximum` 1,000,000 (Fixed) or 10,000 (Recurring) |
| `SfDatePicker` | Start date | Day, Month, Year columns; minimum date DemoToday, maximum DemoToday + 90 days; desktop relative dialog under the field, mobile bottom sheet; header title "Select Start Date"; Cancel and Apply Date footer; value is applied only on Apply Date |
| `SfPopup` | Desktop modals, confirmation banner | `ShowHeader` off (custom header), overlay black 40%, radius 16, centered, 200 ms fade and scale (0 under Reduce Motion), dismisses on Esc, does not dismiss on outside tap for review and closure modals |
| `SfBottomSheet` | Mobile modals | Rounded top 16 dp, drag handle, full-width, opens half or full according to content (review, comparison and details: full height; rename and closure: content height), swipe-down or Back closes (except Review while Create is busy) |
| `SfDataGrid` | Comparison | Read-only, no sorting, no selection of rows, first column frozen, row height 48, header height 56, product header tap selects the column |
| `SfSwitch` | Not used (Settings removed) | Was: On Primary track, 52 × 32 |
| `SfShimmer` | Loading | Band-shaped placeholders (5 bands), wave animation (off under Reduce Motion) |
| `SfButton` | All buttons | Primary / Secondary / Text styles, min height 44, radius 10, disabled style Border background with TextMuted text |

### Edge cases

- Selecting a fourth product, selecting across categories, or comparing with fewer than two products is blocked as described in R5; the message "You can compare up to 3 products." clears after 3 s.
- Tapping Create twice: the command is disabled as soon as it runs (busy label "Creating…" for about 400 ms); only one deposit is created.
- Resizing across 768 dp while a modal is open: the modal re-presents in the new form (popup ↔ sheet) with the same field values.
- Funding balance lower than the product minimum: planner shows the minimum-amount error; Review & Create disabled.
- Deposit name of 40 characters: band name shows on one line with end ellipsis; details and modals wrap.
- All five deposits closed: bands remain, statuses updated; no empty state (empty state is only when the list is empty).
- Rename a closed deposit: allowed.
- Toggling Mask Deposit Balances while a modal is open updates the modal immediately.
- Switching theme while a popup is open updates it immediately.
- Product with a single tenure shows no tenure combo; Income Payout and Flexi Recurring show it.
- Numeric entry cleared: value is empty, the required-amount message applies ("Amount must be at least $X." / contribution range message), the last valid preview stays.
- Date picker opened with a current value: wheels start at that value; Cancel leaves the field unchanged.
- Android back during Review (Create busy) is ignored until creation finishes.
- Activity with no rows (a newly created deposit shows one row; none are empty); filters with no result show the empty message.
- Text scale 200%: bands switch to the stacked mobile layout if columns would clip.

### Tabular numerals

MAUI cannot switch OpenType `tnum` on per label. Financial values use Inter's default numerals (the bundled Inter static fonts) and are right aligned in fixed-width columns so figures line up; the reference's tabular numerals are matched by alignment, not by font feature.

### Fidelity method (pixel-perfect UI)

The Stitch references are Tailwind HTML plus a PNG per screen. MAUI does not render HTML, so the sample rebuilds each screen natively. The method:
1. Take colors, sizes, spacing, radii, widths, icon names (Material Symbols glyphs bundled as an icon font) and copy text from Design tokens, Screen inventory, Screen specifications and Data in this spec. For any value not stated, use the token of the same role (for example label text uses label-md, a gap between related fields uses 8).
2. Put them into the theme and style dictionaries as tokens; views use only tokens.
3. Build each screen at desktop 1280 dp and mobile 390 dp and compare it with a screenshot of the intended layout (reviewer-supplied) per screen and theme; differences larger than 2 dp or any color/text mismatch are fixed or recorded in `design/design-validation.md`.
4. Known limits that cannot be exact: font rendering and anti-aliasing differ per platform (Inter is bundled, so glyphs match; hinting does not); Syncfusion controls (SfTabView, SfSegmentedControl, SfSlider, SfDataGrid, SfDatePicker, SfDataForm) have their own internal paddings that are matched through their style properties and templates, not by the HTML box model; web hover, `backdrop`, `box-shadow` blur and CSS tabular-nums use platform equivalents. The sandbox cannot run an emulator, so on-device pixel comparison is done by the reviewer on a real device or emulator using the same overlay procedure; this sandbox verifies tokens, layout dimensions and build only.

### Components and interfaces

Project layout: `Models/`, `Services/`, `ViewModels/`, `Views/`, `Controls/` (reusable: `DepositBand`, `ProductBand`, `LabelValue`, `StatusBadge`, `CommandBar`, `MoneyLabel`), `Converters/`, `Behaviors/`, `Data/` (`Deposits.json`, `Products.json`, `Activities.json`, `Accounts.json`), `Resources/{Styles,Themes,Fonts,Icons,Images}`, `design/`.

Models: `ExistingDeposit` (also EarlyClosureReduction, PendingInterest, SettlementAccount; fields: Id, Name, Type, SchemeName, MaskedReference, PrincipalOrBalance, Rate, KeyDateLabel, KeyDate, Status, OpeningDate, TenureMonths, InterestPayout, InterestCreditFrequency, OwnershipMode, InstallmentsPaid, InstallmentsTotal, MonthlyContribution), `DepositProduct` (Id, Type, Name, Purpose, Rate, RateMin, RateMax (equal to Rate for every seed product), TenureOptionsMonths, MinAmount, MaxAmount, ContributionMethod, Liquidity, InterestPayout, EarlyClosureRateReduction, AutomaticRenewal, ContributionFrequency, ContributionFlexibility, AutoDebit), `DepositPlan`, `FundingAccount` (Id, Name, MaskedReference, Balance), `DepositActivity`, `DepositProjection`, `ClosureEstimate`, `CustomerProfile`, `AppSettings`, `DepositSession`.

ViewModels: `DepositHubViewModel` (tabs, deposits list, expanded deposit, product category, selected products, compare/open commands), `DepositManagementViewModel` (activity, rename, close/early closure modals), `OpenDepositViewModel` (step state, type, product), `DepositPlannerViewModel` (form fields, projection, validation, review/create), `SettingsViewModel` (theme, mask, reduce motion, profile).

Services (registered in DI as interfaces): `IDepositDataService`, `IDepositCalculationService`, `IDepositValidationService`, `IDepositSessionService`, `INavigationService`, plus `ISettingsService` (Preferences), `IThemeService`, `TimeProvider`.

Resource files: `Resources/Themes/LightTheme.xaml`, `DarkTheme.xaml`, `Resources/Styles/Colors.xaml` (semantic), `Typography.xaml`, `Spacing.xaml`, `Controls.xaml` (buttons, bands, inputs, SfDataForm editor, SfSlider, SfTabView, SfSegmentedControl, SfSwitch, SfPopup).

SfBottomSheet: provided by the `Syncfusion.Maui.Toolkit` NuGet package (namespace `Syncfusion.Maui.Toolkit.BottomSheet`, XAML `xmlns:bottomSheet="clr-namespace:Syncfusion.Maui.Toolkit.BottomSheet;assembly=Syncfusion.Maui.Toolkit"`), registered with `builder.ConfigureSyncfusionToolkit()` (`using Syncfusion.Maui.Toolkit.Hosting;`) in `MauiProgram.cs`. Use `CornerRadius="16,16,0,0"`, `HalfExpandedRatio` and `ContentPadding` for the mobile sheets, the `BottomSheetContent` property for sheet content, `Show()` to open, and the sheet as the last child of the page Grid. No popup fallback is needed.

Package versions: every Syncfusion `PackageReference` in `DepositConnect.csproj` uses `Version="*"` so the sample always restores the latest release (no pinned version). `CommunityToolkit.Mvvm` and Microsoft packages follow the sibling samples.

### Data

Synthetic seed data (all values as shown in the references):

Customer: Alex Rivera, "AR", Customer •••• 2048, USD, United States.

Funding accounts: Everyday Savings •••• 1042 (42,850.65), Reserve Checking •••• 8814 (12,400.00). Settlement accounts: Linked Settlement Account •••• 3807 (deposit closure), External Account •••• 3807 (savings closure).

Existing deposits:

| Name | Type | Ref | Status | Main value (label) | Rate | Date (label) | Details |
|---|---|---|---|---|---|---|---|
| Everyday Savings | Savings | •••• 1042 | Active | $42,850.65 (Available Balance) | 3.45% | 31 Dec 2026 (Next Interest Credit) | Opened 12 Mar 2022; Monthly; Individual; activity: Interest Credited 30 Nov 2026 +$123.18, Funds Added 24 Nov 2026 +$750.00, Interest Credited 31 Oct 2026 +$119.46, Funds Added 18 Oct 2026 +$500.00, Interest Credited 30 Sep 2026 +$116.72 |
| Education Reserve | Fixed | •••• 4829 | Locked Term | $25,000.00 (Principal) | 4.65% | 18 Nov 2027 (Maturity Date) | Opened 18 Nov 2025; 24 Months; Interest Payout At Maturity; activity: Deposit Opened 18 Nov 2025 $25,000.00, Interest Accrued 18 May 2026 +$571.23, Interest Accrued 18 Nov 2026 +$1,162.50 |
| Income Builder | Fixed | •••• 2716 | Income Payout | $18,000.00 (Principal) | 4.35% | 15 Dec 2026 (Next Interest Payout) | Opened 15 Dec 2025; 24 Months; Interest Payout Quarterly (15 Mar, 15 Jun, 15 Sep, 15 Dec); early-closure reduction 0.50%; activity: Deposit Opened 15 Dec 2025 $18,000.00, Interest Paid 15 Sep 2026 +$195.75, Interest Paid 15 Jun 2026 +$195.75, Interest Paid 15 Mar 2026 +$195.75 |
| Home Goal | Recurring | •••• 9104 | Auto-Debit Active | $8,400.00 (Principal Paid) | 4.40% | 01 Dec 2026 (Next Contribution) | Start 01 Dec 2025; 24 Months; 12 of 24 Paid; Monthly Contribution $700.00 on 01 Nov, 01 Oct, 01 Sep 2026 |
| Travel Builder | Recurring | •••• 5528 | Auto-Debit Active | $4,800.00 (Principal Paid) | 4.20% | 12 Dec 2026 (Next Contribution) | Start 12 Dec 2025; 24 Months; 12 of 24 Paid; Monthly Contribution $400.00; early-closure reduction 0.50%; activity: Monthly Contribution 12 Nov 2026, 12 Oct 2026, 12 Sep 2026, each +$400.00 |

Status text icons: Active (check_circle), Locked Term (lock), Income Payout (payments), Auto-Debit Active (event_repeat), Closure Requested (schedule), Closed (cancel). Band icons: Savings `savings`, Fixed `lock_clock`, Recurring `autorenew`. Early-closure reduction for Education Reserve, Home Goal and Travel Builder is 0.50%; Home Goal and Education Reserve credit to "Linked Settlement Account •••• 3807". Everyday Savings has Pending Interest $123.18 and credits to "External Account •••• 3807".

Products:

| Name | Type | Purpose | Rate | Tenure | Minimum | Method / liquidity | Payout | Early-closure reduction | Renewal / Auto-debit |
|---|---|---|---|---|---|---|---|---|---|
| Secure 12 | Fixed | Short-term fixed return | 4.65% | 12 | $1,000 | Single lump sum; locked until maturity | At maturity | 0.50% | Optional |
| Growth 24 | Fixed | Higher return over two years | 4.85% | 24 | $2,500 | Single lump sum; locked until maturity | At maturity | 0.75% | Optional |
| Income Payout | Fixed | Regular interest payouts | 4.35% | 12–36 | $5,000 | Single lump sum; locked until maturity | Monthly or quarterly | 0.50% | Optional |
| Steady Saver | Recurring | Build savings through fixed monthly contributions | 4.40% | 24 | $100/month | Monthly; Fixed amount; locked until maturity | n/a | 0.50% | Auto-Debit Required |
| Goal Builder | Recurring | Flexible recurring plan for a defined goal | 4.55% | 36 | $250/month | Monthly; Goal-based adjustment | n/a | 0.75% | Required |
| Flexi Recurring | Recurring | Adjustable monthly contribution plan | 4.20% | 12–36 | $50/month | Monthly; Adjustable monthly amount | n/a | 0.50% | Required |

Comparison rows. Fixed: Annual Interest Rate, Tenure, Minimum Opening Amount, Contribution Method, Liquidity, Interest Payout, Early-Closure Adjustment, Automatic Renewal. Recurring: Annual Interest Rate, Tenure, Minimum Monthly Contribution, Contribution Frequency, Contribution Flexibility, Liquidity, Early-Closure Adjustment, Auto-Debit. Recurring contribution maximum is $5,000 for all products.

### Calculations (service, decimal, round half away from zero to 2 dp)

- Interest convention: the standard Indian bank method, with interest compounded quarterly on both Fixed Deposits and Recurring Deposits. The annual rate r is a nominal rate p.a. (4.65% = 0.0465); the quarterly rate is i = r / 4. All amounts use `decimal`, round half away from zero to 2 dp only at the final displayed value (intermediate powers are computed in `double` or `decimal` without intermediate rounding).
- Fixed (cumulative, interest paid at maturity): Maturity = P × (1 + r/4)^(4 × t) where t = Months / 12; Interest = Maturity − P. Example: $10,000, 4.65%, 12 months: (1.011625)^4 = 1.047317 → Maturity $10,473.17, Interest $473.17. Example: $10,000, 4.85%, 24 months → Maturity $11,012.18, Interest $1,012.18. Tenures that are not multiples of 3 months use the same fractional exponent. The Income Payout product's payout frequency is shown as product information only; the planner projection always uses cumulative quarterly compounding.
- Recurring (Indian RD formula, installments at the start of each month, quarterly compounding): with i = r / 4 and n = Months / 3 quarters, Maturity = R × ((1 + i)^n − 1) / (1 − (1 + i)^(−1/3)) where R is the monthly contribution; Total Principal = R × Months; Interest = Maturity − Total Principal. Example: R = $700, 4.40%, 24 months: i = 0.011, n = 8 → Maturity $17,589.12, Total Principal $16,800.00, Interest $789.12. Example: R = $100, 4.40%, 24 months → Maturity $2,512.73, Interest $112.73.
- Funding after: Fixed Remaining = Balance − Principal; Recurring After First Contribution = Balance − Contribution.
- Fixed early closure: Accrued Interest = P × ((1 + r/4)^(4 × m/12) − 1) with m = completed months since opening (demo date 01 Dec 2026, opened 18 Nov 2025 → m = 12); Adjustment = P × EarlyClosureReduction × (TenureMonths / 12); Settlement = P + Accrued − Adjustment. Example Education Reserve (25,000, 4.65%, reduction 0.50%, 24 months): Accrued $1,182.93, Adjustment $250.00, Settlement $25,932.93.
- Recurring early closure: Principal Paid + interest accrued on the installments paid so far (RD formula with n = paid installments / 3 and R the monthly contribution) − Adjustment, where Adjustment = Principal Paid × EarlyClosureReduction × (TenureMonths / 12). Example Home Goal ($700, 4.40%, 12 paid, 24-month tenure): maturity-style value $8,602.17, Accrued Interest $202.17, Adjustment $84.00, Estimated Settlement $8,518.17. Example Travel Builder ($400, 4.20%, 12 paid): Accrued Interest $110.22, Adjustment $48.00, Settlement $4,862.22.
- Fixed deposits with a payout (Income Builder): interest was already paid out, so Accrued Interest is $0.00, Adjustment = $18,000 × 0.50% × 2 = $180.00 and Settlement = $17,820.00.
- Completed months m = whole months between the opening date and DemoToday (12 for Education Reserve).
- The seed "Interest Accrued" activity rows ($571.23, $1,162.50) are static history rows from the references and are not recomputed.
- Values shown in the reference screens ($465.00, $10,465.00, $761.67, $17,561.67, $25,912.50) came from simple-interest mock data. The sample shows the computed Indian-standard values instead; all other text and layout follow the screens.
- Savings closure: Settlement = Available Balance + Pending Interest ($42,850.65 + $123.18 = $42,973.83).
- Generated ID: four digits not colliding with existing references.

### Validation rules

| Area | Rule | Message |
|---|---|---|
| Product selection | exactly one to open | open action disabled otherwise |
| Comparison | 2–3 products, same category | "Select one more product to compare." / "You can compare up to 3 products." |
| Funding account | required | "Funding account is required." |
| Fixed amount | required, ≥ product minimum | "Amount must be at least $1,000." (uses product minimum) |
| Amount | ≤ selected account available balance | "Amount cannot exceed the available balance of $42,850.65." |
| Recurring contribution | required, between product minimum and $5,000, multiple of $1 | "Monthly contribution must be between $100 and $5,000." |
| Contribution | ≤ available balance | "Contribution cannot exceed the available balance of $42,850.65." |
| Start date | ≥ DemoToday | "Start date cannot be earlier than 01 Dec 2026." |
| Tenure | one of the product's terms | "Select a tenure." |
| Deposit name | optional, max 40 chars; default is product name + " - " + start month and year | counter "n / 40" |
| Rename | required, max 40 | "Deposit name is required." |
| Review | all fields valid and terms accepted | Create disabled |
| Closure | acknowledgment checked | action disabled |

Validation shows after first edit or after attempting to continue; the planner opens with no errors visible but with Review & Create disabled until valid (the reference screens' error texts are shown only for invalid fields).

Local persistence: `Preferences` keys `theme`, `maskBalances` only. Deposits and created deposits are in memory for the session.

### Error handling
- Missing or malformed JSON: `DepositDataService` returns a failed result; views show "Deposits could not be loaded." / "Products could not be loaded." with Retry; log and never crash.
- Invalid planner input: field-level message, last valid preview kept, primary action disabled.
- Creating a deposit when the funding balance has changed to less than the amount: Create stays disabled and the amount field shows the balance message.
- Unsupported platform features (e.g. Inter font not available): fallback to Segoe UI / system font through `FontFamily` resource.
- Early closure and account closure never perform real operations; messages say "Simulated in this sample". Statement download writes a CSV file and shares it; it does not change any balance.

### Testing
- No automated test project is part of this task (customer decision).
- Verification: `dotnet build -f net10.0-android` with 0 errors, plus a manual design check of each screen in the Screen inventory at 1280 dp and 390 dp in both themes, recorded in `design/design-validation.md`. The calculation examples in Data (473.17, 11,012.18, 17,589.12, 789.12, 2,512.73, 25,932.93, 42,973.83) are used as manual reference values when checking the planner and closure modals.

### Risks
- Syncfusion packages use `Version="*"`, so a new release may change control APIs or default styling; the sample targets the latest release at implementation time.
- `SfDataGrid` frozen column and header-tap selection inside a popup may need custom templates.
- Single-expansion with `SfListView` and `SfExpander` heights may require a custom item template and measure refresh.
- Tabular numerals and Inter are not guaranteed on every platform; layout must not depend on exact glyph widths.
- Windows/iOS/Mac builds cannot be validated in the sandbox; only the Android build is verified here.
- True pixel-for-pixel parity with the web mockups is not achievable across four native platforms; the goal is token-exact, layout-exact within 2 dp (see Fidelity method). No emulator is available here, so visual comparison needs a reviewer on device.
- Indian-standard compounding gives different figures from the mockups; reviewers comparing numbers with screens will see differences by design.
- Reference screens and written rules differ in places (see Decisions); resolved by choosing the screens for UI and the written rules for logic.

## Notes

### Decisions
- Reference screens are authoritative for UI content and layout; the written rules are authoritative for behavior and validation. Where they differ the decision is listed here.
- The Explore segmented control has Fixed Deposit and Recurring Deposit only (the screens and the customer: no Savings tab), although the design system lists Savings too.
- Location: repository `maui-usecase-demos`, folder `DepositConnect` (customer wrote "DepsoitConnect" and confirmed the corrected spelling). The earlier plan for `maui-ai-usecase-demos` is dropped.
- Interest: Indian standard, quarterly compounding for FD and RD (customer choice); computed values replace the mockup figures (customer accepted).
- Mobile: top bar only, no bottom navigation (customer decision). The static "AR" initials show on both widths; there is no avatar menu, Profile or Settings on any width (customer decision).
- Platforms: all MAUI targets (customer decision).
- No AI: this is not an AI sample (customer decision). No AI AssistView, no AI services, no AI credentials; the README AI Workflow section states this.
- Currency: US dollars ($, en-US formatting, thousands separators, 2 decimals) everywhere (customer decision).
- The planner screens, not the Syncfusion mapping table, define the planner's fields. The planner form is a plain layout (no `SfDataForm`) using `SfComboBox`, `SfNumericEntry` and a date field that opens `SfDatePicker`.
- The servicing actions (View Activity, Rename, Close Account, Request Early Closure) are in scope because reference screens exist for them; they are simulated.
- The deposit-created, review and comparison modals follow the design-system popup rules (centered desktop, bottom sheet mobile).
- Desktop width threshold is 768 dp; content max width is 1280 dp.
- Theme has two choices, Light and Dark, and the sample does not follow the device theme (customer decision). Default on first launch: Theme Light. A theme saved by an earlier build as System reads as Light.
- Default settings on first launch: Theme Light, Mask Deposit Balances off. The OS reduce-motion preference is read at launch and on resume (Android `Settings.Global.AnimatorDurationScale == 0`, Windows `UISettings.AnimationsEnabled == false`, iOS and Mac Catalyst `UIAccessibility.IsReduceMotionEnabled`); motion is off when it is on. There is no in-app Reduce Motion switch (Settings was removed).
- Hub tab, Explore category and selections reset to My Deposits, Fixed Deposit and none on each app launch (only the three settings persist).
- The confirmation banner and the "You can compare up to 3 products." message are announced to screen readers.
- Dates are shown as "dd MMM yyyy" (en-US month names), money as "$#,##0.00" (comparison, band and minimum values with no cents when the source is a whole-dollar product minimum, for example "$1,000"), rates as "0.00% p.a.", tenures as "12 Months" and "12–36 Months".
- Income Payout (fixed): pays interest monthly or quarterly, but the planner has no payout field. The planner projects cumulative quarterly compounding for every fixed product, and the payout frequency is shown as product information only.
- Recurring early closure uses the Fixed adjustment (reduction × principal paid × tenure years) plus RD interest on the paid installments.
- Tenures that are not whole quarters use the fractional exponent in the compounding formula.
- Values the references do not show are fixed here: Reserve Checking balance $12,400.00; Income Builder 24 months with monthly payout; Travel Builder $400 monthly, 12 of 24 paid; statuses "Closure Requested" and "Closed".
- Inter font is bundled (OFL license) in `Resources/Fonts`, with Material Symbols as an icon font.
- On-device pixel comparison needs a person with an emulator or device (the sandbox has none); `design/design-validation.md` lists what remains for them.
- Builds on no other task. TASK-0001 and TASK-0002 are unrelated samples; the overlap is only the new sample's entry in the repository README list.

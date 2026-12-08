---
name: "Deposit Connect Design System"
description: "Calm, financially precise international deposit-banking design system with deep navy structure, emerald-teal actions, warm gold maturity emphasis, and light/dark theme support."
---

Deposit Connect Design System
Design Intent
Deposit Connect is an international deposit-banking experience for viewing existing deposits, exploring deposit products, comparing terms, configuring deposits, analyzing projected growth, and confirming deposit creation.
The interface must feel:


Trustworthy

Contemporary

Calm

Financially precise

Distinctive

User-controlled

Professional enough for banking

Visually strong enough for a product landing page
Create visual impact through hierarchy, typography, geometry, controlled motion, and purposeful interaction.
Do not create visual impact through dashboards, decorative effects, excessive cards, or invented financial information.
Experience Principles
Clarity Before Novelty
Unconventional layouts must remain immediately understandable.
Every screen must communicate:


What the customer is viewing

What information is important

What action is available

What happens next
One Primary Action
Each screen or workflow state must have one visually dominant action.
Primary actions use the emerald-teal treatment. Secondary actions use restrained outlines or text treatment.
Progressive Disclosure
Show essential banking information first.
Reveal detailed terms, calculations, and servicing information only when requested.
User Control
The customer selects products, changes configuration, reviews projections, accepts terms, and confirms deposit creation.
The interface must never imply that the application automatically chooses, opens, edits, or closes a deposit.
Calm Banking Character
Use confident spacing, clear alignment, restrained color, and stable interaction patterns.
Avoid visual noise, competing highlights, unnecessary badges, and excessive decoration.
Color System
Light Theme


Page Canvas: #F4F7F9

Primary Surface: #FFFFFF

Secondary Surface: #EAF1F5

Subtle Selected Surface: #E4F4F0

Deep Navy: #102A43

Deep Navy Hover: #173F5F

Emerald Teal: #087F6D

Emerald Teal Hover: #066B5C

Emerald Teal Pressed: #05584D

Warm Gold: #C89520

Primary Text: #172B4D

Secondary Text: #52606D

Muted Text: #7B8794

Border: #D7E0E7

Strong Divider: #C4D0D9

Success: #167C57

Warning: #A96916

Error: #C43D4E

Focus Ring: #2EB7A0
Dark Theme


Page Canvas: #091522

Primary Surface: #122538

Secondary Surface: #183149

Subtle Selected Surface: #173D3A

Deep Navy: #07111D

Emerald Teal: #35B9A1

Emerald Teal Hover: #4CC9B3

Warm Gold: #E0B64B

Primary Text: #F2F6F8

Secondary Text: #B3C1CC

Muted Text: #8496A5

Border: #294257

Strong Divider: #38546A

Success: #46BE8A

Warning: #E0A64B

Error: #F0717E

Focus Ring: #57D3BD
Color Usage


Use deep navy for structural identity and the command bar.

Use emerald teal for primary actions, selected states, focus, and annual interest rates.

Reserve warm gold for projected maturity value and important maturity emphasis.

Use success, warning, and error colors only for real states.

Always pair status color with text or an icon.

Never communicate meaning through color alone.
Do not use:


Yellow or gold underlines

Decorative rate dots

Decorative gradients

Glass effects

Neon accents

Multiple competing accent colors

Colored pill backgrounds for financial values

```yaml
colors:
  category-savings: "#2B6CB0"
  category-fixed: "#087F6D"
  category-recurring: "#6B5B95"
  light:
    primary: "#087F6D"
    on-primary: "#FFFFFF"
    primary-hover: "#066B5C"
    primary-pressed: "#05584D"
    secondary: "#102A43"
    on-secondary: "#FFFFFF"
    secondary-hover: "#173F5F"
    accent: "#C89520"
    on-accent: "#172B4D"
    background: "#F4F7F9"
    surface: "#FFFFFF"
    surface-secondary: "#EAF1F5"
    surface-selected: "#E4F4F0"
    on-surface: "#172B4D"
    on-surface-secondary: "#52606D"
    on-surface-muted: "#7B8794"
    outline: "#D7E0E7"
    outline-strong: "#C4D0D9"
    success: "#167C57"
    warning: "#A96916"
    error: "#C43D4E"
    focus: "#2EB7A0"
  dark:
    primary: "#35B9A1"
    on-primary: "#07111D"
    primary-hover: "#4CC9B3"
    secondary: "#07111D"
    on-secondary: "#F2F6F8"
    accent: "#E0B64B"
    on-accent: "#07111D"
    background: "#091522"
    surface: "#122538"
    surface-secondary: "#183149"
    surface-selected: "#173D3A"
    on-surface: "#F2F6F8"
    on-surface-secondary: "#B3C1CC"
    on-surface-muted: "#8496A5"
    outline: "#294257"
    outline-strong: "#38546A"
    success: "#46BE8A"
    warning: "#E0A64B"
    error: "#F0717E"
    focus: "#57D3BD"
```
Typography
Use a clean, modern sans-serif typeface with excellent readability across desktop and mobile.
Preferred family:


Inter

Segoe UI

Equivalent system sans-serif where required
Type Scale


Application Name: 18–20 px, semibold

Page Title: 26–28 px, semibold

Workspace Tab: 15–16 px, semibold

Section Heading: 18–20 px, semibold

Deposit or Product Name: 16–18 px, semibold

Primary Financial Value: 24–30 px, semibold

Important Result: 28–34 px, semibold

Body: 14–16 px, regular

Field Label: 12–14 px, medium

Supporting Text: 12–14 px, regular

Button Label: 14–16 px, semibold

Caption: 11–12 px, regular
Financial Typography
Use tabular numerals for:


Balances

Principal

Contributions

Interest rates

Dates

Tenure

Projected maturity values
Do not use:


Oversized marketing headlines

Thin font weights for critical information

Decorative serif fonts

Condensed fonts

All-uppercase financial labels

```yaml
typography:
  display-md:
    fontFamily: "Inter"
    fontSize: 34px
    fontWeight: 600
    lineHeight: 40px
    letterSpacing: -0.5px
    fontFeature: '"tnum" 1'
  display-md-mobile:
    fontFamily: "Inter"
    fontSize: 28px
    fontWeight: 600
    lineHeight: 34px
    letterSpacing: -0.25px
    fontFeature: '"tnum" 1'
  display-sm:
    fontFamily: "Inter"
    fontSize: 28px
    fontWeight: 600
    lineHeight: 34px
    letterSpacing: -0.25px
    fontFeature: '"tnum" 1'
  headline-lg:
    fontFamily: "Inter"
    fontSize: 28px
    fontWeight: 600
    lineHeight: 36px
    letterSpacing: -0.25px
  headline-sm:
    fontFamily: "Inter"
    fontSize: 20px
    fontWeight: 600
    lineHeight: 28px
  title-lg:
    fontFamily: "Inter"
    fontSize: 20px
    fontWeight: 600
    lineHeight: 28px
  title-md:
    fontFamily: "Inter"
    fontSize: 18px
    fontWeight: 600
    lineHeight: 24px
  title-sm:
    fontFamily: "Inter"
    fontSize: 16px
    fontWeight: 600
    lineHeight: 24px
  body-md:
    fontFamily: "Inter"
    fontSize: 15px
    fontWeight: 400
    lineHeight: 24px
  body-sm:
    fontFamily: "Inter"
    fontSize: 14px
    fontWeight: 400
    lineHeight: 20px
  label-lg:
    fontFamily: "Inter"
    fontSize: 15px
    fontWeight: 600
    lineHeight: 20px
  label-md:
    fontFamily: "Inter"
    fontSize: 13px
    fontWeight: 500
    lineHeight: 18px
  label-sm:
    fontFamily: "Inter"
    fontSize: 12px
    fontWeight: 400
    lineHeight: 16px
```
Spacing System
Use an 8-point spacing rhythm.


4 px: tightly related icon or caption spacing

8 px: compact metadata spacing

12 px: small control separation

16 px: standard internal padding

24 px: grouped-content separation

32 px: section separation

40 px: standard desktop outer margin

48 px: maximum page-level separation

```yaml
spacing:
  xs: 4px
  sm: 8px
  md-sm: 12px
  md: 16px
  lg: 24px
  xl: 32px
  2xl: 40px
  3xl: 48px
```
Density
Desktop layouts must feel information-rich but calm.
Mobile layouts must remain touch-friendly without excessive scrolling.
Do not:


Increase spacing merely to fill the viewport

Compress data until labels wrap awkwardly

Create large unused containers

Use excessive outer margins

Stretch controls vertically without purpose
Shape Language


Small Radius: 6 px

Standard Radius: 10 px

Large Radius: 14 px

Popup Radius: 16 px

Fully Rounded: Reserved for compact status indicators only
Use:


Thin borders

Subtle surface separation

Restrained shadows

Clear rectangular banking geometry
Avoid:


Excessive pills

Highly rounded card layouts

Circular containers for ordinary content

Decorative cutouts

Irregular shapes that reduce alignment

```yaml
rounded:
  sm: 6px
  DEFAULT: 10px
  lg: 14px
  xl: 16px
  full: 9999px
```
Elevation
Use elevation sparingly.
Level 0
Page canvas and embedded content.
Level 1
Primary banking surfaces and grouped sections.
Use a thin border and minimal shadow.
Level 2
Sticky command areas, selected expanded content, and floating summaries.
Level 3
Popups, bottom sheets, and confirmation surfaces.
Do not apply shadows to every row, field, or product.
Shared Application Shell
Desktop Command Bar
Use one compact command bar across main pages.
Left side


Deposit Connect wordmark

Current page title
Right side


Open New Deposit

Balance visibility

Theme

Customer avatar
Open New Deposit must remain visible and use the primary teal treatment.
Profile and Settings are available through the customer-avatar menu.
Do not use a persistent Navigation Drawer in the finalized desktop layout.
Mobile Shell
Use persistent bottom navigation for:


Deposits

Profile

Settings
Keep Open New Deposit as a prominent page action above the bottom navigation. Do not treat it as a navigation destination.
Command Bar Styling


Deep-navy structural surface

Clear white or high-contrast text

Compact vertical height

Balanced left and right groups

Consistent icon size

Clear keyboard focus

No decorative content
The command bar should frame the application without dominating it.
TabView Styling
Use SfTabView for the two Deposit Hub workspaces:


My Deposits

Explore Products
Tab Header


Fixed headers

Text with restrained supporting icons

No filled pill treatment

No oversized tab bar

Clear selected-state indicator

Emerald-teal selected indicator

High-contrast selected text

Muted unselected text

Keyboard-visible focus state
Tab Content


Each tab occupies the complete available workspace.

Switching tabs replaces the full workspace content.

Preserve the customer’s previous selection within each tab.

Avoid nested TabViews.

Do not imitate browser tabs or a sample-browser layout.
Deposit-Band Pattern
Existing deposits use full-width horizontal banking bands.
Each band includes:


Deposit-type edge marker

Deposit icon

Deposit name

Status

Masked reference

Main financial value

Annual interest rate

Relevant date or status

Expansion affordance
Band Styling


Use one connected ledger-style surface.

Separate bands with strong but restrained dividers.

Avoid independent floating cards.

Keep primary values prominent.

Keep metadata compact and readable.

Use consistent alignment across all deposit types.
Selected and Expanded Band


Add a subtle emerald-teal edge treatment.

Increase surface contrast slightly.

Reveal details directly beneath the header.

Keep other bands visible.

Do not use a popup or side panel.

Do not allow more than one deposit to remain expanded.
Deposit-Type Edge Markers
Use restrained category colors:


Savings: Cool blue

Fixed Deposit: Emerald teal

Recurring Deposit: Muted violet
Category color is secondary to product identity. Do not recolor the complete band.
Expander Styling
Use SfExpander for existing-deposit details.
Header


Entire header is one accessible expansion target.

Keep one trailing expansion indicator.

Maintain stable alignment between collapsed and expanded states.

Do not add a separate View Details link beside the expansion control.
Content
Use a responsive label-and-value grid:


Maximum two field groups per row on desktop

One field group per row when constrained

Label above value

Left-aligned value

Consistent row and column spacing
Motion


Short vertical unfold

Smooth easing

No bounce

No rotation

No dramatic scaling
Respect Reduced Motion by removing nonessential animation.
Explore Products Workspace
Use a full-width professional rate-canvas layout.
Product Category Selector
Use SfSegmentedControl for:


Savings

Fixed Deposit

Recurring Deposit
Style:


Compact height

Strong selected state

Emerald-teal selected treatment

Neutral unselected treatment

Equal or content-appropriate widths

No decorative pills
Product Bands
Products use wide horizontal bands rather than cards or a conventional table.
Each collapsed product displays:


Product name

Short purpose

Indicative annual interest rate

Primary tenure or contribution pattern

Minimum opening amount

Selection state

Expansion affordance
Expanded Product
Reveal:


Annual interest-rate range

Available tenure

Minimum opening amount

Contribution method

Liquidity

Early-withdrawal terms
Do not show customer-specific maturity value before amount and tenure are configured.
Product Selection


Use a visible checkbox or selection marker.

Selected products receive a thin teal outline and subtle selected tint.

Avoid oversized checkmarks or decorative badges.

Comparison requires at least two selected products.
Product Action Area
Use a stable command area below the product bands.


Secondary: Compare Products

Primary: Context-sensitive opening action
Do not repeat actions inside every product row.
Button System
Primary Button


Emerald-teal background

High-contrast text

Semibold label

Minimum height: 44 px

Clear hover, pressed, disabled, and focused states
Secondary Button


Transparent or white surface

Deep-navy or teal border

Clear text

Same height as primary button
Text Action
Use only for low-priority actions such as Reset or Change Product.
Do not underline buttons.
Destructive Actions
Do not add destructive styling unless the workflow contains a genuine destructive action.
DataGrid Styling
Use SfDataGrid only for Product Comparison.
Appearance


Strong product-column headers

Fixed comparison-criteria column

Restrained row dividers

Comfortable row height

Clear selected-product treatment

Subtle difference highlighting

No spreadsheet-like density

No unnecessary gridlines

No editing controls
Comparison Behavior


Selected product is clearly emphasized.

Important differences use typography and subtle surface tint.

Avoid horizontal scrolling at the intended desktop width.

Preserve readability when columns adapt.
DataForm Styling
Use SfDataForm for deposit configuration.
Form Layout


Group related fields

Use visible labels

Use consistent editor heights

Use a two-column field grid only when width permits

Switch to one column when constrained

Keep the live summary visually separate but connected
Validation


Show validation near the affected field.

Use concise, specific messages.

Do not rely on color alone.

Preserve valid values.

Keep Continue disabled until required fields are valid.
Input Styling


Standard height: 44–48 px

Clear border

Visible label

Strong focus ring

Right-align currency values where appropriate

Maintain tabular numerals

Do not use placeholder text as the only label
Slider Styling
Use SfSlider for amount, tenure, and recurring-contribution adjustments.


Show meaningful interval labels

Use discrete steps where required

Show tooltip during interaction

Use a clear thumb and track

Keep precise numeric entry available

Do not rely on the slider alone for high-value financial inputs
Chart Styling
Use SfCartesianChart only on the Deposit Growth Analyzer.
Series


Principal: deep navy or blue

Interest earned: emerald teal

Maturity emphasis: warm gold
Appearance


Minimal gridlines

Clear axes

Short, readable labels

Accessible legend

Clear maturity endpoint

Restrained tooltip

No decorative chart backgrounds

No multiple unrelated charts
Interaction


Smooth update when valid inputs change

Preserve the previous valid chart when input is invalid

Respect Reduced Motion
Popup Styling
Use SfPopup for Product Comparison and Review & Confirmation.
Desktop Popup


Centered

Large enough for content without becoming full screen

Clear title

Clear close action

Stable body region

Footer with secondary and primary actions

Application context visible but inactive behind it
Mobile Bottom Sheet


Large bottom sheet

Visible drag handle

Clear title and close action

Sticky primary action when needed

No nested sheets
Modal Principles


Use modal surfaces only for short, bounded tasks.

Do not use popups for ordinary deposit details.

Do not nest dialogs or popups.
Live Summary Pattern
Use on Planner and Analyzer screens.


Visually connected to the active form or controls

Strong projected maturity value

Clear principal and interest separation

No KPI-style tile row

Update only from valid inputs

Keep labels and assumptions visible
Status Styling
Use compact status indicators with text.
Examples:


Active

Locked Term

Auto-Debit Active

Ready for Confirmation

Deposit Created
Rules:


Pair icon and text when useful

Avoid color-only status

Keep indicators close to the related object

Use consistent status placement
Financial Value Styling
Annual Interest Rate


Emerald-teal

Semibold

No underline

No dot

No icon

No colored pill
Projected Maturity Value


Warm gold

Semibold

Highest emphasis within calculation or review contexts
Balance and Principal


Primary text color

Large tabular numerals

Clear supporting label
Masked References
Use readable formats such as:


Savings Account •••• 1042

Fixed Deposit •••• 4829

Recurring Deposit •••• 9104
Never reveal a complete reference.
Balance Masking
The balance-visibility action affects monetary values only.
When hidden, mask:


Balances

Principal

Contributions

Interest earned

Maturity values
Keep visible:


Labels

Product names

Rates

Dates

Statuses

Masked references
Profile Styling
Use one structured profile surface.
Include:


Customer avatar

Synthetic customer name

Masked customer reference

Preferred currency

Region

Compact deposit summary
Do not add credential, identity-verification, or compliance fields.
Settings Styling
Organize settings into:


Appearance

Privacy

Accessibility
Use:


SfSegmentedControl for System, Light, and Dark theme

SfSwitch for balance masking and reduced motion
Keep setting rows full width, clearly labeled, and vertically aligned.
Success Styling
Use a calm confirmation composition.
Include:


Clear success icon

Deposit type

Synthetic masked reference

Opening amount

Annual interest rate

Maturity date

Confirmation summary
Actions:


View My Deposits

Open Another Deposit
Avoid celebration confetti, excessive animation, or promotional messaging.
Responsive Principles
Wide Desktop


Full-width Hub tab workspaces

Two-column grids only inside expanded details when appropriate

Planner uses a form-and-summary split

Analyzer uses a chart-and-controls split
Constrained Desktop


Stack internal columns

Preserve tabs and command bar

Allow vertical scrolling

Use full-width action rows where required

Preserve all functionality
Mobile


Single-column flow

Persistent bottom navigation

Touch targets of at least 44 px

Bottom sheets for comparison and confirmation

No compressed desktop grids

No horizontal card carousel

No unnecessary nested scrolling
Motion System
Use motion to explain state changes.


Tab switch: subtle fade or short horizontal movement

Deposit expansion: controlled vertical unfold

Product expansion: short accordion transition

Popup: restrained fade and scale

Chart update: smooth series transition

Success: brief confirmation transition
Motion duration should feel responsive and controlled.
Avoid:


Bounce

Rotation

3D effects

Decorative parallax

Continuous animation

Attention-seeking motion
Respect Reduced Motion by disabling nonessential transitions.

```yaml
motion:
  tab-switch:
    duration: 180ms
    delay: 0ms
    timingFunction: ease-out
  deposit-expansion:
    duration: 220ms
    delay: 0ms
    timingFunction: cubic-bezier(0.2, 0, 0, 1)
  product-expansion:
    duration: 200ms
    delay: 0ms
    timingFunction: cubic-bezier(0.2, 0, 0, 1)
  popup:
    duration: 200ms
    delay: 0ms
    timingFunction: cubic-bezier(0.2, 0, 0, 1)
  chart-update:
    duration: 300ms
    delay: 0ms
    timingFunction: ease-in-out
  success:
    duration: 250ms
    delay: 0ms
    timingFunction: ease-out
```
Accessibility


Meet accessible contrast requirements.

Support keyboard navigation on desktop.

Provide visible focus states.

Use labels with icons.

Preserve meaning without color.

Support text scaling.

Keep touch and pointer targets at least 44 px.

Keep amounts, rates, dates, terms, and validation messages readable.

Respect reduced motion.

Maintain logical reading and tab order.
Empty-Space Strategy
The interface must feel composed, not sparse or crowded.
Use space through:


Full-width TabView workspaces

Substantial deposit and product bands

Controlled expansion within the document flow

Balanced internal padding

Natural vertical scrolling

Sticky actions only where necessary
Do not:


Add filler content

Add dashboard summaries

Add activity widgets

Stretch rows artificially

Force content to fill the viewport height

Leave oversized unused containers
Prohibited Patterns
Do not use:


KPI dashboards

Bento grids

Card-heavy layouts

Expense categories

Spending summaries

Transaction analytics

Portfolio performance

Recommendations

Financial-health scoring

Promotional banking banners

Chatbot panels

Decorative gradients

Glass effects

3D carousels

Radial navigation

Experimental interactions that obscure basic banking tasks

Oversized headings

Excessive pills

Excessive blank space

Real banking names, logos, or customer data
Design Consistency Rule
Every generated screen must feel like part of the same Deposit Connect product.
Preserve:


Command-bar structure

Tab and selection treatment

Type hierarchy

Spacing rhythm

Button hierarchy

Financial-value treatment

Form styling

Popup styling

Responsive behavior

Accessibility states
Visual creativity must never reduce banking clarity, trust, or user control.

## Components

Component implementations live as individual HTML sticker sheet files in
`components/`. Each file contains the canonical, styled HTML components with
`<!-- COMPONENT: name -->` comment markers. Read each file before use.

- **Accordion** → `@components/accordion.html` — `accordion-single`, `accordion-group`
- **Button** → `@components/button.html` — `button-primary`, `button-icon`, `button-with-icon`
- **Input Field** → `@components/input-field.html` — `input-field-text`, `input-field-icon`
- **Tabs** → `@components/tabs.html` — `tabs-horizontal`, `tabs-with-icon`
- **Typography** → `@components/typography.html` — `typography-display`, `typography-body`, `typography-label`

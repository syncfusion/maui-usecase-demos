# Deposit Connect

## Overview

Deposit Connect is a cross-platform .NET MAUI banking sample for managing existing deposits, exploring deposit products, comparing products, configuring deposit plans, reviewing projected outcomes, and creating synthetic deposits.

The application demonstrates modern banking experiences using Syncfusion .NET MAUI controls while following MVVM architecture and responsive design patterns.

---

# Application Information

| Property | Value |
|-----------|---------|
| Application Name | Deposit Connect |
| Framework | .NET MAUI |
| Architecture | MVVM |
| Data Source | Local JSON / In-Memory |
| Platforms | Android, Windows, iOS, macOS |
| Authentication | Not Included |
| AI Features | Not Included |
| Backend Services | Not Included |

---

# Design System

## Experience Goals

The application must feel:

- Trustworthy
- Contemporary
- Financially Precise
- User-Controlled
- Calm
- Professional
- Strong Information Hierarchy

Visual impact should come from:

- Layout hierarchy
- Typography
- Spacing
- Information organization
- Purposeful interaction

Avoid:

- Dashboards
- KPI Tiles
- Glass Effects
- Decorative Gradients
- Promotional Banners
- Excessive Cards
- Financial Advice
- Recommendation Engines

---

# Theme Specification

## Primary Font

```text
Inter

Fallback:
Segoe UI

Final Fallback:
System Sans Serif
```

---

# Color Palette

## Light Theme

```text
Primary: #087F6D
Primary Hover: #066B5C
Primary Pressed: #05584D

Deep Navy: #102A43
Warm Gold: #C89520

Background: #F4F7F9
Surface: #FFFFFF
Surface Secondary: #EAF1F5
Selected Surface: #E4F4F0

Primary Text: #172B4D
Secondary Text: #52606D
Muted Text: #7B8794

Border: #D7E0E7

Success: #167C57
Warning: #A96916
Error: #C43D4E
```

## Dark Theme

```text
Primary: #35B9A1

Deep Navy: #07111D
Warm Gold: #E0B64B

Background: #091522
Surface: #122538
Surface Secondary: #183149

Primary Text: #F2F6F8
Secondary Text: #B3C1CC
Muted Text: #8496A5

Border: #294257
```

---

# Deposit Type Colors

```text
Savings:
#2B6CB0

Fixed Deposit:
#087F6D

Recurring Deposit:
#6B5B95
```

Category colors must only be used as edge indicators and not as full-surface backgrounds.

---

# Typography

## Application Styles

| Element | Size | Weight |
|----------|----------|----------|
| App Name | 20 | SemiBold |
| Page Title | 28 | SemiBold |
| Section Heading | 20 | SemiBold |
| Product Name | 18 | SemiBold |
| Tab Header | 16 | SemiBold |
| Body | 15 | Regular |
| Field Label | 13 | Medium |
| Button | 15 | SemiBold |
| Caption | 12 | Regular |

## Financial Values

Use tabular numerals.

| Element | Size |
|----------|----------|
| Balance | 28 |
| Principal | 24 |
| Interest Rate | 16 |
| Maturity Value | 34 |

---

# Spacing System

| Token | Value |
|---------|---------|
| XS | 4 |
| SM | 8 |
| MD-SM | 12 |
| MD | 16 |
| LG | 24 |
| XL | 32 |
| XXL | 40 |
| MAX | 48 |

---

# Corner Radius

| Type | Value |
|----------|----------|
| Small | 6 |
| Standard | 10 |
| Large | 14 |
| Popup | 16 |

---

# Application Shell

## Desktop

Left Section

```text
Deposit Connect
Page Title
```

Right Section

```text
Open New Deposit
Balance Visibility
Theme
Customer Avatar
```

Use:

```text
Deep Navy Background
White Text
Compact Height
No Navigation Drawer
```

---

## Mobile

Bottom Navigation

```text
Deposits
Profile
Settings
```

Open New Deposit appears as a floating primary action.

---

# Syncfusion Control Mapping

| Screen | Control |
|----------|----------|
| Deposit Hub | SfTabView |
| Deposit List | SfListView |
| Deposit Details | SfExpander |
| Product Category | SfSegmentedControl |
| Product Comparison | SfDataGrid |
| Deposit Form | SfDataForm |
| Amount Input | SfNumericEntry |
| Amount Selection | SfSlider |
| Review | SfPopup |
| Mobile Review | SfBottomSheet |
| Workflow | SfStepProgressBar |

---

# Target Audience

- Banking customers evaluating deposit choices
- Banking teams exploring digital deposit experiences
- Developers evaluating Syncfusion MAUI controls

---

# Customer Value

- Manage multiple deposits
- Explore deposit products
- Compare products
- Configure deposit plans
- Estimate maturity values
- Create synthetic deposits

---

# Sample Data

Use:

- Synthetic Deposits
- Synthetic Products
- Synthetic Accounts
- Synthetic Activities

Data Source:

```text
Local JSON
or
In-Memory Collections
```

No real customer information.

---

# Scope Exclusions

Exclude:

- Authentication
- Real Banking Access
- Backend Services
- Payments
- Transfers
- Investments
- Loans
- Credit Cards
- Production Deposit Creation
- Financial Advice

---

# Pages

## Deposit Hub

### Controls

```text
SfTabView
SfListView
SfExpander
SfSegmentedControl
```

### Tabs

1. My Deposits
2. Explore Products

---

## My Deposits

Deposit Bands contain:

```text
Deposit Name
Deposit Type
Masked Reference
Balance
Interest Rate
Maturity Date
Status
Expansion Indicator
```

Only one deposit may remain expanded.

Use SfExpander.

---

## Explore Products

Use product bands.

Collapsed Product

```text
Product Name
Description
Interest Rate
Minimum Amount
Tenure
```

Expanded Product

```text
Rate Range
Liquidity
Withdrawal Terms
Contribution Pattern
```

Action Area

```text
Compare Products
Open Deposit
```

---

## Open New Deposit

### Controls

```text
SfSegmentedControl
SfRadioButton
SfStepProgressBar
```

### Flow

```text
Choose Type
→ Select Product
→ Continue
```

---

## Deposit Planner

### Controls

```text
SfDataForm
SfComboBox
SfNumericEntry
SfSlider
SfDatePicker
```

Field Groups

```text
Deposit Information
Funding Information
Amount Configuration
Tenure Configuration
```

---

## Review & Create

Desktop:

```text
SfPopup
```

Mobile:

```text
SfBottomSheet
```

Show:

```text
Deposit Type
Product Name
Principal
Interest
Maturity Value
Terms Confirmation
```

---

## Deposit Created

Show:

```text
Success Icon
Masked Deposit Reference
Opening Amount
Interest Rate
Maturity Date
```

Actions

```text
View My Deposits
Open Another Deposit
```

---

## Settings

### Controls

```text
SfSegmentedControl
SfSwitch
```

Settings

```text
Theme
Balance Masking
Reduced Motion
```

Persist settings locally.

---

# Validation Rules

## Product Selection

- Exactly one product required
- Comparison requires 2-3 products
- Comparison only within the same category

## Planner

- Funding account required
- Amount required
- Amount must satisfy product limits
- Amount must not exceed available balance
- Start date cannot be before current date

## Review

- All fields valid
- Terms accepted

Create action remains disabled until valid.

---

# Deposit Calculation Rules

Fixed Deposit

```text
Interest =
Principal × Rate × Years

Maturity =
Principal + Interest
```

Recurring Deposit

```text
Contribution Total =
Monthly Contribution × Months

Maturity =
Contribution Total + Interest
```

Use deterministic calculations only.

---

# Accessibility

Requirements

- Keyboard Navigation
- Focus Visibility
- WCAG Contrast
- Screen Reader Support
- Text Scaling
- Reduced Motion Support
- 44px Minimum Touch Areas

---

# Motion System

| Action | Duration |
|------------|------------|
| Tab Switch | 180ms |
| Deposit Expansion | 220ms |
| Product Expansion | 200ms |
| Popup | 200ms |
| Chart Update | 300ms |

Avoid:

- Bounce
- Rotation
- Continuous Animation
- Parallax

---

# Responsive Behavior

## Desktop

- Full-width workspace
- Two-column planner
- Centered popups

## Mobile

- Single-column layout
- Bottom sheets
- Sticky actions
- Floating primary action

---

# Architecture

## Models

```text
DepositProduct
ExistingDeposit
DepositPlan
FundingAccount
DepositActivity
DepositProjection
ClosureEstimate
CustomerProfile
AppSettings
DepositSession
```

## ViewModels

```text
DepositHubViewModel
OpenDepositViewModel
DepositPlannerViewModel
DepositManagementViewModel
SettingsViewModel
```

## Services

```text
DepositDataService
DepositCalculationService
DepositValidationService
DepositSessionService
NavigationService
```

---

# Project Structure

```text
Models
Services
ViewModels
Views

Resources
 ├─ Styles
 ├─ Themes
 ├─ Fonts
 ├─ Icons
 └─ Images

Data
 ├─ Deposits.json
 ├─ Products.json
 └─ Activities.json
```

---

# AI Implementation Rules

1. Follow MVVM architecture.
2. No business logic in code-behind.
3. Use Syncfusion controls as specified.
4. Implement ResourceDictionary-based theming.
5. Create LightTheme.xaml and DarkTheme.xaml.
6. Use banking-band layouts instead of card-heavy layouts.
7. Support desktop and mobile responsive layouts.
8. Follow spacing, typography, and color tokens exactly.
9. Maintain accessibility requirements.
10. Preserve design consistency across all pages.
11. Prioritize banking clarity over visual experimentation.
12. Analyze the Stitch design and use it as the authoritative UI reference before implementing any screen.
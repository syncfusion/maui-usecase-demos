# Deposit Connect

A local-only .NET MAUI banking sample. A customer reviews existing deposits, explores and compares deposit products, configures a deposit plan, reviews the projected maturity, and creates a synthetic deposit. It uses Syncfusion .NET MAUI controls, MVVM, and `ResourceDictionary` theming with light and dark themes.

## Overview

Deposit Connect is a demonstration of a deposit-opening workflow. Everything runs on synthetic data inside the app. No account, payment or real banking service is involved.

## Features

- **My Deposits**: Savings, Fixed and Recurring deposits in a ledger. Expand one deposit at a time to see its details and its three most recent activities.
- **Deposit actions**: View Activity (date range and activity type filters), Rename Deposit (40 characters, live counter), and Close Account or Request Early Closure with an acknowledgment. Closure is simulated.
- **Explore Products**: Fixed and Recurring products, selection with checkboxes (up to three, one category at a time), and product details.
- **Open New Deposit**: Choose a product, then configure the deposit (name, funding account, amount or monthly contribution, tenure, start date) with a live certificate preview, a review step, and creation of the deposit in memory.
- **Calculations**: Indian-standard quarterly compounding for Fixed and Recurring deposits, with early-closure estimates.
- **Theme and masking**: Light or Dark theme (applied without restart, Light by default) and balance masking, both set from the command bar. Reduced motion follows the operating system preference. There is no Settings or Profile page.
- **Responsive layout**: Desktop command bar at 768 dp and wider; a mobile top bar and a floating "+" action below 768 dp.

## AI Workflow

This sample does not use AI. The workflow is deterministic: the calculation service computes the projections and the validation service checks each input. No model, prompt or external AI service is called.

## Getting Started

1. Open `DepositConnect/DepositConnect.slnx` in Visual Studio 2022 or later, or in a shell with the .NET 10 SDK and the .NET MAUI workload.
2. Optional: set the `SYNCFUSION_LICENSE_KEY` environment variable to your Syncfusion license key. Without it the app runs with the Syncfusion trial behaviour.
3. Choose a target framework (`net10.0-android`, `net10.0-ios`, `net10.0-maccatalyst` or `net10.0-windows10.0.19041.0`) and run.

The sample loads its seed data from `Data/*.json`, which are embedded in the app. Fixed "today" is 01 Dec 2026 (`DemoTimeProvider`) so the figures are deterministic.

## Screenshots

Screenshots are not included yet. They have to be captured on a device or emulator. Capture these, in light and dark themes, at about 1280 dp wide (desktop) and 390 dp wide (mobile): My Deposits with one deposit expanded, Explore Products with the comparison, the Deposit Planner with the certificate preview, Review & Create, Deposit Created, and Settings. Save them in `docs/screenshots/` and link them here. The remaining device checks are listed in `design/design-validation.md`.

## Requirements

- .NET 10 SDK with the .NET MAUI workload
- Syncfusion .NET MAUI packages (`Version="*"`)
- Android SDK and JDK for Android builds; Xcode for iOS and Mac Catalyst; Windows App SDK for Windows
- Optional: `SYNCFUSION_LICENSE_KEY`

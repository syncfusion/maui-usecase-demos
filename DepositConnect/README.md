# Deposit Connect

A local-only .NET MAUI banking sample built with Syncfusion .NET MAUI controls, MVVM, and `ResourceDictionary` theming.

## Overview

Deposit Connect demonstrates a structured deposit management and opening workflow:

- **My Deposits**: View active Savings, Fixed, and Recurring deposits in a connected ledger, expand any deposit for details and recent activity, rename deposits, or simulate closure.
- **Explore Products**: Browse Fixed and Recurring deposit products, compare up to 3 products side by side, and launch the deposit setup flow.
- **Open New Deposit**: Choose a product, configure principal or monthly contribution with live Indian-standard quarterly compounding projections, review terms, and create a synthetic deposit in memory.
- **Settings & Profile**: Switch between Light, Dark, and System themes, mask deposit balances, toggle reduced motion, and view synthetic customer summary counts.

## Requirements

- .NET 10 SDK (`net10.0-android`, `net10.0-ios`, `net10.0-maccatalyst`, `net10.0-windows10.0.19041.0`)
- Syncfusion .NET MAUI packages (`Version="*"`)
- Optional `SYNCFUSION_LICENSE_KEY` environment variable for Syncfusion license registration
- Synthetic local data only (`Data/*.json`); no network calls or real banking operations

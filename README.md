# ExpenseTracker

ExpenseTracker is a local desktop expense-recording application built with an ASP.NET Core Web API, Windows Forms, Dapper, and SQL Server LocalDB.

The application provides a reusable item catalog, transactional expense recording, historical item snapshots, Budget Account management, account activity tracking, regional display formatting, and a responsive desktop dashboard.

## Project Goals

ExpenseTracker is designed as a focused learning project for practicing:

- C# and .NET application development
- ASP.NET Core Web API design
- Windows Forms desktop development
- Dependency injection and service lifetimes
- Feature-first project organization
- Dapper-based SQL persistence
- Database transactions and historical records
- API integration testing
- Responsive desktop layouts
- Clear separation between backend authority and frontend presentation

The project intentionally favors concrete classes, explicit ownership, and small focused workflows over speculative abstractions.

## Current Features

### Item Management

- Create reusable catalog items
- Retrieve all items or one item by ID
- Search items locally by name, code, or brand
- Partially update items through `PATCH`
- Delete items while preserving historical expense details
- Prevent duplicate items by the combination of name, code, and brand
- Format unit prices according to the selected display region

### Expense Recording

- Record expenses containing one or more catalog items
- Require an expense title and allow optional notes
- Accept quantities with up to three decimal places
- Combine repeated item IDs into one normalized expense line
- Calculate line totals and the final expense total in the API
- Generate expense timestamps in UTC through SQL Server
- Return the complete API-confirmed expense after creation
- Display a dedicated successful-recording result view
- Optionally pay an expense from an Open Budget Account
- Preview the available balance, expense total, and balance after payment

### Historical Expense Data

Each Expense Item stores a historical snapshot of:

- Item name
- Item code
- Brand
- Quantity
- Unit price
- Line total

Deleting a source Item sets the historical `ItemId` reference to `null` while retaining the snapshot. Existing Expense history therefore remains readable even when the original catalog Item no longer exists.

### Budget Accounts

- Create accounts with a name, optional description, and opening balance
- View responsive account cards with balance, status, description, and last update
- Edit account details, balance, and status
- Delete accounts while preserving existing Expense records
- Review Account Opened, Expense, and Balance Change activity
- Support positive, zero, and negative balances
- Use Open, Archived, and Settled account statuses

Only Open accounts can pay an expense. Open and Archived accounts can be updated, while Settled accounts cannot be changed. Expenses may reduce an account below zero.

Budget activity follows this invariant:

```text
BalanceBefore + Amount = BalanceAfter
```

Increases are positive. Expense deductions and other decreases are negative.

### Home Dashboard

- Display the total number of recorded expenses
- Display the total recorded cost
- Calculate and display the average expense
- Display the current regional preset
- Display the five most recent expenses
- Display current Budget Account balances and statuses
- Refresh dashboard information manually
- Reformat displayed money and dates when regional settings change
- Adapt summary cards and activity panels to the available width

### Regional Display Settings

The Windows Forms client supports regional display presets for:

- Philippines
- United States
- Germany
- France
- United Kingdom
- China
- Japan
- India
- United Arab Emirates
- Hong Kong
- Vietnam
- South Korea
- Russia

A preset controls currency formatting, date and time formatting, and Windows time-zone conversion. The API continues to store authoritative decimal values and UTC timestamps.

Regional settings are currently session-only. Local persistence is planned but not yet implemented.

### Validation and Error Handling

- Validate Item, Expense, and Budget Account requests with FluentValidation
- Reject unknown JSON properties globally
- Return client-safe error responses
- Require enums to use string values in JSON
- Convert known application failures into appropriate HTTP status codes
- Return standardized `ProblemDetails` responses
- Log unexpected errors without exposing internal details
- Parse validation errors and API errors in WinForms
- Display reusable error dialogs in the desktop client

## Technology Stack

- C# and .NET 10
- ASP.NET Core Web API
- Windows Forms
- Microsoft Generic Host
- Microsoft dependency injection
- Dapper
- FluentValidation
- Microsoft SQL Server LocalDB
- SQL Server Database Project
- xUnit v3
- `WebApplicationFactory` API integration tests

## Architecture Overview

```text
Windows Forms Client
        |
        | HTTPS and JSON
        v
ASP.NET Core Web API
        |
        | Services and repositories
        v
Dapper and SQL Server LocalDB
```

The Windows Forms application never connects directly to the database. All business operations pass through the API.

The API remains authoritative for:

- Validation and duplicate detection
- Quantity normalization
- Item snapshot creation
- Line-total and Expense-total calculation
- Budget Account status rules
- Balance updates and activity creation
- UTC timestamps
- Transaction boundaries
- Persistence

The Windows Forms client owns user interaction, local searching, responsive presentation, regional formatting, temporary estimates, balance previews, and session-only display settings.

## Solution Structure

```text
ExpenseTracker.slnx
├── ExpenseTracker.Api/
│   ├── Features/
│   │   ├── Items/
│   │   ├── Expenses/
│   │   │   ├── Entries/
│   │   │   └── Items/
│   │   └── Budget/
│   │       ├── Accounts/
│   │       └── Logs/
│   ├── Infrastructure/
│   │   ├── Database/
│   │   ├── Errors/
│   │   └── Routing/
│   ├── ExpenseTracker.Api.http
│   └── Program.cs
├── ExpenseTracker.Api.Tests/
│   ├── Features/
│   │   ├── Items/
│   │   ├── Expenses/
│   │   └── Budget/
│   └── Infrastructure/
├── ExpenseTracker.Database/
│   └── Tables/
│       ├── Items.sql
│       ├── ExpenseEntries.sql
│       ├── ExpenseItems.sql
│       ├── BudgetAccounts.sql
│       └── BudgetAccountLogs.sql
└── ExpenseTracker.WinForms/
    ├── Features/
    │   ├── Home/
    │   ├── Items/
    │   ├── Expenses/
    │   ├── Budget/
    │   └── Settings/
    ├── Infrastructure/
    │   ├── Dialogs/
    │   ├── Http/
    │   └── Presentation/
    ├── Shell/
    ├── Program.cs
    └── appsettings.json
```

## Feature Ownership

The solution uses feature-first organization. Business capabilities are grouped by ownership rather than by global technical layers.

### API Ownership

`Features/Items` owns the reusable Item catalog.

`Features/Expenses` is the parent Expense feature:

- `Entries` owns persisted Expense Entry information and summary retrieval.
- `Items` owns historical item lines belonging to an Expense.
- `ExpenseService` coordinates Items, Entries, Expense Items, and optional budget-funded recording.

`Features/Budget` is the parent Budget feature:

- `Accounts` owns account data and account status rules.
- `Logs` owns account activity records.
- `BudgetService` coordinates account and activity workflows and their transaction boundaries.

### WinForms Ownership

Each main page is a complete `UserControl` hosted by `MainForm`:

- `HomeView`
- `ItemsView`
- `ExpensesView`
- `BudgetsView`
- `SettingsView`

The Home dashboard is divided into `ExpenseSummaryPanel`, `RecentExpensesPanel`, and `BudgetAccountsPanel`. WinForms owns copied transport models and does not reference the API project.

## API Endpoints

All controllers are mapped under:

```text
/api/v1
```

### Items

```text
GET     /api/v1/items
GET     /api/v1/items/{itemId}
POST    /api/v1/items
PATCH   /api/v1/items/{itemId}
DELETE  /api/v1/items/{itemId}
```

### Expenses

```text
GET     /api/v1/expenses
GET     /api/v1/expenses/{expenseEntryId}
POST    /api/v1/expenses
GET     /api/v1/expenses/entries/summary
```

`POST /api/v1/expenses` accepts an optional `budgetAccountId`. When an Open account is used, the immediate response includes `BudgetExpenseResult` with the updated account and created activity. Expense GET operations intentionally return `BudgetExpenseResult` as `null`.

### Budget Accounts

```text
GET     /api/v1/budget/accounts
GET     /api/v1/budget/accounts/{budgetAccountId}
POST    /api/v1/budget/accounts
PATCH   /api/v1/budget/accounts/{budgetAccountId}
DELETE  /api/v1/budget/accounts/{budgetAccountId}
```

### Budget Account Activity

```text
GET     /api/v1/budget/logs
GET     /api/v1/budget/logs/accounts/{budgetAccountId}
GET     /api/v1/budget/logs/expense-entries/{expenseEntryId}
```

## Database Design

The application uses SQL Server LocalDB:

```text
(localdb)\MSSQLLocalDB
```

Development and testing use separate databases:

```text
ExpenseTracker
ExpenseTracker.Tests
```

The schema contains five tables:

- `Items`
- `ExpenseEntries`
- `ExpenseItems`
- `BudgetAccounts`
- `BudgetAccountLogs`

<hr>

```mermaid
erDiagram
    ITEMS ||--o{ EXPENSE_ITEMS : "referenced by"
    EXPENSE_ENTRIES ||--|{ EXPENSE_ITEMS : contains
    BUDGET_ACCOUNTS ||--o{ BUDGET_ACCOUNT_LOGS : records
    EXPENSE_ENTRIES o|--o| BUDGET_ACCOUNT_LOGS : "may reference"

    ITEMS {
        int ItemId PK
        nvarchar Name
        nvarchar Code
        nvarchar Brand
        decimal UnitPrice
    }

    EXPENSE_ENTRIES {
        int ExpenseEntryId PK
        nvarchar Title
        datetime ExpenseDateTime
        decimal TotalCost
        nvarchar Notes
    }

    EXPENSE_ITEMS {
        int ExpenseItemId PK
        int ExpenseEntryId FK
        int ItemId FK "nullable"
        decimal Quantity
        decimal UnitPriceSnapshot
        decimal LineTotal
    }

    BUDGET_ACCOUNTS {
        int BudgetAccountId PK
        nvarchar Name
        decimal Balance
        varchar Status
    }

    BUDGET_ACCOUNT_LOGS {
        int BudgetAccountLogId PK
        int BudgetAccountId FK
        int ExpenseEntryId FK "nullable"
        decimal Amount
        decimal BalanceBefore
        decimal BalanceAfter
        varchar LogType
    }
```

Deletion behavior:

- Deleting an Expense Entry cascades to its Expense Items.
- Deleting a source Item sets `ExpenseItems.ItemId` to `null`.
- Deleting an Expense Entry sets `BudgetAccountLogs.ExpenseEntryId` to `null`.
- Deleting a Budget Account cascades to its activity records.
- Deleting a Budget Account does not delete existing Expenses.

## Database Infrastructure

Database access is organized around:

- `SqlConnectionFactory`, which creates SQL Server connections
- `UnitOfWork`, which owns the scoped connection and active transaction
- `TransactionManager`, which coordinates transaction startup, commit, rollback, and cleanup
- `DatabaseExecutor`, which reuses the active transaction or creates a temporary connection

Repository methods use Dapper `CommandDefinition` objects and propagate cancellation tokens.

Expense creation executes inside one transaction:

1. Normalize repeated Item IDs.
2. Retrieve and verify all source Items.
3. Calculate line totals and the final total.
4. Create the Expense Entry.
5. Create historical Expense Item snapshots.
6. If selected, verify the Budget Account is Open.
7. Deduct the final API-calculated total and create Expense activity.
8. Commit only when the complete operation succeeds.

Creating a Budget Account and its Account Opened activity is atomic. Updating an account and recording a required Balance Change is also atomic.

## Windows Forms Client

The desktop application uses the .NET Generic Host and dependency injection. `Program.cs` registers the named API `HttpClient`, API clients, display services, Home panels, feature views, and `MainForm`.

The API base address is read from:

```text
ExpenseTracker.WinForms/appsettings.json
```

It must remain absolute and include a trailing slash:

```text
https://localhost:7120/api/v1/
```

The desktop shell provides Home, Items, Expenses, Budgets, and Settings pages.

## Testing

The automated suite contains validator unit tests and API integration tests using `WebApplicationFactory`. Integration tests exercise the request pipeline, controllers, services, repositories, Dapper, transactions, and the isolated LocalDB test database.

Coverage includes:

- Item CRUD, duplicate detection, and validation
- Expense validation, creation, retrieval, ordering, and summaries
- Quantity normalization, rounding, and historical snapshots
- Strict JSON property and enum handling
- Budget Account CRUD, validation, statuses, and activity
- Positive, zero, and negative balances
- Budget-funded Expenses and negative resulting balances
- Missing, Archived, and Settled account rollback
- Immediate POST budget results versus later GET retrieval

Latest verified result:

```text
138 passed
0 failed
0 skipped
0 errors
```

Successful Expense tests leave immutable Expense records in `ExpenseTracker.Tests`. Source Items are cleaned up, which sets historical `ItemId` references to `null`. Delete and republish the test database when a clean data set is needed.

## Running the Application

### Prerequisites

- Windows
- Visual Studio with .NET desktop and ASP.NET workloads
- .NET 10 SDK
- SQL Server LocalDB
- SQL Server Database Project tooling

### Publish the databases

Publish `ExpenseTracker.Database` to:

```text
Server:   (localdb)\MSSQLLocalDB
Database: ExpenseTracker
```

Publish the same schema for integration tests:

```text
Server:   (localdb)\MSSQLLocalDB
Database: ExpenseTracker.Tests
```

Publish profiles are ignored by Git, so create or select a local profile in Visual Studio.

### Start the API

1. Open `ExpenseTracker.slnx` in Visual Studio.
2. Start `ExpenseTracker.Api` with the HTTPS launch profile.
3. Confirm that the API is available at `https://localhost:7120`.
4. Use `ExpenseTracker.Api/ExpenseTracker.Api.http` for manual endpoint verification.

### Start WinForms

1. Keep `ExpenseTracker.Api` running.
2. Confirm that `ExpenseTracker.WinForms/appsettings.json` points to `https://localhost:7120/api/v1/`.
3. Start `ExpenseTracker.WinForms`.

### Run automated tests

1. Publish the current schema to `ExpenseTracker.Tests`.
2. Run the tests through Visual Studio Test Explorer or execute:

```powershell
dotnet test ExpenseTracker.Api.Tests/ExpenseTracker.Api.Tests.csproj
```

## Current Status

Implemented:

- Database and transaction infrastructure
- Item backend and WinForms management
- Transactional Expense recording
- Historical Expense Item snapshots
- Expense summaries and recent activity
- Budget Account backend and WinForms management
- Budget Account activity history
- Optional budget-funded Expense recording
- Immediate Paid From confirmation
- Global API error handling
- Validator and integration tests
- Session-only regional display settings
- Responsive Home, Expenses, and Budgets views

Planned next:

1. Add local persistence for regional display settings.

## Scope

ExpenseTracker is intentionally a small local learning project. It is not intended to be a cloud-hosted, multi-tenant, banking, payroll, tax, or full accounting system.

Budget Accounts provide practical fund allocation and expense-tracking behavior without attempting to implement general-ledger accounting or enterprise financial controls.

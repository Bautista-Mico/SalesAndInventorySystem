# SalesAndInventorySystem

A C# WinForms sales-and-inventory system (POS, catalogue, stock ledger, receipts and
reports) that runs entirely on **SQLite** — no SQL Server install, no LocalDB, no
stored procedures, no `CREATE DATABASE` step. The database file is created
automatically the first time the app starts.

---

## Requirements

* [.NET SDK 10.0](https://dotnet.microsoft.com/download/dotnet/10.0) (the solution targets `net10.0` / `net10.0-windows`)

That is all — `Microsoft.Data.Sqlite` ships the native SQLite engine with the app.

---

## Build and run

```powershell
dotnet build SalesAndInventorySystem.slnx
dotnet run --project SalesAndInventorySystem/UI.csproj
```

Or open `SalesAndInventorySystem.slnx` in Visual Studio and start
**SalesAndInventorySystem**.

---

## Where the database lives

By default the database is a single file in the current user's profile:

```
%LOCALAPPDATA%\SalesInventory\SalesInventory.db
```

Nothing is written under `Program Files` or the app folder, so several users on the
same machine each get their own database.

### Overriding the location

Checked in this order — the first one that exists wins:

1. **`SALESINV_CONNSTR` environment variable** — a full SQLite connection string, e.g.

   ```powershell
   $env:SALESINV_CONNSTR = "Data Source=C:\Data\demo.db"
   ```

2. **`dbconfig.json` next to the `.exe`** — the `ConnectionString` value may be a full
   connection string *or* a bare file path (absolute, or relative to the `.exe`).
   `%VAR%` style environment references are expanded.

   ```json
   {
     "ConnectionString": "%LOCALAPPDATA%/SalesInventory/SalesInventory.db"
   }
   ```

3. **The default** `%LOCALAPPDATA%\SalesInventory\SalesInventory.db`.

Delete the `.db` file to reset the system; it is rebuilt and re-seeded on the next run.

---

## First-run setup

`DbSetup.EnsureDatabase()` runs on every start and is idempotent. It executes the
scripts of the `DB` project in order, which are copied next to the `.exe by the UI
project:

| Folder        | Contents                                              |
|---------------|-------------------------------------------------------|
| `DB/Table`    | 11 tables (`01_Users` … `11_SuspendedTransactions`)   |
| `DB/View`     | `vwProductInventory`, `vwSaleSummary`, `vwStockLedger`|
| `DB/PostScript`| categories, suppliers and product seed data          |

`DB/StoredProc/` no longer exists — see below.

### Demo accounts

Seeded only when the user table is empty (change these passwords):

| Username     | Password      | Role            |
|--------------|---------------|-----------------|
| `admin`      | `Admin@1234`  | Administrator   |
| `manager`    | `Manager@1234`| Store Manager   |
| `cashier`    | `Cashier@1234`| Cashier         |
| `inventory`  | `Inventory@1234` | Inventory Staff |

---

## How the SQL Server → SQLite conversion works

Repositories still call `Db.Query("dbo.spSomething", …)` exactly as they did in the
SQL Server version — **no repository, controller or form was rewritten**. The name is
resolved by a small dispatcher:

* **`BusinessLogic/Repository/Procs.cs`** holds the SQLite equivalent of all 40
  procedures.
  * **33** are plain SQLite text in the `Scripts` table (searches, lists, inserts,
    the nine reports, …).
  * **7** are C# methods, because SQLite has no `RAISE`/`THROW`, no `OUTPUT`
    parameters and no table-valued parameters: `spSaleComplete`, `spSaleVoid`,
    `spStockAdjust`, `spProductSave`, `spProductDelete`, `spSupplierSave`,
    `spUserSave`.
* **`BusinessLogic/Repository/Db.cs`** is the thin ADO.NET helper: connection
  lifetime, parameter normalisation and typed column reads.

### Notable differences from the SQL Server version

| SQL Server                                   | This version                                                  |
|----------------------------------------------|---------------------------------------------------------------|
| `SELECT TOP n`                               | `LIMIT n`                                                     |
| `ISNULL(a, b)`                               | `COALESCE(a, b)`                                              |
| `DATEADD(DAY, 1, @To)`                       | `datetime(@To, '+1 day')`                                     |
| `CAST(x AS DATE)` (returns an integer here)  | `date(x)`                                                     |
| `SYSDATETIME()`                              | `datetime('now','localtime')`                                 |
| `RAISEERROR` / `THROW`                       | `BusinessRuleException` thrown from the C# procedure          |
| `OUTPUT` parameters / `SCOPE_IDENTITY()`     | the procedure returns a one-row result set                    |
| table-valued parameter for the cart          | a `DataTable` passed as `@Items`                              |
| `DATETIME2` columns                          | `TEXT` in `'yyyy-MM-dd HH:mm:ss'` form (sorts and compares correctly) |
| `DECIMAL(18,2)` columns                      | `REAL`, rounded to 2 dp whenever a value is read              |
| sequences / TVP types                        | `INTEGER PRIMARY KEY AUTOINCREMENT`; the `00_SequencesAndTypes.sql` script was dropped |
| `SET XACT_ABORT` + explicit transactions      | `Procs.Run` wraps every call in a transaction unless the caller already owns one |

`StockRepository.AdjustBatch` opens its own connection and transaction and passes it
down, so `spStockAdjust` deliberately issues no `BEGIN`/`COMMIT` (a nested `BEGIN`
is an error in SQLite).

### Fixed along the way

* `spProductSave` never actually existed in the SQL Server project — the file
  `DB/StoredProc/spProductSave.sql` contained a *second* copy of `spProductDelete`.
  The procedure is now implemented properly (insert/update with SKU uniqueness,
  audit row and an `Initial Stock` / `Discrepancy Adjustment` ledger entry).

---

## Project layout

```
SalesAndInventorySystem.slnx
├── Model/                      # POCOs: Product, Sale, User, StockLine, …
├── BusinessLogic/
│   ├── Controller/             # Auth, Pricing, Payment, Receipt, Report, …
│   └── Repository/             # Db.cs, Procs.cs, *Repository.cs, DbSetupRepository.cs
├── DB/                         # SQLite schema + seed scripts (copied next to the .exe)
├── UI/                         # dbconfig.json used by the app
└── SalesAndInventorySystem/    # the WinForms executable
```

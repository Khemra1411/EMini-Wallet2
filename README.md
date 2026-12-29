# PayPocket · EMini-Wallet

PayPocket is a Windows Forms wallet simulator written in C# with .NET 10 and SQL Server. It persists balances and transactions in SQL Server. Deposits, withdrawals and cards are simulated. Use fictional data.

## Run locally

1. Use Windows with the .NET 10 SDK and access to a development SQL Server instance.
2. Restore an existing Mini_Ewallet database with the base tables below. [WalletSchema.sql](WalletSchema.sql) upgrades an existing schema. It cannot create the database from scratch. Review and apply it to the development database if the wallet and card columns are missing.
3. [Database.cs](EMini-Wallet/Database.cs) defaults to the original desktop's SQL Express instance with Windows authentication. For another server, set the connection string in the same PowerShell window before launching the app. Both the app and the checks use this setting.

```powershell
$env:EMINI_WALLET_CONNECTION_STRING = 'Server=.\SQLEXPRESS;Database=Mini_Ewallet;Integrated Security=True;Encrypt=True;TrustServerCertificate=True'
dotnet build EMini-Wallet.slnx
dotnet run --project EMini-Wallet
```

The example trusts the local development server certificate. Keep credentials out of source control. If using Visual Studio, open the solution and start EMini-Wallet. A running Visual Studio instance will not inherit a variable set later in a terminal.

## Follow one transfer through the code

1. [Program.cs](EMini-Wallet/Program.cs) starts [Navigation](EMini-Wallet/Navigation.cs), an ApplicationContext. It creates Login, connects event handlers through IPage.Connect and keeps the signed-in WalletStore across page changes. Opening Dashboard directly skips that setup.
2. Registration creates a user and a USD wallet together. A successful login returns a store tied to the account. Logout clears it. PINs use a random salt and PBKDF2. A PIN is a string so leading zeros survive.
3. From Dashboard or My Wallet, opening Send goes through [WalletUI.ActionDialog](EMini-Wallet/WalletUI.cs). Configure fills the selector and returns an action. Only confirming the dialog runs that action. The selected wallet ID identifies the source.
4. [WalletStore.Move and Post](EMini-Wallet/WalletStore.cs) validate the amount, ownership, active status and destination. Use the exact wallet number if an email or phone matches multiple wallets in the same currency. USD and KHR stay separate.
5. One SQL transaction writes a transaction reference, updates balances and records signed wallet entries. The source update checks available funds. An exception before completion rolls back the operation. The initiating session queues a notification after the write returns.
6. [History](EMini-Wallet/History.cs) derives signed amounts from the transaction's sender and receiver. It filters in memory and exports the displayed rows to CSV. [Dashboard](EMini-Wallet/Dashboard.cs) filters by currency and groups activity by local date.

**Example** — Alice deposits $125.25, sends Bob $25.25 and withdraws $10. Alice ends with $90 and Bob has $25.25. The transfer has one reference and two wallet entries, −$25.25 and +$25.25. Deposits and withdrawals have one entry each. A transfer between two wallets owned by Alice appears twice in her history because each wallet has its own side.

## Transaction receipts

After a deposit, withdrawal, transfer or wallet opening deposit, PayPocket shows a simulated receipt. Choose **Copy ID** to copy its reference or **Save PNG** to save a local image in the current theme. The image includes the wallet name and transaction note.

In **History**, select a row and choose **View receipt**, double-click the row or press Enter. Pending and failed transactions open as **View details**. For transfers between your own wallets, select the outgoing or incoming row to see that wallet's side.

## Close a card or delete a wallet

On **Card**, choose **Close card** and check the label and last four digits before confirming. Closing an active or frozen card is permanent. The linked wallet keeps its balance. Use **Freeze card** for a temporary pause.

On **My Wallet**, choose **Delete wallet** and check the wallet number. Transfer or withdraw the full balance, close any linked cards and wait for pending transactions to finish. Keep at least one active wallet. If you delete the main wallet, the oldest remaining wallet takes its place.

Both actions preserve the database records. Closed cards cannot be used again. Deleted wallets no longer accept transfers, and their transactions remain available in **History** under the filter marked **(deleted)**.

## Database and data structures

| Table | Responsibility |
| --- | --- |
| users | Account identity, status and PIN hash |
| wallets | Owner, wallet number, currency and current balance |
| transactions | Reference, sender, receiver, amount, type, time and status |
| wallet_entries | Signed change per affected wallet |
| payment_methods | Linked demo cards, last four digits, expiry and settings |

| Structure | Where to find it | Why it fits |
| --- | --- | --- |
| List<T> | MyWalletFrm, History, CardFrm | Ordered display and constant-time indexed access. Filtering scans the list in O(n). |
| Queue<ActivityRow> | WalletStore and WalletUI | Receipts appear in FIFO order. Enqueue is amortized O(1) and dequeue is O(1). The queue is session-only. History retains the transactions. |
| Dictionary<int, Wallet> | CardFrm | Build the index once in O(w) and look up each card's wallet in O(1) on average. Total expected work is O(w + c) for w wallets and c cards. |
| LINQ ToLookup | Dashboard | Group posted activity by date once, then read the seven chart days. |
| Records and SequenceEqual | WalletStore and page refresh methods | Value comparisons let pages skip rebuilding unchanged lists. Comparison still takes O(n) in the worst case. |

The SQL tables outlive the app. Lists, indexes and notifications are in memory. Designer files describe controls, while partial classes can split the behavior across files. For example, inspect both Send.cs and WalletUI.cs when changing transfers.

## Verify changes

Run the separate checks project on a development database from an interactive Windows desktop.

```powershell
dotnet run --project Checks
```

The checks open forms, create temporary accounts and exercise SQL writes inside rollback scopes. SQL identity counters may advance. A failed check prints its exception and returns exit code 1. Building the solution alone does not execute these tests.

For a demonstration, sign up two fictional users, copy the recipient wallet number, make the example transfer and compare both histories. Try an overdraft and verify that the balance stays unchanged. Add a KHR wallet and switch the dashboard currency. Issue a demo card, freeze it and check that it disappears from the available deposit methods.

## Limitations worth explaining

- The card's daily limit and online and international preferences are stored. There is no purchase authorization flow enforcing those settings. Card deposits check ownership, wallet linkage, active status and expiry.
- Monthly deposits count deposits only. The seven-day chart counts all positive entries as income and negative entries as spending. Moving money between your own wallets can increase both chart totals without changing your total balance.
- Dashboard and History load the user's full history synchronously. The refresh timer runs every 15 seconds on the active page. For larger histories, use SQL aggregates, paging and asynchronous loading.
- The desktop client connects directly to SQL Server. There is no login throttling in WalletStore. Keep this as a demo. A deployed service would need a separate authorization boundary, abuse controls and a full database provisioning process.

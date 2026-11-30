-- Held ("suspended") carts waiting to be resumed by a cashier.
CREATE TABLE IF NOT EXISTS SuspendedTransactions
(
    SuspendedId  INTEGER PRIMARY KEY AUTOINCREMENT,
    CashierId    INTEGER NOT NULL REFERENCES Users(UserId),
    CustomerType TEXT    NOT NULL,
    CustomerRef  TEXT    NULL,
    CartJson     TEXT    NOT NULL,
    CreatedAt    TEXT    NOT NULL DEFAULT (datetime('now','localtime'))
);

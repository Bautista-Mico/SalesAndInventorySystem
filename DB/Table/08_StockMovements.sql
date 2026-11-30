-- Append-only stock ledger. Rows are never updated or deleted; corrections are
-- new rows. Quantity is a signed change.
CREATE TABLE IF NOT EXISTS StockMovements
(
    MovementId INTEGER PRIMARY KEY AUTOINCREMENT,
    ProductId  INTEGER NOT NULL REFERENCES Products(ProductId),
    ActionType TEXT    NOT NULL,
    Quantity   INTEGER NOT NULL,
    QtyBefore  INTEGER NOT NULL,
    QtyAfter   INTEGER NOT NULL,
    Location   TEXT    NULL,
    Reference  TEXT    NULL,
    Reason     TEXT    NULL,
    UserId     INTEGER NULL REFERENCES Users(UserId),
    CreatedAt  TEXT    NOT NULL DEFAULT (datetime('now','localtime'))
);

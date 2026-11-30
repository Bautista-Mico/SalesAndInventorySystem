-- Generated receipts (originals and printed duplicates).
CREATE TABLE IF NOT EXISTS Receipts
(
    ReceiptId      INTEGER PRIMARY KEY AUTOINCREMENT,
    SaleId         INTEGER NOT NULL REFERENCES Sales(SaleId),
    InvoiceNo      TEXT    NOT NULL,
    OutputFormat   TEXT    NOT NULL,
    Destination    TEXT    NULL,
    TaxInfo        TEXT    NULL,
    Content        TEXT    NOT NULL,
    IsDuplicate    INTEGER NOT NULL DEFAULT 0 CONSTRAINT ck_Receipts_IsDuplicate CHECK (IsDuplicate IN (0,1)),
    DeliveryStatus TEXT    NOT NULL DEFAULT 'Generated',
    Note           TEXT    NULL,
    CreatedBy      INTEGER NOT NULL REFERENCES Users(UserId),
    CreatedAt      TEXT    NOT NULL DEFAULT (datetime('now','localtime'))
);

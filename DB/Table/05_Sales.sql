-- One row per completed (or voided) transaction.
CREATE TABLE IF NOT EXISTS Sales
(
    SaleId             INTEGER PRIMARY KEY AUTOINCREMENT,
    InvoiceNo          TEXT NOT NULL,
    SaleDate           TEXT NOT NULL DEFAULT (datetime('now','localtime')),
    CashierId          INTEGER NOT NULL REFERENCES Users(UserId),
    CustomerType       TEXT NOT NULL DEFAULT 'Walk-in',
    CustomerRef        TEXT NULL,
    Subtotal           REAL NOT NULL,
    DiscountPercent    REAL NOT NULL DEFAULT 0,
    DiscountAmount     REAL NOT NULL DEFAULT 0,
    VatAmount          REAL NOT NULL DEFAULT 0,
    TotalAmount        REAL NOT NULL,
    PaymentMode        TEXT NOT NULL,
    PaymentRef         TEXT NULL,
    CashTendered       REAL NULL,
    ChangeDue          REAL NULL,
    OverrideApprovedBy INTEGER NULL,
    Status             TEXT NOT NULL DEFAULT 'Paid' CONSTRAINT ck_Sales_Status CHECK (Status IN ('Paid','Voided')),
    VoidReason         TEXT NULL,
    VoidedBy           INTEGER NULL,
    VoidedAt           TEXT NULL,
    CONSTRAINT UQ_Sales_InvoiceNo UNIQUE (InvoiceNo)
);

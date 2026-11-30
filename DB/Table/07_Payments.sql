-- Payment attempts against a sale (card/wallet gateways and cash).
CREATE TABLE IF NOT EXISTS Payments
(
    PaymentId   INTEGER PRIMARY KEY AUTOINCREMENT,
    SaleId      INTEGER NOT NULL REFERENCES Sales(SaleId),
    PaymentMode TEXT    NOT NULL,
    Amount      REAL    NOT NULL,
    Reference   TEXT    NULL,
    Status      TEXT    NOT NULL DEFAULT 'Success' CONSTRAINT ck_Payments_Status CHECK (Status IN ('Pending','Success','Refunded')),
    CreatedAt   TEXT    NOT NULL DEFAULT (datetime('now','localtime'))
);

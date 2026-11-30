-- Frozen line items of a sale (snapshot of the product at time of sale).
CREATE TABLE IF NOT EXISTS SaleItems
(
    SaleItemId      INTEGER PRIMARY KEY AUTOINCREMENT,
    SaleId          INTEGER NOT NULL REFERENCES Sales(SaleId),
    ProductId       INTEGER NOT NULL REFERENCES Products(ProductId),
    SKU             TEXT    NOT NULL,
    ProductName     TEXT    NOT NULL,
    Quantity        INTEGER NOT NULL CONSTRAINT ck_SaleItems_Quantity CHECK (Quantity > 0),
    UnitPrice       REAL    NOT NULL,
    GrossAmount     REAL    NOT NULL,
    DiscountAmount  REAL    NOT NULL DEFAULT 0,
    LineTotal       REAL    NOT NULL,
    VatAmount       REAL    NOT NULL DEFAULT 0,
    PriceOverridden INTEGER NOT NULL DEFAULT 0 CONSTRAINT ck_SaleItems_PriceOverridden CHECK (PriceOverridden IN (0,1))
);

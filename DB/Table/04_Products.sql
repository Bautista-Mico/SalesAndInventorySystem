-- Product catalogue. QtyOnHand is the live on-hand balance; the append-only
-- history lives in StockMovements.
CREATE TABLE IF NOT EXISTS Products
(
    ProductId       INTEGER PRIMARY KEY AUTOINCREMENT,
    SKU             TEXT    NOT NULL,
    Name            TEXT    NOT NULL,
    Description     TEXT    NULL,
    Specification   TEXT    NULL,
    CategoryId      INTEGER NOT NULL REFERENCES Categories(CategoryId),
    SupplierId      INTEGER NULL     REFERENCES Suppliers(SupplierId),
    UnitOfMeasure   TEXT    NOT NULL DEFAULT 'Piece',
    UnitCost        REAL    NOT NULL DEFAULT 0 CONSTRAINT ck_Products_UnitCost CHECK (UnitCost >= 0),
    SellingPrice    REAL    NOT NULL CONSTRAINT ck_Products_SellingPrice CHECK (SellingPrice >= 0),
    TaxGroup        TEXT    NOT NULL DEFAULT 'VAT' CONSTRAINT ck_Products_TaxGroup CHECK (TaxGroup IN ('VAT','Exempt')),
    DiscountEligible INTEGER NOT NULL DEFAULT 0 CONSTRAINT ck_Products_DiscountEligible CHECK (DiscountEligible IN (0,1)),
    ImagePath       TEXT    NULL,
    StorageLocation TEXT    NULL,
    QtyOnHand       INTEGER NOT NULL DEFAULT 0 CONSTRAINT ck_Products_QtyOnHand CHECK (QtyOnHand >= 0),
    ReorderPoint    INTEGER NOT NULL DEFAULT 5 CONSTRAINT ck_Products_ReorderPoint CHECK (ReorderPoint > 0),
    IsActive        INTEGER NOT NULL DEFAULT 1 CONSTRAINT ck_Products_IsActive CHECK (IsActive IN (0,1)),
    CreatedAt       TEXT    NOT NULL DEFAULT (datetime('now','localtime')),
    UpdatedAt       TEXT    NULL,
    CONSTRAINT UQ_Products_SKU UNIQUE (SKU)
);

-- Suppliers. Seeded from PostScript/02_SeedSuppliers.sql.
CREATE TABLE IF NOT EXISTS Suppliers
(
    SupplierId  INTEGER PRIMARY KEY AUTOINCREMENT,
    Name        TEXT NOT NULL,
    ContactInfo TEXT NULL,
    CONSTRAINT UQ_Suppliers_Name UNIQUE (Name)
);

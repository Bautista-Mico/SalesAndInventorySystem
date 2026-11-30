-- Product categories. Seeded from PostScript/01_SeedCategories.sql.
CREATE TABLE IF NOT EXISTS Categories
(
    CategoryId INTEGER PRIMARY KEY AUTOINCREMENT,
    Name       TEXT    NOT NULL,
    CONSTRAINT UQ_Categories_Name UNIQUE (Name)
);

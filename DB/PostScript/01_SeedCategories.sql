-- Product categories. INSERT OR IGNORE relies on UQ_Categories_Name, so this
-- script is safe to run on every start.
INSERT OR IGNORE INTO Categories (Name) VALUES ('Textbooks');
INSERT OR IGNORE INTO Categories (Name) VALUES ('Uniforms');
INSERT OR IGNORE INTO Categories (Name) VALUES ('School Supplies');
INSERT OR IGNORE INTO Categories (Name) VALUES ('Office Supplies');
INSERT OR IGNORE INTO Categories (Name) VALUES ('School Merchandise');

INSERT OR IGNORE INTO Products (SKU, Name, Description, Specification, CategoryId, SupplierId, UnitOfMeasure, UnitCost, SellingPrice,
                     TaxGroup, DiscountEligible, StorageLocation, QtyOnHand, ReorderPoint)
WITH v(SKU, Name, Descr, Spec, Cat, Sup, Uom, Cost, Price, Tax, Disc, Loc, Qty, Reorder) AS (VALUES
 ('TXT-0001', 'Grade 7 English Textbook',    'Core English textbook',          'Edition 2026',        'Textbooks',         'Rex Book Supply',     'Piece', 320.00, 450.00, 'Exempt', 1, 'Warehouse A, Shelf B1', 40, 10),
 ('TXT-0002', 'Grade 7 Science Textbook',    'Core Science textbook',          'Edition 2026',        'Textbooks',         'Rex Book Supply',     'Piece', 340.00, 480.00, 'Exempt', 1, 'Warehouse A, Shelf B1', 35, 10),
 ('TXT-0003', 'Grade 8 Mathematics Textbook','Core Mathematics textbook',      'Edition 2026',        'Textbooks',         'Rex Book Supply',     'Piece', 330.00, 465.00, 'Exempt', 1, 'Warehouse A, Shelf B2', 8,  10),
 ('UNI-0001', 'Polo Shirt (Small)',          'School polo shirt',              'Size S, White',       'Uniforms',          'Uniform Hub Trading', 'Piece', 180.00, 285.00, 'VAT',    1, 'Warehouse A, Rack U1',  50, 15),
 ('UNI-0002', 'Polo Shirt (Medium)',         'School polo shirt',              'Size M, White',       'Uniforms',          'Uniform Hub Trading', 'Piece', 190.00, 295.00, 'VAT',    1, 'Warehouse A, Rack U1',  60, 15),
 ('UNI-0003', 'PE Jogging Pants (Large)',    'Physical education uniform',     'Size L, Navy',        'Uniforms',          'Uniform Hub Trading', 'Piece', 220.00, 340.00, 'VAT',    1, 'Warehouse A, Rack U2',  25, 10),
 ('SUP-0001', 'Notebook 80 Leaves',          'Ruled notebook',                 '80 leaves, Brand: Sunrise', 'School Supplies', 'Metro Office Depot', 'Piece', 18.00,  30.00,  'VAT',    0, 'Warehouse B, Shelf S1', 200, 50),
 ('SUP-0002', 'Ballpen Blue (Box of 12)',    'Ballpoint pens',                 '0.7mm, Blue',         'School Supplies',   'Metro Office Depot',  'Box',   60.00,  95.00,  'VAT',    0, 'Warehouse B, Shelf S2', 40, 10),
 ('SUP-0003', 'Pad Paper (Pack of 10)',      'Intermediate pad paper',         'Short, 80 sheets',    'School Supplies',   'Metro Office Depot',  'Pack',  70.00,  110.00, 'VAT',    0, 'Warehouse B, Shelf S2', 5,  12),
 ('OFF-0001', 'A4 Bond Paper (Ream)',        'Copy paper',                     'A4, 70gsm, 500 sheets', 'Office Supplies', 'Metro Office Depot',  'Pack',  220.00, 295.00, 'VAT',    0, 'Warehouse B, Shelf O1', 30, 10),
 ('MER-0001', 'School Logo Tote Bag',        'Canvas tote bag with school logo','Natural canvas',     'School Merchandise','Uniform Hub Trading', 'Piece', 90.00,  165.00, 'VAT',    1, 'Warehouse A, Shelf M1', 45, 10),
 ('MER-0002', 'School ID Lanyard',           'Printed ID lanyard',             'Blue, 20mm',          'School Merchandise','Uniform Hub Trading', 'Piece', 25.00,  50.00,  'VAT',    1, 'Warehouse A, Shelf M1', 120, 30)
)
SELECT v.SKU, v.Name, v.Descr, v.Spec, c.CategoryId, s.SupplierId, v.Uom, v.Cost, v.Price, v.Tax, v.Disc, v.Loc, v.Qty, v.Reorder
FROM v
JOIN Categories c ON c.Name = v.Cat
LEFT JOIN Suppliers s ON s.Name = v.Sup
WHERE NOT EXISTS (SELECT 1 FROM Products p WHERE p.SKU = v.SKU);

-- Opening ledger entry for any product that has no movement yet
INSERT OR IGNORE INTO StockMovements (ProductId, ActionType, Quantity, QtyBefore, QtyAfter, Location, Reference, Reason, UserId)
SELECT p.ProductId, 'Initial Stock', p.QtyOnHand, 0, p.QtyOnHand, p.StorageLocation, p.SKU, 'Seed data', NULL
FROM Products p
WHERE p.QtyOnHand > 0 AND NOT EXISTS (SELECT 1 FROM StockMovements m WHERE m.ProductId = p.ProductId);

-- Inventory projection used by product search/detail: joins category and
-- supplier names and derives the low-stock flag and inventory value.
CREATE VIEW IF NOT EXISTS vwProductInventory AS
SELECT p.ProductId, p.SKU, p.Name, p.Description, p.Specification,
       p.CategoryId, c.Name AS CategoryName,
       p.SupplierId, s.Name AS SupplierName,
       p.UnitOfMeasure, p.UnitCost, p.SellingPrice, p.TaxGroup, p.DiscountEligible,
       p.ImagePath, p.StorageLocation, p.QtyOnHand, p.ReorderPoint, p.IsActive,
       ROUND(p.QtyOnHand * p.UnitCost, 2) AS InventoryValue,
       CASE WHEN p.QtyOnHand <= p.ReorderPoint THEN 1 ELSE 0 END AS IsLowStock
FROM Products p
JOIN Categories c ON c.CategoryId = p.CategoryId
LEFT JOIN Suppliers s ON s.SupplierId = p.SupplierId;

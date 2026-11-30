-- Stock ledger with product name/SKU and the acting user's name.
CREATE VIEW IF NOT EXISTS vwStockLedger AS
SELECT m.MovementId, m.CreatedAt, m.ProductId, p.SKU, p.Name AS ProductName,
       m.ActionType, m.Quantity, m.QtyBefore, m.QtyAfter, m.Location, m.Reference, m.Reason,
       COALESCE(u.FullName, 'System') AS UserName
FROM StockMovements m
JOIN Products p ON p.ProductId = m.ProductId
LEFT JOIN Users u ON u.UserId = m.UserId;

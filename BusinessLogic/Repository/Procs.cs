using System.Data;
using System.Globalization;
using Microsoft.Data.Sqlite;
using SalesInventory.Model;

namespace SalesInventory.BusinessLogic.Repository;

/// <summary>
/// The SQLite stand-in for the SQL Server stored procedures this project used
/// to ship in the DB project.
///
/// Two kinds of definition live here:
///  - <see cref="Scripts"/> holds plain SQLite for the procedures that are a
///    single query or a straight insert/update;
///  - the handful of procedures that validated, branched or needed values back
///    from the database are implemented as C# methods, because SQLite has no
///    RAISE/THROW, no OUTPUT parameters and no table-valued parameters.
///
/// Repositories still call Db.Query("dbo.spSomething", ...) exactly as before.
/// </summary>
internal static class Procs
{
    // ---------------------------------------------------------------- dispatch

    public static DataTable Run(SqliteConnection con, SqliteTransaction tx, string proc, IReadOnlyDictionary<string, object> args)
    {
        var name = proc.StartsWith("dbo.", StringComparison.OrdinalIgnoreCase) ? proc.Substring(4) : proc;

        // A caller that supplied a transaction owns it (StockRepository.AdjustBatch);
        // otherwise every procedure runs atomically, matching SET XACT_ABORT.
        if (tx != null) return Execute(con, tx, name, args);

        using var own = con.BeginTransaction();
        try
        {
            var result = Execute(con, own, name, args);
            own.Commit();
            return result;
        }
        catch
        {
            try { own.Rollback(); } catch { /* the connection may already have unwound it */ }
            throw;
        }
    }

    private static DataTable Execute(SqliteConnection con, SqliteTransaction tx, string name, IReadOnlyDictionary<string, object> args)
    {
        switch (name)
        {
            case "spSaleComplete": return SaleComplete(con, tx, args);
            case "spSaleVoid": return SaleVoid(con, tx, args);
            case "spStockAdjust": return StockAdjust(con, tx, args);
            case "spProductSave": return ProductSave(con, tx, args);
            case "spProductDelete": return ProductDelete(con, tx, args);
            case "spSupplierSave": return SupplierSave(con, tx, args);
            case "spUserSave": return UserSave(con, tx, args);
        }

        if (!Scripts.TryGetValue(name, out var sql))
            throw new InvalidOperationException($"No SQLite definition is registered for database procedure '{name}'.");

        return Db.RunSql(con, tx, sql, args);
    }

    // ------------------------------------------------------------ helper calls

    /// <summary>Runs one script and returns its result set (empty when it returns none).</summary>
    private static DataTable Go(SqliteConnection con, SqliteTransaction tx, string sql, params (string Name, object Value)[] p)
    {
        var args = new Dictionary<string, object>(StringComparer.OrdinalIgnoreCase);
        foreach (var (name, value) in p) args[name] = Db.Normalize(value);
        return Db.RunSql(con, tx, sql, args);
    }

    private static long Scalar(SqliteConnection con, SqliteTransaction tx, string sql, params (string Name, object Value)[] p)
    {
        var dt = Go(con, tx, sql, p);
        return dt.Rows.Count == 0 || dt.Rows[0][0] == DBNull.Value
            ? 0
            : Convert.ToInt64(dt.Rows[0][0], CultureInfo.InvariantCulture);
    }

    private static DataTable One(params (string Name, object Value)[] cols)
    {
        var dt = new DataTable();
        foreach (var (name, _) in cols) dt.Columns.Add(name, typeof(object));
        var row = dt.NewRow();
        for (var i = 0; i < cols.Length; i++) row[i] = cols[i].Value ?? DBNull.Value;
        dt.Rows.Add(row);
        return dt;
    }

    private static string S(IReadOnlyDictionary<string, object> a, string k) =>
        a.TryGetValue(k, out var v) && v != null && v != DBNull.Value
            ? Convert.ToString(v, CultureInfo.InvariantCulture)
            : null;

    private static int I(IReadOnlyDictionary<string, object> a, string k) =>
        a.TryGetValue(k, out var v) && v != null && v != DBNull.Value
            ? Convert.ToInt32(v, CultureInfo.InvariantCulture)
            : 0;

    private static int? INull(IReadOnlyDictionary<string, object> a, string k) =>
        a.TryGetValue(k, out var v) && v != null && v != DBNull.Value
            ? Convert.ToInt32(v, CultureInfo.InvariantCulture)
            : (int?)null;

    private static decimal D(IReadOnlyDictionary<string, object> a, string k) =>
        a.TryGetValue(k, out var v) && v != null && v != DBNull.Value
            ? Convert.ToDecimal(v, CultureInfo.InvariantCulture)
            : 0m;

    private static decimal? DNull(IReadOnlyDictionary<string, object> a, string k) =>
        a.TryGetValue(k, out var v) && v != null && v != DBNull.Value
            ? Convert.ToDecimal(v, CultureInfo.InvariantCulture)
            : (decimal?)null;

    private static DataTable Tbl(IReadOnlyDictionary<string, object> a, string k) =>
        a.TryGetValue(k, out var v) ? v as DataTable : null;

    // -------------------------------------------------- price override approval

    private static bool IsPriceOverrideApprover(SqliteConnection con, SqliteTransaction tx, int? userId)
    {
        if (userId == null) return false;
        var dt = Go(con, tx,
            "SELECT COUNT(*) AS n FROM Users WHERE UserId = @UserId AND IsActive = 1 AND Role IN ('Administrator','StoreManager')",
            ("@UserId", userId.Value));
        return Convert.ToInt64(dt.Rows[0]["n"], CultureInfo.InvariantCulture) > 0;
    }

    // --------------------------------------------------------------- code procs

    /// <summary>dbo.spSaleComplete - atomically finalizes a cart, decrements stock and writes every ledger row.</summary>
    private static DataTable SaleComplete(SqliteConnection con, SqliteTransaction tx, IReadOnlyDictionary<string, object> a)
    {
        var cashierId = I(a, "@CashierId");
        var customerType = S(a, "@CustomerType");
        var customerRef = S(a, "@CustomerRef");
        var discountPercent = D(a, "@DiscountPercent");
        var paymentMode = S(a, "@PaymentMode");
        var paymentRef = S(a, "@PaymentRef");
        var cashTendered = DNull(a, "@CashTendered");
        var overrideApprovedBy = INull(a, "@OverrideApprovedBy");
        var items = Tbl(a, "@Items");

        if (items == null || items.Rows.Count == 0)
            throw new BusinessRuleException("The cart cannot be finalized because it contains zero items.");
        if (items.Rows.Cast<DataRow>().Any(r => Convert.ToInt32(r["Quantity"], CultureInfo.InvariantCulture) <= 0))
            throw new BusinessRuleException("Quantities must be positive whole numbers.");
        if (paymentMode != "Cash" && paymentMode != "Card" && paymentMode != "Mobile Wallet")
            throw new BusinessRuleException("Unsupported payment mode.");
        if (paymentMode != "Cash" && string.IsNullOrWhiteSpace(paymentRef))
            throw new BusinessRuleException("A successful gateway response is required for card and wallet payments.");
        if (discountPercent < 0 || discountPercent > 100)
            throw new BusinessRuleException("Invalid discount rate.");
        if (items.Rows.Cast<DataRow>().Any(r => r["OverridePrice"] != DBNull.Value) &&
            !IsPriceOverrideApprover(con, tx, overrideApprovedBy))
            throw new BusinessRuleException("Manual price overrides require supervisor or administrator authorization.");

        // Collapse duplicate cart lines the way the original table variable did.
        var lines = items.Rows.Cast<DataRow>()
            .GroupBy(r => Convert.ToInt32(r["ProductId"], CultureInfo.InvariantCulture))
            .Select(g => new
            {
                ProductId = g.Key,
                Quantity = g.Sum(r => Convert.ToInt32(r["Quantity"], CultureInfo.InvariantCulture)),
                OverridePrice = g.Max(r => r["OverridePrice"] == DBNull.Value
                    ? (decimal?)null
                    : Convert.ToDecimal(r["OverridePrice"], CultureInfo.InvariantCulture))
            })
            .ToList();

        var calc = new List<Line>();
        foreach (var l in lines)
        {
            var pr = Go(con, tx,
                "SELECT SKU, Name, TaxGroup, QtyOnHand, SellingPrice, DiscountEligible, StorageLocation, IsActive " +
                "FROM Products WHERE ProductId = @ProductId", ("@ProductId", l.ProductId));
            if (pr.Rows.Count == 0 || !Db.Val<bool>(pr.Rows[0], "IsActive")) continue;

            calc.Add(new Line
            {
                ProductId = l.ProductId,
                Quantity = l.Quantity,
                OverridePrice = l.OverridePrice,
                SKU = Db.Val<string>(pr.Rows[0], "SKU"),
                ProductName = Db.Val<string>(pr.Rows[0], "Name"),
                QtyBefore = Db.Val<int>(pr.Rows[0], "QtyOnHand"),
                SellingPrice = Db.Val<decimal>(pr.Rows[0], "SellingPrice"),
                DiscountEligible = Db.Val<bool>(pr.Rows[0], "DiscountEligible"),
                Location = Db.Val<string>(pr.Rows[0], "StorageLocation")
            });
        }

        if (calc.Count != lines.Count)
            throw new BusinessRuleException("One or more products are unavailable or inactive.");
        if (calc.Any(c => c.Quantity > c.QtyBefore))
            throw new BusinessRuleException("Insufficient stock for one or more items.");

        var subtotal = 0m;
        var discountTotal = 0m;
        var total = 0m;
        foreach (var c in calc)
        {
            var unit = c.OverridePrice ?? c.SellingPrice;
            var gross = Math.Round(unit * c.Quantity, 2, MidpointRounding.AwayFromZero);
            var disc = c.DiscountEligible
                ? Math.Round(gross * discountPercent / 100m, 2, MidpointRounding.AwayFromZero)
                : 0m;
            c.UnitPrice = unit;
            c.Gross = gross;
            c.Discount = disc;
            c.LineTotal = gross - disc;
            subtotal += gross;
            discountTotal += disc;
            total += c.LineTotal;
        }

        decimal? change = null;
        if (paymentMode == "Cash")
        {
            if (cashTendered == null || cashTendered < total)
                throw new BusinessRuleException("Cash tendered is less than the total amount due.");
            change = cashTendered - total;
        }
        else
        {
            cashTendered = null;
        }

        // SQLite has no sequence objects; AUTOINCREMENT guarantees MAX(SaleId) is
        // never reused, so the next sale id is also the next invoice number.
        var nextId = Scalar(con, tx, "SELECT COALESCE(MAX(SaleId), 0) + 1 FROM Sales");
        var invoice = "INV-" + DateTime.Now.ToString("yyyyMMdd", CultureInfo.InvariantCulture) +
                      "-" + nextId.ToString("D6", CultureInfo.InvariantCulture);

        Go(con, tx,
            "INSERT INTO Sales (InvoiceNo, CashierId, CustomerType, CustomerRef, Subtotal, DiscountPercent, DiscountAmount, VatAmount, TotalAmount, " +
            "PaymentMode, PaymentRef, CashTendered, ChangeDue, OverrideApprovedBy, Status) " +
            "VALUES (@InvoiceNo, @CashierId, @CustomerType, @CustomerRef, @Subtotal, @DiscountPercent, @DiscountAmount, @VatAmount, @TotalAmount, " +
            "@PaymentMode, @PaymentRef, @CashTendered, @ChangeDue, @OverrideApprovedBy, 'Paid')",
            ("@InvoiceNo", invoice), ("@CashierId", cashierId), ("@CustomerType", customerType), ("@CustomerRef", customerRef),
            ("@Subtotal", subtotal), ("@DiscountPercent", discountPercent), ("@DiscountAmount", discountTotal),
            ("@VatAmount", 0m), ("@TotalAmount", total), ("@PaymentMode", paymentMode), ("@PaymentRef", paymentRef),
            ("@CashTendered", cashTendered), ("@ChangeDue", change), ("@OverrideApprovedBy", overrideApprovedBy));

        var saleId = Scalar(con, tx, "SELECT last_insert_rowid()");

        foreach (var c in calc)
        {
            Go(con, tx,
                "INSERT INTO SaleItems (SaleId, ProductId, SKU, ProductName, Quantity, UnitPrice, GrossAmount, DiscountAmount, LineTotal, VatAmount, PriceOverridden) " +
                "VALUES (@SaleId, @ProductId, @SKU, @ProductName, @Quantity, @UnitPrice, @GrossAmount, @DiscountAmount, @LineTotal, @VatAmount, @PriceOverridden)",
                ("@SaleId", saleId), ("@ProductId", c.ProductId), ("@SKU", c.SKU), ("@ProductName", c.ProductName),
                ("@Quantity", c.Quantity), ("@UnitPrice", c.UnitPrice), ("@GrossAmount", c.Gross),
                ("@DiscountAmount", c.Discount), ("@LineTotal", c.LineTotal), ("@VatAmount", 0m),
                ("@PriceOverridden", c.OverridePrice.HasValue));

            Go(con, tx,
                "INSERT INTO StockMovements (ProductId, ActionType, Quantity, QtyBefore, QtyAfter, Location, Reference, Reason, UserId) " +
                "VALUES (@ProductId, 'POS Sales Decrement', @Quantity, @QtyBefore, @QtyAfter, @Location, @Reference, 'POS sale', @UserId)",
                ("@ProductId", c.ProductId), ("@Quantity", -c.Quantity), ("@QtyBefore", c.QtyBefore),
                ("@QtyAfter", c.QtyBefore - c.Quantity), ("@Location", c.Location), ("@Reference", invoice),
                ("@UserId", cashierId));

            Go(con, tx,
                "UPDATE Products SET QtyOnHand = QtyOnHand - @Quantity, UpdatedAt = datetime('now','localtime') WHERE ProductId = @ProductId",
                ("@Quantity", c.Quantity), ("@ProductId", c.ProductId));
        }

        Go(con, tx,
            "INSERT INTO Payments (SaleId, PaymentMode, Amount, Reference, Status) VALUES (@SaleId, @PaymentMode, @Amount, @Reference, 'Success')",
            ("@SaleId", saleId), ("@PaymentMode", paymentMode), ("@Amount", total), ("@Reference", paymentRef));

        Go(con, tx, "INSERT INTO AuditLogs (UserId, Action, Details) VALUES (@UserId, 'SaleCompleted', @Details)",
            ("@UserId", cashierId),
            ("@Details", invoice + " total " + total.ToString(CultureInfo.InvariantCulture)));

        return One(("SaleId", saleId), ("InvoiceNo", invoice));
    }

    /// <summary>dbo.spSaleVoid - restores stock, refunds payment and marks the sale voided.</summary>
    private static DataTable SaleVoid(SqliteConnection con, SqliteTransaction tx, IReadOnlyDictionary<string, object> a)
    {
        var saleId = I(a, "@SaleId");
        var approvedBy = I(a, "@ApprovedBy");
        var reason = S(a, "@Reason");

        if (string.IsNullOrWhiteSpace(reason))
            throw new BusinessRuleException("An explicit reason is required to void or refund a sale.");

        var approver = Go(con, tx,
            "SELECT COUNT(*) AS n FROM Users WHERE UserId = @ApprovedBy AND Role = 'Administrator' AND IsActive = 1",
            ("@ApprovedBy", approvedBy));
        if (Convert.ToInt64(approver.Rows[0]["n"], CultureInfo.InvariantCulture) == 0)
            throw new BusinessRuleException("Voiding or refunding a finalized sale requires administrator authorization.");

        var sale = Go(con, tx, "SELECT Status FROM Sales WHERE SaleId = @SaleId", ("@SaleId", saleId));
        if (sale.Rows.Count == 0 || Db.Val<string>(sale.Rows[0], "Status") != "Paid")
            throw new BusinessRuleException("Only finalized (Paid) sales can be voided.");

        return Go(con, tx,
            "INSERT INTO StockMovements (ProductId, ActionType, Quantity, QtyBefore, QtyAfter, Location, Reference, Reason, UserId) " +
            "SELECT p.ProductId, 'Void Return', si.Quantity, p.QtyOnHand, p.QtyOnHand + si.Quantity, p.StorageLocation, s.InvoiceNo, @Reason, @ApprovedBy " +
            "FROM SaleItems si JOIN Products p ON p.ProductId = si.ProductId JOIN Sales s ON s.SaleId = si.SaleId " +
            "WHERE si.SaleId = @SaleId;" +

            // SQLite does not accept an alias on the UPDATE target table and has
            // no UPDATE ... FROM in every build, so the restoration is a correlated
            // sub-select against the sale's lines instead.
            "UPDATE Products SET QtyOnHand = QtyOnHand + COALESCE((SELECT Quantity FROM SaleItems WHERE SaleId = @SaleId AND ProductId = Products.ProductId), 0), " +
            "UpdatedAt = datetime('now','localtime') " +
            "WHERE ProductId IN (SELECT ProductId FROM SaleItems WHERE SaleId = @SaleId);" +

            "UPDATE Sales SET Status = 'Voided', VoidReason = @Reason, VoidedBy = @ApprovedBy, VoidedAt = datetime('now','localtime') " +
            "WHERE SaleId = @SaleId;" +

            "UPDATE Payments SET Status = 'Refunded' WHERE SaleId = @SaleId;" +

            "INSERT INTO AuditLogs (UserId, Action, Details) " +
            "SELECT @ApprovedBy, 'SaleVoided', InvoiceNo || ' - ' || @Reason FROM Sales WHERE SaleId = @SaleId;",
            ("@Reason", reason), ("@ApprovedBy", approvedBy), ("@SaleId", saleId));
    }

    /// <summary>dbo.spStockAdjust - one ledger-backed stock change. Called inside StockRepository's transaction.</summary>
    private static DataTable StockAdjust(SqliteConnection con, SqliteTransaction tx, IReadOnlyDictionary<string, object> a)
    {
        var productId = I(a, "@ProductId");
        var actionType = S(a, "@ActionType");
        var quantity = I(a, "@Quantity");
        var location = S(a, "@Location");
        var reference = S(a, "@Reference");
        var reason = S(a, "@Reason");
        var userId = I(a, "@UserId");
        var approvedBy = INull(a, "@ApprovedBy");
        var approvalLimit = D(a, "@ApprovalLimit");

        if (quantity == 0)
            throw new BusinessRuleException("Adjustment quantity cannot be zero.");
        if (string.IsNullOrWhiteSpace(reason))
            throw new BusinessRuleException("An inventory reason code is required for every stock change.");
        if (actionType != "Replenishment" && actionType != "Damage Writeoff" && actionType != "Discrepancy Adjustment")
            throw new BusinessRuleException("Unsupported stock action type.");

        var delta = actionType switch
        {
            "Replenishment" => Math.Abs(quantity),
            "Damage Writeoff" => -Math.Abs(quantity),
            _ => quantity
        };

        var product = Go(con, tx,
            "SELECT QtyOnHand, UnitCost, StorageLocation FROM Products WHERE ProductId = @ProductId",
            ("@ProductId", productId));
        if (product.Rows.Count == 0)
            throw new BusinessRuleException("Product not found.");

        var before = Db.Val<int>(product.Rows[0], "QtyOnHand");
        var unitCost = Db.Val<decimal>(product.Rows[0], "UnitCost");
        var productLocation = Db.Val<string>(product.Rows[0], "StorageLocation");

        if (before + delta < 0)
            throw new BusinessRuleException("The decrement exceeds the available stock-on-hand balance.");
        if (delta < 0 && Math.Abs(delta) * unitCost > approvalLimit && approvedBy == null)
            throw new BusinessRuleException("This write-off exceeds the financial limit and needs manager or administrator authorization.");

        var effectiveLocation = string.IsNullOrWhiteSpace(location) ? productLocation : location.Trim();
        var after = before + delta;

        Go(con, tx,
            "UPDATE Products SET QtyOnHand = @QtyOnHand, StorageLocation = @StorageLocation, UpdatedAt = datetime('now','localtime') " +
            "WHERE ProductId = @ProductId",
            ("@QtyOnHand", after), ("@StorageLocation", effectiveLocation), ("@ProductId", productId));

        Go(con, tx,
            "INSERT INTO StockMovements (ProductId, ActionType, Quantity, QtyBefore, QtyAfter, Location, Reference, Reason, UserId) " +
            "VALUES (@ProductId, @ActionType, @Quantity, @QtyBefore, @QtyAfter, @Location, @Reference, @Reason, @UserId)",
            ("@ProductId", productId), ("@ActionType", actionType), ("@Quantity", delta),
            ("@QtyBefore", before), ("@QtyAfter", after), ("@Location", effectiveLocation),
            ("@Reference", reference), ("@Reason", reason), ("@UserId", userId));

        if (approvedBy != null)
            Go(con, tx, "INSERT INTO AuditLogs (UserId, Action, Details) VALUES (@UserId, 'StockAdjustApproved', @Details)",
                ("@UserId", approvedBy.Value),
                ("@Details", "Product " + productId + " delta " + delta + " - " + reason));

        return One(("NewQty", after));
    }

    /// <summary>dbo.spProductSave - inserts or updates a catalogue row and keeps the audit trail and ledger in step.</summary>
    private static DataTable ProductSave(SqliteConnection con, SqliteTransaction tx, IReadOnlyDictionary<string, object> a)
    {
        var productId = INull(a, "@ProductId");
        var sku = S(a, "@SKU");
        var name = S(a, "@Name");
        var qtyOnHand = I(a, "@QtyOnHand");
        var userId = I(a, "@UserId");

        if (string.IsNullOrWhiteSpace(sku))
            throw new BusinessRuleException("SKU is required.");
        if (string.IsNullOrWhiteSpace(name))
            throw new BusinessRuleException("Product name is mandatory.");

        var clash = Go(con, tx,
            "SELECT COUNT(*) AS n FROM Products WHERE SKU = @SKU AND (@ProductId IS NULL OR ProductId <> @ProductId)",
            ("@SKU", sku), ("@ProductId", productId));
        if (Convert.ToInt64(clash.Rows[0]["n"], CultureInfo.InvariantCulture) > 0)
            throw new BusinessRuleException("That SKU is already assigned to another product.");

        if (productId == null || productId == 0)
        {
            var inserted = Go(con, tx,
                "INSERT INTO Products (SKU, Name, Description, Specification, CategoryId, SupplierId, UnitOfMeasure, UnitCost, SellingPrice, " +
                "TaxGroup, DiscountEligible, ImagePath, StorageLocation, QtyOnHand, ReorderPoint) " +
                "VALUES (@SKU, @Name, @Description, @Specification, @CategoryId, @SupplierId, @UnitOfMeasure, @UnitCost, @SellingPrice, " +
                "@TaxGroup, @DiscountEligible, @ImagePath, @StorageLocation, @QtyOnHand, @ReorderPoint);" +
                "SELECT last_insert_rowid() AS ProductId;",
                ("@SKU", sku), ("@Name", name), ("@Description", S(a, "@Description")), ("@Specification", S(a, "@Specification")),
                ("@CategoryId", I(a, "@CategoryId")), ("@SupplierId", INull(a, "@SupplierId")), ("@UnitOfMeasure", S(a, "@UnitOfMeasure")),
                ("@UnitCost", D(a, "@UnitCost")), ("@SellingPrice", D(a, "@SellingPrice")), ("@TaxGroup", S(a, "@TaxGroup")),
                ("@DiscountEligible", I(a, "@DiscountEligible")), ("@ImagePath", S(a, "@ImagePath")),
                ("@StorageLocation", S(a, "@StorageLocation")), ("@QtyOnHand", qtyOnHand), ("@ReorderPoint", I(a, "@ReorderPoint")));

            var newId = Db.Val<int>(inserted.Rows[0], "ProductId");

            Go(con, tx, "INSERT INTO AuditLogs (UserId, Action, Details) VALUES (@UserId, 'ProductCreated', @Details)",
                ("@UserId", userId), ("@Details", sku));

            if (qtyOnHand > 0)
                Go(con, tx,
                    "INSERT INTO StockMovements (ProductId, ActionType, Quantity, QtyBefore, QtyAfter, Location, Reference, Reason, UserId) " +
                    "VALUES (@ProductId, 'Initial Stock', @Quantity, 0, @Quantity, @Location, @SKU, 'Product created', @UserId)",
                    ("@ProductId", newId), ("@Quantity", qtyOnHand), ("@Location", S(a, "@StorageLocation")),
                    ("@SKU", sku), ("@UserId", userId));

            return One(("ProductId", newId));
        }

        var existing = Go(con, tx, "SELECT QtyOnHand FROM Products WHERE ProductId = @ProductId", ("@ProductId", productId.Value));
        if (existing.Rows.Count == 0)
            throw new BusinessRuleException("Product not found.");
        var before = Db.Val<int>(existing.Rows[0], "QtyOnHand");

        Go(con, tx,
            "UPDATE Products SET SKU = @SKU, Name = @Name, Description = @Description, Specification = @Specification, " +
            "CategoryId = @CategoryId, SupplierId = @SupplierId, UnitOfMeasure = @UnitOfMeasure, UnitCost = @UnitCost, " +
            "SellingPrice = @SellingPrice, TaxGroup = @TaxGroup, DiscountEligible = @DiscountEligible, ImagePath = @ImagePath, " +
            "StorageLocation = @StorageLocation, QtyOnHand = @QtyOnHand, ReorderPoint = @ReorderPoint, UpdatedAt = datetime('now','localtime') " +
            "WHERE ProductId = @ProductId",
            ("@SKU", sku), ("@Name", name), ("@Description", S(a, "@Description")), ("@Specification", S(a, "@Specification")),
            ("@CategoryId", I(a, "@CategoryId")), ("@SupplierId", INull(a, "@SupplierId")), ("@UnitOfMeasure", S(a, "@UnitOfMeasure")),
            ("@UnitCost", D(a, "@UnitCost")), ("@SellingPrice", D(a, "@SellingPrice")), ("@TaxGroup", S(a, "@TaxGroup")),
            ("@DiscountEligible", I(a, "@DiscountEligible")), ("@ImagePath", S(a, "@ImagePath")),
            ("@StorageLocation", S(a, "@StorageLocation")), ("@QtyOnHand", qtyOnHand), ("@ReorderPoint", I(a, "@ReorderPoint")),
            ("@ProductId", productId.Value));

        // The ledger is append-only, so a hand-edited quantity is recorded rather
        // than allowed to drift away from the movement history.
        if (qtyOnHand != before)
            Go(con, tx,
                "INSERT INTO StockMovements (ProductId, ActionType, Quantity, QtyBefore, QtyAfter, Location, Reference, Reason, UserId) " +
                "VALUES (@ProductId, 'Discrepancy Adjustment', @Quantity, @QtyBefore, @QtyAfter, @Location, @SKU, 'Quantity edited on product form', @UserId)",
                ("@ProductId", productId.Value), ("@Quantity", qtyOnHand - before), ("@QtyBefore", before),
                ("@QtyAfter", qtyOnHand), ("@Location", S(a, "@StorageLocation")), ("@SKU", sku), ("@UserId", userId));

        Go(con, tx, "INSERT INTO AuditLogs (UserId, Action, Details) VALUES (@UserId, 'ProductUpdated', @Details)",
            ("@UserId", userId), ("@Details", sku));

        return One(("ProductId", productId.Value));
    }

    /// <summary>dbo.spProductDelete - archives a product with history, erases one without.</summary>
    private static DataTable ProductDelete(SqliteConnection con, SqliteTransaction tx, IReadOnlyDictionary<string, object> a)
    {
        var productId = I(a, "@ProductId");
        var userId = I(a, "@UserId");

        var product = Go(con, tx, "SELECT QtyOnHand, SKU FROM Products WHERE ProductId = @ProductId", ("@ProductId", productId));
        if (product.Rows.Count == 0)
            throw new BusinessRuleException("Product not found.");

        var qty = Db.Val<int>(product.Rows[0], "QtyOnHand");
        var sku = Db.Val<string>(product.Rows[0], "SKU");
        if (qty > 0)
            throw new BusinessRuleException("A product with active on-hand quantity cannot be archived or deleted. Write off or sell the stock first.");

        var history = Scalar(con, tx,
            "SELECT (SELECT COUNT(*) FROM SaleItems WHERE ProductId = @ProductId) + " +
            "(SELECT COUNT(*) FROM StockMovements WHERE ProductId = @ProductId)", ("@ProductId", productId)) > 0;

        if (history)
        {
            Go(con, tx,
                "UPDATE Products SET IsActive = 0, UpdatedAt = datetime('now','localtime') WHERE ProductId = @ProductId",
                ("@ProductId", productId));
            Go(con, tx, "INSERT INTO AuditLogs (UserId, Action, Details) VALUES (@UserId, 'ProductDeactivated', @Details)",
                ("@UserId", userId), ("@Details", sku));
            return One(("Result", "Deactivated"));
        }

        Go(con, tx, "DELETE FROM Products WHERE ProductId = @ProductId", ("@ProductId", productId));
        Go(con, tx, "INSERT INTO AuditLogs (UserId, Action, Details) VALUES (@UserId, 'ProductDeleted', @Details)",
            ("@UserId", userId), ("@Details", sku));
        return One(("Result", "Deleted"));
    }

    /// <summary>dbo.spSupplierSave - inserts or updates a supplier, rejecting duplicate names.</summary>
    private static DataTable SupplierSave(SqliteConnection con, SqliteTransaction tx, IReadOnlyDictionary<string, object> a)
    {
        var supplierId = INull(a, "@SupplierId");
        var name = S(a, "@Name");
        var contact = S(a, "@ContactInfo");

        if (string.IsNullOrWhiteSpace(name))
            throw new BusinessRuleException("Supplier name is required.");

        var clash = Go(con, tx,
            "SELECT COUNT(*) AS n FROM Suppliers WHERE Name = @Name AND (@SupplierId IS NULL OR SupplierId <> @SupplierId)",
            ("@Name", name), ("@SupplierId", supplierId));
        if (Convert.ToInt64(clash.Rows[0]["n"], CultureInfo.InvariantCulture) > 0)
            throw new BusinessRuleException("A supplier with that name already exists.");

        if (supplierId == null || supplierId == 0)
            return Go(con, tx,
                "INSERT INTO Suppliers (Name, ContactInfo) VALUES (@Name, @ContactInfo);" +
                "SELECT last_insert_rowid() AS SupplierId;",
                ("@Name", name), ("@ContactInfo", contact));

        Go(con, tx, "UPDATE Suppliers SET Name = @Name, ContactInfo = @ContactInfo WHERE SupplierId = @SupplierId",
            ("@Name", name), ("@ContactInfo", contact), ("@SupplierId", supplierId.Value));
        return One(("SupplierId", supplierId.Value));
    }

    /// <summary>dbo.spUserSave - inserts or updates an account with the original uniqueness rules.</summary>
    private static DataTable UserSave(SqliteConnection con, SqliteTransaction tx, IReadOnlyDictionary<string, object> a)
    {
        var userId = INull(a, "@UserId");
        var username = S(a, "@Username");
        var email = S(a, "@Email");
        var fullName = S(a, "@FullName");
        var role = S(a, "@Role");
        var isActive = I(a, "@IsActive") != 0;
        var passwordHash = S(a, "@PasswordHash");

        var clash = Go(con, tx,
            "SELECT COUNT(*) AS n FROM Users WHERE Username = @Username AND (@UserId IS NULL OR UserId <> @UserId)",
            ("@Username", username), ("@UserId", userId));
        if (Convert.ToInt64(clash.Rows[0]["n"], CultureInfo.InvariantCulture) > 0)
            throw new BusinessRuleException("That username is already taken.");

        clash = Go(con, tx,
            "SELECT COUNT(*) AS n FROM Users WHERE Email = @Email AND (@UserId IS NULL OR UserId <> @UserId)",
            ("@Email", email), ("@UserId", userId));
        if (Convert.ToInt64(clash.Rows[0]["n"], CultureInfo.InvariantCulture) > 0)
            throw new BusinessRuleException("That email address is already registered.");

        if (userId == null || userId == 0)
        {
            if (passwordHash == null)
                throw new BusinessRuleException("A password is required for a new user.");
            return Go(con, tx,
                "INSERT INTO Users (Username, Email, FullName, PasswordHash, Role, IsActive) " +
                "VALUES (@Username, @Email, @FullName, @PasswordHash, @Role, @IsActive);" +
                "SELECT last_insert_rowid() AS UserId;",
                ("@Username", username), ("@Email", email), ("@FullName", fullName),
                ("@PasswordHash", passwordHash), ("@Role", role), ("@IsActive", isActive));
        }

        Go(con, tx,
            "UPDATE Users SET Username = @Username, Email = @Email, FullName = @FullName, Role = @Role, IsActive = @IsActive, " +
            "PasswordHash = COALESCE(@PasswordHash, PasswordHash) WHERE UserId = @UserId",
            ("@Username", username), ("@Email", email), ("@FullName", fullName), ("@Role", role),
            ("@IsActive", isActive), ("@PasswordHash", passwordHash), ("@UserId", userId.Value));
        return One(("UserId", userId.Value));
    }

    // ---------------------------------------------------------------- line calc

    private sealed class Line
    {
        public int ProductId;
        public int Quantity;
        public decimal? OverridePrice;
        public string SKU;
        public string ProductName;
        public int QtyBefore;
        public decimal SellingPrice;
        public bool DiscountEligible;
        public string Location;
        public decimal UnitPrice;
        public decimal Gross;
        public decimal Discount;
        public decimal LineTotal;
    }

    // ---------------------------------------------------------- SQL-only procs

    private static readonly IReadOnlyDictionary<string, string> Scripts =
        new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // ---- users ------------------------------------------------------
            ["spUserGetAll"] =
                "SELECT UserId, Username, Email, FullName, PasswordHash, Role, IsActive, FailedAttempts, LockoutEnd, LastLoginAt, " +
                "CASE WHEN LockoutEnd IS NOT NULL AND LockoutEnd > datetime('now','localtime') THEN 1 ELSE 0 END AS IsLocked " +
                "FROM Users " +
                "WHERE @Search IS NULL OR @Search = '' " +
                "   OR Username LIKE '%' || @Search || '%' OR FullName LIKE '%' || @Search || '%' OR Email LIKE '%' || @Search || '%' " +
                "ORDER BY FullName;",

            ["spUserLogin"] =
                "SELECT UserId, Username, Email, FullName, PasswordHash, Role, IsActive, FailedAttempts, LockoutEnd, LastLoginAt, " +
                "CASE WHEN LockoutEnd IS NOT NULL AND LockoutEnd > datetime('now','localtime') THEN 1 ELSE 0 END AS IsLocked " +
                "FROM Users WHERE Username = @Login OR Email = @Login;",

            ["spUserRecordFailedLogin"] =
                "UPDATE Users SET FailedAttempts = FailedAttempts + 1 WHERE UserId = @UserId;" +
                "UPDATE Users SET LockoutEnd = datetime('now','localtime','+' || @LockMinutes || ' minutes'), FailedAttempts = 0 " +
                "WHERE UserId = @UserId AND FailedAttempts >= @MaxAttempts;" +
                "SELECT FailedAttempts, " +
                "CASE WHEN LockoutEnd IS NOT NULL AND LockoutEnd > datetime('now','localtime') THEN 1 ELSE 0 END AS IsLocked " +
                "FROM Users WHERE UserId = @UserId;",

            ["spUserRecordSuccess"] =
                "UPDATE Users SET FailedAttempts = 0, LockoutEnd = NULL, LastLoginAt = datetime('now','localtime') " +
                "WHERE UserId = @UserId;",

            ["spUserCount"] = "SELECT COUNT(*) AS Total FROM Users;",

            ["spUserSetPassword"] =
                "UPDATE Users SET PasswordHash = @PasswordHash, FailedAttempts = 0, LockoutEnd = NULL WHERE UserId = @UserId;",

            ["spAuditLogAdd"] =
                "INSERT INTO AuditLogs (UserId, Action, Details) VALUES (@UserId, @Action, @Details);",

            // ---- products ---------------------------------------------------
            ["spProductSearch"] =
                "SELECT * FROM vwProductInventory " +
                "WHERE (@IncludeInactive = 1 OR IsActive = 1) " +
                "  AND (@CategoryId IS NULL OR CategoryId = @CategoryId) " +
                "  AND (@LowStockOnly = 0 OR IsLowStock = 1) " +
                "  AND (@Search IS NULL OR @Search = '' " +
                "       OR SKU LIKE '%' || @Search || '%' OR Name LIKE '%' || @Search || '%' OR CategoryName LIKE '%' || @Search || '%') " +
                "ORDER BY Name;",

            ["spProductGet"] = "SELECT * FROM vwProductInventory WHERE ProductId = @ProductId;",

            ["spProductSetActive"] =
                "UPDATE Products SET IsActive = @IsActive, UpdatedAt = datetime('now','localtime') WHERE ProductId = @ProductId;",

            ["spCategoryGetAll"] = "SELECT CategoryId, Name FROM Categories ORDER BY Name;",

            ["spCategorySave"] =
                "INSERT OR IGNORE INTO Categories (Name) VALUES (@Name);" +
                "SELECT CategoryId FROM Categories WHERE Name = @Name;",

            ["spSupplierGetAll"] = "SELECT SupplierId, Name, ContactInfo FROM Suppliers ORDER BY Name;",

            // ---- sales ------------------------------------------------------
            ["spSaleGet"] = "SELECT * FROM vwSaleSummary WHERE SaleId = @SaleId;",

            ["spSaleGetItems"] =
                "SELECT ProductId, SKU, ProductName, Quantity, UnitPrice, DiscountAmount, LineTotal, VatAmount " +
                "FROM SaleItems WHERE SaleId = @SaleId ORDER BY SaleItemId;",

            ["spSaleSearch"] =
                "SELECT * FROM vwSaleSummary " +
                "WHERE (@Search IS NULL OR @Search = '' " +
                "       OR InvoiceNo LIKE '%' || @Search || '%' OR CustomerRef LIKE '%' || @Search || '%') " +
                "  AND (@From IS NULL OR SaleDate >= @From) " +
                "  AND (@To IS NULL OR SaleDate < datetime(@To, '+1 day')) " +
                "  AND (@Status IS NULL OR Status = @Status) " +
                "  AND (@CashierId IS NULL OR CashierId = @CashierId) " +
                "ORDER BY SaleDate DESC LIMIT 500;",

            ["spSuspendSave"] =
                "INSERT INTO SuspendedTransactions (CashierId, CustomerType, CustomerRef, CartJson) " +
                "VALUES (@CashierId, @CustomerType, @CustomerRef, @CartJson);" +
                "SELECT last_insert_rowid() AS SuspendedId;",

            ["spSuspendList"] =
                "SELECT SuspendedId, CustomerType, CustomerRef, CartJson, CreatedAt " +
                "FROM SuspendedTransactions WHERE CashierId = @CashierId ORDER BY CreatedAt DESC;",

            ["spSuspendDelete"] = "DELETE FROM SuspendedTransactions WHERE SuspendedId = @SuspendedId;",

            // ---- receipts ---------------------------------------------------
            ["spReceiptSave"] =
                "INSERT INTO Receipts (SaleId, InvoiceNo, OutputFormat, Destination, TaxInfo, Content, IsDuplicate, DeliveryStatus, Note, CreatedBy) " +
                "VALUES (@SaleId, @InvoiceNo, @OutputFormat, @Destination, @TaxInfo, @Content, @IsDuplicate, @DeliveryStatus, @Note, @CreatedBy);" +
                "SELECT last_insert_rowid() AS ReceiptId;",

            ["spReceiptList"] =
                "SELECT r.ReceiptId, r.InvoiceNo, r.OutputFormat, r.Destination, r.TaxInfo, " +
                "CASE WHEN r.IsDuplicate = 1 THEN 'Yes' ELSE 'No' END AS Duplicate, " +
                "r.DeliveryStatus, r.Note, u.FullName AS CreatedBy, r.CreatedAt " +
                "FROM Receipts r JOIN Users u ON u.UserId = r.CreatedBy " +
                "WHERE (@Search IS NULL OR @Search = '' OR r.InvoiceNo LIKE '%' || @Search || '%') " +
                "  AND (@DuplicatesOnly = 0 OR r.IsDuplicate = 1) " +
                "ORDER BY r.CreatedAt DESC LIMIT 500;",

            ["spReceiptOriginalTax"] =
                "SELECT TaxInfo FROM Receipts WHERE SaleId = @SaleId AND IsDuplicate = 0 " +
                "ORDER BY ReceiptId DESC LIMIT 1;",

            // ---- stock ------------------------------------------------------
            ["spStockLedger"] =
                "SELECT CreatedAt, SKU, ProductName, ActionType, Quantity, QtyBefore, QtyAfter, Location, Reference, Reason, UserName " +
                "FROM vwStockLedger " +
                "WHERE (@From IS NULL OR CreatedAt >= @From) " +
                "  AND (@To IS NULL OR CreatedAt < datetime(@To, '+1 day')) " +
                "  AND (@ActionType IS NULL OR ActionType = @ActionType) " +
                "  AND (@Search IS NULL OR @Search = '' " +
                "       OR SKU LIKE '%' || @Search || '%' OR ProductName LIKE '%' || @Search || '%') " +
                "ORDER BY CreatedAt DESC, MovementId DESC LIMIT 1000;",

            // ---- reports ----------------------------------------------------
            ["spDashboardSummary"] =
                "SELECT " +
                "(SELECT COALESCE(SUM(TotalAmount), 0) FROM Sales WHERE Status = 'Paid' AND date(SaleDate) = date('now','localtime')) AS TodaySales, " +
                "(SELECT COUNT(*) FROM Sales WHERE Status = 'Paid' AND date(SaleDate) = date('now','localtime')) AS TodayTransactions, " +
                "(SELECT COUNT(*) FROM Products WHERE IsActive = 1) AS ActiveProducts, " +
                "(SELECT COUNT(*) FROM Products WHERE IsActive = 1 AND QtyOnHand <= ReorderPoint) AS LowStockItems, " +
                "(SELECT COALESCE(SUM(QtyOnHand * UnitCost), 0) FROM Products WHERE IsActive = 1) AS InventoryValue;",

            ["spReportDailySales"] =
                "SELECT date(s.SaleDate) AS SaleDate, COUNT(*) AS Transactions, " +
                "SUM(s.Subtotal) AS GrossSales, SUM(s.DiscountAmount) AS Discounts, SUM(s.VatAmount) AS Vat, SUM(s.TotalAmount) AS NetSales " +
                "FROM Sales s " +
                "WHERE s.Status = 'Paid' AND s.SaleDate >= @From AND s.SaleDate < datetime(@To, '+1 day') " +
                "  AND (@CashierId IS NULL OR s.CashierId = @CashierId) " +
                "GROUP BY date(s.SaleDate) ORDER BY date(s.SaleDate);",

            ["spReportInventoryValuation"] =
                "SELECT CategoryName AS Category, COUNT(*) AS Items, SUM(QtyOnHand) AS UnitsOnHand, " +
                "SUM(InventoryValue) AS InventoryValue, ROUND(SUM(QtyOnHand * SellingPrice), 2) AS RetailValue " +
                "FROM vwProductInventory WHERE IsActive = 1 " +
                "GROUP BY CategoryName ORDER BY InventoryValue DESC;",

            ["spReportPaymentModes"] =
                "SELECT s.PaymentMode, COUNT(*) AS Transactions, SUM(s.TotalAmount) AS Amount, " +
                "ROUND(100.0 * SUM(s.TotalAmount) / NULLIF(SUM(SUM(s.TotalAmount)) OVER (), 0), 2) AS SharePct " +
                "FROM Sales s " +
                "WHERE s.Status = 'Paid' AND s.SaleDate >= @From AND s.SaleDate < datetime(@To, '+1 day') " +
                "  AND (@CashierId IS NULL OR s.CashierId = @CashierId) " +
                "GROUP BY s.PaymentMode ORDER BY Amount DESC;",

            ["spReportCashDrawer"] =
                "SELECT date(s.SaleDate) AS SaleDate, u.FullName AS Cashier, " +
                "COUNT(CASE WHEN s.Status = 'Paid' THEN 1 END) AS Transactions, " +
                "SUM(CASE WHEN s.Status = 'Paid' AND s.PaymentMode = 'Cash' THEN s.TotalAmount ELSE 0 END) AS ExpectedCash, " +
                "SUM(CASE WHEN s.Status = 'Paid' AND s.PaymentMode = 'Card' THEN s.TotalAmount ELSE 0 END) AS CardTotal, " +
                "SUM(CASE WHEN s.Status = 'Paid' AND s.PaymentMode = 'Mobile Wallet' THEN s.TotalAmount ELSE 0 END) AS WalletTotal, " +
                "SUM(CASE WHEN s.Status = 'Paid' THEN s.TotalAmount ELSE 0 END) AS TotalSales, " +
                "COUNT(CASE WHEN s.Status = 'Voided' THEN 1 END) AS Voids " +
                "FROM Sales s JOIN Users u ON u.UserId = s.CashierId " +
                "WHERE s.SaleDate >= @From AND s.SaleDate < datetime(@To, '+1 day') AND (@CashierId IS NULL OR s.CashierId = @CashierId) " +
                "GROUP BY date(s.SaleDate), u.FullName ORDER BY date(s.SaleDate), u.FullName;",

            ["spReportStockVariance"] =
                "SELECT m.CreatedAt, p.SKU, p.Name AS ProductName, m.ActionType, m.Quantity, " +
                "ROUND(m.Quantity * p.UnitCost, 2) AS ValueImpact, m.Reason, COALESCE(u.FullName, 'System') AS UserName " +
                "FROM StockMovements m JOIN Products p ON p.ProductId = m.ProductId " +
                "LEFT JOIN Users u ON u.UserId = m.UserId " +
                "WHERE m.ActionType IN ('Damage Writeoff', 'Discrepancy Adjustment') " +
                "  AND m.CreatedAt >= @From AND m.CreatedAt < datetime(@To, '+1 day') " +
                "ORDER BY m.CreatedAt DESC;",

            ["spReportTopProducts"] =
                "SELECT si.SKU, si.ProductName, SUM(si.Quantity) AS Units, SUM(si.LineTotal) AS Revenue " +
                "FROM SaleItems si JOIN Sales s ON s.SaleId = si.SaleId " +
                "WHERE s.Status = 'Paid' AND s.SaleDate >= @From AND s.SaleDate < datetime(@To, '+1 day') " +
                "  AND (@CashierId IS NULL OR s.CashierId = @CashierId) " +
                "GROUP BY si.SKU, si.ProductName ORDER BY Revenue DESC LIMIT 20;",

            ["spReportTax"] =
                "SELECT date(s.SaleDate) AS SaleDate, COUNT(DISTINCT s.SaleId) AS Invoices, " +
                "SUM(CASE WHEN si.VatAmount > 0 THEN si.LineTotal ELSE 0 END) AS VatableSales, " +
                "SUM(CASE WHEN si.VatAmount = 0 THEN si.LineTotal ELSE 0 END) AS ExemptSales, " +
                "SUM(si.VatAmount) AS VatAmount " +
                "FROM Sales s JOIN SaleItems si ON si.SaleId = s.SaleId " +
                "WHERE s.Status = 'Paid' AND s.SaleDate >= @From AND s.SaleDate < datetime(@To, '+1 day') " +
                "  AND (@CashierId IS NULL OR s.CashierId = @CashierId) " +
                "GROUP BY date(s.SaleDate) ORDER BY date(s.SaleDate);",

            ["spReportVoids"] =
                "SELECT u.FullName AS Cashier, COUNT(*) AS TotalSales, " +
                "COUNT(CASE WHEN s.Status = 'Voided' THEN 1 END) AS Voids, " +
                "SUM(CASE WHEN s.Status = 'Voided' THEN s.TotalAmount ELSE 0 END) AS VoidedAmount, " +
                "ROUND(100.0 * COUNT(CASE WHEN s.Status = 'Voided' THEN 1 END) / COUNT(*), 2) AS VoidRatePct, " +
                "SUM(CASE WHEN s.OverrideApprovedBy IS NOT NULL THEN 1 ELSE 0 END) AS PriceOverrides " +
                "FROM Sales s JOIN Users u ON u.UserId = s.CashierId " +
                "WHERE s.SaleDate >= @From AND s.SaleDate < datetime(@To, '+1 day') AND (@CashierId IS NULL OR s.CashierId = @CashierId) " +
                "GROUP BY u.FullName ORDER BY Voids DESC;",

            ["spReportPayments"] =
                "SELECT p.CreatedAt, s.InvoiceNo, p.PaymentMode, p.Reference AS GatewayToken, p.Amount, p.Status " +
                "FROM Payments p JOIN Sales s ON s.SaleId = p.SaleId " +
                "WHERE p.CreatedAt >= @From AND p.CreatedAt < datetime(@To, '+1 day') " +
                "ORDER BY p.CreatedAt DESC LIMIT 500;",
        };
}

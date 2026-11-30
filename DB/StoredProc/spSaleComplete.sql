-- Atomically finalizes a sale: validates the cart, recomputes prices/discount on the server,
-- decrements stock, writes the stock ledger, the invoice, its lines and the payment.
-- VAT has been removed: every line's Vat is 0.
CREATE OR ALTER PROCEDURE dbo.spSaleComplete
    @CashierId INT, @CustomerType NVARCHAR(20), @CustomerRef NVARCHAR(50) = NULL,
    @DiscountPercent DECIMAL(5,2) = 0, @PaymentMode NVARCHAR(20), @PaymentRef NVARCHAR(100) = NULL,
    @CashTendered DECIMAL(18,2) = NULL, @OverrideApprovedBy INT = NULL,
    @Items dbo.SaleItemType READONLY,
    @SaleId INT OUTPUT, @InvoiceNo NVARCHAR(30) OUTPUT
AS
BEGIN
    SET NOCOUNT ON; SET XACT_ABORT ON;

    IF NOT EXISTS (SELECT 1 FROM @Items) THROW 50040, 'The cart cannot be finalized because it contains zero items.', 1;
    IF EXISTS (SELECT 1 FROM @Items WHERE Quantity <= 0) THROW 50041, 'Quantities must be positive whole numbers.', 1;
    IF @PaymentMode NOT IN ('Cash', 'Card', 'Mobile Wallet') THROW 50042, 'Unsupported payment mode.', 1;
    IF @PaymentMode <> 'Cash' AND ISNULL(LTRIM(RTRIM(@PaymentRef)), '') = ''
        THROW 50043, 'A successful gateway response is required for card and wallet payments.', 1;
    IF @DiscountPercent < 0 OR @DiscountPercent > 100 THROW 50048, 'Invalid discount rate.', 1;
    IF EXISTS (SELECT 1 FROM @Items WHERE OverridePrice IS NOT NULL)
       AND NOT EXISTS (SELECT 1 FROM dbo.Users WHERE UserId = @OverrideApprovedBy AND IsActive = 1 AND Role IN ('Administrator', 'StoreManager'))
        THROW 50044, 'Manual price overrides require supervisor or administrator authorization.', 1;

    DECLARE @Lines TABLE (ProductId INT PRIMARY KEY, Quantity INT NOT NULL, OverridePrice DECIMAL(18,2) NULL);
    INSERT @Lines SELECT ProductId, SUM(Quantity), MAX(OverridePrice) FROM @Items GROUP BY ProductId;

    DECLARE @Calc TABLE (ProductId INT PRIMARY KEY, SKU NVARCHAR(40), ProdName NVARCHAR(200), TaxGroup NVARCHAR(20),
                         Qty INT, UnitPrice DECIMAL(18,2), Gross DECIMAL(18,2), Disc
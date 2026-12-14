-- Optional sample records for a fresh, separate UMVC demo database.
-- Run the schema and starter seed first, with both scripts targeting umvc_canteen_demo.
USE umvc_canteen_demo;
SET NAMES utf8mb4 COLLATE utf8mb4_0900_ai_ci;
SET time_zone = '+00:00';

START TRANSACTION;

-- The fixture uses its own product codes and runs only once per demo database.
SET @seed_demo = DATABASE() = 'umvc_canteen_demo'
    AND (SELECT COUNT(*) FROM users WHERE Username IN ('demo.manager', 'demo.cashier', 'demo.clerk')) = 3
    AND NOT EXISTS (SELECT 1 FROM products WHERE ProductCode LIKE 'DEMO-%');
SET @demo_now = UTC_TIMESTAMP();
SET @demo_opened = @demo_now - INTERVAL 12 DAY;
SET @demo_manager = (SELECT UserID FROM users WHERE Username = 'demo.manager');
SET @demo_cashier = (SELECT UserID FROM users WHERE Username = 'demo.cashier');
SET @demo_clerk = (SELECT UserID FROM users WHERE Username = 'demo.clerk');

INSERT INTO products
    (CategoryID, ProductCode, ProductName, Description, CostPrice, SellingPrice, StockQuantity, CriticalStockLevel)
SELECT c.CategoryID, p.Code, p.Name, p.Description, p.Cost, p.Price, p.Stock, p.Critical
FROM (
    SELECT 'Beverages' CategoryName, 'DEMO-BEV-01' Code, 'Iced Coffee' Name, 'Chilled coffee with milk' Description,
        24.00 Cost, 45.00 Price, 36 Stock, 10 Critical
    UNION ALL SELECT 'Beverages', 'DEMO-BEV-02', 'Calamansi Juice', 'Bottled calamansi juice', 15.00, 28.00, 24, 8
    UNION ALL SELECT 'Snacks', 'DEMO-SNK-01', 'Banana Chips', 'Single-serve pouch', 14.00, 25.00, 20, 6
    UNION ALL SELECT 'Snacks', 'DEMO-SNK-02', 'Oat Cookies', 'Pack of three cookies', 16.00, 30.00, 4, 6
    UNION ALL SELECT 'Meals', 'DEMO-MEA-01', 'Chicken Adobo Rice Meal', 'Chicken adobo with steamed rice', 48.00, 75.00, 18, 5
    UNION ALL SELECT 'Meals', 'DEMO-MEA-02', 'Pork Tocino Rice Meal', 'Pork tocino with steamed rice', 45.00, 70.00, 12, 5
    UNION ALL SELECT 'Bakery & Pastries', 'DEMO-BAK-01', 'Cheese Ensaymada', 'Soft roll topped with cheese', 19.00, 35.00, 12, 4
    UNION ALL SELECT 'Bakery & Pastries', 'DEMO-BAK-02', 'Pandesal', 'Pack of four rolls', 12.00, 22.00, 0, 5
    UNION ALL SELECT 'Sandwiches & Wraps', 'DEMO-SAN-01', 'Tuna Sandwich', 'Tuna filling on sliced bread', 29.00, 48.00, 8, 3
    UNION ALL SELECT 'Noodles & Soups', 'DEMO-NDL-01', 'Pancit Canton', 'Stir-fried noodles', 35.00, 58.00, 6, 4
    UNION ALL SELECT 'Desserts', 'DEMO-DES-01', 'Leche Flan Cup', 'Individual custard dessert', 20.00, 36.00, 2, 5
    UNION ALL SELECT 'Fresh Fruit', 'DEMO-FRT-01', 'Sliced Mango', 'Chilled mango portion', 18.00, 32.00, 0, 4
) p JOIN categories c ON c.CategoryName = p.CategoryName
WHERE @seed_demo;

INSERT INTO inventory_transactions
    (MovementKey, ProductID, RecordedByUserID, MovementType, QuantityChange, QuantityAfter, Reference, RecordedAt)
SELECT UUID(), ProductID, @demo_clerk, 'Opening', StockQuantity, StockQuantity, 'DEMO-OPENING', @demo_opened
FROM products
WHERE @seed_demo AND ProductCode LIKE 'DEMO-%' AND StockQuantity > 0;

INSERT INTO suppliers (SupplierName, ContactPerson, Email, Address)
SELECT s.Name, s.Contact, s.Email, s.Address
FROM (
    SELECT 'Demo Northline Foods' Name, 'Jamie Cruz' Contact, 'orders@northline.example' Email, 'Tagum City' Address
    UNION ALL SELECT 'Demo Davao Fresh Produce', 'Alex Reyes', 'sales@davaofresh.example', 'Davao City'
    UNION ALL SELECT 'Demo Golden Oven Bakery', 'Maya Santos', 'orders@goldenoven.example', 'Panabo City'
) s
WHERE @seed_demo AND NOT EXISTS (SELECT 1 FROM suppliers WHERE SupplierName = s.Name);

INSERT INTO purchase_orders
    (PurchaseOrderNumber, SupplierID, CreatedByUserID, Status, CreatedAt, ExpectedDeliveryDate, Notes)
SELECT o.Number, s.SupplierID, @demo_manager, o.Status, @demo_now - INTERVAL 1 DAY,
    DATE(@demo_now) + INTERVAL 3 DAY, 'UMVC demo purchase order'
FROM (
    SELECT 'DEMO-PO-001' Number, 'Demo Northline Foods' Supplier, 'Ordered' Status
    UNION ALL SELECT 'DEMO-PO-002', 'Demo Davao Fresh Produce', 'Draft'
    UNION ALL SELECT 'DEMO-PO-003', 'Demo Golden Oven Bakery', 'Ordered'
) o
JOIN suppliers s ON s.SupplierID = (SELECT MIN(SupplierID) FROM suppliers WHERE SupplierName = o.Supplier)
WHERE @seed_demo;

INSERT INTO purchase_order_items (PurchaseOrderID, ProductID, QuantityOrdered, UnitCost)
SELECT o.PurchaseOrderID, p.ProductID, i.Units, p.CostPrice
FROM (
    SELECT 'DEMO-PO-001' Number, 'DEMO-SNK-02' Code, 24 Units
    UNION ALL SELECT 'DEMO-PO-001', 'DEMO-BEV-02', 30
    UNION ALL SELECT 'DEMO-PO-002', 'DEMO-FRT-01', 20
    UNION ALL SELECT 'DEMO-PO-003', 'DEMO-BAK-02', 30
    UNION ALL SELECT 'DEMO-PO-003', 'DEMO-BAK-01', 16
) i
JOIN purchase_orders o ON o.PurchaseOrderNumber = i.Number
JOIN products p ON p.ProductCode = i.Code
WHERE @seed_demo;

INSERT INTO sales (SaleNumber, CashierUserID, CashierNameSnapshot, Status, OpenedAt, PaidAt)
SELECT s.Number, @demo_cashier, u.FullName, 'Paid',
    TIMESTAMPADD(MINUTE, -2, s.PaidAt), s.PaidAt
FROM (
    SELECT 'DEMO-SALE-001' Number, @demo_now - INTERVAL 8 DAY PaidAt
    UNION ALL SELECT 'DEMO-SALE-002', @demo_now - INTERVAL 3 DAY
    UNION ALL SELECT 'DEMO-SALE-003', @demo_now - INTERVAL 1 DAY
    UNION ALL SELECT 'DEMO-SALE-004', CAST(@demo_now AS DATETIME)
) s JOIN users u ON u.UserID = @demo_cashier
WHERE @seed_demo;

INSERT INTO sale_items (SaleID, ProductID, ProductCodeSnapshot, ProductNameSnapshot, Quantity, UnitPrice, TaxAmount)
SELECT s.SaleID, p.ProductID, p.ProductCode, p.ProductName, i.Units, p.SellingPrice,
    ROUND(i.Units * p.SellingPrice * 0.08, 2)
FROM (
    SELECT 'DEMO-SALE-001' Number, 'DEMO-BEV-01' Code, 2 Units
    UNION ALL SELECT 'DEMO-SALE-002', 'DEMO-MEA-01', 1
    UNION ALL SELECT 'DEMO-SALE-003', 'DEMO-SNK-01', 3
    UNION ALL SELECT 'DEMO-SALE-004', 'DEMO-BAK-01', 2
) i
JOIN sales s ON s.SaleNumber = i.Number
JOIN products p ON p.ProductCode = i.Code
WHERE @seed_demo;

INSERT INTO payments (SaleID, Method, Amount, CashTendered)
SELECT s.SaleID, 'Cash', SUM(i.Quantity * i.UnitPrice + i.TaxAmount),
    CEIL(SUM(i.Quantity * i.UnitPrice + i.TaxAmount) / 10) * 10
FROM sales s JOIN sale_items i ON i.SaleID = s.SaleID
WHERE @seed_demo AND s.SaleNumber LIKE 'DEMO-SALE-%'
GROUP BY s.SaleID;

INSERT INTO inventory_transactions
    (MovementKey, ProductID, RecordedByUserID, SaleItemID, MovementType, QuantityChange, QuantityAfter, Reference, RecordedAt)
SELECT UUID(), p.ProductID, @demo_cashier, i.SaleItemID, 'Sale', -i.Quantity,
    p.StockQuantity - i.Quantity, s.SaleNumber, s.PaidAt
FROM sale_items i JOIN sales s ON s.SaleID = i.SaleID JOIN products p ON p.ProductID = i.ProductID
WHERE @seed_demo AND s.SaleNumber LIKE 'DEMO-SALE-%';

-- Each sample sale uses a different product, so each seeded product has at most one debit.
UPDATE products p
JOIN inventory_transactions m ON m.ProductID = p.ProductID AND m.Reference LIKE 'DEMO-SALE-%'
SET p.StockQuantity = m.QuantityAfter
WHERE @seed_demo AND p.ProductCode LIKE 'DEMO-%';

-- Activity examples describe the records inserted by this fixture and stay in the demo database.
INSERT INTO audit_logs (ActorUserID, Action, TargetType, TargetID, Details, OccurredAt)
SELECT @demo_manager, 'Product created', 'Product', CAST(ProductID AS CHAR),
    JSON_OBJECT('message', CONCAT('Demo product: ', ProductName)), @demo_opened
FROM products WHERE @seed_demo AND ProductCode LIKE 'DEMO-%'
UNION ALL
SELECT @demo_manager, 'Supplier created', 'Supplier', CAST(SupplierID AS CHAR),
    JSON_OBJECT('message', SupplierName), @demo_opened
FROM suppliers WHERE @seed_demo AND SupplierName IN ('Demo Northline Foods', 'Demo Davao Fresh Produce', 'Demo Golden Oven Bakery')
UNION ALL
SELECT @demo_manager, 'Purchase order created', 'PurchaseOrder', CAST(PurchaseOrderID AS CHAR),
    JSON_OBJECT('message', PurchaseOrderNumber), CreatedAt
FROM purchase_orders WHERE @seed_demo AND PurchaseOrderNumber LIKE 'DEMO-PO-%'
UNION ALL
SELECT @demo_cashier, 'Sale completed', 'Sale', CAST(SaleID AS CHAR),
    JSON_OBJECT('message', SaleNumber), PaidAt
FROM sales WHERE @seed_demo AND SaleNumber LIKE 'DEMO-SALE-%';

COMMIT;

SELECT IF(@seed_demo, 'Demo data installed.', 'No changes: demo data already exists or starter data is missing.') AS Result;

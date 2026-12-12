-- Optional development seed. Run after 01_create_schema.sql.
-- Demo accounts are inactive and have no usable password or manager PIN.
-- To provision a real account, supply an encoded password hash from your
-- authentication implementation before activating it. Set ManagerPinHash
-- only when a manager PIN is enrolled through an authorization workflow.

USE umvc_canteen_inventory_system;

START TRANSACTION;

INSERT INTO roles (RoleName, Description)
VALUES
    ('Admin', 'Manage users, products, pricing and approvals'),
    ('Cashier', 'Process sales and request refunds or voids'),
    ('InventoryClerk', 'Maintain inventory and post stock movements')
ON DUPLICATE KEY UPDATE RoleID = roles.RoleID;

INSERT INTO users (RoleID, Username, FullName, PasswordHash, ManagerPinHash, IsActive)
SELECT r.RoleID, example.Username, example.FullName, '!UNPROVISIONED', NULL, FALSE
FROM (
    SELECT 'Admin' AS RoleName, 'demo.manager' AS Username, 'Demo Manager' AS FullName
    UNION ALL SELECT 'Cashier', 'demo.cashier', 'Demo Cashier'
    UNION ALL SELECT 'InventoryClerk', 'demo.clerk', 'Demo Inventory Clerk'
) AS example
JOIN roles AS r ON r.RoleName = example.RoleName
ON DUPLICATE KEY UPDATE UserID = users.UserID;

INSERT INTO categories (CategoryName, Description)
VALUES
    ('Beverages', 'Drinks sold in the canteen'),
    ('Snacks', 'Packaged snacks'),
    ('Meals', 'Prepared canteen meals'),
    ('Bakery & Pastries', 'Pandesal, ensaymada, rolls, and other baked goods'),
    ('Sandwiches & Wraps', 'Filled sandwiches, wraps, and other handheld meals'),
    ('Noodles & Soups', 'Pancit, sopas, mami, and other soups or noodle dishes'),
    ('Desserts', 'Leche flan, fruit jelly, and other sweet treats'),
    ('Fresh Fruit', 'Bananas, mango slices, and other fresh fruit portions')
ON DUPLICATE KEY UPDATE CategoryID = categories.CategoryID;

-- Opening stock is zero. Post a ledger movement when actual stock is received.
INSERT INTO products
    (CategoryID, ProductCode, Barcode, ProductName, CostPrice, SellingPrice)
SELECT c.CategoryID, example.ProductCode, NULL, example.ProductName,
       example.CostPrice, example.SellingPrice
FROM (
    SELECT 'Beverages' AS CategoryName, 'BEV-001' AS ProductCode,
           'Bottled Water' AS ProductName, 10.00 AS CostPrice, 15.00 AS SellingPrice
    UNION ALL SELECT 'Snacks', 'SNK-001', 'Crackers', 8.00, 12.00
    UNION ALL SELECT 'Meals', 'MEA-001', 'Rice Meal', 35.00, 50.00
) AS example
JOIN categories AS c ON c.CategoryName = example.CategoryName
ON DUPLICATE KEY UPDATE ProductID = products.ProductID;

COMMIT;

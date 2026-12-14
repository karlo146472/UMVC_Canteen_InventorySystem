-- Select the application database before running this migration.
-- This adds an optional supplier link and preserves existing products.
SET @add_supplier_column = IF(
    EXISTS (
        SELECT 1 FROM information_schema.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'products' AND COLUMN_NAME = 'SupplierID'
    ),
    'SELECT 1',
    'ALTER TABLE products ADD COLUMN SupplierID INT NULL DEFAULT NULL'
);
PREPARE product_supplier_column FROM @add_supplier_column;
EXECUTE product_supplier_column;
DEALLOCATE PREPARE product_supplier_column;

SET @add_supplier_fk = IF(
    EXISTS (
        SELECT 1 FROM information_schema.KEY_COLUMN_USAGE
        WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'products' AND COLUMN_NAME = 'SupplierID'
            AND REFERENCED_TABLE_NAME = 'suppliers' AND REFERENCED_COLUMN_NAME = 'SupplierID'
    ),
    'SELECT 1',
    'ALTER TABLE products ADD CONSTRAINT fk_products_SupplierID FOREIGN KEY (SupplierID) REFERENCES suppliers (SupplierID)'
);
PREPARE product_supplier_fk FROM @add_supplier_fk;
EXECUTE product_supplier_fk;
DEALLOCATE PREPARE product_supplier_fk;

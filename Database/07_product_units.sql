-- Select the application database before running this migration.
SET @add_unit_column = IF(
    EXISTS (SELECT 1 FROM information_schema.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'products' AND COLUMN_NAME = 'UnitOfMeasurement'),
    'SELECT 1',
    'ALTER TABLE products ADD COLUMN UnitOfMeasurement VARCHAR(16) NULL'
);
PREPARE unit_column FROM @add_unit_column;
EXECUTE unit_column;
DEALLOCATE PREPARE unit_column;

SET @add_unit_column = IF(
    EXISTS (SELECT 1 FROM information_schema.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'sale_items' AND COLUMN_NAME = 'UnitOfMeasurementSnapshot'),
    'SELECT 1',
    'ALTER TABLE sale_items ADD COLUMN UnitOfMeasurementSnapshot VARCHAR(16) NULL'
);
PREPARE unit_column FROM @add_unit_column;
EXECUTE unit_column;
DEALLOCATE PREPARE unit_column;

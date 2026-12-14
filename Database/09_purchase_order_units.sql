-- Select the application database before running this migration.
-- Earlier order lines remain unassigned because their order-time units are unknown.
SET @add_order_unit = IF(
    EXISTS (SELECT 1 FROM information_schema.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'purchase_order_items'
            AND COLUMN_NAME = 'UnitOfMeasurementSnapshot'),
    'SELECT 1',
    'ALTER TABLE purchase_order_items ADD COLUMN UnitOfMeasurementSnapshot VARCHAR(16) NULL'
);
PREPARE order_unit_column FROM @add_order_unit;
EXECUTE order_unit_column;
DEALLOCATE PREPARE order_unit_column;

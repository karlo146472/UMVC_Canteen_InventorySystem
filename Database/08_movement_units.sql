-- Select the application database before running this migration.
-- Earlier movements remain unlabeled because their original units are unknown.
SET @add_movement_unit = IF(
    EXISTS (SELECT 1 FROM information_schema.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'inventory_transactions'
            AND COLUMN_NAME = 'UnitOfMeasurementSnapshot'),
    'SELECT 1',
    'ALTER TABLE inventory_transactions ADD COLUMN UnitOfMeasurementSnapshot VARCHAR(16) NULL'
);
PREPARE movement_unit_column FROM @add_movement_unit;
EXECUTE movement_unit_column;
DEALLOCATE PREPARE movement_unit_column;

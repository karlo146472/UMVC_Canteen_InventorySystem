-- Select the application database before running this migration.
-- Leave legacy name parts empty until an administrator reviews and saves them.
SET @add_name_column = IF(
    EXISTS (SELECT 1 FROM information_schema.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'users' AND COLUMN_NAME = 'FirstName'),
    'SELECT 1',
    'ALTER TABLE users ADD COLUMN FirstName VARCHAR(100) NULL'
);
PREPARE user_name_column FROM @add_name_column;
EXECUTE user_name_column;
DEALLOCATE PREPARE user_name_column;

SET @add_name_column = IF(
    EXISTS (SELECT 1 FROM information_schema.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'users' AND COLUMN_NAME = 'MiddleName'),
    'SELECT 1',
    'ALTER TABLE users ADD COLUMN MiddleName VARCHAR(100) NULL'
);
PREPARE user_name_column FROM @add_name_column;
EXECUTE user_name_column;
DEALLOCATE PREPARE user_name_column;

SET @add_name_column = IF(
    EXISTS (SELECT 1 FROM information_schema.COLUMNS
        WHERE TABLE_SCHEMA = DATABASE() AND TABLE_NAME = 'users' AND COLUMN_NAME = 'LastName'),
    'SELECT 1',
    'ALTER TABLE users ADD COLUMN LastName VARCHAR(100) NULL'
);
PREPARE user_name_column FROM @add_name_column;
EXECUTE user_name_column;
DEALLOCATE PREPARE user_name_column;

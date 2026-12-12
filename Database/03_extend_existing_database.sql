-- Run against the existing deployment that uses stock_movements and refund_requests.
-- Apply once. All new columns are nullable to preserve rows created before the app was integrated.
USE umvc_canteen;

ALTER TABLE users ADD COLUMN ManagerPinHash VARCHAR(255) NULL;

ALTER TABLE sales
    ADD COLUMN CashierNameSnapshot VARCHAR(100) NULL,
    ADD COLUMN Subtotal DECIMAL(12,2) NULL,
    ADD COLUMN TaxAmount DECIMAL(12,2) NULL;

ALTER TABLE sale_items
    ADD COLUMN ProductNameSnapshot VARCHAR(100) NULL,
    ADD COLUMN ProductCodeSnapshot VARCHAR(30) NULL,
    ADD COLUMN TaxAmount DECIMAL(12,2) NULL;
                                                                                                                                                            
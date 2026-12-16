-- UMVC Canteen Inventory System
-- Fresh installation on MySQL 8.4. Run with a client that stops on SQL errors.
-- CREATE DATABASE fails if umvc_canteen_inventory_system already exists. Plan a migration for
-- an existing catalog.
-- Foreign keys use MySQL's default NO ACTION, equivalent to RESTRICT in InnoDB.
-- Checkout, stock posting, approvals, and other cross-table rules belong in
-- the application's MySql.Data transactions. See documentation/DatabaseSchemaReview.md.

CREATE DATABASE umvc_canteen_inventory_system
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_0900_ai_ci;

USE umvc_canteen_inventory_system;

-- The application must configure its own writing sessions to use UTC as well.
SET SESSION time_zone = '+00:00';

CREATE TABLE roles (
    RoleID INT NOT NULL AUTO_INCREMENT,
    RoleName VARCHAR(30) NOT NULL,
    Description VARCHAR(255) NULL DEFAULT NULL,

    PRIMARY KEY (RoleID),
    UNIQUE KEY uq_roles_RoleName (RoleName),

    CONSTRAINT ck_roles_name CHECK (CHAR_LENGTH(TRIM(RoleName)) > 0)
) ENGINE = InnoDB;

CREATE TABLE users (
    UserID INT NOT NULL AUTO_INCREMENT,
    RoleID INT NOT NULL,
    Username VARCHAR(80) NOT NULL,
    FullName VARCHAR(120) NOT NULL,
    FirstName VARCHAR(100) NULL,
    MiddleName VARCHAR(100) NULL,
    LastName VARCHAR(100) NULL,
    PasswordHash VARCHAR(255) NOT NULL,
    ManagerPinHash VARCHAR(255) NULL DEFAULT NULL,
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),

    PRIMARY KEY (UserID),
    UNIQUE KEY uq_users_Username (Username),
    KEY ix_users_role_active (RoleID, IsActive),

    CONSTRAINT fk_users_RoleID
        FOREIGN KEY (RoleID) REFERENCES roles (RoleID),

    CONSTRAINT ck_users_username CHECK (CHAR_LENGTH(TRIM(Username)) > 0),
    CONSTRAINT ck_users_name CHECK (CHAR_LENGTH(TRIM(FullName)) > 0),
    CONSTRAINT ck_users_password_hash CHECK (CHAR_LENGTH(TRIM(PasswordHash)) > 0),
    CONSTRAINT ck_users_active CHECK (IsActive IN (0, 1))
) ENGINE = InnoDB;

CREATE TABLE register_opening_floats (
    BusinessDate DATE NOT NULL,
    Amount DECIMAL(14,2) NOT NULL,
    RecordedByUserID INT NOT NULL,
    RecordedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    PRIMARY KEY (BusinessDate, RecordedByUserID),
    CONSTRAINT fk_opening_float_user FOREIGN KEY (RecordedByUserID) REFERENCES users (UserID),
    CONSTRAINT ck_opening_float_amount CHECK (Amount >= 0)
) ENGINE = InnoDB;

CREATE TABLE categories (
    CategoryID INT NOT NULL AUTO_INCREMENT,
    CategoryName VARCHAR(100) NOT NULL,
    Description VARCHAR(255) NULL DEFAULT NULL,
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,

    PRIMARY KEY (CategoryID),
    UNIQUE KEY uq_categories_CategoryName (CategoryName),

    CONSTRAINT ck_categories_name CHECK (CHAR_LENGTH(TRIM(CategoryName)) > 0),
    CONSTRAINT ck_categories_active CHECK (IsActive IN (0, 1))
) ENGINE = InnoDB;

CREATE TABLE products (
    ProductID INT NOT NULL AUTO_INCREMENT,
    CategoryID INT NOT NULL,
    ProductCode VARCHAR(30) NOT NULL,
    Barcode VARCHAR(64) COLLATE utf8mb4_0900_bin NULL DEFAULT NULL,
    ProductName VARCHAR(100) NOT NULL,
    UnitOfMeasurement VARCHAR(16) NULL,
    Description TEXT NULL DEFAULT NULL,
    CostPrice DECIMAL(14,2) NOT NULL,
    SellingPrice DECIMAL(14,2) NOT NULL,
    StockQuantity INT NOT NULL DEFAULT 0,
    CriticalStockLevel INT NOT NULL DEFAULT 0,
    ImagePath VARCHAR(255) NULL DEFAULT NULL,
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,

    PRIMARY KEY (ProductID),
    UNIQUE KEY uq_products_ProductCode (ProductCode),
    UNIQUE KEY uq_products_Barcode (Barcode),
    KEY ix_products_category_active_name (CategoryID, IsActive, ProductName),
    KEY ix_products_active_name (IsActive, ProductName),

    CONSTRAINT fk_products_CategoryID
        FOREIGN KEY (CategoryID) REFERENCES categories (CategoryID),

    CONSTRAINT ck_products_code CHECK (CHAR_LENGTH(TRIM(ProductCode)) > 0),
    CONSTRAINT ck_products_barcode CHECK (Barcode IS NULL OR CHAR_LENGTH(TRIM(Barcode)) > 0),
    CONSTRAINT ck_products_name CHECK (CHAR_LENGTH(TRIM(ProductName)) > 0),
    CONSTRAINT ck_products_prices CHECK (SellingPrice >= 0 AND CostPrice >= 0),
    CONSTRAINT ck_products_stock CHECK (StockQuantity >= 0 AND CriticalStockLevel >= 0),
    CONSTRAINT ck_products_active CHECK (IsActive IN (0, 1))
) ENGINE = InnoDB;

CREATE TABLE sales (
    SaleID INT NOT NULL AUTO_INCREMENT,
    SaleNumber VARCHAR(40) NOT NULL,
    CashierUserID INT NOT NULL,
    CashierNameSnapshot VARCHAR(120) NOT NULL,
    Status ENUM('Open', 'Paid', 'Voided') NOT NULL DEFAULT 'Open',
    OpenedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    PaidAt DATETIME(6) NULL DEFAULT NULL,

    PRIMARY KEY (SaleID),
    UNIQUE KEY uq_sales_SaleNumber (SaleNumber),
    KEY ix_sales_status_paid (Status, PaidAt),
    KEY ix_sales_cashier_paid (CashierUserID, PaidAt),

    CONSTRAINT fk_sales_CashierUserID
        FOREIGN KEY (CashierUserID) REFERENCES users (UserID),

    CONSTRAINT ck_sales_number CHECK (CHAR_LENGTH(TRIM(SaleNumber)) > 0),
    CONSTRAINT ck_sales_paid_at CHECK (
        (Status = 'Paid' AND PaidAt IS NOT NULL AND PaidAt >= OpenedAt)
        OR (Status IN ('Open', 'Voided') AND PaidAt IS NULL)
    )
) ENGINE = InnoDB;

CREATE TABLE sale_items (
    SaleItemID INT NOT NULL AUTO_INCREMENT,
    SaleID INT NOT NULL,
    ProductID INT NOT NULL,
    ProductCodeSnapshot VARCHAR(30) NOT NULL,
    UnitOfMeasurementSnapshot VARCHAR(16) NULL,
    ProductNameSnapshot VARCHAR(100) NOT NULL,
    Quantity INT NOT NULL,
    UnitPrice DECIMAL(14,2) NOT NULL,
    TaxAmount DECIMAL(14,2) NOT NULL DEFAULT 0.00,

    PRIMARY KEY (SaleItemID),
    KEY ix_sale_items_sale (SaleID),
    KEY ix_sale_items_product_sale (ProductID, SaleID),

    CONSTRAINT fk_sale_items_SaleID
        FOREIGN KEY (SaleID) REFERENCES sales (SaleID),
    CONSTRAINT fk_sale_items_ProductID
        FOREIGN KEY (ProductID) REFERENCES products (ProductID),

    CONSTRAINT ck_sale_items_quantity CHECK (Quantity > 0),
    CONSTRAINT ck_sale_items_money CHECK (UnitPrice >= 0 AND TaxAmount >= 0)
) ENGINE = InnoDB;

CREATE TABLE payments (
    PaymentID INT NOT NULL AUTO_INCREMENT,
    SaleID INT NOT NULL,
    Method ENUM('Cash', 'Card') NOT NULL,
    Amount DECIMAL(14,2) NOT NULL,
    CashTendered DECIMAL(14,2) NULL DEFAULT NULL,
    ExternalReference VARCHAR(100) NULL DEFAULT NULL,

    PRIMARY KEY (PaymentID),
    UNIQUE KEY uq_payments_SaleID (SaleID),

    CONSTRAINT fk_payments_SaleID
        FOREIGN KEY (SaleID) REFERENCES sales (SaleID),

    CONSTRAINT ck_payments_amount CHECK (Amount >= 0),
    CONSTRAINT ck_payments_method CHECK (
        (Method = 'Cash' AND CashTendered IS NOT NULL AND CashTendered >= Amount
            AND ExternalReference IS NULL)
        OR (Method = 'Card' AND CashTendered IS NULL)
    )
) ENGINE = InnoDB;

CREATE TABLE suppliers (
    SupplierID INT NOT NULL AUTO_INCREMENT,
    SupplierName VARCHAR(150) NOT NULL,
    ContactPerson VARCHAR(120) NULL DEFAULT NULL,
    Phone VARCHAR(40) NULL DEFAULT NULL,
    Email VARCHAR(254) NULL DEFAULT NULL,
    Address VARCHAR(255) NULL DEFAULT NULL,
    IsActive BOOLEAN NOT NULL DEFAULT TRUE,

    PRIMARY KEY (SupplierID),
    KEY ix_suppliers_name (SupplierName),

    CONSTRAINT ck_suppliers_name CHECK (CHAR_LENGTH(TRIM(SupplierName)) > 0),
    CONSTRAINT ck_suppliers_active CHECK (IsActive IN (0, 1))
) ENGINE = InnoDB;

ALTER TABLE products
    ADD COLUMN SupplierID INT NULL DEFAULT NULL,
    ADD CONSTRAINT fk_products_SupplierID
        FOREIGN KEY (SupplierID) REFERENCES suppliers (SupplierID);

CREATE TABLE purchase_orders (
    PurchaseOrderID INT NOT NULL AUTO_INCREMENT,
    PurchaseOrderNumber VARCHAR(40) NOT NULL,
    SupplierID INT NOT NULL,
    CreatedByUserID INT NOT NULL,
    Status ENUM('Draft', 'Ordered', 'Closed', 'Cancelled') NOT NULL DEFAULT 'Draft',
    CreatedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    ExpectedDeliveryDate DATE NULL DEFAULT NULL,
    Notes VARCHAR(500) NULL DEFAULT NULL,

    PRIMARY KEY (PurchaseOrderID),
    UNIQUE KEY uq_po_PurchaseOrderNumber (PurchaseOrderNumber),
    KEY ix_po_supplier_created (SupplierID, CreatedAt),
    KEY ix_po_creator (CreatedByUserID),
    KEY ix_po_status_delivery (Status, ExpectedDeliveryDate),

    CONSTRAINT fk_po_SupplierID
        FOREIGN KEY (SupplierID) REFERENCES suppliers (SupplierID),
    CONSTRAINT fk_po_CreatedByUserID
        FOREIGN KEY (CreatedByUserID) REFERENCES users (UserID),

    CONSTRAINT ck_po_number CHECK (CHAR_LENGTH(TRIM(PurchaseOrderNumber)) > 0)
) ENGINE = InnoDB;

CREATE TABLE purchase_order_items (
    PurchaseOrderItemID INT NOT NULL AUTO_INCREMENT,
    PurchaseOrderID INT NOT NULL,
    ProductID INT NOT NULL,
    QuantityOrdered INT NOT NULL,
    UnitOfMeasurementSnapshot VARCHAR(16) NULL,
    UnitCost DECIMAL(14,2) NOT NULL,

    PRIMARY KEY (PurchaseOrderItemID),
    KEY ix_po_items_order (PurchaseOrderID),
    KEY ix_po_items_product (ProductID),

    CONSTRAINT fk_po_items_PurchaseOrderID
        FOREIGN KEY (PurchaseOrderID) REFERENCES purchase_orders (PurchaseOrderID),
    CONSTRAINT fk_po_items_ProductID
        FOREIGN KEY (ProductID) REFERENCES products (ProductID),

    CONSTRAINT ck_po_items_quantity CHECK (QuantityOrdered > 0),
    CONSTRAINT ck_po_items_cost CHECK (UnitCost >= 0)
) ENGINE = InnoDB;

CREATE TABLE stock_adjustments (
    AdjustmentID INT NOT NULL AUTO_INCREMENT,
    Reason VARCHAR(255) NOT NULL,
    Reference VARCHAR(80) NULL DEFAULT NULL,

    PRIMARY KEY (AdjustmentID),

    CONSTRAINT ck_stock_adjustments_reason CHECK (CHAR_LENGTH(TRIM(Reason)) > 0)
) ENGINE = InnoDB;

CREATE TABLE refunds (
    RefundID INT NOT NULL AUTO_INCREMENT,
    RequestKey CHAR(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
    SaleID INT NOT NULL,
    RequestedByUserID INT NOT NULL,
    DecidedByUserID INT NULL DEFAULT NULL,
    CompletedByUserID INT NULL DEFAULT NULL,
    Status ENUM('Pending', 'Approved', 'Rejected', 'Cancelled', 'Completed') NOT NULL DEFAULT 'Pending',
    Reason VARCHAR(255) NOT NULL,
    RequestedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    DecidedAt DATETIME(6) NULL DEFAULT NULL,
    CompletedAt DATETIME(6) NULL DEFAULT NULL,
    ExternalReference VARCHAR(100) NULL DEFAULT NULL,

    PRIMARY KEY (RefundID),
    UNIQUE KEY uq_refunds_RequestKey (RequestKey),
    KEY ix_refunds_sale_status (SaleID, Status),
    KEY ix_refunds_requester_date (RequestedByUserID, RequestedAt),
    KEY ix_refunds_decision_user (DecidedByUserID),
    KEY ix_refunds_completion_user (CompletedByUserID),
    KEY ix_refunds_status_completed (Status, CompletedAt),

    CONSTRAINT fk_refunds_SaleID
        FOREIGN KEY (SaleID) REFERENCES sales (SaleID),
    CONSTRAINT fk_refunds_RequestedByUserID
        FOREIGN KEY (RequestedByUserID) REFERENCES users (UserID),
    CONSTRAINT fk_refunds_DecidedByUserID
        FOREIGN KEY (DecidedByUserID) REFERENCES users (UserID),
    CONSTRAINT fk_refunds_CompletedByUserID
        FOREIGN KEY (CompletedByUserID) REFERENCES users (UserID),

    CONSTRAINT ck_refunds_request_key CHECK (IS_UUID(RequestKey) = 1),
    CONSTRAINT ck_refunds_reason CHECK (CHAR_LENGTH(TRIM(Reason)) > 0),
    CONSTRAINT ck_refunds_decision CHECK (
        (Status IN ('Approved', 'Rejected', 'Completed')
            AND DecidedByUserID IS NOT NULL AND DecidedAt >= RequestedAt
            AND DecidedAt IS NOT NULL)
        OR (Status IN ('Pending', 'Cancelled')
            AND DecidedByUserID IS NULL AND DecidedAt IS NULL)
    ),
    CONSTRAINT ck_refunds_completion CHECK (
        (Status = 'Completed' AND CompletedByUserID IS NOT NULL
            AND CompletedAt IS NOT NULL AND CompletedAt >= DecidedAt)
        OR (Status <> 'Completed' AND CompletedByUserID IS NULL
            AND CompletedAt IS NULL AND ExternalReference IS NULL)
    )
) ENGINE = InnoDB;

CREATE TABLE refund_items (
    RefundItemID INT NOT NULL AUTO_INCREMENT,
    RefundID INT NOT NULL,
    SaleItemID INT NOT NULL,
    Quantity INT NOT NULL,
    RefundSubtotal DECIMAL(14,2) NOT NULL,
    RefundTax DECIMAL(14,2) NOT NULL DEFAULT 0.00,
    RestockQuantity INT NOT NULL DEFAULT 0,

    PRIMARY KEY (RefundItemID),
    UNIQUE KEY uq_refund_items_refund_sale_item (RefundID, SaleItemID),
    KEY ix_refund_items_sale_item (SaleItemID),

    CONSTRAINT fk_refund_items_RefundID
        FOREIGN KEY (RefundID) REFERENCES refunds (RefundID),
    CONSTRAINT fk_refund_items_SaleItemID
        FOREIGN KEY (SaleItemID) REFERENCES sale_items (SaleItemID),

    CONSTRAINT ck_refund_items_quantity CHECK (Quantity > 0 AND RestockQuantity BETWEEN 0 AND Quantity),
    CONSTRAINT ck_refund_items_money CHECK (RefundSubtotal >= 0 AND RefundTax >= 0)
) ENGINE = InnoDB;

CREATE TABLE voids (
    VoidID INT NOT NULL AUTO_INCREMENT,
    RequestKey CHAR(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
    SaleID INT NOT NULL,
    RequestedByUserID INT NOT NULL,
    DecidedByUserID INT NULL DEFAULT NULL,
    Status ENUM('Pending', 'Approved', 'Rejected', 'Cancelled') NOT NULL DEFAULT 'Pending',
    Reason VARCHAR(255) NOT NULL,
    RequestedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),
    DecidedAt DATETIME(6) NULL DEFAULT NULL,

    PRIMARY KEY (VoidID),
    UNIQUE KEY uq_voids_RequestKey (RequestKey),
    KEY ix_voids_sale_status (SaleID, Status),
    KEY ix_voids_requester_date (RequestedByUserID, RequestedAt),
    KEY ix_voids_decision_user_date (DecidedByUserID, DecidedAt),

    CONSTRAINT fk_voids_SaleID
        FOREIGN KEY (SaleID) REFERENCES sales (SaleID),
    CONSTRAINT fk_voids_RequestedByUserID
        FOREIGN KEY (RequestedByUserID) REFERENCES users (UserID),
    CONSTRAINT fk_voids_DecidedByUserID
        FOREIGN KEY (DecidedByUserID) REFERENCES users (UserID),

    CONSTRAINT ck_voids_request_key CHECK (IS_UUID(RequestKey) = 1),
    CONSTRAINT ck_voids_reason CHECK (CHAR_LENGTH(TRIM(Reason)) > 0),
    CONSTRAINT ck_voids_decision CHECK (
        (Status IN ('Approved', 'Rejected')
            AND DecidedByUserID IS NOT NULL AND DecidedAt >= RequestedAt
            AND DecidedAt IS NOT NULL)
        OR (Status IN ('Pending', 'Cancelled')
            AND DecidedByUserID IS NULL AND DecidedAt IS NULL)
    )
) ENGINE = InnoDB;

CREATE TABLE inventory_transactions (
    UnitOfMeasurementSnapshot VARCHAR(16) NULL,
    InventoryTransactionID INT NOT NULL AUTO_INCREMENT,
    MovementKey CHAR(36) CHARACTER SET ascii COLLATE ascii_general_ci NOT NULL,
    ProductID INT NOT NULL,
    RecordedByUserID INT NOT NULL,
    AdjustmentID INT NULL DEFAULT NULL,
    SaleItemID INT NULL DEFAULT NULL,
    RefundItemID INT NULL DEFAULT NULL,
    PurchaseOrderItemID INT NULL DEFAULT NULL,
    SupplierID INT NULL DEFAULT NULL,
    MovementType ENUM('Opening', 'StockIn', 'StockOut', 'Adjustment', 'Sale', 'RefundRestock') NOT NULL,
    QuantityChange INT NOT NULL,
    QuantityAfter INT NOT NULL,
    Reference VARCHAR(80) NULL DEFAULT NULL,
    Notes VARCHAR(500) NULL DEFAULT NULL,
    RecordedAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),

    PRIMARY KEY (InventoryTransactionID),
    UNIQUE KEY uq_inventory_MovementKey (MovementKey),
    UNIQUE KEY uq_inventory_SaleItemID (SaleItemID),
    UNIQUE KEY uq_inventory_RefundItemID (RefundItemID),
    UNIQUE KEY uq_inventory_adjustment_product (AdjustmentID, ProductID),
    KEY ix_inventory_product_history (ProductID, InventoryTransactionID),
    KEY ix_inventory_recorder_date (RecordedByUserID, RecordedAt),
    KEY ix_inventory_type_date (MovementType, RecordedAt),
    KEY ix_inventory_po_item (PurchaseOrderItemID),
    KEY ix_inventory_supplier (SupplierID),

    CONSTRAINT fk_inventory_ProductID
        FOREIGN KEY (ProductID) REFERENCES products (ProductID),
    CONSTRAINT fk_inventory_RecordedByUserID
        FOREIGN KEY (RecordedByUserID) REFERENCES users (UserID),
    CONSTRAINT fk_inventory_AdjustmentID
        FOREIGN KEY (AdjustmentID) REFERENCES stock_adjustments (AdjustmentID),
    CONSTRAINT fk_inventory_SaleItemID
        FOREIGN KEY (SaleItemID) REFERENCES sale_items (SaleItemID),
    CONSTRAINT fk_inventory_RefundItemID
        FOREIGN KEY (RefundItemID) REFERENCES refund_items (RefundItemID),
    CONSTRAINT fk_inventory_PurchaseOrderItemID
        FOREIGN KEY (PurchaseOrderItemID) REFERENCES purchase_order_items (PurchaseOrderItemID),
    CONSTRAINT fk_inventory_SupplierID
        FOREIGN KEY (SupplierID) REFERENCES suppliers (SupplierID),

    CONSTRAINT ck_inventory_movement_key CHECK (IS_UUID(MovementKey) = 1),
    CONSTRAINT ck_inventory_balance CHECK (QuantityAfter >= 0),
    CONSTRAINT ck_inventory_sign CHECK (
        (MovementType IN ('Opening', 'StockIn', 'RefundRestock') AND QuantityChange > 0)
        OR (MovementType IN ('StockOut', 'Sale') AND QuantityChange < 0)
        OR (MovementType = 'Adjustment' AND QuantityChange <> 0)
    ),
    CONSTRAINT ck_inventory_source CHECK (
        (MovementType = 'Adjustment') = (AdjustmentID IS NOT NULL)
        AND (MovementType = 'Sale') = (SaleItemID IS NOT NULL)
        AND (MovementType = 'RefundRestock') = (RefundItemID IS NOT NULL)
        AND (PurchaseOrderItemID IS NULL OR MovementType = 'StockIn')
        AND (SupplierID IS NULL OR (MovementType = 'StockIn' AND PurchaseOrderItemID IS NULL))
    )
) ENGINE = InnoDB;

CREATE TABLE audit_logs (
    AuditLogID BIGINT NOT NULL AUTO_INCREMENT,
    ActorUserID INT NOT NULL,
    Action VARCHAR(60) NOT NULL,
    TargetType VARCHAR(40) NULL DEFAULT NULL,
    TargetID VARCHAR(64) NULL DEFAULT NULL,
    Details JSON NULL DEFAULT NULL,
    OccurredAt DATETIME(6) NOT NULL DEFAULT CURRENT_TIMESTAMP(6),

    PRIMARY KEY (AuditLogID),
    KEY ix_audit_logs_actor_date (ActorUserID, OccurredAt),
    KEY ix_audit_logs_target_date (TargetType, TargetID, OccurredAt),
    KEY ix_audit_logs_date (OccurredAt),

    CONSTRAINT fk_audit_logs_ActorUserID
        FOREIGN KEY (ActorUserID) REFERENCES users (UserID),

    CONSTRAINT ck_audit_logs_action CHECK (CHAR_LENGTH(TRIM(Action)) > 0),
    CONSTRAINT ck_audit_logs_target CHECK ((TargetType IS NULL) = (TargetID IS NULL))
) ENGINE = InnoDB;

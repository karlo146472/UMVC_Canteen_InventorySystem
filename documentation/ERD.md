# UMVC Canteen Inventory System ERD

This diagram follows the MySQL schema in [Database/01_create_schema.sql](../Database/01_create_schema.sql). It includes purchasing, stock movements, POS, account-level opening floats, and activity logs. The diagram describes the project schema rather than a particular database installation.

```mermaid
erDiagram
    roles ||..o{ users : RoleID
    users ||--o{ register_opening_floats : RecordedByUserID
    categories ||..o{ products : CategoryID
    suppliers o|..o{ products : SupplierID
    users ||..o{ sales : CashierUserID
    sales ||..o{ sale_items : SaleID
    products ||..o{ sale_items : ProductID
    sales ||..o| payments : SaleID
    suppliers ||..o{ purchase_orders : SupplierID
    users ||..o{ purchase_orders : CreatedByUserID
    purchase_orders ||..o{ purchase_order_items : PurchaseOrderID
    products ||..o{ purchase_order_items : ProductID
    sales ||..o{ refunds : SaleID
    users ||..o{ refunds : RequestedByUserID
    users o|..o{ refunds : DecidedByUserID
    users o|..o{ refunds : CompletedByUserID
    refunds ||..o{ refund_items : RefundID
    sale_items ||..o{ refund_items : SaleItemID
    sales ||..o{ voids : SaleID
    users ||..o{ voids : RequestedByUserID
    users o|..o{ voids : DecidedByUserID
    products ||..o{ inventory_transactions : ProductID
    users ||..o{ inventory_transactions : RecordedByUserID
    stock_adjustments o|..o{ inventory_transactions : AdjustmentID
    sale_items o|..o| inventory_transactions : SaleItemID
    refund_items o|..o| inventory_transactions : RefundItemID
    purchase_order_items o|..o{ inventory_transactions : PurchaseOrderItemID
    suppliers o|..o{ inventory_transactions : SupplierID
    users ||..o{ audit_logs : ActorUserID

    roles {
        int RoleID PK
        varchar RoleName UK
        varchar Description
    }

    users {
        int UserID PK
        int RoleID FK
        varchar Username UK
        varchar FullName
        varchar FirstName
        varchar MiddleName
        varchar LastName
        varchar PasswordHash
        varchar ManagerPinHash
        boolean IsActive
        datetime CreatedAt
    }

    register_opening_floats {
        date BusinessDate PK
        decimal Amount
        int RecordedByUserID PK, FK
        datetime RecordedAt
    }

    categories {
        int CategoryID PK
        varchar CategoryName UK
        varchar Description
        boolean IsActive
    }

    products {
        int ProductID PK
        int CategoryID FK
        int SupplierID FK
        varchar ProductCode UK
        varchar Barcode UK
        varchar ProductName
        varchar UnitOfMeasurement
        text Description
        decimal CostPrice
        decimal SellingPrice
        int StockQuantity
        int CriticalStockLevel
        varchar ImagePath
        boolean IsActive
    }

    sales {
        int SaleID PK
        varchar SaleNumber UK
        int CashierUserID FK
        varchar CashierNameSnapshot
        enum Status "Open, Paid, Voided"
        datetime OpenedAt
        datetime PaidAt
    }

    sale_items {
        int SaleItemID PK
        int SaleID FK
        int ProductID FK
        varchar ProductCodeSnapshot
        varchar UnitOfMeasurementSnapshot
        varchar ProductNameSnapshot
        int Quantity
        decimal UnitPrice
        decimal TaxAmount
    }

    payments {
        int PaymentID PK
        int SaleID FK, UK
        enum Method "Cash, Card"
        decimal Amount
        decimal CashTendered
        varchar ExternalReference
    }

    suppliers {
        int SupplierID PK
        varchar SupplierName
        varchar ContactPerson
        varchar Phone
        varchar Email
        varchar Address
        boolean IsActive
    }

    purchase_orders {
        int PurchaseOrderID PK
        varchar PurchaseOrderNumber UK
        int SupplierID FK
        int CreatedByUserID FK
        enum Status "Draft, Ordered, Closed, Cancelled"
        datetime CreatedAt
        date ExpectedDeliveryDate
        varchar Notes
    }

    purchase_order_items {
        int PurchaseOrderItemID PK
        int PurchaseOrderID FK
        int ProductID FK
        int QuantityOrdered
        varchar UnitOfMeasurementSnapshot
        decimal UnitCost
    }

    stock_adjustments {
        int AdjustmentID PK
        varchar Reason
        varchar Reference
    }

    refunds {
        int RefundID PK
        char RequestKey UK
        int SaleID FK
        int RequestedByUserID FK
        int DecidedByUserID FK
        int CompletedByUserID FK
        enum Status "Pending, Approved, Rejected, Cancelled, Completed"
        varchar Reason
        datetime RequestedAt
        datetime DecidedAt
        datetime CompletedAt
        varchar ExternalReference
    }

    refund_items {
        int RefundItemID PK
        int RefundID FK
        int SaleItemID FK
        int Quantity
        decimal RefundSubtotal
        decimal RefundTax
        int RestockQuantity
    }

    voids {
        int VoidID PK
        char RequestKey UK
        int SaleID FK
        int RequestedByUserID FK
        int DecidedByUserID FK
        enum Status "Pending, Approved, Rejected, Cancelled"
        varchar Reason
        datetime RequestedAt
        datetime DecidedAt
    }

    inventory_transactions {
        varchar UnitOfMeasurementSnapshot
        int InventoryTransactionID PK
        char MovementKey UK
        int ProductID FK
        int RecordedByUserID FK
        int AdjustmentID FK
        int SaleItemID FK, UK
        int RefundItemID FK, UK
        int PurchaseOrderItemID FK
        int SupplierID FK
        enum MovementType "Opening, StockIn, StockOut, Adjustment, Sale, RefundRestock"
        int QuantityChange
        int QuantityAfter
        varchar Reference
        varchar Notes
        datetime RecordedAt
    }

    audit_logs {
        bigint AuditLogID PK
        int ActorUserID FK
        varchar Action
        varchar TargetType
        varchar TargetID
        json Details
        datetime OccurredAt
    }
```

## Reading the diagram

- `PK`, `FK`, and `UK` mark primary keys, foreign keys, and single-column unique keys. Solid lines mark identifying relationships. Dashed lines mark non-identifying relationships.
- Opening floats use the composite primary key `(BusinessDate, RecordedByUserID)`. Each register account can record one opening float per business day.
- Products can have an assigned supplier. Purchase orders have a required supplier, and the app checks that each product belongs to that supplier when creating or submitting the order.
- Purchase order receipts are recorded in `inventory_transactions` as `StockIn` rows linked to purchase order items. Multiple receipts can reference the same order item. The app displays database statuses `Ordered` and `Closed` as **Pending** and **Received**.
- Order lines, sale lines, and stock movements store unit snapshots for historical display. Earlier rows can have an empty snapshot.
- The schema also enforces composite uniqueness for `refund_items (RefundID, SaleItemID)` and `inventory_transactions (AdjustmentID, ProductID)`. Audit targets use `TargetType` and `TargetID` without foreign keys to the target tables.

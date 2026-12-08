# UMVC Canteen Management ERD

This ERD translates the data concepts and workflows shown in the UMVC Canteen Management Figma file into a proposed relational database structure. The Figma screens show product categories, products and stock levels, suppliers and purchase orders, sales and receipts, payments, refunds and voids, cashier/manager actions, and activity logging. The repository currently has model stubs for most of these areas, so field names and key placement below are a schema proposal where the Figma does not define database details.

```mermaid
erDiagram
    USER_ACCOUNT ||--o{ SALE : processes
    USER_ACCOUNT ||--o{ PURCHASE_ORDER : creates
    USER_ACCOUNT ||--o{ STOCK_MOVEMENT : records
    USER_ACCOUNT ||--o{ TRANSACTION_AUTHORIZATION : requests
    USER_ACCOUNT o|--o{ TRANSACTION_AUTHORIZATION : approves
    USER_ACCOUNT ||--o| MANAGER_CREDENTIAL : has
    USER_ACCOUNT ||--o{ AUDIT_LOG : performs

    PRODUCT_CATEGORY ||--o{ PRODUCT : groups
    PRODUCT ||--o{ SALE_ITEM : sold_as
    SALE ||--|{ SALE_ITEM : contains
    SALE ||--o{ PAYMENT : receives

    SUPPLIER ||--o{ PURCHASE_ORDER : receives
    PURCHASE_ORDER ||--|{ PURCHASE_ORDER_ITEM : contains
    PRODUCT ||--o{ PURCHASE_ORDER_ITEM : ordered_as

    PRODUCT ||--o{ STOCK_MOVEMENT : changes
    PURCHASE_ORDER_ITEM o|--o{ STOCK_MOVEMENT : may_receive
    SALE_ITEM o|--o{ STOCK_MOVEMENT : may_deduct

    SALE ||--o{ TRANSACTION_AUTHORIZATION : has
    SALE o|--o{ AUDIT_LOG : related_to
    PRODUCT o|--o{ AUDIT_LOG : related_to
    PURCHASE_ORDER o|--o{ AUDIT_LOG : related_to

    USER_ACCOUNT {
        int user_id PK
        string full_name
        string username UK
        string password_hash
        string role "Admin, Cashier, InventoryClerk"
        boolean is_active
        datetime created_at
    }

    MANAGER_CREDENTIAL {
        int user_id PK, FK
        string pin_hash
        boolean is_active
        datetime updated_at
    }

    PRODUCT_CATEGORY {
        int category_id PK
        string category_name UK
        string description
        boolean is_active
    }

    PRODUCT {
        int product_id PK
        int category_id FK
        string product_code UK
        string product_name
        string description
        decimal selling_price
        decimal cost_price
        int stock_quantity
        int critical_stock_level
        string product_image
        boolean is_active
    }

    SUPPLIER {
        int supplier_id PK
        string supplier_name
        string contact_person
        string phone
        string email
        string address
        boolean is_active
    }

    PURCHASE_ORDER {
        int purchase_order_id PK
        int supplier_id FK
        int created_by_user_id FK
        datetime order_date
        string status "Draft, Pending, Received, Cancelled"
        decimal total_cost
        string supplier_reference
        string notes
    }

    PURCHASE_ORDER_ITEM {
        int purchase_order_item_id PK
        int purchase_order_id FK
        int product_id FK
        int quantity_ordered
        int quantity_received
        decimal unit_cost
    }

    SALE {
        int sale_id PK
        string sale_number UK
        int cashier_user_id FK
        datetime created_at
        datetime completed_at
        string status "Open, Paid, Refunded, Voided"
        decimal subtotal
        decimal tax_amount
        decimal total_amount
    }

    SALE_ITEM {
        int sale_item_id PK
        int sale_id FK
        int product_id FK
        string product_code_snapshot
        string product_name_snapshot
        int quantity
        decimal unit_price
        decimal line_total
    }

    PAYMENT {
        int payment_id PK
        int sale_id FK
        string method "Cash, Card"
        decimal amount
        decimal amount_received
        decimal change_given
        datetime paid_at
        string status
    }

    STOCK_MOVEMENT {
        int stock_movement_id PK
        int product_id FK
        int recorded_by_user_id FK
        int purchase_order_item_id FK "nullable"
        int sale_item_id FK "nullable"
        string movement_type "StockIn, StockOut, Adjustment, Sale, Refund"
        int quantity_change
        int quantity_after
        string reference
        string notes
        datetime recorded_at
    }

    TRANSACTION_AUTHORIZATION {
        int authorization_id PK
        int sale_id FK
        int requested_by_user_id FK
        int approved_by_user_id FK "nullable until approved"
        string action_type "Refund, Void"
        string reason
        decimal amount
        string status "Pending, Approved, Rejected, Cancelled"
        datetime requested_at
        datetime decided_at
    }

    AUDIT_LOG {
        int audit_log_id PK
        int actor_user_id FK
        int sale_id FK "nullable"
        int product_id FK "nullable"
        int purchase_order_id FK "nullable"
        string action
        string details
        datetime occurred_at
    }
```

## Relationship and implementation notes

- A sale records the cashier, its line items, and one or more payments. Each sale item stores the product name, code, and price at the time of sale so later catalog edits do not rewrite receipt history.
- A product belongs to one category. The product stores current stock and the critical-stock threshold shown by the inventory screens; stock movements provide the history and source of quantity changes.
- A purchase order belongs to a supplier and contains product lines. Receiving a line can create a stock-in movement tied to that purchase-order item.
- Refund and void requests are represented by one authorization table because both Figma workflows require a reason and manager approval. `approved_by_user_id` stays null while approval is pending. A refund request references the original sale and records the approved amount; a void request references the still-open sale.
- The manager PIN entered in the refund/void approval screens is verified against `MANAGER_CREDENTIAL.pin_hash`. The PIN itself is never stored. A credential row belongs to a manager account; an approved authorization records that manager in `approved_by_user_id`.
- Audit log records who performed an action and when. Its optional references connect common logged actions to a sale, product, or purchase order. If strict database-enforced polymorphic references are required, replace these nullable references with a dedicated audited-entity table or separate typed audit tables.
- `role`, status, payment method, and movement type are shown as strings for readability. Production schema should constrain them with enums/check constraints or lookup tables. Passwords must be stored as hashes, never plaintext.
- Figma calls out cash and card tender in the broader sales screens. Cashier payment UI in this app may expose only cash; the ERD retains both methods to reflect the broader Figma specification.

## Figma scope represented

The design includes product/category and stock management, stock movement and low-stock views, supplier directory and purchase orders, cashier product selection and checkout, sale/receipt history, refunds and voids requiring manager authorization, user management, and activity logging. This document is a design-level ERD; it does not claim that every proposed field or relationship is already implemented in the application database.

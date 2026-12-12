# UMVC Canteen Inventory System database schema

## 1. Database overview

**Review draft.** Proposed target is MySQL 8.4 with InnoDB, database name `umvc_canteen_inventory_system`, and UTF-8 text using `utf8mb4`. The installed MySQL version and live table definitions still need confirmation before a migration. The C# project uses .NET Framework 4.7.2 and MySql.Data. Signed `INT` identifiers and quantities match the catalog's C# `int` fields, and `DECIMAL(14,2)` maps to C# `decimal`. Write `DATETIME(6)` values in UTC and configure every writing session to UTC so the timestamp defaults agree. Use the Manila reporting day if the canteen confirms that reporting timezone.

- Preserve existing `products` and `categories` names and catalog columns. `ProductCode` is the required, unique internal product identifier. `Barcode` is a separate, nullable, unique text identifier for future scanners. Treat blank barcode input as `NULL`, preserve leading zeroes, and compare barcode values with a case-sensitive binary collation. Multiple products can have `NULL` in the unique barcode column. Keep typed search on product name or internal code and use an exact barcode lookup for future scanner input. [MySQL CREATE TABLE reference](https://dev.mysql.com/doc/refman/8.4/en/create-table.html)
- The product repository already reads `Barcode` and currently writes stock during catalog edits. The checkout panel builds a demo receipt and uses a hard-coded 8% tax calculation. The void dialog describes cancelling an unpaid sale and currently accepts a PIN field without verifying it against an account. The proposed posting and approval rules cover the database-backed versions of these workflows.
- The review assumes one canteen, whole item units, Philippine pesos, a single tender per checkout, and fixed permissions for the three roles. Partial refunds are allocated to original sale lines. Supplier and purchase order tables cover screens already in the project.

## 2. Proposed tables

| Table | Purpose |
| --- | --- |
| `roles` | Defines the three application roles. |
| `users` | Stores accounts, role assignments, and authorization credentials. |
| `categories` | Groups catalog products. |
| `products` | Stores catalog details, current prices, and stock levels. |
| `sales` | Identifies carts and completed or voided sales. |
| `sale_items` | Records products, quantities, and historical receipt prices and tax. |
| `payments` | Records the successful tender for a paid sale. |
| `suppliers` | Maintains supplier contact records. |
| `purchase_orders` | Stores order headers for the existing purchasing workflow. |
| `purchase_order_items` | Records products, quantities ordered, and agreed unit costs. |
| `stock_adjustments` | Groups stock corrections made for one reason. |
| `inventory_transactions` | Records every posted stock change and its operator. |
| `refunds` | Records refund requests, manager decisions, and payout. |
| `refund_items` | Links returned quantities and amounts to original sale lines. |
| `voids` | Records open-sale cancellation requests and manager decisions. |
| `audit_logs` | Preserves administrative and transaction activity. |

## 3. Detailed table structures

PK means primary key, FK means foreign key, and UQ means unique. A dash in the Default column means no default is declared. Integer types indicate storage size, independent of display width. `BOOLEAN` is the MySQL boolean alias and should accept only zero or one. Composite unique constraints are listed with the indexes below.

### `roles`

| Column | MySQL type | Null | Keys | Default | Purpose |
| --- | --- | --- | --- | --- | --- |
| `RoleID` | `INT` | No | PK | Auto-increment | Role identifier. |
| `RoleName` | `VARCHAR(30)` | No | UQ | — | Stable role name. Initial roles are Admin, Cashier, and InventoryClerk. |
| `Description` | `VARCHAR(255)` | Yes | — | `NULL` | Purpose of the role. |

### `users`

| Column | MySQL type | Null | Keys | Default | Purpose |
| --- | --- | --- | --- | --- | --- |
| `UserID` | `INT` | No | PK | Auto-increment | Account identifier. |
| `RoleID` | `INT` | No | FK → `roles.RoleID` | — | Assigned role. |
| `Username` | `VARCHAR(80)` | No | UQ | — | Unique sign-in name under case-insensitive comparison. |
| `FullName` | `VARCHAR(120)` | No | — | — | Display name. |
| `PasswordHash` | `VARCHAR(255)` | No | — | — | Encoded salted password hash with its algorithm parameters. |
| `ManagerPinHash` | `VARCHAR(255)` | Yes | — | `NULL` | Optional encoded hash for a manager's POS authorization PIN. |
| `IsActive` | `BOOLEAN` | No | — | `TRUE` | Whether the account can sign in and act. |
| `CreatedAt` | `DATETIME(6)` | No | — | `CURRENT_TIMESTAMP(6)` | UTC account creation time. |

### `categories`

| Column | MySQL type | Null | Keys | Default | Purpose |
| --- | --- | --- | --- | --- | --- |
| `CategoryID` | `INT` | No | PK | Auto-increment | Category identifier. |
| `CategoryName` | `VARCHAR(100)` | No | UQ | — | Unique category name. |
| `Description` | `VARCHAR(255)` | Yes | — | `NULL` | Optional category description. |
| `IsActive` | `BOOLEAN` | No | — | `TRUE` | Whether the category is available for new assignments. |

### `products`

| Column | MySQL type | Null | Keys | Default | Purpose |
| --- | --- | --- | --- | --- | --- |
| `ProductID` | `INT` | No | PK | Auto-increment | Surrogate product identifier used by foreign keys. |
| `CategoryID` | `INT` | No | FK → `categories.CategoryID` | — | Product category. |
| `ProductCode` | `VARCHAR(30)` | No | UQ | — | Existing internal item code for manual entry and search. |
| `Barcode` | `VARCHAR(64)` | Yes | UQ | `NULL` | Optional scanner identifier. Preserve leading zeros and compare exactly. |
| `ProductName` | `VARCHAR(100)` | No | — | — | Current catalog name. |
| `Description` | `TEXT` | Yes | — | `NULL` | Optional product details. |
| `CostPrice` | `DECIMAL(14,2)` | No | — | — | Current reference cost per unit. |
| `SellingPrice` | `DECIMAL(14,2)` | No | — | — | Current selling price per unit. |
| `StockQuantity` | `INT` | No | — | `0` | Current balance maintained by inventory posting. |
| `CriticalStockLevel` | `INT` | No | — | `0` | Quantity at or below which an active product is flagged. |
| `ImagePath` | `VARCHAR(255)` | Yes | — | `NULL` | Optional product image path. |
| `IsActive` | `BOOLEAN` | No | — | `TRUE` | Whether new sales can use the product. |

### `sales`

| Column | MySQL type | Null | Keys | Default | Purpose |
| --- | --- | --- | --- | --- | --- |
| `SaleID` | `INT` | No | PK | Auto-increment | Sale identifier. |
| `SaleNumber` | `VARCHAR(40)` | No | UQ | — | Transaction number allocated when the sale opens and used on its paid receipt. |
| `CashierUserID` | `INT` | No | FK → `users.UserID` | — | User operating the register for this sale. |
| `CashierNameSnapshot` | `VARCHAR(120)` | No | — | — | Register operator's display name as printed on the historical receipt. |
| `Status` | `ENUM('Open','Paid','Voided')` | No | — | `Open` | Sale lifecycle state. A refund leaves the original sale Paid. |
| `OpenedAt` | `DATETIME(6)` | No | — | `CURRENT_TIMESTAMP(6)` | UTC time the sale was opened. |
| `PaidAt` | `DATETIME(6)` | Yes | — | `NULL` | UTC checkout time, populated only for Paid sales. |

### `sale_items`

| Column | MySQL type | Null | Keys | Default | Purpose |
| --- | --- | --- | --- | --- | --- |
| `SaleItemID` | `INT` | No | PK | Auto-increment | Sale line identifier. |
| `SaleID` | `INT` | No | FK → `sales.SaleID` | — | Sale containing the line. |
| `ProductID` | `INT` | No | FK → `products.ProductID` | — | Catalog product. |
| `ProductCodeSnapshot` | `VARCHAR(30)` | No | — | — | Internal item code retained for receipt reprints. |
| `ProductNameSnapshot` | `VARCHAR(100)` | No | — | — | Product name retained for receipt reprints. |
| `Quantity` | `INT` | No | — | — | Positive quantity of units sold or currently in the open cart. |
| `UnitPrice` | `DECIMAL(14,2)` | No | — | — | Pre-tax price per unit applied to this line. |
| `TaxAmount` | `DECIMAL(14,2)` | No | — | `0.00` | Historical tax allocated to this line, finalized at checkout. |

### `payments`

| Column | MySQL type | Null | Keys | Default | Purpose |
| --- | --- | --- | --- | --- | --- |
| `PaymentID` | `INT` | No | PK | Auto-increment | Completed payment identifier. |
| `SaleID` | `INT` | No | FK → `sales.SaleID`, UQ | — | Sale paid by this tender. Unique for single-tender checkout. |
| `Method` | `ENUM('Cash','Card')` | No | — | — | Tender type. |
| `Amount` | `DECIMAL(14,2)` | No | — | — | Amount applied to the sale, excluding cash change. |
| `CashTendered` | `DECIMAL(14,2)` | Yes | — | `NULL` | Physical cash received, required for Cash. |
| `ExternalReference` | `VARCHAR(100)` | Yes | — | `NULL` | Optional non-sensitive terminal or acquirer reference for Card. |

### `suppliers`

| Column | MySQL type | Null | Keys | Default | Purpose |
| --- | --- | --- | --- | --- | --- |
| `SupplierID` | `INT` | No | PK | Auto-increment | Supplier identifier. |
| `SupplierName` | `VARCHAR(150)` | No | — | — | Supplier business name. |
| `ContactPerson` | `VARCHAR(120)` | Yes | — | `NULL` | Supplier contact name. |
| `Phone` | `VARCHAR(40)` | Yes | — | `NULL` | Supplier phone number. |
| `Email` | `VARCHAR(254)` | Yes | — | `NULL` | Supplier email address. |
| `Address` | `VARCHAR(255)` | Yes | — | `NULL` | Supplier address. |
| `IsActive` | `BOOLEAN` | No | — | `TRUE` | Whether new orders can be placed with the supplier. |

### `purchase_orders`

| Column | MySQL type | Null | Keys | Default | Purpose |
| --- | --- | --- | --- | --- | --- |
| `PurchaseOrderID` | `INT` | No | PK | Auto-increment | Purchase order identifier. |
| `PurchaseOrderNumber` | `VARCHAR(40)` | No | UQ | — | Unique business reference. |
| `SupplierID` | `INT` | No | FK → `suppliers.SupplierID` | — | Supplier the order was placed with. |
| `CreatedByUserID` | `INT` | No | FK → `users.UserID` | — | User who created the order. |
| `Status` | `ENUM('Draft','Ordered','Closed','Cancelled')` | No | — | `Draft` | Order workflow state. Receiving progress comes from posted quantities. |
| `CreatedAt` | `DATETIME(6)` | No | — | `CURRENT_TIMESTAMP(6)` | UTC order creation time. |
| `ExpectedDeliveryDate` | `DATE` | Yes | — | `NULL` | Expected local delivery date. |
| `Notes` | `VARCHAR(500)` | Yes | — | `NULL` | Optional order instructions or notes. |

### `purchase_order_items`

| Column | MySQL type | Null | Keys | Default | Purpose |
| --- | --- | --- | --- | --- | --- |
| `PurchaseOrderItemID` | `INT` | No | PK | Auto-increment | Order line identifier. |
| `PurchaseOrderID` | `INT` | No | FK → `purchase_orders.PurchaseOrderID` | — | Parent purchase order. |
| `ProductID` | `INT` | No | FK → `products.ProductID` | — | Product ordered. |
| `QuantityOrdered` | `INT` | No | — | — | Positive number of units ordered. |
| `UnitCost` | `DECIMAL(14,2)` | No | — | — | Agreed per-unit cost for this order line. |

### `stock_adjustments`

| Column | MySQL type | Null | Keys | Default | Purpose |
| --- | --- | --- | --- | --- | --- |
| `AdjustmentID` | `INT` | No | PK | Auto-increment | Identifier for a posted stock correction. |
| `Reason` | `VARCHAR(255)` | No | — | — | Reason common to the corrected lines, such as a physical count discrepancy. |
| `Reference` | `VARCHAR(80)` | Yes | — | `NULL` | Optional count sheet or other document reference. |

### `inventory_transactions`

| Column | MySQL type | Null | Keys | Default | Purpose |
| --- | --- | --- | --- | --- | --- |
| `InventoryTransactionID` | `INT` | No | PK | Auto-increment | Ledger entry identifier. |
| `MovementKey` | `CHAR(36)` | No | UQ | — | Stable operation-line UUID reused on retry. |
| `ProductID` | `INT` | No | FK → `products.ProductID` | — | Product whose stock changed. |
| `RecordedByUserID` | `INT` | No | FK → `users.UserID` | — | User responsible for posting the movement. |
| `AdjustmentID` | `INT` | Yes | FK → `stock_adjustments.AdjustmentID` | `NULL` | Header for a counted-stock correction. |
| `SaleItemID` | `INT` | Yes | FK → `sale_items.SaleItemID`, UQ | `NULL` | Original checkout line for a sale deduction. At most one deduction per line. |
| `RefundItemID` | `INT` | Yes | FK → `refund_items.RefundItemID`, UQ | `NULL` | Original refund line for a return to sellable stock. At most one restock per refund line. |
| `PurchaseOrderItemID` | `INT` | Yes | FK → `purchase_order_items.PurchaseOrderItemID` | `NULL` | Order line supplied by this receipt, with multiple deliveries permitted. |
| `SupplierID` | `INT` | Yes | FK → `suppliers.SupplierID` | `NULL` | Optional source on direct stock-in without a purchase order. |
| `MovementType` | `ENUM('Opening','StockIn','StockOut','Adjustment','Sale','RefundRestock')` | No | — | — | Reason class that determines permitted links and quantity direction. |
| `QuantityChange` | `INT` | No | — | — | Signed change to stock in whole units. |
| `QuantityAfter` | `INT` | No | — | — | Balance immediately after this posting. |
| `Reference` | `VARCHAR(80)` | Yes | — | `NULL` | Optional stock movement document reference. |
| `Notes` | `VARCHAR(500)` | Yes | — | `NULL` | Movement-specific explanation. |
| `RecordedAt` | `DATETIME(6)` | No | — | `CURRENT_TIMESTAMP(6)` | UTC posting time. |

### `refunds`

| Column | MySQL type | Null | Keys | Default | Purpose |
| --- | --- | --- | --- | --- | --- |
| `RefundID` | `INT` | No | PK | Auto-increment | Refund request identifier. |
| `RequestKey` | `CHAR(36)` | No | UQ | — | Stable request UUID reused on retry. |
| `SaleID` | `INT` | No | FK → `sales.SaleID` | — | Original paid sale. |
| `RequestedByUserID` | `INT` | No | FK → `users.UserID` | — | User requesting the refund. |
| `DecidedByUserID` | `INT` | Yes | FK → `users.UserID` | `NULL` | Manager who approved or rejected the request. |
| `CompletedByUserID` | `INT` | Yes | FK → `users.UserID` | `NULL` | Authorized user who recorded payout. |
| `Status` | `ENUM('Pending','Approved','Rejected','Cancelled','Completed')` | No | — | `Pending` | Request, decision, and payout lifecycle. |
| `Reason` | `VARCHAR(255)` | No | — | — | Reason given for the refund. |
| `RequestedAt` | `DATETIME(6)` | No | — | `CURRENT_TIMESTAMP(6)` | UTC request time. |
| `DecidedAt` | `DATETIME(6)` | Yes | — | `NULL` | UTC approval or rejection time, paired with manager ID. |
| `CompletedAt` | `DATETIME(6)` | Yes | — | `NULL` | UTC payout time, paired with completing user ID. |
| `ExternalReference` | `VARCHAR(100)` | Yes | — | `NULL` | Optional non-sensitive terminal reference for a card refund. |

### `refund_items`

| Column | MySQL type | Null | Keys | Default | Purpose |
| --- | --- | --- | --- | --- | --- |
| `RefundItemID` | `INT` | No | PK | Auto-increment | Refund line identifier. |
| `RefundID` | `INT` | No | FK → `refunds.RefundID` | — | Parent refund request. |
| `SaleItemID` | `INT` | No | FK → `sale_items.SaleItemID` | — | Original line from the refunded sale. |
| `Quantity` | `INT` | No | — | — | Number of originally sold units being refunded. |
| `RefundSubtotal` | `DECIMAL(14,2)` | No | — | — | Approved pre-tax amount for this line once approved. |
| `RefundTax` | `DECIMAL(14,2)` | No | — | `0.00` | Approved tax portion within the original line's remaining tax. |
| `RestockQuantity` | `INT` | No | — | `0` | Refunded units eligible to return to sellable stock, between zero and Quantity. |

### `voids`

| Column | MySQL type | Null | Keys | Default | Purpose |
| --- | --- | --- | --- | --- | --- |
| `VoidID` | `INT` | No | PK | Auto-increment | Void request identifier. |
| `RequestKey` | `CHAR(36)` | No | UQ | — | Stable request UUID reused on retry. |
| `SaleID` | `INT` | No | FK → `sales.SaleID` | — | Original open sale. |
| `RequestedByUserID` | `INT` | No | FK → `users.UserID` | — | User requesting the void. |
| `DecidedByUserID` | `INT` | Yes | FK → `users.UserID` | `NULL` | Manager who approved or rejected the void. |
| `Status` | `ENUM('Pending','Approved','Rejected','Cancelled')` | No | — | `Pending` | Request state. Approval and application occur together. |
| `Reason` | `VARCHAR(255)` | No | — | — | Reason given for voiding the sale. |
| `RequestedAt` | `DATETIME(6)` | No | — | `CURRENT_TIMESTAMP(6)` | UTC request time. |
| `DecidedAt` | `DATETIME(6)` | Yes | — | `NULL` | UTC approval or rejection time, paired with manager ID. |

### `audit_logs`

| Column | MySQL type | Null | Keys | Default | Purpose |
| --- | --- | --- | --- | --- | --- |
| `AuditLogID` | `BIGINT` | No | PK | Auto-increment | Audit event identifier. |
| `ActorUserID` | `INT` | No | FK → `users.UserID` | — | Authenticated user responsible for the event. |
| `Action` | `VARCHAR(60)` | No | — | — | Stable action name such as ProductPriceChanged or RefundApproved. |
| `TargetType` | `VARCHAR(40)` | Yes | — | `NULL` | Kind of object affected by the event. |
| `TargetID` | `VARCHAR(64)` | Yes | — | `NULL` | Historical object identifier, paired with TargetType. |
| `Details` | `JSON` | Yes | — | `NULL` | Structured event context, such as old and new prices or a user's previous role. |
| `OccurredAt` | `DATETIME(6)` | No | — | `CURRENT_TIMESTAMP(6)` | UTC event time. |

## 4. Relationships, indexes, and integrity

### Foreign keys and cardinality

Each FK appears at its owning column above and as its own line in the ERD. Every FK uses `ON DELETE RESTRICT` and `ON UPDATE RESTRICT`. Keys are immutable. Deactivate catalog entries and accounts to preserve history. For open carts, removing an unposted line is allowed while it has no dependent records. Posted rows remain available for reports and reprints.

- One role can be shared by many users, and every user has one role. One category can group many products, and every product has one category.
- Each sale has one register operator. Sales and products form a many-to-many relationship through `sale_items`. An open sale can be empty. A paid sale must have one or more lines and exactly one payment. An unpaid voided sale has zero payments.
- Each refund belongs to one paid sale and contains one or more lines. Each refund line points to a line from that same sale. A sale line may be refunded in several requests up to its original quantity and amount. Each void request belongs to one open sale at submission. Multiple attempts may be recorded, and only one can be applied to a sale.
- Each refund or void has one requester and gains one manager for a decision. A completed refund also has one payout operator. Each purchase order has one supplier, one creator, and one or more lines. Each order line has one product and may have multiple stock receipts.
- Each inventory transaction has one product and one posting user. The optional source FKs apply according to movement type. An adjustment groups one or more ledger entries. A sale line or restocked refund line has at most one linked movement. Every audit event has one user. The optional audit target is stored as historical metadata so one log can describe different object types.

The ERD shows the allowed range for each relationship. Minimum child counts, status-dependent rules, role eligibility, and cross-table product and sale matches are enforced during posting. Foreign keys enforce referenced-row existence. MySQL row checks enforce the rules that can be evaluated within one row. [MySQL CHECK constraints](https://dev.mysql.com/doc/refman/8.4/en/create-table-check-constraints.html)

### Indexes

In addition to PKs and the single-column unique keys in the data dictionary, define the following access paths. Ensure every FK is backed by a leading index and reuse an existing PK, UQ, or listed index when possible.

| Table | Additional key or index | Use |
| --- | --- | --- |
| `users` | `(RoleID, IsActive)` | Role membership and active accounts. |
| `products` | `(CategoryID, IsActive, ProductName)`, `(IsActive, ProductName)` | Category lists and active name-prefix search. Exact code and barcode lookups use unique indexes. |
| `sales` | `(Status, PaidAt)`, `(CashierUserID, PaidAt)` | Paid sales by day and cashier history. |
| `sale_items` | `(SaleID)`, `(ProductID, SaleID)` | Receipt detail and product sales history. |
| `suppliers` | `(SupplierName)` | Supplier lookup. |
| `purchase_orders` | `(SupplierID, CreatedAt)`, `(CreatedByUserID)`, `(Status, ExpectedDeliveryDate)` | Supplier history and outstanding orders. |
| `purchase_order_items` | `(PurchaseOrderID)`, `(ProductID)` | Order lines and buying history by product. |
| `inventory_transactions` | UQ `(AdjustmentID, ProductID)`; indexes `(ProductID, InventoryTransactionID)`, `(RecordedByUserID, RecordedAt)`, `(MovementType, RecordedAt)`, `(PurchaseOrderItemID)`, `(SupplierID)` | One correction per product in an adjustment, product ledger order, stock activity by user and type, and receiving history. |
| `refunds` | `(SaleID, Status)`, `(RequestedByUserID, RequestedAt)`, `(DecidedByUserID)`, `(CompletedByUserID)`, `(Status, CompletedAt)` | Sale refund limits, manager queues, and payout reporting. |
| `refund_items` | UQ `(RefundID, SaleItemID)`; index `(SaleItemID)` | One entry per original sale line per refund and remaining refund quantity. |
| `voids` | `(SaleID, Status)`, `(RequestedByUserID, RequestedAt)`, `(DecidedByUserID, DecidedAt)` | Request history and approved void reporting. |
| `audit_logs` | `(ActorUserID, OccurredAt)`, `(TargetType, TargetID, OccurredAt)`, `(OccurredAt)` | Timeline, user activity, and object history. |

The low-stock rule is `IsActive` and `StockQuantity <= CriticalStockLevel`. It compares two columns, and the first version can evaluate it over the active catalog. A typical B-tree name index supports prefix searches. Contains search can scan the small catalog.

### Posting and state rules

| Operation | Required behavior |
| --- | --- |
| Product and opening stock | New products start at zero. Post any opening balance once per product with an identified operator. Migrate existing quantities as opening entries unless a reliable historical ledger can be imported and reconciled. Remove balance updates from the ordinary catalog edit operation. |
| Checkout | Lock the open sale and affected product rows in a consistent order. Verify the operator, the payable total, active products, and sufficient stock. Freeze receipt fields and line price and tax, record the single payment, insert one deduction per sale line, update stock, mark the sale Paid, and write the audit event in one MySql.Data transaction. Print after commit and reprint by sale number. A retry with the same sale ID returns the persisted receipt if payment already committed. |
| Stock posting | Each movement records a nonzero signed change and a nonnegative resulting balance. Opening and StockIn are positive, StockOut and Sale are negative, Adjustment may be positive or negative, and RefundRestock is positive. Require the corresponding source for a sale, refund, or correction. A purchase-order receipt uses its order line as the source and derives the supplier from that order. Direct stock-in can link a supplier. Standalone stock-out can use the reference and notes. |
| Stock consistency and receiving | Lock records governing the operation, then lock affected products by ascending ID. Verify a linked movement uses the same product and expected quantity as its source. Reject over-receipt after reading the quantity already posted under the order lock. Insert ledger entries and update the balance in the same transaction, reusing each movement UUID on retries. Reconcile each product against the sum of posted movements, including opening stock. |
| Void | Lock the sale before approving. Require an open, unpaid sale and an authenticated active Admin decision. Approve the request, mark the sale Voided, and record the audit event together. Preserve cart lines for review. Voiding has no payment or stock effects because an open cart does not reserve stock. |
| Refund | Approve only against a Paid sale with an eligible payment. Lock the original sale to serialize approvals and payouts, validate that every line belongs to that sale, and cap cumulative approved plus completed quantities, subtotal, and tax at their original line values. An active Admin authorizes the request. On payout, record completion once, post only the eligible restock quantities, and write the audit event. Report gross sales from paid receipts and subtract completed refunds separately. |
| Authorization and audit | Check the current role and active account in the transaction handling the authorization. Verify manager credentials before marking an approval. Cashiers cannot approve requests. Populate decision and completion IDs and timestamps together. Record catalog price changes with old and new values, inventory activity, user management, checkout, and refund and void decisions. Restrict updates and deletes on history and audit rows through database privileges and the write layer. |

For row-local constraints, check positive sale and order quantities, nonnegative prices and tax, nonblank required identifiers, nonnegative critical stock thresholds and balances, and refund restock quantity between zero and refunded quantity. Validate sale state against `PaidAt`, payment method against cash tender fields, positive cash change only when cash tender exceeds the amount due, and request status against its decision and completion timestamps. The payment amount must equal the paid lines' subtotal plus tax. Card terminal integration would also need its own reference, retry, and reconciliation rules because the terminal and MySQL commit independently. [MySQL InnoDB locking reads](https://dev.mysql.com/doc/refman/8.4/en/innodb-locking-reads.html)

## 5. Crow's Foot ERD

A circle means optional, a bar means one, and a crow's foot means many. Dotted lines indicate non-identifying relationships. The data dictionary gives full enum values, exact defaults, and composite keys. The same table appears once even when several relationships point to it.

```mermaid
erDiagram
    direction LR
    roles ||..o{ users : "assigns"
    users ||..o{ sales : "operates"
    categories ||..o{ products : "classifies"
    sales ||..o{ sale_items : "contains"
    products ||..o{ sale_items : "sold on"
    sales ||..o| payments : "receives"
    suppliers ||..o{ purchase_orders : "supplies"
    users ||..o{ purchase_orders : "creates"
    purchase_orders ||..|{ purchase_order_items : "contains"
    products ||..o{ purchase_order_items : "ordered on"
    products ||..o{ inventory_transactions : "has movements"
    users ||..o{ inventory_transactions : "posts"
    stock_adjustments o|..|{ inventory_transactions : "groups posted corrections"
    sale_items o|..o| inventory_transactions : "deducts"
    refund_items o|..o| inventory_transactions : "restocks"
    purchase_order_items o|..o{ inventory_transactions : "receives"
    suppliers o|..o{ inventory_transactions : "supplies direct stock-in"
    sales ||..o{ refunds : "has refund requests"
    users ||..o{ refunds : "requests refund"
    users o|..o{ refunds : "decides refund"
    users o|..o{ refunds : "completes refund"
    refunds ||..|{ refund_items : "contains"
    sale_items ||..o{ refund_items : "refunded on"
    sales ||..o{ voids : "has void requests"
    users ||..o{ voids : "requests void"
    users o|..o{ voids : "decides void"
    users ||..o{ audit_logs : "performs"

    roles {
        int RoleID PK
        varchar(30) RoleName UK
        varchar(255) Description "nullable"
    }

    users {
        int UserID PK
        int RoleID FK
        varchar(80) Username UK
        varchar(120) FullName
        varchar(255) PasswordHash
        varchar(255) ManagerPinHash "nullable"
        boolean IsActive
        datetime CreatedAt
    }

    categories {
        int CategoryID PK
        varchar(100) CategoryName UK
        varchar(255) Description "nullable"
        boolean IsActive
    }

    products {
        int ProductID PK
        int CategoryID FK
        varchar(30) ProductCode UK
        varchar(64) Barcode UK "nullable"
        varchar(100) ProductName
        text Description "nullable"
        decimal CostPrice "14,2"
        decimal SellingPrice "14,2"
        int StockQuantity
        int CriticalStockLevel
        varchar(255) ImagePath "nullable"
        boolean IsActive
    }

    sales {
        int SaleID PK
        varchar(40) SaleNumber UK
        int CashierUserID FK
        varchar(120) CashierNameSnapshot
        enum Status
        datetime OpenedAt
        datetime PaidAt "nullable"
    }

    sale_items {
        int SaleItemID PK
        int SaleID FK
        int ProductID FK
        varchar(30) ProductCodeSnapshot
        varchar(100) ProductNameSnapshot
        int Quantity
        decimal UnitPrice "14,2"
        decimal TaxAmount "14,2"
    }

    payments {
        int PaymentID PK
        int SaleID FK, UK
        enum Method
        decimal Amount "14,2"
        decimal CashTendered "14,2 / nullable"
        varchar(100) ExternalReference "nullable"
    }

    suppliers {
        int SupplierID PK
        varchar(150) SupplierName
        varchar(120) ContactPerson "nullable"
        varchar(40) Phone "nullable"
        varchar(254) Email "nullable"
        varchar(255) Address "nullable"
        boolean IsActive
    }

    purchase_orders {
        int PurchaseOrderID PK
        varchar(40) PurchaseOrderNumber UK
        int SupplierID FK
        int CreatedByUserID FK
        enum Status
        datetime CreatedAt
        date ExpectedDeliveryDate "nullable"
        varchar(500) Notes "nullable"
    }

    purchase_order_items {
        int PurchaseOrderItemID PK
        int PurchaseOrderID FK
        int ProductID FK
        int QuantityOrdered
        decimal UnitCost "14,2"
    }

    stock_adjustments {
        int AdjustmentID PK
        varchar(255) Reason
        varchar(80) Reference "nullable"
    }

    inventory_transactions {
        int InventoryTransactionID PK
        char(36) MovementKey UK
        int ProductID FK
        int RecordedByUserID FK
        int AdjustmentID FK "nullable"
        int SaleItemID FK, UK "nullable"
        int RefundItemID FK, UK "nullable"
        int PurchaseOrderItemID FK "nullable"
        int SupplierID FK "nullable"
        enum MovementType
        int QuantityChange
        int QuantityAfter
        varchar(80) Reference "nullable"
        varchar(500) Notes "nullable"
        datetime RecordedAt
    }

    refunds {
        int RefundID PK
        char(36) RequestKey UK
        int SaleID FK
        int RequestedByUserID FK
        int DecidedByUserID FK "nullable"
        int CompletedByUserID FK "nullable"
        enum Status
        varchar(255) Reason
        datetime RequestedAt
        datetime DecidedAt "nullable"
        datetime CompletedAt "nullable"
        varchar(100) ExternalReference "nullable"
    }

    refund_items {
        int RefundItemID PK
        int RefundID FK
        int SaleItemID FK
        int Quantity
        decimal RefundSubtotal "14,2"
        decimal RefundTax "14,2"
        int RestockQuantity
    }

    voids {
        int VoidID PK
        char(36) RequestKey UK
        int SaleID FK
        int RequestedByUserID FK
        int DecidedByUserID FK "nullable"
        enum Status
        varchar(255) Reason
        datetime RequestedAt
        datetime DecidedAt "nullable"
    }

    audit_logs {
        bigint AuditLogID PK
        int ActorUserID FK
        varchar(60) Action
        varchar(40) TargetType "nullable"
        varchar(64) TargetID "nullable"
        json Details "nullable"
        datetime OccurredAt
    }
```

## 6. Normalization

- **1NF.** Each line or event occupies its own row. Sale products, refund products, purchase order products, and stock movements use child records. Audit JSON carries event context only.
- **2NF.** Line facts depend on the complete line identity. A refund line's approved quantity depends on the refund and original sale line. Order quantities and unit cost belong to individual order lines.
- **3NF.** Role names live in `roles`, category names live in `categories`, and supplier details live in `suppliers`. A product's current price belongs to its catalog row. Its applied selling price and tax belong to each sale line as historical facts. Receipt labels are snapshots of what was printed. The payment records actual tender and the inventory balance is a controlled projection of the ledger.
- Sale subtotal and tax are the sums of line amounts. Gross total is subtotal plus tax. Cash change is tendered cash minus the applied amount. Refund totals come from their lines. Received quantities come from posted receipts and purchase order totals come from order lines. Reporting uses these records directly.

## 7–8. SQL, sample data, and operational queries

For a fresh installation, run [01_create_schema.sql](../Database/01_create_schema.sql), followed by the optional [02_seed_data.sql](../Database/02_seed_data.sql). The seed provides example roles, inactive users, categories, and zero-stock products. The example users have no usable password or manager PIN. The operational queries and migration for existing data are separate from these two installation scripts.

The desktop app uses this 16-table schema in `umvc_canteen_inventory_system`. The `UMVC_DB_CONNECTION` environment variable can override the project connection. [03_extend_existing_database.sql](../Database/03_extend_existing_database.sql) applies only to the older `umvc_canteen` layout.

For the first active administrator, build the desktop app and run `bin\Debug\UMVC_Canteen_InventorySystem.exe --setup-admin` from the project folder. Enter the work email, display name, and password in the setup dialog. After signing in, use the admin profile menu's **Set manager PIN** action to enroll a PIN. Checkout retains the existing 8% rate. External card charges and refund payouts are handled at the register or terminal, and the app records the amounts.

## 9. Role support

| Role | Access |
| --- | --- |
| Admin / Manager | Manage accounts and role assignments, manage products and pricing, approve voids and refunds, and review activity, stock and sales reports. Admin-operated register sales still identify their operator. |
| Cashier | Search the active catalog by name or ProductCode, view stock, manage an open cart, post checkout, print receipts, and request refunds and voids. |
| Inventory Clerk | Maintain permitted product information, record authorized stock-in, stock-out, and adjustments, and view product history, critical stock and inventory reports. Current price changes are reserved for Admin. |

## Decisions to confirm before SQL

1. **Void and refund policy.** Confirm voids apply only to open, unpaid sales and that paid reversals use full or line-based partial refunds. Confirm restocking is optional by line, whether refunds must use the original tender, and whether an Admin who initiated a request may approve it.
2. **Payment and tax.** Confirm single tender, cash and card availability, and whether card entries merely record a separate terminal result. Confirm the real tax rule, rounding policy, and any required receipt numbering. The design stores finalized line tax and derives receipt totals.
3. **Role permissions.** Confirm fixed permissions and Admin-only pricing, whether managers must authorize with the PIN shown in the POS, and which staff can place purchase orders or post receipts. A requirement for administrator-configurable permissions would add permission and role-permission tables.
4. **Database and inventory scope.** Confirm the installed MySQL version and whether existing catalog data must be migrated. Confirm whether this is one stock location with whole-item counts or whether locations, fractional units, or lot and expiry tracking are required.

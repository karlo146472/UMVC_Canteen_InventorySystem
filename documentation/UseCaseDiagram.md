# UMVC Canteen Inventory System Use Case Diagram

Solid lines connect actors to their actions. Dashed arrows show required steps. The actions are based on the role-specific screens in the project.

```mermaid
flowchart LR
    A["«actor» Admin / Manager"]
    C["«actor» Cashier"]
    K["«actor» Inventory Clerk"]

    subgraph system["UMVC Canteen Inventory System"]
        subgraph access["Account access"]
            Login(["Sign in"])
            Logout(["Sign out"])
        end
        subgraph pos["Point of sale and transactions"]
            Float(["Record opening float"])
            Cart(["Search or scan items and manage the cart"])
            Pay(["Complete a cash sale"])
            History(["View transaction history and receipts"])
            Request(["Request a refund"])
            Refund(["Process a refund"])
            Void(["Void a sale or cart item"])
            Approval(["Authorize with manager credentials"])
        end
        subgraph inventory["Inventory"]
            Browse(["Search and filter products"])
            Edit(["Add or edit products and assign suppliers"])
            Category(["Add product categories"])
            Stock(["Record stock in, stock out, or an adjustment"])
            Movements(["View stock movement history"])
        end
        subgraph purchasing["Suppliers and purchasing"]
            Supplier(["Add, view, edit, or deactivate a supplier"])
            Order(["Create an order or save a draft"])
            Details(["View order details and receiving history"])
            Status(["Submit a draft or cancel an eligible order"])
            Receive(["Receive all or part of an order"])
            Update(["Add confirmed quantities to inventory"])
        end
        subgraph management["Administration and reports"]
            Dashboard(["View the Admin Dashboard"])
            Users(["Create users and edit names"])
            PIN(["Set manager PIN"])
            Sales(["View sales and end-of-day reports"])
            Purchasing(["View and export purchasing reports"])
            Inventory(["Generate and export inventory reports"])
            Audit(["View activity logs"])
        end
    end

    A --- Login & Logout
    C --- Login & Logout
    K --- Login & Logout
    A --- Float & Cart & Pay & History & Refund & Void & Approval
    C --- Float & Cart & Pay & History & Request & Refund & Void
    A --- Browse & Edit & Category & Stock & Movements
    K --- Browse & Edit & Stock & Movements & Inventory
    C --- Browse
    A --- Supplier & Order & Details & Status & Receive
    A --- Dashboard & Users & PIN & Sales & Purchasing & Audit

    Pay -. "requires daily float" .-> Float
    Refund -. "includes" .-> Approval
    Void -. "includes" .-> Approval
    Receive -. "includes" .-> Update
```

## Workflow notes

- The Admin / Manager and Cashier each record an opening float before operating POS for the day.
- A Cashier can initiate refund processing and voids. A manager provides the approval credentials. Cashier transaction history is scoped to their own sales.
- The order list and receiving actions are exposed on the Admin Suppliers page. Confirming a partial receipt adds the delivered quantities to stock and leaves outstanding quantities pending.
- The Clerk inventory workflow includes supplier assignment when adding a product. Existing supplier assignments follow the shared Edit Product rules.

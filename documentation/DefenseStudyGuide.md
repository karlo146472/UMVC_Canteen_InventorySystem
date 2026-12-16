# UMVC Canteen Inventory System Defense Study Guide

## 1. A concise project introduction

“Our WinForms application helps canteen staff manage products, stock, purchasing, and sales using a MySQL database. Admins manage users, suppliers, purchase orders, and reporting. Cashiers run the register. Inventory Clerks maintain the product catalog and record stock changes. In the demo, I'll show a user action, trace it to the method that saves it, and verify the result in the relevant table or screen.”

For a practical question, answer in this order. Name the screen or class, explain its responsibility, point to the method or interface, and demonstrate what changes in the app or database.

## 2. Find the purpose of each class

Start with these classes. The full [Class Diagram](ClassDiagram.md) lists the remaining types and their members.

| Class or interface | Purpose | What to show the professor |
| --- | --- | --- |
| Program | Starts the application and opens sign-in or first-admin setup. | Show the application entry point and explain what the first window does. |
| LoginForm | Collects credentials and opens the window for the signed-in role. | Trace sign-in to CanteenStore and show the role-based form selection. |
| User | Holds the authenticated account ID, username, name, and role. | Explain how the account ID reaches sales, stock movements, and audit records. |
| AdminMainForm, MainForm, ClerkMainForm | Host the Admin, Cashier, and Clerk pages. MainForm is the Cashier window. | Compare sidebar actions and show how navigation loads a UserControl. |
| InventoryOverview, ucAdminInventoryPreview, ucClerkInventory | Present product records and filters. | Filter a product list and open the appropriate Add Product or Edit Product dialog. |
| InventoryProductEditor | Loads product data, validates input, and calls the shared save operation. | Show category-based product codes, supplier and unit fields, and validation without entering any production data. |
| ucClerkStockLevels | Shows on-hand quantities and movement history. It launches Stock In, Stock Out, and Adjust Stock. | Select a product, open a movement dialog, and compare the preview with the recorded result. |
| frmClerkStockIn, frmClerkStockOut, frmClerkAdjustStock | Collect stock movement details and preview the result before posting. | Explain why an adjustment takes a physical count and a stock out takes a quantity to subtract. |
| Product, ProductCategory, Supplier | Represent catalog and supplier data. Product has category and supplier references. | Follow ProductID, CategoryID, and SupplierID in the ERD. |
| IProductService, IProductRepository, ICategoryRepository | Define contracts for catalog operations and persistence. | Compare the interface signatures with the implementations. |
| ProductService | Provides catalog access and classifies stock status. Its constructor accepts repository interfaces. | Open the constructor and GetStockStatus. Trace the normal editor write separately through TrySaveProduct. |
| ProductRepository, CategoryRepository | Read and map MySQL catalog records. ProductRepository joins supplier data and supplies thresholds. | Follow ProductRepository.GetAll from a database row to a Product object. |
| IDatabaseConnection, Database | Define and provide the database connection used by repositories. | Show constructor injection into ProductRepository. Keep connection credentials out of the demonstration. |
| StockThresholdPolicy | Calculates the fallback critical stock threshold from recent stock and sales history. | Show that fewer than seven stocked days uses five units. A stored positive threshold takes precedence. |
| BarcodeHelper, ProductUnits, Peso | Normalize and match identifiers, format units, and handle peso formatting and price validation. | Explain why a barcode is a string and why prices use decimal. |
| ucPointOfSalePreview | Runs the shared Admin/Cashier register and manages catalog search, cart state, and checkout dialogs. | Scan an item, change its quantity, and show the totals and payment flow. |
| RegisterState | Keeps the cart and sale reference while the user navigates between pages. It also tracks the opening-float check for the account and date. | Explain why reopening POS can restore an in-progress cart within the same register session. |
| PosCartLine, PosSaleReceipt | Represent a cart line and the result used by the receipt UI. | Show the difference between a cart line subtotal and the completed receipt total. |
| ucSupplier, AddSupplierDialog | Manage the supplier directory and expose purchase order details, status changes, and receiving. | View an inactive supplier and explain why old orders still reference it. |
| PurchaseOrderEditor | Builds an order from products assigned to the selected supplier and calculates line totals and the order total. | Show the supplier filter, add two items, and compare Save draft with submission. |
| CanteenStore | Shared database access and workflow coordinator. Its partial files cover accounts, sales, inventory, purchasing, reports, and float. | Use TrySaveProduct, PostStock, FinishSale, ReceiveOrderItems, or TryCreateAccount to trace a complete operation. All partial files compile into one class. |
| OpeningFloatDialog, ManagerPinDialog | Collect starting cash and handle manager PIN setup or approval prompts. | Explain that opening float belongs to a register account and business date. Authorization for refunds or voids is a separate check. |
| CreateUserAccount, ucUserManagement | Create and list user accounts and support the name-edit workflow. | Try a duplicate email in a test database and explain the unique username constraint. |
| ucTransactionHistory, ucHistory, EndOfDayReport | Show transactions, receipts, and reconciliation information. | Explain the scope of Cashier history and how the daily float contributes to expected cash. |
| ucReportsAnalytics, ucClerkReports, ucActivityLogs | Present sales, purchasing, inventory, and permission-scoped audit information. | Show a stock movement in history and the related audit action. |
| IPageLoading, PageLoading, ButtonLoading | Share async page loading and operation feedback across screens. | Show a loading state and explain how ButtonLoading blocks repeated submissions while work is in progress. |
| RoundedCorners, UiTheme | Centralize common visual styling for WinForms controls. | Point to reused colors and border behavior across roles. |

Source pointers: [Class diagram](ClassDiagram.md) · [ERD](ERD.md) · [Use case diagram](UseCaseDiagram.md)

## 3. Objective 1 — Implement OOP principles

| Principle | Project example | Answer you can explain in your own words |
| --- | --- | --- |
| Encapsulation | ProductService keeps its repository fields private and readonly. CanteenStore keeps command construction and transaction helpers private. | “The caller asks for an operation. The class owns the details of how the dependencies and SQL command are used.” The Product model has public setters, so show operation-level validation for business rules. |
| Inheritance | LoginForm, AdminMainForm, and the role-specific windows derive from WinForms Form. CanteenDataGridView derives from DataGridView and overrides OnCellPainting. | “The inherited control supplies its standard behavior. Our derived grid adds its header painting behavior through an override.” |
| Polymorphism | PageLoading.Show accepts a UserControl and invokes LoadPageAsync through IPageLoading. Different pages implement that method. | “The helper makes the same interface call. Inventory, Stock Levels, and other pages each load their own data.” |
| Abstraction | IDatabaseConnection exposes GetConnection. IProductRepository exposes catalog persistence operations. | “A repository uses the connection contract. The Database implementation handles the MySQL connection details.” |

**Common follow-up.** Are Admin and Cashier subclasses of User? The active sign-in flow uses User.Role and routes to different forms. The similarly named model classes are placeholders. Use the WinForms inheritance hierarchy as your inheritance example.

## 4. Objective 2 — Implement SOLID principles

| Principle | Evidence in this project | How to defend it |
| --- | --- | --- |
| S — Single Responsibility | BarcodeHelper handles identifier rules. StockThresholdPolicy handles threshold calculation. ProductRepository handles product data access. | Point to a concrete class with one reason to change. A new threshold formula belongs in the policy rather than in grid event handlers. |
| O — Open/Closed | PageLoading consumes IPageLoading. A new page can implement the interface and reuse the loader. | Explain where a new page would be wired into navigation and how the loader already supports it. |
| L — Liskov Substitution | PageLoading can use any IPageLoading implementation that honors the async loading contract. | A replacement needs to complete after it loads data and propagate failure in a way the caller can handle. Interface implementation alone does not prove substitutability. |
| I — Interface Segregation | ICategoryRepository offers category operations. IProductRepository handles product persistence. IPageLoading has a single loading method. | Show how a catalog dependency can use relevant operations without also requiring sales, account, or reporting methods. |
| D — Dependency Inversion | ProductService accepts IProductRepository and ICategoryRepository. ProductRepository accepts IDatabaseConnection. | Trace which class depends on an abstraction and where concrete implementations are created. Constructor injection makes those dependencies explicit. |

**Design trade-off.** CanteenStore is a static coordinator used directly by several screens, so dependency inversion is stronger in the catalog service path than across the whole app. If asked how to improve it, suggest injecting smaller purchasing and sales services behind interfaces so UI workflows can be tested with substitutes.

## 5. Objectives 3 and 4 — Show the WinForms application and architecture

The normal flow is **WinForms event → validation → workflow method → MySQL → refreshed view**. The catalog read path often uses **page → ProductService → repository → Database**. A product save uses **InventoryProductEditor → CanteenStore.TrySaveProduct**. The repository pattern, constructor injection, role-based page hosting, and transaction boundary are visible choices in the code.

| Practical question | Short answer or demonstration |
| --- | --- |
| Where are the controls declared? | Open a form's .Designer.cs to see layout and event hookups. Open its .cs file to see validation, asynchronous loading, and workflow calls. A partial class can span both files. |
| How does the UI guide users? | Show the supplier and category dropdowns, search filters, selection prompts, units beside quantities, readable barcode cells, and field-specific error messages. |
| Why use async calls for saves? | Show ButtonLoading.RunAsync. Database work runs in the background, the submit action is locked during the operation, and the UI handles success or failure afterward. |
| How is access enforced? | Show role-specific navigation and then CanteenStore.Actor. Actor checks the signed-in account's current active status and allowed database role before the operation proceeds. |
| Why use parameterized SQL? | Show CanteenStore.Command. Values are passed as parameters rather than interpolated into the SQL statement. |
| What happens if saving fails halfway? | Explain the transaction boundary. Sales and receiving write related records together. An exception before commit leaves the transaction uncommitted, and disposal rolls it back. |
| Why use a row lock? | Show LockProduct or the receiving order lock. Operations use a current quantity from the locked row and serialize updates to the same stock or order record. |
| Why does the POS check availability again? | The catalog can change after a product is added to the cart. Checkout rechecks price and product status, and stock posting rejects a deduction that would make stock negative. |
| How is a sale total calculated? | Quantity × unit price gives each line subtotal. SaleTax applies the app's configured 8% rate and rounds to two decimals. For two items at ₱15 each, subtotal is ₱30, tax is ₱2.40, and total is ₱32.40. Paying ₱40 gives ₱7.60 change. |
| When does stock change during checkout? | A completed sale records the sale, line items, payment, and stock movements together. Adding products to the cart prepares the sale. |
| What is an opening float? | Starting cash is recorded once per Admin or Cashier account per business date. In reconciliation it is added to cash collected, with cash refunds deducted. |
| How can an item keep its original units on a receipt? | The transaction stores the unit as a snapshot. The receipt uses the saved snapshot even if the product catalog is edited later. |
| What happens when you deactivate a supplier? | They are excluded from new order selection. The supplier row stays in the database for existing products and purchase orders. |
| Does saving a purchase order increase stock? | A draft or pending order records an intention to buy. Only receiving confirmed quantities posts stock movements and updates on-hand counts. |
| How is partial receiving handled? | For 10 ordered and 4 received, 6 remain pending. The receiving transaction recalculates outstanding quantities under the order lock and rejects a stale or excessive receipt. |
| What is the difference between stock out and adjust stock? | Stock out subtracts a positive removal amount. Adjustment records a physical count and posts the difference from the recorded on-hand quantity. From 20 on hand, removing 3 gives 17. An adjustment count of 18 instead posts a change of −2. |
| What if an email is already registered? | The user sees a prompt and can correct the email in the form. The database's unique username constraint is the final guard if two requests try to create the same email. |
| What does an audit log answer? | It records who performed an action, when it occurred, and an action description. Show the receipt actor or stock movement and the corresponding log entry. |

## 6. Objective 5 — Demonstrate Git and GitHub proficiency

Explain that Git records local history, branches, and merges. GitHub hosts a remote repository and supports collaboration through pull requests, reviews, and issues. Show one change you can explain from the commit message down to the diff.

```powershell
git status --short --branch
git branch --list
git log --graph --oneline --decorate -20
git show --stat 896ae8d
git show -s --format="%h %p %s" c774f98
git show --stat c9342da
git remote
```

| Commit | What you can demonstrate |
| --- | --- |
| 896ae8d — Implement Clerk Inventory UI and product modals | Show the files added or changed for the Clerk workflow. |
| c774f98 — Merge Clerk inventory with Admin and Cashier updates | Identify the two parent commits and explain how the merge combines separate lines of work. |
| c9342da — final fixes and changes | Pick a file touched by the commit and explain the change shown in its diff. |

**GitHub demonstration.** Open your repository on GitHub and show the commit history and branches. If your team used a pull request, open an actual one and show the source branch, target branch, file changes, discussion, and merge result. This handout verifies the local Git history and the presence of an origin remote. Confirm hosted pull-request evidence in GitHub before presenting it.

**Likely follow-ups**

- **Why create a branch?** It lets a team member develop and test a change separately before integrating it into the shared branch.
- **How do you resolve a conflict?** Inspect both versions, reconcile the behavior, stage the resolved files, build, and complete the merge. Explain what you checked afterward.
- **How do you undo a shared commit?** git revert records a new commit that reverses the selected change and keeps the published history intact.
- **How do you prove your own contribution?** Point to a commit or PR you actually worked on, explain the relevant diff, and demonstrate the resulting behavior.

## 7. Rehearse a practical defense

Use a test database or clearly labeled demo data for actions that change stock, purchase orders, or user accounts.

1. **Open Inventory as Clerk.** Search by name or barcode, open Edit, and explain the product code, barcode, supplier, and unit. Point to the Product class.
2. **Record a stock movement.** Open Stock Levels and select a product. Show the quantity preview, submit a small valid movement, then check the result and history. Explain what validates the quantity at the database layer.
3. **Create and receive an order as Admin.** Choose an active supplier, pick one of its products, and create a test order. Verify that stock stays the same while pending. Receive part of the order and show the remaining balance, the new stock, and the receiving history.
4. **Run the Cashier POS.** Enter the opening float, scan or search for a product, adjust the cart, then complete a test sale. Explain the subtotal, tax, cash received, change, and receipt number.
5. **Show one failure case.** Try an over-receipt, a stock out greater than stock on hand, an invalid product form, or a duplicate email in the test database. Explain where validation occurs and confirm that the expected record stays intact.
6. **Finish in Git.** Show the commit graph, explain one branch or merge, and connect a real diff to a screen you demonstrated.

## 8. Self-check before the defense

- Can I name the class and method behind each action I plan to show?
- Can I find one concrete example of every OOP and SOLID principle and describe its limits?
- Can I explain separately why saving an order, receiving it, and adjusting stock are different operations?
- Can I show the database relationship behind a supplier, a product, an order line, and a stock movement?
- Can I explain one real commit and merge, and point to any actual GitHub collaboration evidence I intend to present?

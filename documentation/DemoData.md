# UMVC sample data

Use a separate MySQL database for demos. The existing sample accounts have no usable passwords and remain inactive.

1. Open copies of `Database/01_create_schema.sql` and `Database/02_seed_data.sql` in MySQL Workbench. In both copies, replace `umvc_canteen_inventory_system` with `umvc_canteen_demo`.
2. Run the schema copy, then the starter seed copy, then `Database/04_demo_data.sql`. The last script skips inserts if the sample products already exist.
3. To view the samples, point a separate development copy of the app at `umvc_canteen_demo`. Create an administrator through the app’s existing first-run setup. Leave the regular app connection pointed at its current database.

The demo adds 12 products across eight categories, three suppliers, three purchase orders, and four paid cash sales. Opening and sale movements reconcile with product balances, which include in-stock, low-stock, and out-of-stock examples. Activity Logs entries describe the seeded records and use dates relative to the import, so the date filters and pagination can be demonstrated.

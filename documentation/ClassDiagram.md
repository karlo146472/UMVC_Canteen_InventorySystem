# UMVC Canteen Inventory System Class Diagram

This diagram documents the compiled application. Panels are grouped by namespace so the class attributes and methods remain readable. A type referenced in another panel has its full member list under its own namespace.

The panels include declared fields, properties, events, constructors, and methods, including private members and WinForms designer fields. Compiler-generated artifacts such as backing fields, property accessors, and async state machines are omitted. Relationships show inheritance, interface implementation, nesting, and dependencies visible in member declarations.

## UMVC_Canteen_InventorySystem

Database, Form1, Program

```mermaid
classDiagram
    class T0["Database"]
    class T0 {
        -String connectionString
        +Database()
        +GetConnection() IDbConnection
    }
    class T1["Form1"]
    class T1 {
        -IContainer components
        +Form1()
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class T60["Program"]
    class T60 {
        <<static>>
        -Main(String[] args) Void$
    }
    class T32["IDatabaseConnection"]
    T0 ..|> T32
    class External_Form["Form"]
    T1 --|> External_Form
```

## UMVC_Canteen_InventorySystem.Forms.AdminForms

ActivityDetailsDialog, AddCategoryDialog, AddSupplierDialog, AdminConfirmationDialog

```mermaid
classDiagram
    class T2["ActivityDetailsDialog"]
    class T2 {
        -IContainer components
        -RoundedCorners roundedCorners
        -Label heading
        -Label description
        -Button closeButton
        -TextBox recordedDetails
        +ActivityDetailsDialog()
        ~ActivityDetailsDialog(String details)
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class T3["AddCategoryDialog"]
    class T3 {
        -Container components
        -TextBox categoryName
        -TextBox description
        -Label feedback
        ~Int32 CategoryId
        ~AddCategoryDialog()
        -SaveCategory(Object sender, EventArgs args) Void
        -AddField(RoundedCorners corners, String label, Int32 top, Int32 height, Int32 maxLength, Int32 tabIndex, Boolean multiline) TextBox
        -AddButton(RoundedCorners corners, String text, Int32 left, Int32 width, Int32 tabIndex, Boolean primary) Button
        -LabelAt(String text, Int32 top, Int32 height, Single size, FontStyle style, Color color) Label
        #Dispose(Boolean disposing) Void
        -<.ctor>b__8_0(Object sender, EventArgs args) Void
        -<.ctor>b__8_1(Object sender, EventArgs args) Void
    }
    class T4["AddSupplierDialog"]
    class T4 {
        -Nullable~Int32~ supplierId
        -IContainer components
        -RoundedCorners roundedCorners
        -Label heading
        -Label subtitle
        -Button close
        -Label supplierNameLabel
        -Panel supplierNameBox
        -TextBox supplierName
        -Label contactPersonLabel
        -Panel contactPersonBox
        -TextBox contactPerson
        -Label emailLabel
        -Panel emailBox
        -TextBox email
        -Label contactNumberLabel
        -Panel contactNumberBox
        -TextBox contactNumber
        -Label addressLabel
        -Panel addressBox
        -TextBox address
        -Panel footerRule
        -SearchableComboBox supplierStatus
        -Label supplierStatusLabel
        -Button cancel
        -Button save
        ~Boolean SupplierActive
        +String SupplierName
        +String ContactPerson
        +String EmailAddress
        +String PhoneNumber
        +String SupplierAddress
        +AddSupplierDialog()
        ~AddSupplierDialog(DataRow supplier)
        -SaveSupplier(Object sender, EventArgs e) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__1_0(Object sender, EventArgs args) Void
        -<.ctor>b__1_1(Object sender, EventArgs args) Void
    }
    class T5["AdminConfirmationDialog"]
    class T5 {
        -IContainer components
        -RoundedCorners roundedCorners
        -Label heading
        -Label description
        -Label detail
        -Button backButton
        +AdminConfirmationDialog()
        ~AdminConfirmationDialog(String title, String message, String detailText, String returnButtonText)
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class T130["RoundedCorners"]
    T2 --> T130 : roundedCorners
    class External_Form["Form"]
    T2 --|> External_Form
    T3 ..> T130 : uses
    T3 --|> External_Form
    T4 --> T130 : roundedCorners
    class T134["SearchableComboBox"]
    T4 --> T134 : supplierStatus
    T4 --|> External_Form
    T5 --> T130 : roundedCorners
    T5 --|> External_Form
```

CreateUserAccount, frmAdminAddProduct, ManagerPinDialog, ManagerUsernameInput

```mermaid
classDiagram
    class T6["CreateUserAccount"]
    class T6 {
        -Boolean firstAdmin
        -Nullable~Int32~ editingUserId
        -IContainer components
        -RoundedCorners roundedCorners
        -Label heading
        -Label subtitle
        -Button close
        -Label firstNameLabel
        -Label middleNameLabel
        -Label lastNameLabel
        -Panel firstNameOutline
        -Panel middleNameOutline
        -Panel lastNameOutline
        -Panel firstNameBox
        -Panel middleNameBox
        -Panel lastNameBox
        -TextBox firstName
        -TextBox middleName
        -TextBox lastName
        -Label workEmailLabel
        -Panel workEmailOutline
        -Panel workEmailBox
        -TextBox workEmail
        -Label passwordLabel
        -Panel passwordOutline
        -Panel passwordBox
        -TextBox password
        -Label roleLabel
        -Panel roleOutline
        -Panel roleBox
        -SearchableComboBox role
        -Label roleHint
        -Panel footer
        -Panel footerRule
        -Button cancel
        -Button submit
        ~String FirstName
        ~String MiddleName
        ~String LastName
        +String FullName
        +String WorkEmail
        +String UserRole
        ~String InitialPassword
        +CreateUserAccount()
        ~CreateUserAccount(Boolean firstAdmin)
        ~ShowForAdmin(Form owner, String returnButtonText) Boolean$
        ~ConfigureNameEdit(Int32 userId, String name, String savedFirstName, String savedMiddleName, String savedLastName) Void
        -SubmitUser(Object sender, EventArgs e) Void
        -SaveUser(Func~Boolean~ work) Task
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__3_0(Object sender, EventArgs args) Void
        -<.ctor>b__3_1(Object sender, EventArgs args) Void
    }
    class T7["frmAdminAddProduct"]
    class T7 {
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel pnlHeader
        -Label lblModalTitle
        -Label lblModalDescription
        -Button btnClose
        -TableLayoutPanel tlpModalContent
        -Panel pnlLeftColumn
        -Panel pnlRightColumn
        -Panel pnlProductInformation
        -Panel pnlProductInformationSurface
        -Label lblProductInformation
        -Panel pnlProductImage
        -Panel pnlProductImageSurface
        -Label lblProductImage
        -Panel pnlPricing
        -Panel pnlPricingSurface
        -Label lblPricing
        -Panel pnlStockSettings
        -Panel pnlStockSettingsSurface
        -Label lblStockSettings
        -Panel pnlLeftGap
        -Panel pnlRightGap
        -TableLayoutPanel tlpProductFields
        -TableLayoutPanel tlpPricingFields
        -Panel pnlProductBarcodeField
        -Panel pnlSkuField
        -Panel pnlProductBarcodeBorder
        -Panel pnlSkuBorder
        -Panel pnlProductBarcodeInput
        -Panel pnlSkuInput
        -Label lblProductBarcode
        -Label lblSku
        -TextBox txtProductBarcode
        -TextBox txtSku
        -Panel pnlProductNameField
        -Panel pnlProductNameBorder
        -Panel pnlProductNameInput
        -Label lblProductName
        -TextBox txtProductName
        -Panel pnlCategoryField
        -Panel pnlCategoryBorder
        -Panel pnlCategoryInput
        -Label lblCategory
        -SearchableComboBox cmbCategory
        -Panel pnlPrimarySupplierField
        -Panel pnlPrimarySupplierBorder
        -Panel pnlPrimarySupplierInput
        -Label lblPrimarySupplier
        -SearchableComboBox cmbPrimarySupplier
        -Panel pnlDescriptionField
        -Panel pnlDescriptionBorder
        -Panel pnlDescriptionInput
        -Label lblDescription
        -TextBox txtDescription
        -Panel pnlUnitPriceField
        -Panel pnlUnitPriceBorder
        -Panel pnlUnitPriceInput
        -Label lblUnitPrice
        -Label lblUnitPriceCurrency
        -NumericUpDown nudUnitPrice
        -Panel pnlCostPriceField
        -Panel pnlCostPriceBorder
        -Panel pnlCostPriceInput
        -Label lblCostPrice
        -Label lblCostPriceCurrency
        -NumericUpDown nudCostPrice
        -Panel pnlCriticalStockLevelField
        -Panel pnlCriticalStockLevelBorder
        -Panel pnlCriticalStockLevelInput
        -Label lblCriticalStockLevel
        -TextBox txtCriticalStockLevel
        -Panel pnlOpeningStock
        -Label lblOpeningStock
        -Label lblOpeningStockValue
        -Panel pnlImageActions
        -Label lblImageStatus
        -Button btnUploadImage
        -Label lblValidation
        -Panel pnlFooter
        -FlowLayoutPanel flpFooterButtons
        -Button btnCreateProduct
        -Button btnCancel
        +frmAdminAddProduct()
        ~frmAdminAddProduct(String sku, String productName, String category, Int32 stockOnHand, Int32 criticalStockLevel)
        -FormatUnits(Int32 quantity) String$
        #OnLoad(EventArgs e) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class T8["ManagerPinDialog"]
    class T8 {
        -Container components
        -TextBox account
        -ManagerUsernameInput managerUsername
        -TextBox pin
        -TextBox confirmation
        -Button submitButton
        -Label error
        -Func~String,String,ManagerPinUpdateResult~ savePin
        -Func~ManagerIdentity,String,String~ approve
        -Boolean setup
        ~ManagerPinDialog(Func~String,String,ManagerPinUpdateResult~ save)
        ~ManagerPinDialog(String title, String detail, String buttonText, Func~ManagerIdentity,String,String~ approve)
        -ManagerPinDialog(String title, String detail, String buttonText, Func~String,String,ManagerPinUpdateResult~ savePin, Func~ManagerIdentity,String,String~ approve)
        -NewLabel(String text, Int32 top, Int32 height, Single size, FontStyle style, Color color) Label
        -AddInput(RoundedCorners corners, String label, Int32 top, Int32 tabIndex, Boolean masked, Boolean numeric) TextBox
        -AddInputPanel(RoundedCorners corners, Control input, Int32 top, Int32 tabIndex) Void
        -NewButton(String text, Int32 left, Int32 width, Boolean primary) Button
        -UpdateSubmitState() Void
        -Submit(Object sender, EventArgs args) Void
        #Dispose(Boolean disposing) Void
        -<AddInput>b__14_1(Object sender, EventArgs args) Void
    }
    class T9["ManagerUsernameInput"]
    class T9 {
        -LinkLabel caption
        -Label feedback
        -TextBox pin
        -Action updateApprovalState
        -Boolean lookingUp
        -Boolean updatingInput
        -Dictionary~String,ManagerIdentity~ managers
        ~ManagerIdentity MatchedManager
        ~ManagerUsernameInput()
        ~Connect(LinkLabel caption, Label feedback, TextBox pin, Action updateApprovalState) Void
        -ClearUsername(Boolean focus) Void
        -SetManager(ManagerIdentity manager) Void
        -LoadManagerNames(Object sender, EventArgs e) Void
        #OnTextChanged(EventArgs e) Void
        #OnSelectionChangeCommitted(EventArgs e) Void
        #ProcessCmdKey(ref Message msg, Keys keyData) Boolean
        -ResolveManager() Void
        -ShowMatchedManager(ManagerIdentity manager) Void
        -ShowLookupError(String message) Void
        -<Connect>b__12_0(Object sender, LinkLabelLinkClickedEventArgs args) Void
        -<LoadManagerNames>b__15_1(String name) Boolean
    }
    class T130["RoundedCorners"]
    T6 --> T130 : roundedCorners
    class T134["SearchableComboBox"]
    T6 --> T134 : role
    class External_Form["Form"]
    T6 --|> External_Form
    T7 --> T130 : roundedCorners
    T7 --> T134 : cmbCategory
    T7 --> T134 : cmbPrimarySupplier
    T7 --|> External_Form
    T8 --> T9 : managerUsername
    class T63["ManagerPinUpdateResult"]
    T8 --> T63 : savePin
    class T62["ManagerIdentity"]
    T8 --> T62 : approve
    T8 ..> T63 : uses
    T8 ..> T62 : uses
    T8 ..> T130 : uses
    T8 --|> External_Form
    T9 --> T62 : managers
    T9 --> T62 : MatchedManager
    T9 ..> T62 : uses
    T9 --|> T134
```

PosRefundCompleteDialog, PosRefundPreviewDialog, PosVoidDialog, PurchaseOrderItemDialog

```mermaid
classDiagram
    class T10["PosRefundCompleteDialog"]
    class T10 {
        -IContainer components
        -RoundedCorners roundedCorners
        -Label dialogTitle
        -TextBox subtitle
        -Button closeDialog
        -Panel refundBody
        -Panel headerDivider
        -Panel refundInfoBorder
        -Panel refundInfo
        -Label refundMethod
        -Label refundMessage
        -Label cashAmount
        -Panel footerDivider
        -Button backToRegister
        +PosRefundCompleteDialog()
        ~PosRefundCompleteDialog(PosSaleReceipt receipt)
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class T11["PosRefundPreviewDialog"]
    class T11 {
        -Boolean liveLookup
        -IContainer components
        -RoundedCorners roundedCorners
        -Label dialogTitle
        -Label subtitle
        -Button closeDialog
        -Panel refundBody
        -Panel headerDivider
        -Label receiptLabel
        -Panel receiptBoxBorder
        -Panel receiptBox
        -TextBox receiptNumber
        -Label receiptShortcut
        -Label reasonLabel
        -Panel reasonBoxBorder
        -Panel reasonBox
        -SearchableComboBox reason
        -Label pinLabel
        -Panel pinBoxBorder
        -Panel pinBox
        -TextBox managerPin
        -Label pinHint
        -Panel refundInfoBorder
        -Panel refundInfo
        -Label refundMethod
        -Label refundAmount
        -Panel footerDivider
        -Button cancelRefund
        -Button confirmRefund
        ~String ReceiptNumber
        ~String SelectedReason
        ~PosSaleReceipt RefundableReceipt
        +PosRefundPreviewDialog()
        ~PosRefundPreviewDialog(Boolean liveLookup)
        -FindReceipt(Object sender, EventArgs e) Void
        -RefundFieldsChanged(Object sender, EventArgs e) Void
        #ProcessCmdKey(ref Message msg, Keys keyData) Boolean
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__2_0(Object sender, EventArgs e) Void
        -<.ctor>b__2_1(Object sender, EventArgs e) Void
        -<.ctor>b__2_2(Object sender, EventArgs e) Void
    }
    class T12["PosVoidDialog"]
    class T12 {
        -Boolean previewOnly
        -ManagerUsernameInput managerUsername
        -Label approvalError
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel productSummary
        -Label productName
        -Label productDetails
        -Label productTotal
        -Label eyebrow
        -Label title
        -Label description
        -Label reasonLabel
        -Panel reasonBox
        -SearchableComboBox reason
        -Label pinLabel
        -Panel pinBox
        -TextBox pin
        -Button keepSale
        -Button approve
        ~Func~String,ManagerIdentity,String,String~ Authorize
        #CreateParams CreateParams
        +String SelectedReason
        +String ManagerPin
        +PosVoidDialog()
        ~PosVoidDialog(Boolean previewOnly, Int32 previewItemCount)
        ~PosVoidDialog(String name, String code, String quantity, String unitPrice, String lineTotal)
        +PosVoidDialog(String saleNumber, Int32 itemCount)
        ~PosVoidDialog(String saleNumber, String itemName, Int32 quantity)
        -SendMessage(IntPtr handle, Int32 message, IntPtr parameter, String text) IntPtr$
        -ConfigurePreview(Int32 itemCount) Void
        -AddManagerUsername(ref LinkLabel caption) ManagerUsernameInput
        -ApprovalFields_Changed(Object sender, EventArgs e) Void
        -UpdateApprovalState() Void
        -Approve_Click(Object sender, EventArgs e) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__9_1(Object sender, EventArgs e) Void
    }
    class T13["PurchaseOrderItemDialog"]
    class T13 {
        -Container components
        -IList~Product~ catalog
        -TextBox search
        -ListBox products
        -TextBox quantity
        -TextBox unitCost
        -Label stock
        -Label total
        -Label error
        -Product lastSelected
        -Decimal MaxUnitCost$
        ~PurchaseOrderItemDraft Item
        ~PurchaseOrderItemDialog(IList~Product~ catalog, PurchaseOrderItemDraft existing)
        -static initializer()$
        -FilterProducts() Void
        -SelectSearchResult(Object sender, KeyEventArgs args) Void
        -FocusQuantity() Void
        -ProductChanged(Object sender, EventArgs args) Void
        -TryQuantity(ref Int32 value) Boolean
        -TryUnitCost(ref Decimal value) Boolean
        -RefreshTotal() Void
        -SaveItem(Object sender, EventArgs args) Void
        -AddInput(RoundedCorners corners, String name, Int32 left, Int32 top, Int32 width, Int32 tabIndex) TextBox
        -AddButton(RoundedCorners corners, String text, Int32 left, Int32 width, Int32 tabIndex, Boolean primary) Button
        -LabelAt(String text, Int32 left, Int32 top, Int32 width, Int32 height, Single size, FontStyle style, Color color) Label
        #Dispose(Boolean disposing) Void
        -<.ctor>b__15_1(Object sender, EventArgs args) Void
        -<.ctor>b__15_2(Object sender, EventArgs args) Void
        -<.ctor>b__15_3(Object sender, EventArgs args) Void
        -<.ctor>b__15_4(Object sender, EventArgs args) Void
    }
    class T130["RoundedCorners"]
    T10 --> T130 : roundedCorners
    class T51["PosSaleReceipt"]
    T10 ..> T51 : uses
    class External_Form["Form"]
    T10 --|> External_Form
    T11 --> T130 : roundedCorners
    class T134["SearchableComboBox"]
    T11 --> T134 : reason
    T11 --> T51 : RefundableReceipt
    T11 --|> External_Form
    class T9["ManagerUsernameInput"]
    T12 --> T9 : managerUsername
    T12 --> T130 : roundedCorners
    T12 --> T134 : reason
    class T62["ManagerIdentity"]
    T12 --> T62 : Authorize
    T12 ..> T9 : uses
    T12 --|> External_Form
    class T52["Product"]
    T13 --> T52 : catalog
    T13 --> T52 : lastSelected
    class T14["PurchaseOrderItemDraft"]
    T13 --> T14 : Item
    T13 ..> T52 : uses
    T13 ..> T14 : uses
    T13 ..> T130 : uses
    T13 --|> External_Form
```

PurchaseOrderItemDraft, ReceiptPreviewDialog, RefundDetailsDialog

```mermaid
classDiagram
    class T14["PurchaseOrderItemDraft"]
    class T14 {
        ~Product Product
        ~Int32 Quantity
        ~Decimal UnitCost
        ~Decimal LineTotal
        ~PurchaseOrderItemDraft(Product product, Int32 quantity, Decimal unitCost)
    }
    class T15["ReceiptPreviewDialog"]
    class T15 {
        -TableLayoutPanel paper
        -Font StoreFont$
        -Font TotalFont$
        ~ReceiptPreviewDialog(PosSaleReceipt receipt)
        -static initializer()$
        #OnLoad(EventArgs e) Void
        #ProcessDialogKey(Keys keyData) Boolean
        -Money(Decimal value) String$
        -CreateLabel(String text, ContentAlignment alignment) Label$
        -AddLine(String label, String value, Font font, Boolean copyable) Void
        -AddDivider() Void
        -AddFullWidth(Control control) Void
    }
    class T16["RefundDetailsDialog"]
    class T16 {
        -Container components
        -ComboBox reason
        -TextBox otherReason
        -Label otherLabel
        -Panel otherField
        -Label stockLabel
        -ComboBox stock
        -Button cancel
        -Button continueButton
        -String OtherReason$
        ~String SelectedReason
        ~Boolean Restock
        ~RefundDetailsDialog(String receiptNumber, String amount)
        -AddLabel(String text, Int32 top, Int32 height, Single size, FontStyle style) Label
        -AddChoice(String label, Int32 top, Int32 tabIndex, String[] choices) ComboBox
        -AddButton(RoundedCorners corners, String text, Int32 left, Int32 width, Int32 tabIndex) Button
        -UpdateReasonLayout() Void
        -UpdateContinueState() Void
        #Dispose(Boolean disposing) Void
        -<.ctor>b__14_0(Object sender, EventArgs args) Void
        -<.ctor>b__14_1(Object sender, EventArgs args) Void
        -<.ctor>b__14_2(Object sender, EventArgs args) Void
    }
    class T52["Product"]
    T14 --> T52 : Product
    T14 ..> T52 : uses
    class T51["PosSaleReceipt"]
    T15 ..> T51 : uses
    class External_Form["Form"]
    T15 --|> External_Form
    class T130["RoundedCorners"]
    T16 ..> T130 : uses
    T16 --|> External_Form
```

## UMVC_Canteen_InventorySystem.Forms

AdminMainForm, ChangePasswordForm, LoginForm, Logout

```mermaid
classDiagram
    class T17["AdminMainForm"]
    class T17 {
        -RegisterState posRegister
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel pnlContent
        -Panel sidebar
        -Panel brandTile
        -PictureBox brandLogo
        -Label brandName
        -Label brandSubtitle
        -Label workspaceTitle
        -FlowLayoutPanel navigation
        -Button btnDashboard
        -Button btnPointOfSale
        -Button btnInventoryManagement
        -Button btnSupplier
        -Button btnSalesManagement
        -Button btnReportAnalysis
        -Button btnAdministration
        -Panel pnlProfile
        -PictureBox picProfileIcon
        -Label lblProfileName
        -Label lblProfileRole
        -Button btnProfileDropdown
        -ContextMenuStrip profileMenu
        -ToolStripMenuItem backupMenuItem
        -ToolStripMenuItem activityMenuItem
        -ToolStripMenuItem logoutMenuItem
        +AdminMainForm()
        ~AdminMainForm(Boolean inventoryPreview)
        -SetManagerPin(Object sender, EventArgs args) Void
        -LoadUserControl(UserControl uc, String title, PageLayout layout) Void
        -panel1_Paint(Object sender, PaintEventArgs e) Void
        ~OpenInventory() Void
        ~OpenInventoryStock() Void
        -ShowDashboard() Void
        -ShowDashboardAddProduct() Void
        -ShowDashboardStockIn() Void
        -OpenPurchaseOrderEditor() Void
        -btnInventoryManagement_Click(Object sender, EventArgs e) Void
        -ShowInventoryPreview(Boolean openStockInOnSelection) Void
        -btnPointOfSale_Click(Object sender, EventArgs e) Void
        -btnDashboard_Click(Object sender, EventArgs e) Void
        -btnSalesManagement_Click(Object sender, EventArgs e) Void
        -btnAdministration_Click(Object sender, EventArgs e) Void
        -OpenProfileMenu(Object sender, EventArgs e) Void
        -btnSupplier_Click(Object sender, EventArgs e) Void
        -btnReportAnalysis_Click(Object sender, EventArgs e) Void
        -btnActivityLogs_Click(Object sender, EventArgs e) Void
        -ShowSuppliers() Void
        -ShowReports() Void
        -btnLogout_Click(Object sender, EventArgs e) Void
        -pnlContent_Paint(Object sender, PaintEventArgs e) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<ShowDashboard>b__8_0(Object s, EventArgs e) Void
        -<ShowDashboard>b__8_1(Object s, EventArgs e) Void
        -<ShowDashboard>b__8_2(Object s, EventArgs e) Void
        -<ShowDashboard>b__8_3(Object s, EventArgs e) Void
        -<ShowDashboard>b__8_4(Object s, EventArgs e) Void
        -<ShowDashboard>b__8_5(Object s, EventArgs e) Void
    }
    class T19["ChangePasswordForm"]
    class T19 {
        -IContainer components
        +ChangePasswordForm()
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class T26["LoginForm"]
    class T26 {
        -Boolean showingPassword
        -IContainer components
        -TableLayoutPanel tlpMain
        -Panel pnlBranding
        -Panel pnlLogin
        -PictureBox picLogo
        -Label lblBrandName
        -Label lblUniversityName
        -Panel pnlBrandMessage
        -Panel pnlAccentLine
        -Label lblSystemName
        -Label lblBrandHeadline
        -Label lblBrandDescription
        -Panel pnlLoginForm
        -Label lblSignInTitle
        -Label lblSignInDescription
        -Label lblEmail
        -Panel pnlEmailInput
        -TextBox txtEmail
        -Label lblPassword
        -Panel pnlPasswordInput
        -TextBox txtPassword
        -Button btnTogglePassword
        -Button btnSignIn
        -Panel pnlDivider
        -Label lblVersion
        -Label lblPasswordPlaceholder
        -String EmailPlaceholder$
        +LoginForm()
        -ApplyAvailableFont() Void
        -ApplyFont(Control parent, Font font) Void$
        -CenterLoginForm() Void
        -pnlLogin_Resize(Object sender, EventArgs e) Void
        -btnTogglePassword_Click(Object sender, EventArgs e) Void
        -SetPasswordVisibility(Boolean visible) Void
        -btnSignIn_Click(Object sender, EventArgs e) Void
        -lnkForgotPassword_LinkClicked(Object sender, LinkLabelLinkClickedEventArgs e) Void
        -btnSignIn_MouseEnter(Object sender, EventArgs e) Void
        -btnSignIn_MouseLeave(Object sender, EventArgs e) Void
        -UpdatePasswordHint(Object sender, EventArgs e) Void
        -lblPasswordPlaceholder_Click(Object sender, EventArgs e) Void
        -pnlLoginForm_Paint(Object sender, PaintEventArgs e) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__2_0(Object sender, EventArgs args) Void
        -<.ctor>b__2_1(Object sender, EventArgs args) Void
        -<btnSignIn_Click>b__9_0(Object closed, FormClosedEventArgs args) Void
    }
    class T27["Logout"]
    class T27 {
        -IContainer components
        -Button button1
        -Button button2
        -Label label1
        -Label messageLabel
        -RoundedCorners roundedCorners
        -Int32 CornerRadius$
        +Logout()
        #OnPaint(PaintEventArgs e) Void
        -button1_Click(Object sender, EventArgs e) Void
        -button2_Click(Object sender, EventArgs e) Void
        -Logout_Load(Object sender, EventArgs e) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class T94["RegisterState"]
    T17 --> T94 : posRegister
    class T130["RoundedCorners"]
    T17 --> T130 : roundedCorners
    class T120["PageLayout"]
    T17 ..> T120 : uses
    class External_Form["Form"]
    T17 --|> External_Form
    T19 --|> External_Form
    T26 --|> External_Form
    T27 --> T130 : roundedCorners
    T27 --|> External_Form
```

MainForm, Receipt, RequestRefund

```mermaid
classDiagram
    class T28["MainForm"]
    class T28 {
        -RegisterState posRegister
        -RoundedCorners runtimeRoundedCorners
        -IContainer components
        -Panel sidebar
        -Panel brandTile
        -PictureBox brandLogo
        -Label brandName
        -Label brandSubtitle
        -Label workspaceTitle
        -FlowLayoutPanel navigation
        -Button btnPOS
        -Button btnInventory
        -Button btnHistory
        -Panel pnlProfile
        -PictureBox picProfileIcon
        -Label lblProfileName
        -Label lblProfileRole
        -Button btnProfileDropdown
        -ContextMenuStrip profileMenu
        -ToolStripMenuItem logoutMenuItem
        -Panel pnlContent
        +MainForm()
        -MainForm_Load(Object sender, EventArgs e) Void
        -ApplyRoundedCorners() Void
        -LoadPOSUserControl(UserControl uc, String title, PageLayout layout) Void
        -SetNavigationState(Button button, Boolean isActive) Void$
        -btnInventory_Click(Object sender, EventArgs e) Void
        -btnPOS_Click(Object sender, EventArgs e) Void
        -btnHistory_Click(Object sender, EventArgs e) Void
        -OpenProfileMenu(Object sender, EventArgs e) Void
        -btnLogout_Click(Object sender, EventArgs e) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class T29["Receipt"]
    class T29 {
        -IContainer components
        -Label label16
        -Label label17
        -Label lblPaymentMethod
        -Label lblChange
        -Label lblCashReceived
        -Label lblTotalAmount
        -Label lblTotalItems
        -Label label15
        -Label label9
        -Label label12
        -Label label10
        -Label label11
        -Label label7
        -Label label8
        -DataGridView dataGridView1
        -DataGridViewTextBoxColumn dgvItem
        -DataGridViewTextBoxColumn dgvQty
        -DataGridViewTextBoxColumn dgvPrice
        -DataGridViewTextBoxColumn dgvAmount
        -Label label13
        -Label label14
        -Label lblTime
        -Label lblDate
        -Label lblReceiptNumber
        -Label label6
        -Label label5
        -Label label4
        -Label label3
        -Label label2
        -Label label1
        -PictureBox pictureBox1
        -Label label18
        +Receipt()
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class T30["RequestRefund"]
    class T30 {
        -IContainer components
        -MaskedTextBox txtTransactionNumber
        -Label label2
        -Button button1
        -TextBox txtRequestReason
        -Label label5
        -RadioButton rdVoid
        -RadioButton rdRefund
        -Label label4
        -MaskedTextBox txtAmount
        -Label label1
        -Label label3
        -Panel panel3
        +RequestRefund()
        ~RequestRefund(String number, Decimal amount)
        -StyleField(TextBoxBase input, RoundedCorners corners) Void
        -RequestRefund_Load(Object sender, EventArgs e) Void
        -panel3_Paint(Object sender, PaintEventArgs e) Void
        -txtTransactionNumber_MaskInputRejected(Object sender, MaskInputRejectedEventArgs e) Void
        -button1_Click(Object sender, EventArgs e) Void
        -txtRequestReason_TextChanged(Object sender, EventArgs e) Void
        -label5_Click(Object sender, EventArgs e) Void
        -rdVoid_CheckedChanged(Object sender, EventArgs e) Void
        -rdRefund_CheckedChanged(Object sender, EventArgs e) Void
        -label4_Click(Object sender, EventArgs e) Void
        -txtAmount_MaskInputRejected(Object sender, MaskInputRejectedEventArgs e) Void
        -label1_Click(Object sender, EventArgs e) Void
        -label3_Click(Object sender, EventArgs e) Void
        -label2_Click(Object sender, EventArgs e) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class T94["RegisterState"]
    T28 --> T94 : posRegister
    class T130["RoundedCorners"]
    T28 --> T130 : runtimeRoundedCorners
    class T120["PageLayout"]
    T28 ..> T120 : uses
    class External_Form["Form"]
    T28 --|> External_Form
    T29 --|> External_Form
    T30 ..> T130 : uses
    T30 --|> External_Form
```

## UMVC_Canteen_InventorySystem.Forms.CashierForms

OpeningFloatDialog

```mermaid
classDiagram
    class T18["OpeningFloatDialog"]
    class T18 {
        -Container components
        -TextBox amount
        -Button submit
        -Label error
        ~OpeningFloatDialog(DateTime date)
        #Dispose(Boolean disposing) Void
    }
    class External_Form["Form"]
    T18 --|> External_Form
```

## UMVC_Canteen_InventorySystem.Forms.ClerkForms

ClerkEditProductDialog, ClerkMainForm, frmClerkAddProduct, frmClerkAdjustStock

```mermaid
classDiagram
    class T20["ClerkEditProductDialog"]
    class T20 {
        -ClerkInventoryItem item
        -Func~String,Boolean~ isDuplicateCode
        -String imagePath
        -IContainer components
        -RoundedCorners roundedCorners
        -Label lblHeading
        -Label lblSubtitle
        -Panel pnlInformation
        -Panel pnlInformationSurface
        -Label lblInformation
        -Label lblProductCode
        -TextBox txtProductCode
        -Label lblCodeCategoryNote
        -Label lblProductName
        -TextBox txtProductName
        -Label lblCategory
        -Label lblSupplier
        -Label lblUnit
        -SearchableComboBox cmbCategory
        -TextBox txtSupplier
        -SearchableComboBox cmbUnit
        -Label lblBarcode
        -TextBox txtBarcode
        -Label lblDescription
        -TextBox txtDescription
        -Panel pnlImage
        -Panel pnlImageSurface
        -Label lblImage
        -Label lblImageName
        -Button btnChooseImage
        -Panel pnlPricing
        -Panel pnlPricingSurface
        -Label lblPricing
        -Label lblSellingPrice
        -TextBox txtSellingPrice
        -Label lblCostPrice
        -TextBox txtCostPrice
        -Panel pnlStock
        -Panel pnlStockSurface
        -Label lblStock
        -Label lblOnHand
        -Label lblOnHandValue
        -Label lblCriticalStock
        -TextBox txtCriticalStockValue
        -Label lblError
        -Button btnCancel
        -Button btnSave
        +ClerkEditProductDialog()
        ~ClerkEditProductDialog(ClerkInventoryItem item, IEnumerable~ProductCategory~ categories, Func~String,Boolean~ isDuplicateCode)
        -PreviewEditedProductCode() Void
        -btnSave_Click(Object sender, EventArgs e) Void
        -ShowError(Control field, String message) Void
        -btnChooseImage_Click(Object sender, EventArgs e) Void
        -SetImagePath(String path) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__4_1(Object sender, EventArgs args) Void
    }
    class T21["ClerkMainForm"]
    class T21 {
        -Dictionary~Button,Image~ navigationIcons
        -Dictionary~ValueTuple~Single,FontStyle~,Font~ bundledFonts
        -PrivateFontCollection poppinsFonts
        -Bitmap activeIcon
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel pnlSidebar
        -Panel pnlContent
        -Panel pnlLogo
        -PictureBox picLogo
        -FlowLayoutPanel flpBrandText
        -Label lblSystemName
        -Label lblSystemDescription
        -Label lblWorkspace
        -FlowLayoutPanel flpNavigation
        -Button btnInventory
        -Button btnStockLevels
        -Button btnReports
        -Panel pnlClerkProfile
        -PictureBox picUserIcon
        -Label lblClerkName
        -Label lblClerkRole
        +ClerkMainForm()
        #OnLoad(EventArgs e) Void
        -SetActiveButton(Button selectedButton) Void
        -TintIcon(Image image, Color color) Bitmap$
        -ApplyBundledFonts() Void
        ~ApplyPoppins(Control control, String family, FontStyle fallbackStyle) Void
        -ReleaseSidebarResources(Object sender, EventArgs e) Void
        ~ShowDimmedDialog(Form owner, Form dialog) DialogResult$
        -ClerkProfile_Click(Object sender, EventArgs e) Void
        -btnInventory_Click(Object sender, EventArgs e) Void
        -btnStockLevels_Click(Object sender, EventArgs e) Void
        -btnReports_Click(Object sender, EventArgs e) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class T22["frmClerkAddProduct"]
    class T22 {
        -String selectedImagePath
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel pnlHeader
        -Label lblModalTitle
        -Label lblModalDescription
        -Button btnClose
        -TableLayoutPanel tlpModalContent
        -Panel pnlLeftColumn
        -Panel pnlRightColumn
        -Panel pnlProductInformation
        -Panel pnlProductInformationSurface
        -Label lblProductInformation
        -Panel pnlProductImage
        -Panel pnlProductImageSurface
        -Label lblProductImage
        -Panel pnlPricing
        -Panel pnlPricingSurface
        -Label lblPricing
        -Panel pnlStockSettings
        -Panel pnlStockSettingsSurface
        -Label lblStockSettings
        -Panel pnlLeftGap
        -Panel pnlRightGap
        -TableLayoutPanel tlpProductFields
        -Panel pnlContentViewport
        -Panel pnlSupplierField
        -Panel pnlSupplierBorder
        -Panel pnlSupplierInput
        -Label lblSupplierName
        -SearchableComboBox cmbSupplier
        -TableLayoutPanel tlpPricingFields
        -Panel pnlProductCodeField
        -Label lblCodeCategoryNote
        -Panel pnlProductCodeBorder
        -Panel pnlProductCodeInput
        -Label lblProductCode
        -TextBox txtProductCode
        -Panel pnlProductNameField
        -Panel pnlProductNameBorder
        -Panel pnlProductNameInput
        -Label lblProductName
        -TextBox txtProductName
        -Panel pnlCategoryField
        -Panel pnlUnitField
        -Panel pnlCategoryBorder
        -Panel pnlUnitBorder
        -Panel pnlCategoryInput
        -Panel pnlUnitInput
        -Label lblCategory
        -Label lblUnit
        -SearchableComboBox cmbCategory
        -SearchableComboBox cmbUnit
        -Panel pnlBarcodeField
        -Panel pnlBarcodeBorder
        -Panel pnlBarcodeInput
        -Label lblBarcode
        -TextBox txtBarcode
        -Panel pnlDescriptionField
        -Panel pnlDescriptionBorder
        -Panel pnlDescriptionInput
        -Label lblDescription
        -TextBox txtDescription
        -Panel pnlUnitPriceField
        -Panel pnlUnitPriceBorder
        -Panel pnlUnitPriceInput
        -Label lblUnitPrice
        -Label lblUnitPriceCurrency
        -NumericUpDown nudUnitPrice
        -Panel pnlCostPriceField
        -Panel pnlCostPriceBorder
        -Panel pnlCostPriceInput
        -Label lblCostPrice
        -Label lblCostPriceCurrency
        -NumericUpDown nudCostPrice
        -Panel pnlCriticalStockLevelField
        -Panel pnlCriticalStockLevelBorder
        -Panel pnlCriticalStockLevelInput
        -Label lblCriticalStockLevel
        -TextBox txtCriticalStockLevel
        -Panel pnlOpeningStock
        -Label lblOpeningStock
        -TextBox txtOpeningStock
        -Panel pnlImageActions
        -Label lblImageStatus
        -Button btnUploadImage
        -Label lblValidation
        -Panel pnlFooter
        -FlowLayoutPanel flpFooterButtons
        -Button btnCreateProduct
        -Button btnCancel
        +frmClerkAddProduct()
        ~frmClerkAddProduct(IEnumerable~ProductCategory~ categories, IEnumerable~KeyValuePair~Int32,String~~ suppliers)
        -RefreshProductCode() Void
        #OnLoad(EventArgs e) Void
        -btnCreateProduct_Click(Object sender, EventArgs e) Void
        -btnUploadImage_Click(Object sender, EventArgs e) Void
        -SetProductImage(String path) Void
        -ShowValidation(Control input, String message) Void
        -ApplyClerkFonts(ClerkMainForm clerk) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__2_0(Object sender, EventArgs args) Void
    }
    class T23["frmClerkAdjustStock"]
    class T23 {
        -Product product
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel pnlHeader
        -Label lblModalTitle
        -Button btnClose
        -TableLayoutPanel tlpModalContent
        -Panel pnlAdjustmentFields
        -Panel pnlStockImpact
        -TableLayoutPanel tlpAdjustmentFields
        -Panel pnlProductField
        -Panel pnlProductBorder
        -Panel pnlProductInput
        -Label lblProduct
        -TextBox txtProduct
        -Panel pnlCountedQuantityField
        -Panel pnlCountedQuantityBorder
        -Panel pnlCountedQuantityInput
        -Label lblCountedQuantity
        -NumericUpDown nudCountedQuantity
        -Label lblQuantityUnit
        -Panel pnlReasonField
        -Panel pnlReasonBorder
        -Panel pnlReasonInput
        -Label lblReason
        -SearchableComboBox cmbReason
        -Panel pnlCountReferenceField
        -Panel pnlCountReferenceBorder
        -Panel pnlCountReferenceInput
        -Label lblCountReference
        -TextBox txtCountReference
        -Panel pnlNotesField
        -Panel pnlNotesBorder
        -Panel pnlNotesInput
        -Label lblNotes
        -TextBox txtNotes
        -Label lblValidation
        -Panel pnlFooter
        -Button btnCancel
        -Button btnSaveAdjustment
        -TableLayoutPanel tlpStockImpactDetails
        -Label lblStockImpact
        -Label lblCurrentQuantity
        -Label lblCurrentQuantityValue
        -Label lblQuantityVariance
        -Label lblQuantityVarianceValue
        -Panel pnlStockImpactDivider
        -Label lblNewQuantity
        -Label lblNewQuantityValue
        +frmClerkAdjustStock()
        ~frmClerkAdjustStock(ClerkInventoryItem item)
        #OnLoad(EventArgs e) Void
        -nudCountedQuantity_ValueChanged(Object sender, EventArgs e) Void
        -MovementInputChanged(Object sender, EventArgs e) Void
        -UpdateStockImpact() Void
        -GetAdjustmentMessage(Int64 variance) String
        -SaveMovement(Object sender, EventArgs args) Void
        -ApplyClerkFonts(ClerkMainForm clerk) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class T102["ClerkInventoryItem"]
    T20 --> T102 : item
    class T130["RoundedCorners"]
    T20 --> T130 : roundedCorners
    class T134["SearchableComboBox"]
    T20 --> T134 : cmbCategory
    T20 --> T134 : cmbUnit
    T20 ..> T102 : uses
    class T53["ProductCategory"]
    T20 ..> T53 : uses
    class External_Form["Form"]
    T20 --|> External_Form
    T21 --> T130 : roundedCorners
    T21 --|> External_Form
    T22 --> T130 : roundedCorners
    T22 --> T134 : cmbSupplier
    T22 --> T134 : cmbCategory
    T22 --> T134 : cmbUnit
    T22 ..> T53 : uses
    T22 ..> T21 : uses
    T22 --|> External_Form
    class T52["Product"]
    T23 --> T52 : product
    T23 --> T130 : roundedCorners
    T23 --> T134 : cmbReason
    T23 ..> T102 : uses
    T23 ..> T21 : uses
    T23 --|> External_Form
```

frmClerkStockIn, frmClerkStockOut

```mermaid
classDiagram
    class T24["frmClerkStockIn"]
    class T24 {
        -Product product
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel pnlHeader
        -Label lblModalTitle
        -Button btnClose
        -TableLayoutPanel tlpModalContent
        -Panel pnlStockInFields
        -Panel pnlStockImpact
        -TableLayoutPanel tlpStockInFields
        -Panel pnlProductField
        -Panel pnlProductBorder
        -Panel pnlProductInput
        -Label lblProduct
        -TextBox txtProduct
        -Panel pnlQuantityReceivedField
        -Panel pnlQuantityReceivedBorder
        -Panel pnlQuantityReceivedInput
        -Label lblQuantityReceived
        -NumericUpDown nudQuantityReceived
        -Label lblQuantityUnit
        -Panel pnlSupplierField
        -Panel pnlSupplierBorder
        -Panel pnlSupplierInput
        -Label lblSupplier
        -TextBox txtSupplier
        -Panel pnlSupplierReferenceField
        -Panel pnlSupplierReferenceBorder
        -Panel pnlSupplierReferenceInput
        -Label lblSupplierReference
        -TextBox txtSupplierReference
        -Panel pnlNotesField
        -Panel pnlNotesBorder
        -Panel pnlNotesInput
        -Label lblNotes
        -TextBox txtNotes
        -Panel pnlFooter
        -Button btnCancel
        -Button btnRecordStockIn
        -TableLayoutPanel tlpStockImpactDetails
        -Label lblStockImpact
        -Label lblCurrentQuantity
        -Label lblCurrentQuantityValue
        -Label lblIncomingQuantity
        -Label lblIncomingQuantityValue
        -Panel pnlStockImpactDivider
        -Label lblNewQuantity
        -Label lblNewQuantityValue
        +frmClerkStockIn()
        ~frmClerkStockIn(ClerkInventoryItem item)
        #OnLoad(EventArgs e) Void
        -nudQuantityReceived_ValueChanged(Object sender, EventArgs e) Void
        -UpdateStockImpact() Void
        -SaveMovement(Object sender, EventArgs args) Void
        -ApplyClerkFonts(ClerkMainForm clerk) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class T25["frmClerkStockOut"]
    class T25 {
        -Product product
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel pnlHeader
        -Label lblModalTitle
        -Button btnClose
        -TableLayoutPanel tlpModalContent
        -Panel pnlStockOutFields
        -Panel pnlStockImpact
        -TableLayoutPanel tlpStockOutFields
        -Panel pnlProductField
        -Panel pnlProductBorder
        -Panel pnlProductInput
        -Label lblProduct
        -TextBox txtProduct
        -Panel pnlQuantityRemovedField
        -Panel pnlQuantityRemovedBorder
        -Panel pnlQuantityRemovedInput
        -Label lblQuantityRemoved
        -NumericUpDown nudQuantityRemoved
        -Label lblQuantityUnit
        -Panel pnlReasonField
        -Panel pnlReasonBorder
        -Panel pnlReasonInput
        -Label lblReason
        -SearchableComboBox cmbReason
        -Panel pnlBatchReferenceField
        -Panel pnlBatchReferenceBorder
        -Panel pnlBatchReferenceInput
        -Label lblBatchReference
        -TextBox txtBatchReference
        -Panel pnlNotesField
        -Panel pnlNotesBorder
        -Panel pnlNotesInput
        -Label lblNotes
        -TextBox txtNotes
        -Label lblValidation
        -Panel pnlFooter
        -Button btnCancel
        -Button btnRecordStockOut
        -TableLayoutPanel tlpStockImpactDetails
        -Label lblStockImpact
        -Label lblCurrentQuantity
        -Label lblCurrentQuantityValue
        -Label lblRemovedQuantity
        -Label lblRemovedQuantityValue
        -Panel pnlStockImpactDivider
        -Label lblNewQuantity
        -Label lblNewQuantityValue
        +frmClerkStockOut()
        ~frmClerkStockOut(ClerkInventoryItem item)
        #OnLoad(EventArgs e) Void
        -nudQuantityRemoved_ValueChanged(Object sender, EventArgs e) Void
        -MovementInputChanged(Object sender, EventArgs e) Void
        -UpdateStockImpact() Void
        -SaveMovement(Object sender, EventArgs args) Void
        -ApplyClerkFonts(ClerkMainForm clerk) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class T52["Product"]
    T24 --> T52 : product
    class T130["RoundedCorners"]
    T24 --> T130 : roundedCorners
    class T102["ClerkInventoryItem"]
    T24 ..> T102 : uses
    class T21["ClerkMainForm"]
    T24 ..> T21 : uses
    class External_Form["Form"]
    T24 --|> External_Form
    T25 --> T52 : product
    T25 --> T130 : roundedCorners
    class T134["SearchableComboBox"]
    T25 --> T134 : cmbReason
    T25 ..> T102 : uses
    T25 ..> T21 : uses
    T25 --|> External_Form
```

## UMVC_Canteen_InventorySystem.Interfaces

ICategoryRepository, IDatabaseConnection, IInventoryRepository, IProductRepository

```mermaid
classDiagram
    class T31["ICategoryRepository"]
    class T31 {
        <<interface>>
        +GetAll() IList~ProductCategory~
    }
    class T32["IDatabaseConnection"]
    class T32 {
        <<interface>>
        +GetConnection() IDbConnection
    }
    class T33["IInventoryRepository"]
    class T33 {
        +IInventoryRepository()
    }
    class T34["IProductRepository"]
    class T34 {
        <<interface>>
        +GetAll() IList~Product~
        +Add(Product product) Int32
        +Update(Product product) Void
    }
    class T53["ProductCategory"]
    T31 ..> T53 : uses
    class T52["Product"]
    T34 ..> T52 : uses
```

IProductService, IReportManager, ISupplierRepository, ITransactionRepository

```mermaid
classDiagram
    class T35["IProductService"]
    class T35 {
        <<interface>>
        +GetProducts() IList~Product~
        +GetCategories() IList~ProductCategory~
        +SaveProduct(Product product) Void
        +GetStockStatus(Product product) String
    }
    class T36["IReportManager"]
    class T36 {
        +IReportManager()
    }
    class T37["ISupplierRepository"]
    class T37 {
        +ISupplierRepository()
    }
    class T38["ITransactionRepository"]
    class T38 {
        +ITransactionRepository()
    }
    class T52["Product"]
    T35 ..> T52 : uses
    class T53["ProductCategory"]
    T35 ..> T53 : uses
```

IUserManager, IUserRepository

```mermaid
classDiagram
    class T39["IUserManager"]
    class T39 {
        +IUserManager()
    }
    class T40["IUserRepository"]
    class T40 {
        +IUserRepository()
    }
```

## UMVC_Canteen_InventorySystem.Managers

InventoryManager, ProductManager, ReportManager, SupplierManager

```mermaid
classDiagram
    class T41["InventoryManager"]
    class T41 {
        +InventoryManager()
    }
    class T42["ProductManager"]
    class T42 {
        +ProductManager()
    }
    class T43["ReportManager"]
    class T43 {
        +ReportManager()
    }
    class T44["SupplierManager"]
    class T44 {
        +SupplierManager()
    }
```

TransactionManager, UserManager

```mermaid
classDiagram
    class T45["TransactionManager"]
    class T45 {
        +TransactionManager()
    }
    class T46["UserManager"]
    class T46 {
        +UserManager()
    }
```

## UMVC_Canteen_InventorySystem.Models

Admin, Cashier, InventoryClerk, PosCartLine

```mermaid
classDiagram
    class T47["Admin"]
    class T47 {
        +Admin()
    }
    class T48["Cashier"]
    class T48 {
        +Cashier()
    }
    class T49["InventoryClerk"]
    class T49 {
        +InventoryClerk()
    }
    class T50["PosCartLine"]
    class T50 {
        +Product Product
        +Int32 Quantity
        +Decimal LineTotal
        +PosCartLine()
    }
    class T52["Product"]
    T50 --> T52 : Product
```

PosSaleReceipt, Product, ProductCategory, PurchaseOrder

```mermaid
classDiagram
    class T51["PosSaleReceipt"]
    class T51 {
        +Int32 SaleID
        +String ReceiptNumber
        +String CashierName
        +String PaymentMethod
        +DateTime PaidAt
        +Decimal Subtotal
        +Decimal Tax
        +Decimal Total
        +Decimal AmountTendered
        +Decimal Change
        +IList~PosCartLine~ Items
        +PosSaleReceipt()
    }
    class T52["Product"]
    class T52 {
        +Int32 ProductID
        +Nullable~Int32~ SupplierID
        +String SupplierName
        +Int32 CategoryID
        +String CategoryName
        +String ProductCode
        +String Barcode
        +String ProductName
        +String Description
        +Decimal SellingPrice
        +Decimal CostPrice
        +String UnitOfMeasurement
        +Int32 StockQuantity
        +Int32 CriticalStockLevel
        +String ProductImage
        +Boolean IsActive
        +Product()
    }
    class T53["ProductCategory"]
    class T53 {
        +Int32 CategoryID
        +String CategoryName
        +String Description
        +ProductCategory()
        +ToString() String
    }
    class T54["PurchaseOrder"]
    class T54 {
        +PurchaseOrder()
    }
    class T50["PosCartLine"]
    T51 --> T50 : Items
```

StockMovement, Supplier, Transaction, TransactionItem

```mermaid
classDiagram
    class T55["StockMovement"]
    class T55 {
        +StockMovement()
    }
    class T56["Supplier"]
    class T56 {
        +Supplier()
    }
    class T57["Transaction"]
    class T57 {
        +Transaction()
    }
    class T58["TransactionItem"]
    class T58 {
        +TransactionItem()
    }
```

User

```mermaid
classDiagram
    class T59["User"]
    class T59 {
        +Int32 Id
        +String Username
        +String Name
        +String Role
        +User()
    }
```

## UMVC_Canteen_InventorySystem.Repositories

CanteenStore, ManagerIdentity, ManagerPinUpdateResult, OrderLine

```mermaid
classDiagram
    class T61["CanteenStore"]
    class T61 {
        <<static>>
        ~ProductService Catalog$
        ~Decimal TaxRate$
        ~String Admin$
        ~String Cashier$
        ~String Clerk$
        ~String DuplicateProductBarcodeMessage$
        -String OrderDeliveryLines$
        -String OpeningFloatQuery$
        -String RefundSaleLookup$
        ~User CurrentUser$
        -static initializer()$
        -Open() MySqlConnection$
        -Command(MySqlConnection connection, MySqlTransaction transaction, String sql, Object[] values) MySqlCommand$
        ~Read(String sql, Object[] values) DataTable$
        -Read(MySqlConnection connection, MySqlTransaction transaction, String sql, Object[] values) DataTable$
        -Execute(MySqlConnection connection, MySqlTransaction transaction, String sql, Object[] values) Int32$
        -Insert(MySqlConnection connection, MySqlTransaction transaction, String sql, Object[] values) Int32$
        -Transaction(Func~MySqlConnection,MySqlTransaction,T~ work) T$
        -Actor(MySqlConnection connection, MySqlTransaction transaction, String[] roles) Int32$
        -Audit(MySqlConnection connection, MySqlTransaction transaction, Int32 actor, String action, String detail) Void$
        ~NewReference(String prefix) String$
        ~LocalDate(Object date) DateTime$
        ~SignIn(String username, String password) User$
        ~NeedsAdministrator() Boolean$
        ~TryCreateAccount(String firstName, String middleName, String lastName, String username, String role, String password, Boolean firstAdmin) Boolean$
        ~UpdateUserName(Int32 userId, String firstName, String middleName, String lastName) Void$
        -FormatUserName(String firstName, String middleName, String lastName) String$
        ~UpdateManagerPin(String password, String pin) ManagerPinUpdateResult$
        ~ActiveManagers() ManagerIdentity[]$
        ~FindManager(String input) ManagerIdentity$
        -ManagerApprovalError(MySqlConnection connection, MySqlTransaction transaction, ManagerIdentity manager, String pin, ref Int32 approver) String$
        ~CreateCategory(String name, String description) Int32$
        ~RegisterAvailability() DataTable$
        ~Suppliers() DataTable$
        ~Movements() DataTable$
        ~PreviewProductCode(Int32 categoryId) String$
        -NextProductCode(MySqlConnection connection, MySqlTransaction transaction, Int32 categoryId, String categoryName) String$
        ~TrySaveProduct(Product product, Nullable~Int32~ supplierId, Boolean generateCode, Nullable~Int32~ updatedThreshold) Boolean$
        -IsDuplicateProductBarcode(MySqlException exception) Boolean$
        -LockProduct(MySqlConnection connection, MySqlTransaction transaction, Int32 product) DataRow$
        ~PostStock(Int32 product, String type, Int32 amount, Nullable~Int32~ supplier, String reference, String note) Int32$
        -Move(MySqlConnection connection, MySqlTransaction transaction, Int32 product, Int32 actor, String type, Int32 before, Int32 delta, Nullable~Int32~ supplier, Nullable~Int32~ saleItem, Nullable~Int32~ refundItem, String reference, String note, Nullable~Int32~ purchaseOrderItem, Nullable~Int32~ adjustment) Int32$
        ~CreateSupplier(String name, String contact, String address, String email, String phone, Boolean active) Void$
        ~SupplierDirectory() DataTable$
        -ValidateSupplier(String name, String contact, String address, String email, String phone) Void$
        ~UpdateSupplier(Int32 supplierId, String name, String contact, String address, String email, String phone, Boolean active) Void$
        ~OrderHeader(Int32 orderId) DataTable$
        ~OrderReceipts(Int32 orderId) DataTable$
        ~ReceivingReport() DataTable$
        ~Orders() DataTable$
        ~ProductsForSupplier(Int32 supplierId) IList~Product~$
        ~OrderItems(Int32 orderId) DataTable$
        ~CreateOrder(String number, Int32 supplier, DateTime expected, String notes, IList~OrderLine~ lines, Boolean draft) Void$
        -ValidateOrderProducts(MySqlConnection connection, MySqlTransaction transaction, Int32 supplier, IEnumerable~Int32~ productIds) Void$
        ~ChangeOrderStatus(Int32 orderId, Boolean submit) Void$
        ~OrderDeliveryPreview(Int32 orderId) DataTable$
        ~OutstandingOrderQuantity(DataRow line) Int32$
        ~ReceiveOrderItems(Int32 order, IDictionary~Int32,Int32~ quantities, IDictionary~Int32,Int32~ expectedOutstanding) Boolean$
        ~Totals(DateTime start, DateTime end) DataRow$
        ~ProductSales(DateTime start, DateTime end) DataTable$
        ~PaymentTotals(DateTime date) DataTable$
        ~CashRefunds(DateTime date) Decimal$
        ~Activity() DataTable$
        ~SaleApprovals(DateTime date) DataTable$
        ~OpeningFloat(DateTime date) Nullable~Decimal~$
        ~AccountOpeningFloat(DateTime date, Int32 accountId) Nullable~Decimal~$
        -ReadOpeningFloat(DataTable rows) Nullable~Decimal~$
        ~RecordOpeningFloat(DateTime date, Decimal amount) Decimal$
        -RecordAccountFloat(DateTime date, Decimal amount) Decimal$
        -WithOpeningFloatTable(Func~T~ operation) T$
        ~SaleTax(Decimal subtotal) Decimal$
        ~FinishSale(String number, IList~PosCartLine~ items, String method, Decimal tendered) PosSaleReceipt$
        ~VoidSale(String number, IList~PosCartLine~ items, String reason, ManagerIdentity manager, String pin) String$
        -RecordSale(String number, IList~PosCartLine~ items, String method, Decimal tendered, String voidReason, ManagerIdentity manager, String pin) ValueTuple~PosSaleReceipt,String~$
        ~RecordItemVoid(String saleReference, Product product, Int32 quantity, String reason, ManagerIdentity manager, String pin) String$
        -ReadReceipt(MySqlConnection connection, MySqlTransaction transaction, Int32 saleId) PosSaleReceipt$
        ~Receipt(Int32 saleId) PosSaleReceipt$
        ~Sales(Nullable~Int32~ cashier) DataTable$
        ~FindRefundableReceipt(String number) ValueTuple~PosSaleReceipt,String~$
        ~RequestRefund(String number, String reason) String$
        ~RefundSale(Int32 sale, String reason, ManagerIdentity manager, String pin, Boolean restock) String$
        -RefundEligibilityError(DataTable sales, Int32 actor) String$
        -FullRefundError(DataTable refunds) String$
        -ExistingRefunds(MySqlConnection connection, MySqlTransaction transaction, Int32 sale, Boolean lockRows) DataTable$
        -SaveRefundLines(MySqlConnection connection, MySqlTransaction transaction, Int32 refund, Int32 sale, Boolean restock) Void$
    }
    class T62["ManagerIdentity"]
    class T62 {
        ~Int32 UserId
        ~String Username
        ~ManagerIdentity(Int32 userId, String username)
    }
    class T63["ManagerPinUpdateResult"]
    class T63 {
        <<enumeration>>
        Saved
        IncorrectPassword
        SamePin
    }
    class T64["OrderLine"]
    class T64 {
        ~Int32 ProductId
        ~Int32 Quantity
        ~Decimal UnitCost
        +OrderLine()
    }
    class T73["ProductService"]
    T61 --> T73 : Catalog
    class T59["User"]
    T61 --> T59 : CurrentUser
    T61 ..> T59 : uses
    T61 ..> T63 : uses
    T61 ..> T62 : uses
    class T52["Product"]
    T61 ..> T52 : uses
    T61 ..> T64 : uses
    class T51["PosSaleReceipt"]
    T61 ..> T51 : uses
    class T50["PosCartLine"]
    T61 ..> T50 : uses
    T62 ..> T61 : nested in
    T63 ..> T61 : nested in
    T64 ..> T61 : nested in
```

CategoryRepository, ProductRepository, PurchaseOrderRepository, StockMovementRepository

```mermaid
classDiagram
    class T65["CategoryRepository"]
    class T65 {
        -IDatabaseConnection database
        +CategoryRepository(IDatabaseConnection database)
        +GetAll() IList~ProductCategory~
    }
    class T66["ProductRepository"]
    class T66 {
        -IDatabaseConnection database
        +ProductRepository(IDatabaseConnection database)
        +GetAll() IList~Product~
        +Add(Product product) Int32
        +Update(Product product) Void
        -AddParameters(IDbCommand command, Product product) Void$
        -AddParameter(IDbCommand command, String name, Object value) Void$
    }
    class T67["PurchaseOrderRepository"]
    class T67 {
        +PurchaseOrderRepository()
    }
    class T68["StockMovementRepository"]
    class T68 {
        +StockMovementRepository()
    }
    class T32["IDatabaseConnection"]
    T65 --> T32 : database
    T65 ..> T32 : uses
    class T53["ProductCategory"]
    T65 ..> T53 : uses
    class T31["ICategoryRepository"]
    T65 ..|> T31
    T66 --> T32 : database
    T66 ..> T32 : uses
    class T52["Product"]
    T66 ..> T52 : uses
    class T34["IProductRepository"]
    T66 ..|> T34
```

SupplierRepository, TransactionItemRepository, TransactionRepository, UserRepository

```mermaid
classDiagram
    class T69["SupplierRepository"]
    class T69 {
        +SupplierRepository()
    }
    class T70["TransactionItemRepository"]
    class T70 {
        +TransactionItemRepository()
    }
    class T71["TransactionRepository"]
    class T71 {
        +TransactionRepository()
    }
    class T72["UserRepository"]
    class T72 {
        +UserRepository()
    }
```

## UMVC_Canteen_InventorySystem.Services

ProductService, StockThresholdPolicy

```mermaid
classDiagram
    class T73["ProductService"]
    class T73 {
        -IProductRepository products
        -ICategoryRepository categories
        +ProductService(IProductRepository products, ICategoryRepository categories)
        +GetProducts() IList~Product~
        +GetCategories() IList~ProductCategory~
        +SaveProduct(Product product) Void
        +GetStockStatus(Product product) String
    }
    class T74["StockThresholdPolicy"]
    class T74 {
        <<static>>
        ~Int32 HistoryDays$
        ~Int32 BusinessUtcOffsetHours$
        ~Int32 MinimumStockedDays$
        ~Int32 FallbackUnits$
        ~Int32 LeadTimeDays$
        ~Int32 BufferDays$
        ~GetWindowEndUtc(DateTime utcNow) DateTime$
        ~Calculate(Decimal netUnitsSold, Int32 stockedDays) Int32$
    }
    class T34["IProductRepository"]
    T73 --> T34 : products
    class T31["ICategoryRepository"]
    T73 --> T31 : categories
    T73 ..> T34 : uses
    T73 ..> T31 : uses
    class T52["Product"]
    T73 ..> T52 : uses
    class T53["ProductCategory"]
    T73 ..> T53 : uses
    class T35["IProductService"]
    T73 ..|> T35
```

## UMVC_Canteen_InventorySystem.Setup

ProductCatalogInitializer

```mermaid
classDiagram
    class T75["ProductCatalogInitializer"]
    class T75 {
        -IDatabaseConnection database
        +ProductCatalogInitializer(IDatabaseConnection database)
        +EnsureReady() Void
        -VerifyColumns(IDbConnection connection, String sql) Void$
    }
    class T32["IDatabaseConnection"]
    T75 --> T32 : database
    T75 ..> T32 : uses
```

## UMVC_Canteen_InventorySystem.UserControls.Admin

EndOfDayReport, InventoryOverview, InventoryProductEditor, InventoryStockOperations

```mermaid
classDiagram
    class T76["EndOfDayReport"]
    class T76 {
        -EventHandler BackRequested
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel viewport
        -Panel surface
        -Panel header
        -Label breadcrumb
        -Label heading
        -Label subtitle
        -Button back
        -Button exportCsv
        -Panel dateBox
        -DateTimePicker businessDate
        -Panel registerBox
        -SearchableComboBox registerFilter
        -Label dateCaption
        -TableLayoutPanel metrics
        -Panel netSalesCard
        -Label netSalesLabel
        -Label netSalesValue
        -Panel completedSalesCard
        -Label completedSalesLabel
        -Label completedSalesValue
        -Panel refundCountCard
        -Label refundCountLabel
        -Label refundCountValue
        -Panel voidCountCard
        -Label voidCountLabel
        -Label voidCountValue
        -TableLayoutPanel breakdown
        -Panel salesBreakdown
        -Panel payments
        -Label salesBreakdownTitle
        -Label salesBreakdownSubtitle
        -Panel salesRule
        -Label grossSalesLabel
        -Label grossSalesValue
        -Label discountsLabel
        -Label discountsValue
        -Label refundsLabel
        -Label refundsValue
        -Panel netBreakdownBand
        -Label netBreakdownLabel
        -Label netBreakdownValue
        -Label paymentsTitle
        -Label paymentsSubtitle
        -Panel paymentsTrack
        -Panel cardSwatch
        -Panel cashSwatch
        -Label cardLabel
        -Label cashLabel
        -Label cardShare
        -Label cashShare
        -Label cardAmount
        -Label cashAmount
        -Panel totalPaymentsBand
        -Label totalPaymentsLabel
        -Label totalPaymentsValue
        -Panel closeout
        -Label closeoutTitle
        -Label closeoutSubtitle
        -Panel registersCard
        -DataGridView registers
        -DataGridViewTextBoxColumn registersRegister
        -DataGridViewTextBoxColumn registersNetsales
        -DataGridViewTextBoxColumn registersOpeningfloat
        -DataGridViewTextBoxColumn registersExpectedcash
        -DataGridViewTextBoxColumn registersCountedcash
        -DataGridViewTextBoxColumn registersVariance
        ~event EventHandler BackRequested
        +EndOfDayReport()
        -EndOfDayReport(DateTime date)
        ~EndOfDayReport(DateTime date, DataRow totals, DataTable payments, Nullable~Decimal~ openingFloat, Decimal cashRefunds)
        -RefreshTotals() Void
        -RenderTotals(DataRow totals, DataTable payments, Nullable~Decimal~ openingFloat, Decimal cashRefunds) Void
        -ExportCsv(Object sender, EventArgs e) Void
        -GoBack(Object sender, EventArgs e) Void
        -ApplyCornerRadiusSettings() Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__1_0(Object sender, EventArgs args) Void
        -<.ctor>b__1_1(Object sender, EventArgs args) Void
    }
    class T77["InventoryOverview"]
    class T77 {
        -IProductService productService
        -IDatabaseConnection database
        -IList~Product~ loadedProducts
        -Boolean responsiveLayoutEnabled
        -Boolean compactMetrics
        -DataGridViewTextBoxColumn productsProduct
        -DataGridViewTextBoxColumn productsCode
        -DataGridViewTextBoxColumn productsBarcode
        -DataGridViewTextBoxColumn productsCategory
        -DataGridViewTextBoxColumn productsSupplier
        -DataGridViewTextBoxColumn productsUnitprice
        -DataGridViewTextBoxColumn productsCostprice
        -DataGridViewTextBoxColumn productsOnhand
        -DataGridViewTextBoxColumn productsCritical
        -DataGridViewTextBoxColumn productsStatus
        -DataGridViewButtonColumn productsAction
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel viewport
        -Panel surface
        -Panel actions
        -Panel header
        -Label breadcrumb
        -Label heading
        -Label subtitle
        -Button addProduct
        -TableLayoutPanel metrics
        -Panel activeCard
        -Label activeTitle
        -Label activeValue
        -Panel unitsCard
        -Label unitsTitle
        -Label unitsValue
        -Panel criticalCard
        -Label criticalTitle
        -Label criticalValue
        -Panel emptyCard
        -Label emptyTitle
        -Label emptyValue
        -Panel searchField
        -Panel searchBox
        -TextBox search
        -Panel categoryFilterHolder
        -Panel categoryFilterBox
        -SearchableComboBox categoryFilter
        -Panel stockFilterHolder
        -Panel stockFilterBox
        -SearchableComboBox stockFilter
        -Panel productsFrame
        -DataGridView products
        -Button stockOperations
        +InventoryOverview()
        +InventoryOverview(IDatabaseConnection database, IProductService productService)
        -UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync() Task
        -ApplyOverviewLayout() Void
        -CreateDatabase() IDatabaseConnection$
        -CreateProductService() IProductService$
        -LoadProducts() Void
        -RefreshProductGrid() Void
        -OpenAdd(Object sender, EventArgs e) Void
        -EditProduct(Object sender, DataGridViewCellEventArgs e) Void
        -OpenStock(Object sender, EventArgs e) Void
        -ApplyCornerRadiusSettings() Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__6_0(Object sender, EventArgs args) Void
        -<.ctor>b__6_1(Object sender, EventArgs args) Void
        -<.ctor>b__6_2(Object sender, EventArgs args) Void
        -<.ctor>b__6_3(Object sender, EventArgs args) Void
        -<.ctor>b__6_4(Object sender, EventArgs args) Void
        -<UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync>b__7_0() ValueTuple~IList~ProductCategory~,IList~Product~~
    }
    class T78["InventoryProductEditor"]
    class T78 {
        -IDatabaseConnection database
        -IProductService productService
        -Product editingProduct
        -String selectedImagePath
        -Boolean stackedLayout
        -Boolean runtimeLayoutEnabled
        -Action~Product~ completeModalSave
        -Int32 originalCategoryId
        -String originalProductCode
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel header
        -Panel editorViewport
        -Panel editorFooter
        -Label breadcrumb
        -Label heading
        -Label subtitle
        -Button cancel
        -Button save
        -TableLayoutPanel editorColumns
        -Panel leftColumn
        -Panel rightColumn
        -Panel info
        -Label infoTitle
        -Panel supplierField
        -Panel measurementField
        -Label supplierLabel
        -Label unitLabel
        -Panel supplierBox
        -Panel unitBox
        -SearchableComboBox supplierPicker
        -SearchableComboBox unitPicker
        -TableLayoutPanel identifiers
        -Panel codeField
        -Label codeCategoryNote
        -Panel productNameField
        -Label codeLabel
        -Panel codeBox
        -TextBox code
        -Label productNameLabel
        -Panel productNameBox
        -TextBox productName
        -TableLayoutPanel sources
        -Panel categoryField
        -Panel barcodeField
        -Label categoryLabel
        -Button addCategory
        -Panel categoryBox
        -SearchableComboBox category
        -Label barcodeLabel
        -Panel barcodeBox
        -TextBox barcode
        -Panel descriptionField
        -Label descriptionLabel
        -Panel descriptionBox
        -TextBox description
        -Panel imageCard
        -Label imageTitle
        -Label imageNote
        -Button upload
        -Panel pricing
        -Label pricingTitle
        -TableLayoutPanel prices
        -Panel unitField
        -Panel costField
        -Label unitPriceLabel
        -Panel unitPriceBox
        -TextBox unitPrice
        -Label costPriceLabel
        -Panel costPriceBox
        -TextBox costPrice
        -Panel settings
        -Label settingsTitle
        -Label stockLabel
        -Panel openingStockBox
        -TextBox openingStock
        -Panel thresholdField
        -Label thresholdLabel
        -Panel thresholdBox
        -TextBox thresholdValue
        -Panel afterCreation
        -Label afterTitle
        -Label afterText
        -Button viewStock
        +InventoryProductEditor()
        +InventoryProductEditor(IDatabaseConnection database, IProductService productService, Product product)
        ~ShowAddModal(Form owner, String returnButtonText) Boolean$
        ~ShowEditModal(Form owner, Product product) Boolean$
        -ShowProductModal(Form owner, Product existingProduct) Product$
        -ConfigureAddProductFields() Void
        -ShowSupplierField() Void
        -ShowCodeCategoryNote(Control codeRow) Void
        -LoadSuppliers() Void
        -PreviewEditedProductCode() Void
        -RefreshAutomaticProductCode() Void
        -ShowCreatedConfirmation(Form owner, Product product, String returnButtonText) Void$
        -CreateDatabase() IDatabaseConnection$
        -CreateProductService() IProductService$
        -AddCategory(Object sender, EventArgs e) Void
        -LoadCategories(Nullable~Int32~ selectedCategoryId) Void
        -ApplyCornerRadiusSettings() Void
        -ApplyResponsiveLayout() Void
        +ShowEditMode() Void
        -LoadProduct(Product product) Void
        -SaveProduct(Object sender, EventArgs e) Void
        -SelectProductImage(Object sender, EventArgs e) Void
        -ReturnToInventory(Object sender, EventArgs e) Void
        -OpenStock(Object sender, EventArgs e) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<ConfigureAddProductFields>b__10_0(Object sender, EventArgs args) Void
        -<.ctor>b__22_0(Object sender, EventArgs args) Void
        -<.ctor>b__22_1(Object sender, EventArgs args) Void
        -<LoadProduct>b__28_0(Object sender, EventArgs args) Void
    }
    class T79["InventoryStockOperations"]
    class T79 {
        -Operation selected
        -List~StockProduct~ catalog
        -Boolean initializing
        -DataGridViewTextBoxColumn historyTime
        -DataGridViewTextBoxColumn historyProduct
        -DataGridViewTextBoxColumn historyType
        -DataGridViewTextBoxColumn historyChange
        -DataGridViewTextBoxColumn historyReasonreference
        -DataGridViewTextBoxColumn historyRecordedby
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel header
        -Label breadcrumb
        -Label heading
        -Label subtitle
        -Button stockIn
        -Button stockOut
        -Button adjust
        -TableLayoutPanel stockColumns
        -Panel entryColumn
        -Panel impactColumn
        -Panel entry
        -Label entryTitle
        -TableLayoutPanel lineOne
        -Panel productField
        -Panel quantityField
        -Label productLabel
        -Panel productBox
        -SearchableComboBox product
        -Label quantityLabel
        -Panel quantityBox
        -TextBox quantity
        -Label quantityUnit
        -TableLayoutPanel lineTwo
        -Panel sourceField
        -Panel referenceField
        -Label sourceLabel
        -Panel sourceBox
        -SearchableComboBox source
        -Label referenceLabel
        -Panel referenceBox
        -TextBox reference
        -Panel notesField
        -Label notesLabel
        -Panel notesBox
        -TextBox notes
        -Button cancel
        -Button record
        -Panel impact
        -Label impactTitle
        -Label current
        -Label difference
        -Panel divider
        -Label result
        -Panel guidance
        -Label guideTitle
        -Label guideText
        -Label historyTitle
        -Panel historyFrame
        -DataGridView history
        +InventoryStockOperations()
        -SelectIn(Object sender, EventArgs e) Void
        -SelectOut(Object sender, EventArgs e) Void
        -SelectAdjustment(Object sender, EventArgs e) Void
        -ReturnToInventory(Object sender, EventArgs e) Void
        -SelectOperation(Operation operation) Void
        -ProductChanged(Object sender, EventArgs e) Void
        -QuantityChanged(Object sender, EventArgs e) Void
        -ResetReference() Void
        -UpdateImpact() Void
        -RecordMovement(Object sender, EventArgs e) Void
        -LoadHistory() Void
        -SetTab(Button button, Boolean selected) Void$
        -ApplyCornerRadiusSettings() Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class T130["RoundedCorners"]
    T76 --> T130 : roundedCorners
    class T134["SearchableComboBox"]
    T76 --> T134 : registerFilter
    class External_UserControl["UserControl"]
    T76 --|> External_UserControl
    class T35["IProductService"]
    T77 --> T35 : productService
    class T32["IDatabaseConnection"]
    T77 --> T32 : database
    class T52["Product"]
    T77 --> T52 : loadedProducts
    T77 --> T130 : roundedCorners
    T77 --> T134 : categoryFilter
    T77 --> T134 : stockFilter
    T77 ..> T32 : uses
    T77 ..> T35 : uses
    class T53["ProductCategory"]
    T77 ..> T53 : uses
    T77 ..> T52 : uses
    T77 --|> External_UserControl
    class T118["IPageLoading"]
    T77 ..|> T118
    T78 --> T32 : database
    T78 --> T35 : productService
    T78 --> T52 : editingProduct
    T78 --> T52 : completeModalSave
    T78 --> T130 : roundedCorners
    T78 --> T134 : supplierPicker
    T78 --> T134 : unitPicker
    T78 --> T134 : category
    T78 ..> T32 : uses
    T78 ..> T35 : uses
    T78 ..> T52 : uses
    T78 --|> External_UserControl
    class T80["Operation"]
    T79 --> T80 : selected
    class T81["StockProduct"]
    T79 --> T81 : catalog
    T79 --> T130 : roundedCorners
    T79 --> T134 : product
    T79 --> T134 : source
    T79 ..> T80 : uses
    T79 --|> External_UserControl
```

Operation, StockProduct, SupplierChoice, PosPaymentPanel

```mermaid
classDiagram
    class T80["Operation"]
    class T80 {
        <<enumeration>>
        StockIn
        StockOut
        Adjustment
    }
    class T81["StockProduct"]
    class T81 {
        -Product product
        +Int32 Id
        +String Name
        +String UnitOfMeasurement
        +Int32 StockQuantity
        ~StockProduct(Product product)
        +ToString() String
    }
    class T82["SupplierChoice"]
    class T82 {
        +Int32 Id
        -String Name
        ~SupplierChoice(Int32 id, String name)
        +ToString() String
    }
    class T83["PosPaymentPanel"]
    class T83 {
        -EventHandler BackRequested
        -EventHandler ReceiptRequested
        -IList~PosCartLine~ cartItems
        -String saleReference
        -Decimal cartSubtotal
        -Decimal taxAmount
        -Decimal totalAmount
        -Boolean previewOnly
        -String presetCashText
        -IContainer components
        -RoundedCorners roundedCorners
        -Button closePayment
        -Panel paymentFooter
        -Panel paymentFooterRule
        -Panel paymentHeaderRule
        -Panel header
        -Label breadcrumb
        -TableLayoutPanel columns
        -Panel primary
        -Panel secondary
        -Label title
        -Label subtitle
        -Panel entry
        -Label methodLabel
        -Button cash
        -Panel amount
        -Label amountLabel
        -TextBox amountInput
        -TableLayoutPanel preset
        -Button presetKey0
        -Button presetKey1
        -Button presetKey2
        -Button presetKey3
        -TableLayoutPanel first
        -Button firstKey0
        -Button firstKey1
        -Button firstKey2
        -TableLayoutPanel second
        -Button secondKey0
        -Button secondKey1
        -Button secondKey2
        -TableLayoutPanel third
        -Button thirdKey0
        -Button thirdKey1
        -Button thirdKey2
        -TableLayoutPanel fourth
        -Button fourthKey0
        -Button fourthKey1
        -Button fourthKey2
        -Button back
        -Panel summary
        -Label summaryTitle
        -TextBox summaryMeta
        -Panel summaryRule
        -Label subtotal
        -Label subtotalValue
        -Label tax
        -Label taxValue
        -Panel totalRule
        -Label due
        -Label dueValue
        -Panel change
        -Label received
        -Label receivedValue
        -Label owed
        -Label owedValue
        -Panel changeRule
        -Label changeDue
        -Label changeValue
        -Button complete
        +PosSaleReceipt CompletedReceipt
        +event EventHandler BackRequested
        +event EventHandler ReceiptRequested
        +PosPaymentPanel()
        +PosPaymentPanel(IList~PosCartLine~ cartItems, String saleReference, Decimal subtotal)
        ~PosPaymentPanel(Decimal subtotal, Int32 itemCount)
        -PosPaymentPanel(IList~PosCartLine~ cartItems, String saleReference, Decimal subtotal, Boolean previewOnly, Int32 itemCount)
        ~UseRegisterModalLayout(Int32 itemCount) Void
        -ConfigurePreview(Int32 itemCount) Void
        -BackClick(Object sender, EventArgs e) Void
        -CompleteClick(Object sender, EventArgs e) Void
        -SelectPreset(Decimal amount, Button selected) Void
        -HighlightPreset(Button selected) Void
        ~FocusCashInput() Void
        #ProcessCmdKey(ref Message message, Keys keyData) Boolean
        -EnterCashKey(Char key) Void
        -UnformatCash(String text) String$
        -IsCashEntry(String text) Boolean$
        -AmountInput_KeyPress(Object sender, KeyPressEventArgs e) Void
        -ReadCashAmount() Decimal
        -UpdateCashSummary() Void
        -Money(Decimal amount) String$
        -ApplyCornerRadiusSettings() Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__20_0(Object sender, EventArgs args) Void
        -<.ctor>b__20_1(Object sender, EventArgs args) Void
    }
    class T79["InventoryStockOperations"]
    T80 ..> T79 : nested in
    class T52["Product"]
    T81 --> T52 : product
    T81 ..> T52 : uses
    T81 ..> T79 : nested in
    T82 ..> T79 : nested in
    class T50["PosCartLine"]
    T83 --> T50 : cartItems
    class T130["RoundedCorners"]
    T83 --> T130 : roundedCorners
    class T51["PosSaleReceipt"]
    T83 --> T51 : CompletedReceipt
    T83 ..> T50 : uses
    class External_UserControl["UserControl"]
    T83 --|> External_UserControl
```

PosReceiptPanel, PurchaseOrderEditor, PurchaseOrderSavedEventArgs, ucActivityLogs

```mermaid
classDiagram
    class T84["PosReceiptPanel"]
    class T84 {
        -EventHandler NextSaleRequested
        -IContainer components
        -RoundedCorners roundedCorners
        -TextBox previewSaleMeta
        -Label previewPaid
        -Label previewReceived
        -Label previewChange
        -Label printerDot
        -Label printerStatus
        -Label previewReceiptDate
        -TextBox previewReceiptId
        -Label previewRegisterId
        -TextBox previewCashier
        -Label previewCoffeeTotal
        -Label previewChipsTotal
        -Label previewCroissantTotal
        -Label previewSubtotal
        -Label previewTax
        -Label previewTotal
        -Label previewCash
        -Label previewChangeLine
        -Label previewCoffee
        -Label previewChips
        -Label previewCroissant
        -Button closeReceipt
        -Panel previewHeaderRule
        -Panel header
        -Label breadcrumb
        -TableLayoutPanel columns
        -Panel primary
        -Panel secondary
        -Label title
        -Label intro
        -Panel confirmation
        -Panel successTile
        -PictureBox successIcon
        -Label success
        -Panel confirmRule
        -Label paid
        -Label received
        -Label change
        -Button print
        -Button next
        -Label previewTitle
        -Panel paper
        -PictureBox logo
        -Label store
        -Label receiptTitle
        -Panel paperRule0
        -Panel paperRule1
        -Panel paperRule2
        -Panel paperRule3
        -Label receiptId
        -Label registerId
        -Label cashier
        -Label sub
        -Label tax
        -Label total
        -Label cash
        -Label changeLine
        -Label thanks
        +event EventHandler NextSaleRequested
        +PosReceiptPanel()
        ~PosReceiptPanel(Boolean previewOnly)
        +PosReceiptPanel(PosSaleReceipt receipt)
        -ClosePreviewClick(Object sender, EventArgs e) Void
        -NextClick(Object sender, EventArgs e) Void
        -AddValue(Control parent, String name, String value, Int32 x, Int32 y, Int32 width, Int32 height, Single fontSize, FontStyle style, Color color) Void$
        -ApplyCornerRadiusSettings() Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class T85["PurchaseOrderEditor"]
    class T85 {
        -List~PurchaseOrderItemDraft~ orderItems
        -String orderReference
        -EventHandler CancelRequested
        -EventHandler~PurchaseOrderSavedEventArgs~ OrderSaved
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel viewport
        -Panel surface
        -Panel header
        -Label heading
        -Label subtitle
        -Button saveDraft
        -Button cancel
        -Button send
        -Panel orderInformation
        -Label orderInformationTitle
        -TableLayoutPanel orderFields
        -Panel leftFields
        -Panel rightFields
        -Label supplierLabel
        -Panel supplierBox
        -SearchableComboBox supplier
        -Label expectedDeliveryLabel
        -Panel expectedDeliveryBox
        -DateTimePicker expectedDelivery
        -Label draftNumberLabel
        -Panel draftNumberBox
        -TextBox draftNumber
        -Button copyOrderNumber
        -Label sendToLabel
        -Panel sendToBox
        -TextBox sendTo
        -Panel summary
        -Label summaryTitle
        -Label items
        -Label quantity
        -Label quantityValue
        -Panel summaryRule
        -Label subtotal
        -Label subtotalValue
        -Label lineItemsHeading
        -Button addItem
        -Panel notesCard
        -Label notesLabel
        -Panel notesBox
        -TextBox notes
        -Panel itemInformation
        -Label itemInformationTitle
        -Label productLabel
        -SearchableComboBox productPicker
        -Label unitCostLabel
        -TextBox unitCostInput
        -Label orderQtyLabel
        -TextBox orderQtyInput
        -Label orderQtyUnit
        -FlowLayoutPanel selectedItems
        -Panel orderFooter
        -Decimal MaxUnitCost$
        ~event EventHandler CancelRequested
        ~event EventHandler~PurchaseOrderSavedEventArgs~ OrderSaved
        +PurchaseOrderEditor()
        -static initializer()$
        ~ShowModal(Form owner, String returnButtonText) PurchaseOrderSavedEventArgs$
        -ResizeSurface(Object sender, EventArgs e) Void
        -CopyPurchaseOrderNumber(Object sender, EventArgs e) Void
        -GoBack(Object sender, EventArgs e) Void
        -LoadSupplierProducts() Void
        -FillUnitCost() Void
        -AddLineItem(Object sender, EventArgs e) Void
        -ShowItemWarning(String message, Control field) Void
        -UpdateSelectedItems() Void
        -CreateSummaryRow(Int32 index, PurchaseOrderItemDraft item) Control
        -CreateSummaryButton(String text, Int32 left, String accessibleName) Button
        -ChangeOrderQuantity(Int32 index, Int32 change) Void
        -SaveOrder(Boolean isDraft) Void
        -UpdateSummary() Void
        -ApplyCornerRadiusSettings() Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__3_0(Object sender, EventArgs args) Void
        -<.ctor>b__3_1(Object sender, EventArgs args) Void
        -<.ctor>b__3_2(Object sender, EventArgs args) Void
        -<.ctor>b__3_3(Object sender, EventArgs args) Void
    }
    class T86["PurchaseOrderSavedEventArgs"]
    class T86 {
        +String OrderNumber
        +String Supplier
        +DateTime ExpectedDate
        +Decimal Total
        +Boolean IsDraft
        +PurchaseOrderSavedEventArgs(String orderNumber, String supplier, DateTime expectedDate, Decimal total, Boolean isDraft)
    }
    class T87["ucActivityLogs"]
    class T87 {
        -ActivityEntry[] entries
        -Int32 currentPage
        -Boolean settingFilters
        -IContainer components
        -RoundedCorners roundedCorners
        -ToolTip metricHints
        -Panel viewport
        -Panel surface
        -Label heading
        -Label subtitle
        -TableLayoutPanel metrics
        -Panel totalCard
        -Label totalIcon
        -Label totalValue
        -Label totalLabel
        -Panel todayCard
        -Label todayIcon
        -Label todayValue
        -Label todayLabel
        -Panel activeCard
        -Label activeIcon
        -Label activeValue
        -Label activeLabel
        -Panel criticalCard
        -Label criticalIcon
        -Label criticalValue
        -Label criticalLabel
        -Panel filterCard
        -TextBox searchInput
        -Button clearFilters
        -SearchableComboBox moduleFilter
        -SearchableComboBox typeFilter
        -SearchableComboBox dateFilter
        -SearchableComboBox userFilter
        -Label fromLabel
        -DateTimePicker dateFrom
        -Label toLabel
        -DateTimePicker dateTo
        -Panel tableCard
        -Panel tableBody
        -CanteenDataGridView dataGridView1
        -DataGridViewTextBoxColumn dgvTime
        -DataGridViewTextBoxColumn dgvUser
        -DataGridViewTextBoxColumn dgvRole
        -DataGridViewTextBoxColumn dgvModule
        -DataGridViewTextBoxColumn dgvActivity
        -DataGridViewTextBoxColumn dgvDescription
        -DataGridViewButtonColumn dgvDetails
        -Label tableState
        -Panel pagination
        -Label recordsShown
        -Label pageIndicator
        -Button previousPage
        -Button nextPage
        -SearchableComboBox pageSize
        +ucActivityLogs()
        -UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync() Task
        -ResizeSurface() Void
        -LoadRecords(DataTable records) Void
        -SetOptions(ComboBox filter, String all, IEnumerable~String~ values) Void$
        -ClearFilters(Object sender, EventArgs e) Void
        -ResetPage(Object sender, EventArgs e) Void
        -RefreshGrid() Void
        -Matches(ComboBox filter, String value) Boolean$
        -Contains(String value, String query) Boolean$
        -ApplyActivityStyle(DataGridViewCell cell, String type) Void$
        -ViewDetails(Object sender, DataGridViewCellEventArgs e) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__3_0(Object sender, EventArgs args) Void
        -<.ctor>b__3_1(Object sender, EventArgs args) Void
        -<.ctor>b__3_2(Object sender, EventArgs args) Void
        -<.ctor>b__3_3(Object sender, EventArgs args) Void
    }
    class T130["RoundedCorners"]
    T84 --> T130 : roundedCorners
    class T51["PosSaleReceipt"]
    T84 ..> T51 : uses
    class External_UserControl["UserControl"]
    T84 --|> External_UserControl
    class T14["PurchaseOrderItemDraft"]
    T85 --> T14 : orderItems
    T85 --> T86 : OrderSaved
    T85 --> T130 : roundedCorners
    class T134["SearchableComboBox"]
    T85 --> T134 : supplier
    T85 --> T134 : productPicker
    T85 ..> T86 : uses
    T85 ..> T14 : uses
    T85 --|> External_UserControl
    class External_EventArgs["EventArgs"]
    T86 --|> External_EventArgs
    class T88["ActivityEntry"]
    T87 --> T88 : entries
    T87 --> T130 : roundedCorners
    T87 --> T134 : moduleFilter
    T87 --> T134 : typeFilter
    T87 --> T134 : dateFilter
    T87 --> T134 : userFilter
    class T114["CanteenDataGridView"]
    T87 --> T114 : dataGridView1
    T87 --> T134 : pageSize
    T87 --|> External_UserControl
    class T118["IPageLoading"]
    T87 ..|> T118
```

ActivityEntry, ucAdminDashboard, ucAdminInventoryPreview, ucAdminPointOfSale

```mermaid
classDiagram
    class T88["ActivityEntry"]
    class T88 {
        ~String Id
        ~String ActorId
        ~String UserName
        ~String Account
        ~String Role
        ~DateTime Timestamp
        ~String Action
        ~String Details
        ~String TargetType
        ~String TargetId
        ~String Module
        ~String Type
        ~String Description
        ~Boolean IsCritical
        ~ActivityEntry(DataRow record)
        -FormatRole(String role) String$
        -Classify(String action) ValueTuple~String,String~$
        ~GetDetailText() String
    }
    class T89["ucAdminDashboard"]
    class T89 {
        -EventHandler CreateUserRequested
        -EventHandler AddProductRequested
        -EventHandler StockInRequested
        -EventHandler CreatePurchaseOrderRequested
        -EventHandler ViewPurchaseOrdersRequested
        -EventHandler ReportsRequested
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel dashboardSurface
        -Panel header
        -Label breadcrumb
        -Label heading
        -Label subtitle
        -Button btnCreateUser
        -TableLayoutPanel metrics
        -Panel netSalesCard
        -Label netSalesTitle
        -Label netSalesValue
        -Panel completedSalesCard
        -Label completedSalesTitle
        -Label completedSalesValue
        -Panel productStockCard
        -Label productStockTitle
        -Label productStockValue
        -Panel pendingPurchasesCard
        -Label pendingPurchasesTitle
        -Label pendingPurchasesValue
        -FlowLayoutPanel quickAccess
        -Label quickTitle
        -Button btnAddProduct
        -Button btnStockIn
        -Button btnNewOrder
        -Button btnReports
        -TableLayoutPanel detailRow
        -Panel hourlySalesPanel
        -Label hourlySalesHeading
        -Label chartMeasure
        -Panel pendingOrdersPanel
        -Label pendingOrdersHeading
        -Panel orderDivider
        -Button btnViewOrders
        -Panel lowStockPanel
        -Label lowStockTitle
        -Button btnCreateOrder
        +event EventHandler CreateUserRequested
        +event EventHandler AddProductRequested
        +event EventHandler StockInRequested
        +event EventHandler CreatePurchaseOrderRequested
        +event EventHandler ViewPurchaseOrdersRequested
        +event EventHandler ReportsRequested
        +ucAdminDashboard()
        -UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync() Task
        -ApplyCornerRadiusSettings() Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__18_0(Object s, EventArgs e) Void
        -<.ctor>b__18_1(Object s, EventArgs e) Void
        -<.ctor>b__18_2(Object s, EventArgs e) Void
        -<.ctor>b__18_3(Object s, EventArgs e) Void
        -<.ctor>b__18_4(Object s, EventArgs e) Void
        -<.ctor>b__18_5(Object s, EventArgs e) Void
        -<.ctor>b__18_6(Object s, EventArgs e) Void
    }
    class T90["ucAdminInventoryPreview"]
    class T90 {
        -Boolean reloading
        -List~ClerkInventoryItem~ products
        -Boolean openStockInOnSelection
        -Int32 headingHeight
        -Int32 actionsTop
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel pnlHeader
        -FlowLayoutPanel flpBreadcrumb
        -Label lblBreadcrumbHome
        -Label lblBreadcrumbSeparator
        -Label lblBreadcrumbCurrent
        -Panel pnlHeaderDivider
        -Panel pnlStockLevelsContent
        -TableLayoutPanel tlpSections
        -Panel pnlPageHeading
        -Label lblPageTitle
        -Label lblPageDescription
        -FlowLayoutPanel flpStockActions
        -Button btnAddProduct
        -Button btnAdjustStock
        -Button btnStockIn
        -Button btnStockOut
        -TableLayoutPanel tlpInventorySummary
        -Panel pnlActiveProducts
        -Panel pnlActiveProductsSurface
        -Label lblActiveProductsTitle
        -Label lblActiveProductsValue
        -Panel pnlUnitsOnHand
        -Panel pnlUnitsOnHandSurface
        -Label lblUnitsOnHandTitle
        -Label lblUnitsOnHandValue
        -Panel pnlCriticalStock
        -Panel pnlCriticalStockSurface
        -Label lblCriticalStockTitle
        -Label lblCriticalStockValue
        -Panel pnlOutOfStock
        -Panel pnlOutOfStockSurface
        -Label lblOutOfStockTitle
        -Label lblOutOfStockValue
        -Panel pnlFilters
        -TableLayoutPanel tlpFilters
        -Panel pnlSearchContainer
        -TextBox txtSearchProduct
        -Panel pnlCategoryContainer
        -SearchableComboBox cmbCategoryFilter
        -Panel pnlStockContainer
        -SearchableComboBox cmbStockLevelFilter
        -Panel pnlStockTable
        -Panel pnlRecentStockMovements
        -Label lblRecentStockMovements
        -Panel pnlStockMovementsTable
        -DataGridView dgvStockLevels
        -DataGridViewTextBoxColumn colProductName
        -DataGridViewTextBoxColumn colProductCode
        -DataGridViewTextBoxColumn colCategory
        -DataGridViewTextBoxColumn colSupplier
        -DataGridViewTextBoxColumn colStockQuantity
        -DataGridViewTextBoxColumn colCriticalStock
        -DataGridViewTextBoxColumn colStockStatus
        -DataGridViewButtonColumn colEdit
        -DataGridView dgvStockMovements
        -DataGridViewTextBoxColumn colMovementTime
        -DataGridViewTextBoxColumn colMovementProduct
        -DataGridViewTextBoxColumn colMovementType
        -DataGridViewTextBoxColumn colQuantityChange
        -DataGridViewTextBoxColumn colReasonReference
        -DataGridViewTextBoxColumn colRecordedBy
        +ucAdminInventoryPreview()
        -ApplyStockFilters(Object sender, EventArgs e) Void
        -btnAddProduct_Click(Object sender, EventArgs e) Void
        -EditProduct(Object sender, DataGridViewCellEventArgs e) Void
        -dgvStockLevels_SelectionChanged(Object sender, EventArgs e) Void
        ~OpenStockInOnNextSelection() Void
        -OpenStockIn() Void
        -ShowStockMovement(Func~ClerkInventoryItem,Form~ createDialog) Void
        -UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync() Task
        -ReadInventory() ValueTuple~List~ClerkInventoryItem~,Object[],DataTable~$
        -ReloadInventory() Void
        -RenderInventory(List~ClerkInventoryItem~ updated, Object[] categories, DataTable movements) Void
        -QueueHeadingLayout(Object sender, EventArgs e) Void
        -UpdateHeadingLayout() Void
        -dgvStockLevels_CellFormatting(Object sender, DataGridViewCellFormattingEventArgs e) Void
        -dgvStockMovements_CellFormatting(Object sender, DataGridViewCellFormattingEventArgs e) Void
        -dgvStockLevels_CellPainting(Object sender, DataGridViewCellPaintingEventArgs e) Void
        -dgvStockMovements_CellPainting(Object sender, DataGridViewCellPaintingEventArgs e) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__5_0(Object sender, EventArgs args) Void
        -<.ctor>b__5_1(Object sender, EventArgs e) Void
        -<.ctor>b__5_2(Object sender, EventArgs e) Void
        -<.ctor>b__5_3(Object sender, EventArgs e) Void
        -<dgvStockLevels_SelectionChanged>b__9_0() Void
    }
    class T91["ucAdminPointOfSale"]
    class T91 {
        -Boolean cashierMode
        -IProductRepository productRepository
        -ICategoryRepository categoryRepository
        -List~PosCartLine~ cart
        -List~Product~ catalogItems
        -FlowLayoutPanel productRows
        -FlowLayoutPanel cartRows
        -UserControl activeStep
        -String saleReference
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel header
        -Label breadcrumb
        -TableLayoutPanel workspace
        -Panel catalog
        -Panel sale
        -Label title
        -Label instruction
        -Panel search
        -PictureBox searchIcon
        -TextBox searchInput
        -Label searchKey
        -Panel categoryPickerBox
        -SearchableComboBox categoryPicker
        -Label catalogHeading
        -Panel results
        -TableLayoutPanel columnHeadings
        -Label columnProduct
        -Label columnCode
        -Label columnBarcode
        -Label columnPrice
        -Label columnStock
        -Label columnAdd
        -Label shortcuts
        -Label saleHeading
        -Label openBadge
        -Panel saleDivider
        -Label subtotal
        -Label salesTax
        -Panel totalDivider
        -Label totalDue
        -Button btnPayment
        -Button btnVoid
        -Label voidKey
        -Int32 SetCueBanner$
        -String RegisterPrompt$
        +ucAdminPointOfSale()
        +ucAdminPointOfSale(Boolean cashierMode)
        -ucAdminPointOfSale(Boolean cashierMode, IDatabaseConnection database)
        ~ucAdminPointOfSale(Boolean cashierMode, IProductRepository productRepository, ICategoryRepository categoryRepository)
        -SendMessage(IntPtr handle, Int32 message, IntPtr parameter, String text) IntPtr$
        -LoadCatalog() Boolean
        -SearchInput_KeyDown(Object sender, KeyEventArgs e) Void
        -SetRegisterFeedback(String message) Void
        -RenderProducts() Void
        -CreateProductRow(Product product, Int32 width) Control
        -Cell(String text) Label$
        -RefreshCategoryPicker(IEnumerable~ProductCategory~ categories) Void
        -AddToCart(Product product) Boolean
        -UpdateCart() Void
        -CartButton(String text, Int32 x) Button
        -ChangeQuantity(PosCartLine item, Int32 delta) Void
        -OpenPayment(Object sender, EventArgs e) Void
        -OpenReceipt(Object sender, EventArgs e) Void
        -ReturnToRegister(Object sender, EventArgs e) Void
        -ShowStep(UserControl next) Void
        #ProcessCmdKey(ref Message msg, Keys keyData) Boolean
        -OpenVoidDialog(Object sender, EventArgs e) Void
        -SearchInput_HandleCreated(Object sender, EventArgs e) Void
        -ApplyCornerRadiusSettings() Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__15_0(Object s, EventArgs e) Void
        -<.ctor>b__15_1(Object s, EventArgs e) Void
        -<.ctor>b__15_2(Object s, EventArgs e) Void
        -<OpenReceipt>b__28_0(Object s, EventArgs args) Void
        -<OpenVoidDialog>b__32_1(String selectedReason, ManagerIdentity username, String pin) String
    }
    class T87["ucActivityLogs"]
    T88 ..> T87 : nested in
    class T130["RoundedCorners"]
    T89 --> T130 : roundedCorners
    class External_UserControl["UserControl"]
    T89 --|> External_UserControl
    class T118["IPageLoading"]
    T89 ..|> T118
    class T102["ClerkInventoryItem"]
    T90 --> T102 : products
    T90 --> T130 : roundedCorners
    class T134["SearchableComboBox"]
    T90 --> T134 : cmbCategoryFilter
    T90 --> T134 : cmbStockLevelFilter
    T90 ..> T102 : uses
    T90 --|> External_UserControl
    T90 ..|> T118
    class T34["IProductRepository"]
    T91 --> T34 : productRepository
    class T31["ICategoryRepository"]
    T91 --> T31 : categoryRepository
    class T50["PosCartLine"]
    T91 --> T50 : cart
    class T52["Product"]
    T91 --> T52 : catalogItems
    T91 --> T130 : roundedCorners
    T91 --> T134 : categoryPicker
    class T32["IDatabaseConnection"]
    T91 ..> T32 : uses
    T91 ..> T34 : uses
    T91 ..> T31 : uses
    T91 ..> T52 : uses
    class T53["ProductCategory"]
    T91 ..> T53 : uses
    T91 ..> T50 : uses
    class T62["ManagerIdentity"]
    T91 ..> T62 : uses
    T91 --|> External_UserControl
```

ucPointOfSalePreview, RegisterItem, RegisterState, ucReportsAnalytics

```mermaid
classDiagram
    class T92["ucPointOfSalePreview"]
    class T92 {
        -Int32 itemCount
        -List~RegisterItem~ cart
        -Dictionary~Int32,Product~ catalogById
        -Int32 defaultCartTop
        -RegisterState register
        -TableLayoutPanel products
        -Label catalogNotice
        -StringBuilder scanBuffer
        -Int32 lastScanCharacter
        -IntPtr scanTarget
        -Timer catalogTimer
        -Boolean checkingCatalog
        -Boolean registerDialogOpen
        -Int32 catalogRefreshVersion
        -IContainer components
        -RoundedCorners roundedCorners
        -Button refund
        -Label productCount
        -Button searchShortcut
        -Button scanShortcut
        -Panel cartItems
        -Panel cartItem1
        -Panel cartItem1Divider
        -Label cartItem1Name
        -Label cartItem1Total
        -Label cartItem1Unit
        -Panel cartItem1Quantity
        -Panel cartItem1QuantitySurface
        -Button cartItem1QuantityMinus
        -Label cartItem1QuantityValue
        -Button cartItem1QuantityPlus
        -Button cartItem1Remove
        -Panel cartItem2
        -Panel cartItem2Divider
        -Label cartItem2Name
        -Label cartItem2Total
        -Label cartItem2Unit
        -Panel cartItem2Quantity
        -Panel cartItem2QuantitySurface
        -Button cartItem2QuantityMinus
        -Label cartItem2QuantityValue
        -Button cartItem2QuantityPlus
        -Button cartItem2Remove
        -Panel cartItem3
        -Panel cartItem3Divider
        -Label cartItem3Name
        -Label cartItem3Total
        -Label cartItem3Unit
        -Panel cartItem3Quantity
        -Panel cartItem3QuantitySurface
        -Button cartItem3QuantityMinus
        -Label cartItem3QuantityValue
        -Button cartItem3QuantityPlus
        -Button cartItem3Remove
        -Panel cartEndDivider
        -Panel cartSummary
        -Label subtotalCaption
        -Label taxCaption
        -Label totalCaption
        -Label subtotalAmount
        -Label taxAmount
        -Label totalAmount
        -Panel summaryDivider
        -Button takePayment
        -Button voidSale
        -Label voidItemCount
        -Panel voidNotice
        -Label voidNoticeTitle
        -Label voidNoticeDescription
        -TableLayoutPanel voidEmptyState
        -Label voidEmptyTitle
        -Label voidEmptyDescription
        -Panel cartItem4
        -Panel cartItem4Divider
        -Label cartItem4Name
        -Label cartItem4Total
        -Label cartItem4Unit
        -Panel cartItem4Quantity
        -Panel cartItem4QuantitySurface
        -Button cartItem4QuantityMinus
        -Label cartItem4QuantityValue
        -Button cartItem4QuantityPlus
        -Button cartItem4Remove
        -Panel cartItem5
        -Panel cartItem5Divider
        -Label cartItem5Name
        -Label cartItem5Total
        -Label cartItem5Unit
        -Panel cartItem5Quantity
        -Panel cartItem5QuantitySurface
        -Button cartItem5QuantityMinus
        -Label cartItem5QuantityValue
        -Button cartItem5QuantityPlus
        -Button cartItem5Remove
        -Panel cartItem6
        -Panel cartItem6Divider
        -Label cartItem6Name
        -Label cartItem6Total
        -Label cartItem6Unit
        -Panel cartItem6Quantity
        -Panel cartItem6QuantitySurface
        -Button cartItem6QuantityMinus
        -Label cartItem6QuantityValue
        -Button cartItem6QuantityPlus
        -Button cartItem6Remove
        -Panel header
        -Label breadcrumb
        -TableLayoutPanel workspace
        -Panel catalog
        -SearchableComboBox categoryFilter
        -Button dismissVoidNotice
        -Panel sale
        -Label title
        -Label instruction
        -Panel search
        -PictureBox searchIcon
        -TextBox searchInput
        -Label searchKey
        -Label catalogHeading
        -Panel results
        -TableLayoutPanel columnHeadings
        -Label columnProduct
        -Label columnBarcode
        -Label columnPrice
        -Label columnStock
        -Label columnAdd
        -Label saleHeading
        -Int32 ScanIdleTimeout$
        -Int32 KeyDownMessage$
        -Int32 CharacterMessage$
        +ucPointOfSalePreview()
        ~ucPointOfSalePreview(RegisterState register, Boolean useCashierCardStyle)
        -UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync() Task
        -InitializeRegister(IEnumerable~Product~ catalogProducts, IEnumerable~ProductCategory~ categories) Void
        -LoadActiveCatalog(IEnumerable~Product~ catalogProducts) Void
        -AddCatalogProduct(Product product) Void
        -CreateCartItem(Product product) RegisterItem
        -CreateCartLabel(Label template, Int32 rowWidth) Label
        -CreateCartButton(Button template) Button$
        -ApplyCategoryFilter(Boolean keepScroll) Void
        -SearchMessage(String query, Int32 count, Boolean hasStock, Boolean canAdd) String
        -SubmitCatalogSearch(Object sender, KeyEventArgs e) Void
        -SubmitCatalogQuery(String query, Boolean backgroundScan) Boolean
        -System.Windows.Forms.IMessageFilter.PreFilterMessage(ref Message message) Boolean
        -AppendScanCharacter(Char character, Int32 timestamp) Void
        -ShowCatalogNotice(String message) Void
        -UpdateCatalogTimer(Object sender, EventArgs e) Void
        -RefreshCatalogOnTimer(Object sender, EventArgs e) Void
        -CanApplyCatalogRefresh(Int32 version) Boolean
        -AddNewCatalogProducts(IList~Product~ newProducts, IEnumerable~ProductCategory~ categories) Void
        -AddMissingCategories(IEnumerable~ProductCategory~ categories) Void
        -ApplyCatalogAvailability(DataTable availability) Boolean
        -OpenPaymentPreview(Object sender, EventArgs e) Void
        -ShowPayment() Void
        -GetCartLines() IList~PosCartLine~
        -OpenRefundReview(Object sender, EventArgs e) Void
        -OpenVoidSale(Object sender, EventArgs e) Void
        -ShowVoidApproval(PosVoidDialog dialog) Boolean
        -RefreshCatalogStock() Void
        -UpdateCatalogStock(RegisterItem item, Int32 quantity) Void$
        -ShowEmptySale() Void
        -ShowVoidNotice(String title, String description) Void
        -ClearVoidNotice() Void
        -MoveCartTop(Int32 top) Void
        -VoidProduct(RegisterItem item) Void
        -CloseCurrentSale() Void
        -ChangeQuantity(RegisterItem item, Int32 change) Void
        -RefreshCart() Void
        -UpdatePreviewTotals(Decimal subtotal) Void
        #ProcessCmdKey(ref Message msg, Keys keyData) Boolean
        -FitCatalogBarcode(RegisterItem item) Void
        -AddCatalogRow(RegisterItem item, String stock) Void
        -CreateCell(String text, Boolean bold) Label$
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<ApplyCategoryFilter>b__27_0(RegisterItem line) Boolean
    }
    class T93["RegisterItem"]
    class T93 {
        -Label nameLabel
        -Label unitLabel
        -Label totalLabel
        -Label quantityLabel
        ~String Name
        ~Decimal Price
        ~Int32 Stock
        ~Product Product
        ~Label CatalogStock
        ~Label CatalogPrice
        ~Label CatalogBarcode
        ~Int32 QuantityLimit
        ~Int32 Quantity
        ~Decimal LineTotal
        ~Panel Row
        ~Button Minus
        ~Button Plus
        ~Button Remove
        ~Button CatalogAdd
        ~Control CatalogRow
        ~Label CatalogName
        ~Label CatalogCategory
        ~PictureBox CatalogIcon
        ~RegisterItem(String name, Decimal price, Int32 stock, Int32 quantity, Panel row, Label nameLabel, Label unitLabel, Label totalLabel, Label quantityLabel, Button minus, Button plus, Button remove)
        ~UpdateStock(Int32 stock) Void
        ~UpdateCatalogIdentity(String name, Int32 categoryId, String category) Void
        ~RefreshRow() Void
    }
    class T94["RegisterState"]
    class T94 {
        ~Dictionary~Int32,Int32~ Quantities
        ~String SaleReference
        ~String VoidTitle
        ~String VoidDescription
        -DateTime openingFloatDate
        -Int32 openingFloatAccountId
        ~Boolean NeedsOpeningFloat
        +RegisterState()
        ~EnsureOpeningFloatAsync(Form owner, Button loadingButton) Task~Boolean~
    }
    class T95["ucReportsAnalytics"]
    class T95 {
        -Button selectedPeriod
        -DateTime reportStart
        -DateTime reportEnd
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel viewport
        -Panel surface
        -Panel header
        -Label breadcrumb
        -Label heading
        -Label subtitle
        -TableLayoutPanel operations
        -Panel sales
        -Panel inventory
        -Label salesHeading
        -Panel periodButtons
        -Button daily
        -Button weekly
        -Button monthly
        -Button yearly
        -Panel dateBox
        -DateTimePicker businessDate
        -TableLayoutPanel salesCards
        -Panel netCard
        -Panel grossCard
        -Panel refundCard
        -Label netSalesCaption
        -Label netSalesValue
        -Label grossSalesCaption
        -Label grossSalesValue
        -Label refundsCaption
        -Label refundsValue
        -Label byProduct
        -Panel productSalesCard
        -DataGridView productSales
        -DataGridViewTextBoxColumn productSalesProduct
        -DataGridViewTextBoxColumn productSalesNetunits
        -DataGridViewTextBoxColumn productSalesNetsales
        -TableLayoutPanel productTotal
        -Label productTotalLabel
        -Label productTotalUnits
        -Label productTotalSales
        -Panel topProducts
        -Label topProductsHeading
        -Label topProductsCaption
        -TableLayoutPanel ranks
        -Panel firstRank
        -Label firstRankLabel
        -Label firstRankValue
        -Panel firstTrack
        -Panel secondRank
        -Label secondRankLabel
        -Label secondRankValue
        -Panel secondTrack
        -Panel thirdRank
        -Label thirdRankLabel
        -Label thirdRankValue
        -Panel thirdTrack
        -Label inventoryHeading
        -Button purchasingReport
        -Label inventorySubtitle
        -Label stockSnapshot
        -Panel unitsCard
        -Label unitsCaption
        -Label unitsValue
        -Label stockHeading
        -Panel stockLevelsCard
        -DataGridView stockLevels
        -DataGridViewTextBoxColumn stockLevelsProduct
        -DataGridViewTextBoxColumn stockLevelsBarcode
        -DataGridViewTextBoxColumn stockLevelsOnhand
        -DataGridViewTextBoxColumn stockLevelsLowStockThreshold
        -Label financialHeading
        -TableLayoutPanel financialCards
        -Panel profit
        -Label profitHeading
        -Panel profitRule
        -Label profitRevenueLabel
        -Label profitRevenueValue
        -Label profitCostsLabel
        -Label profitCostsValue
        -Label profitNetLabel
        -Label profitNetValue
        -Panel revenue
        -Label revenueHeading
        -Panel revenueRule
        -Label revenueGrossLabel
        -Label revenueGrossValue
        -Label revenueRefundsLabel
        -Label revenueRefundsValue
        -Label revenueNetLabel
        -Label revenueNetValue
        -Panel cost
        -Label costHeading
        -Panel costRule
        -Label costGoodsLabel
        -Label costGoodsValue
        -Label costOperatingLabel
        -Label costOperatingValue
        -Label costTotalLabel
        -Label costTotalValue
        -Button printReport
        -Button exportCsv
        -Font HeadingFont$
        -Font CompactHeadingFont$
        +ucReportsAnalytics()
        -static initializer()$
        -UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync() Task
        -ResizeSurface(Object sender, EventArgs e) Void
        -SelectPeriod(Object sender, EventArgs e) Void
        -SetSelectedPeriod(Button period) Void
        -RefreshReport(Button period, Boolean openingPage) Task
        -RenderReport(DataRow totals, DataTable productLines, IEnumerable~Product~ items) Void
        -OpenPurchasingReport(Object sender, EventArgs e) Void
        -PrintReport() Task
        -ApplyCornerRadiusSettings() Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__5_0(Object sender, EventArgs args) Void
        -<.ctor>b__5_1(Object sender, EventArgs args) Void
        -<.ctor>b__5_2(Object sender, EventArgs args) Void
    }
    T92 --> T93 : cart
    class T52["Product"]
    T92 --> T52 : catalogById
    T92 --> T94 : register
    class T130["RoundedCorners"]
    T92 --> T130 : roundedCorners
    class T134["SearchableComboBox"]
    T92 --> T134 : categoryFilter
    T92 ..> T94 : uses
    T92 ..> T52 : uses
    class T53["ProductCategory"]
    T92 ..> T53 : uses
    T92 ..> T93 : uses
    class T50["PosCartLine"]
    T92 ..> T50 : uses
    class T12["PosVoidDialog"]
    T92 ..> T12 : uses
    class External_UserControl["UserControl"]
    T92 --|> External_UserControl
    class T118["IPageLoading"]
    T92 ..|> T118
    class External_IMessageFilter["IMessageFilter"]
    T92 ..|> External_IMessageFilter
    T93 --> T52 : Product
    T93 ..> T92 : nested in
    T94 ..> T92 : nested in
    T95 --> T130 : roundedCorners
    T95 ..> T52 : uses
    T95 --|> External_UserControl
    T95 ..|> T118
```

ucSupplier, ucTransactionHistory, ucUserManagement, UserAccountView

```mermaid
classDiagram
    class T96["ucSupplier"]
    class T96 {
        -DataTable supplierList
        -Boolean rebuildingSupplierFilter
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel viewport
        -Panel surface
        -Panel header
        -Label breadcrumb
        -Label heading
        -Label subtitle
        -Button addSupplier
        -Button createOrder
        -Panel searchBox
        -TextBox search
        -Panel supplierFilterBox
        -SearchableComboBox supplierFilter
        -Panel suppliersCard
        -DataGridView suppliers
        -DataGridViewTextBoxColumn suppliersId
        -DataGridViewTextBoxColumn suppliersSupplier
        -DataGridViewTextBoxColumn suppliersContact
        -DataGridViewTextBoxColumn suppliersAddress
        -DataGridViewTextBoxColumn suppliersEmail
        -DataGridViewTextBoxColumn suppliersPhone
        -Label ordersHeading
        -Panel orderFilterBox
        -SearchableComboBox orderFilter
        -Panel ordersCard
        -DataGridView orders
        -DataGridViewTextBoxColumn ordersOrder
        -DataGridViewTextBoxColumn ordersSupplier
        -DataGridViewTextBoxColumn ordersCreated
        -DataGridViewTextBoxColumn ordersExpected
        -DataGridViewTextBoxColumn ordersStatus
        -DataGridViewTextBoxColumn ordersTotal
        -Font HeadingFont$
        -Font CompactHeadingFont$
        +ucSupplier()
        -static initializer()$
        -UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync() Task
        -ResizeSurface(Object sender, EventArgs e) Void
        -FitTableColumns(DataGridView grid) Void$
        -LayoutHeader(Int32 margin, Int32 width) Int32
        -AddDetailsColumn(DataGridView grid, String name, String label) Void
        -OpenAddSupplier(Object sender, EventArgs e) Void
        -OpenSupplierDetails(Object sender, DataGridViewCellEventArgs args) Void
        -EditSupplier(DataRow supplier) Void
        -OpenPurchaseOrder(Object sender, EventArgs e) Void
        -RefreshSuppliers() Void
        -RefreshOrders() Void
        -RenderOrders(DataTable data) Void
        ~DisplayStatus(String status) String$
        -OpenOrderDetails(Object sender, DataGridViewCellEventArgs args) Void
        -ChangeStatus(Button button, Form owner, Int32 order, Boolean submit) Task
        -ReceiveItems(Button button, Form owner, Int32 orderId, String number) Task~Boolean~$
        ~ShowPurchasingReport(Button button, Form owner) Task$
        -Money(Object amount) String$
        -NewOrderDialog(String title, Int32 width, Int32 height) Form$
        -OrderGrid(String[] headers) DataGridView$
        -AddOrderTab(TabControl tabs, String title, DataGridView grid) Void$
        -OrderButtons() FlowLayoutPanel$
        -OrderButton(FlowLayoutPanel buttons, String text, Boolean primary, EventHandler click) Button$
        -ApplyCornerRadiusSettings() Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__4_0(Object sender, EventArgs args) Void
        -<.ctor>b__4_1(Object sender, EventArgs args) Void
        -<.ctor>b__4_2(Object sender, EventArgs args) Void
    }
    class T97["ucTransactionHistory"]
    class T97 {
        -EndOfDayReport report
        -DataRow selected
        -DataTable history
        -Boolean renderingSales
        -Int32 selectionVersion
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel viewport
        -Panel surface
        -Panel header
        -Label breadcrumb
        -Label heading
        -Label subtitle
        -Button showReport
        -TableLayoutPanel metrics
        -Panel netSalesCard
        -Label netSalesLabel
        -Label netSalesValue
        -Panel completedSalesCard
        -Label completedSalesLabel
        -Label completedSalesValue
        -Panel refundCountCard
        -Label refundCountLabel
        -Label refundCountValue
        -Panel voidCountCard
        -Label voidCountLabel
        -Label voidCountValue
        -Panel searchBox
        -TextBox search
        -Panel dateBox
        -DateTimePicker businessDate
        -Panel registerBox
        -SearchableComboBox registerFilter
        -Panel statusBox
        -SearchableComboBox statusFilter
        -Panel salesCard
        -DataGridView sales
        -DataGridViewTextBoxColumn salesSale
        -DataGridViewTextBoxColumn salesTime
        -DataGridViewTextBoxColumn salesRegister
        -DataGridViewTextBoxColumn salesTender
        -DataGridViewTextBoxColumn salesStatus
        -DataGridViewTextBoxColumn salesTotal
        -Label records
        -Button nextPage
        -Panel details
        -Label detailsHeading
        -TextBox detailsHint
        -Panel saleItemsCard
        -DataGridView saleItems
        -DataGridViewTextBoxColumn saleItemsDescription
        -DataGridViewTextBoxColumn saleItemsAmount
        -Panel totalsRule
        -Label subtotalLabel
        -Label subtotalValue
        -Label cashTotalLabel
        -Label cashTotalValue
        -Button viewReceipt
        -Button requestRefund
        -Label logHeading
        -Label logSubtitle
        -Panel auditCard
        -DataGridView audit
        -DataGridViewTextBoxColumn auditSale
        -DataGridViewTextBoxColumn auditAction
        -DataGridViewTextBoxColumn auditTime
        -DataGridViewTextBoxColumn auditReason
        -DataGridViewTextBoxColumn auditApprovedby
        -DataGridViewTextBoxColumn auditRefundamount
        +ucTransactionHistory()
        -UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync() Task
        -ReadHistory(DateTime date) ValueTuple~DataTable,DataRow,DataTable~$
        -Reload() Void
        -RenderHistory(ValueTuple~DataTable,DataRow,DataTable~ data, Boolean loadSelection) Void
        -Render(Boolean loadSelection) Void
        -ShowSale() Task
        -OpenReceipt() Void
        -Refund() Void
        -LayoutTables(Object sender, EventArgs e) Void
        -OpenReport(Object sender, EventArgs e) Void
        -CloseReport(Object sender, EventArgs e) Void
        -ApplyCornerRadiusSettings() Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__5_0(Object sender, EventArgs args) Void
        -<.ctor>b__5_1(Object sender, EventArgs args) Void
        -<.ctor>b__5_2(Object sender, EventArgs args) Void
        -<.ctor>b__5_3(Object sender, EventArgs args) Void
        -<.ctor>b__5_4(Object sender, EventArgs args) Void
        -<.ctor>b__5_5(Object sender, EventArgs args) Void
        -<.ctor>b__5_6(Object sender, EventArgs args) Void
        -<.ctor>b__5_7(Object sender, EventArgs args) Void
    }
    class T98["ucUserManagement"]
    class T98 {
        -List~UserAccountView~ accounts
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel viewport
        -Panel surface
        -Panel header
        -Label breadcrumb
        -Label heading
        -Label subtitle
        -Button createUser
        -Panel searchBox
        -TextBox search
        -Panel roleFilterBox
        -SearchableComboBox roleFilter
        -Panel statusFilterBox
        -SearchableComboBox statusFilter
        -Panel usersCard
        -DataGridView users
        -DataGridViewTextBoxColumn usersName
        -DataGridViewTextBoxColumn usersWorkemail
        -DataGridViewTextBoxColumn usersRole
        -DataGridViewTextBoxColumn usersStatus
        -Label permissionsHeading
        -Panel permissionsCard
        -DataGridView permissions
        -DataGridViewTextBoxColumn permissionsPermission
        -DataGridViewTextBoxColumn permissionsAdminManager
        -DataGridViewTextBoxColumn permissionsCashier
        -DataGridViewTextBoxColumn permissionsInventoryClerk
        +ucUserManagement()
        -UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync() Task
        -OpenCreateUser(Object sender, EventArgs e) Void
        -OpenEditUser(Object sender, DataGridViewCellEventArgs e) Void
        -LoadUsers() Void
        -ReadUsers() List~UserAccountView~$
        -RefreshUsers() Void
        -ApplyCornerRadiusSettings() Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__1_0(Object sender, EventArgs args) Void
        -<.ctor>b__1_1(Object sender, EventArgs args) Void
        -<.ctor>b__1_2(Object sender, EventArgs args) Void
        -<.ctor>b__1_3(Object sender, EventArgs args) Void
    }
    class T99["UserAccountView"]
    class T99 {
        +Int32 Id
        +String FirstName
        +String MiddleName
        +String LastName
        +String Name
        +String Email
        +String Role
        +String Status
        +UserAccountView(Int32 id, String name, String firstName, String middleName, String lastName, String email, String role, String status)
    }
    class T130["RoundedCorners"]
    T96 --> T130 : roundedCorners
    class T134["SearchableComboBox"]
    T96 --> T134 : supplierFilter
    T96 --> T134 : orderFilter
    class External_UserControl["UserControl"]
    T96 --|> External_UserControl
    class T118["IPageLoading"]
    T96 ..|> T118
    class T76["EndOfDayReport"]
    T97 --> T76 : report
    T97 --> T130 : roundedCorners
    T97 --> T134 : registerFilter
    T97 --> T134 : statusFilter
    T97 --|> External_UserControl
    T97 ..|> T118
    T98 --> T99 : accounts
    T98 --> T130 : roundedCorners
    T98 --> T134 : roleFilter
    T98 --> T134 : statusFilter
    T98 ..> T99 : uses
    T98 --|> External_UserControl
    T98 ..|> T118
    T99 ..> T98 : nested in
```

## UMVC_Canteen_InventorySystem.UserControls

CashierTransactionRecord, ucHistory, ucInventory, InventoryProduct

```mermaid
classDiagram
    class T100["CashierTransactionRecord"]
    class T100 {
        +Int32 Id
        +String Sale
        +String Time
        +String Tender
        +String Status
        +Nullable~Decimal~ Total
        +String RefundReason
        +Nullable~DateTime~ RefundedAt
        +String ApprovedBy
        +CashierTransactionRecord(Int32 id, String sale, String time, String tender, String status, Nullable~Decimal~ total)
    }
    class T106["ucHistory"]
    class T106 {
        -RoundedCorners roundedCorners
        -Boolean updatingRows
        -List~CashierTransactionRecord~ transactions
        -IContainer components
        -Panel pageHeader
        -Panel pageBody
        -Panel historyContent
        -Panel searchBar
        -Panel transactionTableCard
        -Panel summaryCard
        -Panel authorizationCard
        -Panel summaryDivider
        -Panel approvalNotice
        -Label breadcrumbLabel
        -Label titleLabel
        -Label subtitleLabel
        -Label paidBadge
        -Label tenderCaptionLabel
        -Label tenderValueLabel
        -Label refundCaptionLabel
        -Label refundValueLabel
        -Label actionCaptionLabel
        -Label actionValueLabel
        -Label authorizationTitleLabel
        -Label authorizationInfoLabel
        -Label reasonLabel
        -Label approvalNoticeTitle
        -Label approvalNoticeText
        -TextBox searchBox
        -TextBox summaryTitleLabel
        -DataGridView dgvTransactionHistory
        -DataGridViewTextBoxColumn colSale
        -DataGridViewTextBoxColumn colTime
        -DataGridViewTextBoxColumn colTender
        -DataGridViewTextBoxColumn colStatus
        -DataGridViewTextBoxColumn colTotal
        -SearchableComboBox reasonComboBox
        -Button cancelButton
        -Button approveRefundButton
        +ucHistory()
        -UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync() Task
        #ProcessCmdKey(ref Message msg, Keys keyData) Boolean
        -SearchBox_TextChanged(Object sender, EventArgs e) Void
        -ReloadTransactions() Void
        -ReadTransactions(Int32 userId) List~CashierTransactionRecord~$
        -RenderTransactions() Void
        -DgvTransactionHistory_SelectionChanged(Object sender, EventArgs e) Void
        -UpdateSelectedSale() Void
        -AuthorizationFields_Changed(Object sender, EventArgs e) Void
        -RequestApproval(Object sender, EventArgs args) Void
        -ApproveRefund_Click(Object sender, EventArgs e) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__3_0(Object sender, EventArgs args) Void
        -<.ctor>b__3_1(Object sender, EventArgs args) Void
        -<.ctor>b__3_2(Object sender, DataGridViewCellMouseEventArgs args) Void
    }
    class T107["ucInventory"]
    class T107 {
        -List~InventoryProduct~ catalog
        -RoundedCorners roundedCorners
        -IContainer components
        -Panel header
        -Label breadcrumb
        -Label heading
        -Label subtitle
        -TableLayoutPanel metrics
        -Panel activeCard
        -Label activeTitle
        -Label activeValue
        -Label activeDetail
        -Panel unitsCard
        -Label unitsTitle
        -Label unitsValue
        -Label unitsDetail
        -Panel criticalCard
        -Label criticalTitle
        -Label criticalValue
        -Label criticalDetail
        -Panel emptyCard
        -Label emptyTitle
        -Label emptyValue
        -Label emptyDetail
        -Panel alertBanner
        -Label alertTitle
        -Label alertDetail
        -Panel searchBox
        -TextBox search
        -Panel categoryBox
        -SearchableComboBox categoryFilter
        -Panel stockBox
        -SearchableComboBox stockFilter
        -Panel productsFrame
        -DataGridView products
        -DataGridViewTextBoxColumn productsProduct
        -DataGridViewTextBoxColumn productsCode
        -DataGridViewTextBoxColumn productsBarcode
        -DataGridViewTextBoxColumn productsCategory
        -DataGridViewTextBoxColumn productsUnitPrice
        -DataGridViewTextBoxColumn productsCostPrice
        -DataGridViewTextBoxColumn productsOnHand
        -DataGridViewTextBoxColumn productsCritical
        -DataGridViewTextBoxColumn productsStatus
        +ucInventory()
        -UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync() Task
        #ProcessCmdKey(ref Message msg, Keys keyData) Boolean
        -UpdateOverviewStats() Void
        -RefreshProducts() Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync>b__3_2(Object sender, EventArgs args) Void
        -<UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync>b__3_3(Object sender, EventArgs args) Void
        -<UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync>b__3_4(Object sender, EventArgs args) Void
    }
    class T108["InventoryProduct"]
    class T108 {
        +String Name
        +String Code
        +String Barcode
        +String Category
        +Decimal UnitPrice
        +Decimal CostPrice
        +Int32 OnHand
        +Int32 CriticalLevel
        +String Supplier
        +String UnitOfMeasurement
        +String StockStatus
        +InventoryProduct(String name, String code, String barcode, String category, Decimal unitPrice, Decimal costPrice, Int32 onHand, Int32 criticalLevel, String supplier, String unitOfMeasurement)
    }
    class T130["RoundedCorners"]
    T106 --> T130 : roundedCorners
    T106 --> T100 : transactions
    class T134["SearchableComboBox"]
    T106 --> T134 : reasonComboBox
    T106 ..> T100 : uses
    class External_UserControl["UserControl"]
    T106 --|> External_UserControl
    class T118["IPageLoading"]
    T106 ..|> T118
    T107 --> T108 : catalog
    T107 --> T130 : roundedCorners
    T107 --> T134 : categoryFilter
    T107 --> T134 : stockFilter
    T107 --|> External_UserControl
    T107 ..|> T118
    T108 ..> T107 : nested in
```

ucPOS, ucPOSReceipt, ReceiptItem

```mermaid
classDiagram
    class T109["ucPOS"]
    class T109 {
        -IContainer components
        -Panel pnlRegister
        -Panel pnlBreadcrumb
        -Label lblBreadcrumb
        -TableLayoutPanel tlpRegister
        -TableLayoutPanel tlpCatalog
        -Panel pnlPageHeading
        -Label lblPageTitle
        -Label lblPageSubtitle
        -Panel pnlSearch
        -PictureBox lblSearchIcon
        -TextBox txtProductSearch
        -Label lblSearchShortcut
        -FlowLayoutPanel flpCategories
        -Button btnCategoryAll
        -Button btnCategoryDrinks
        -Button btnCategorySnacks
        -Button btnCategoryBakery
        -Button btnCategoryEssentials
        -TableLayoutPanel tlpCatalogHeading
        -Label lblCatalogTitle
        -Label lblProductCount
        -Panel pnlProductList
        -DataGridView dgvProducts
        -DataGridViewTextBoxColumn colProduct
        -DataGridViewTextBoxColumn colCode
        -DataGridViewTextBoxColumn colPrice
        -DataGridViewTextBoxColumn colStock
        -DataGridViewButtonColumn colAdd
        -Label lblKeyboardHints
        -Panel pnlSaleCard
        -TableLayoutPanel tlpSale
        -TableLayoutPanel tlpSaleHeader
        -Label lblCurrentSale
        -Label lblSaleStatus
        -TableLayoutPanel tlpSaleMeta
        -Label saleNumber
        -Label lblSaleItemCount
        -Panel pnlSaleDivider
        -FlowLayoutPanel cartRows
        -TableLayoutPanel tlpTotals
        -Label lblSubtotalCaption
        -Label lblSubtotalValue
        -Label lblTaxCaption
        -Label lblTaxValue
        -Label lblTotalCaption
        -Label lblTotalValue
        -Button btnConfirmPayment
        -Button btnVoidSale
        -Label lblVoidShortcut
        +ucPOS()
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
    }
    class T110["ucPOSReceipt"]
    class T110 {
        -List~ReceiptItem~ items
        -PrintDocument printDocument
        -String receiptNumber
        -String cashierName
        -DateTime completedAt
        -Decimal subtotal
        -Decimal tax
        -Decimal total
        -Decimal cashReceived
        -Decimal change
        -EventHandler StartNextSaleRequested
        -IContainer components
        -Panel pnlBreadcrumb
        -Label lblBreadcrumb
        -TableLayoutPanel tlpPage
        -TableLayoutPanel tlpContent
        -TableLayoutPanel tlpLeft
        -Panel pnlTitle
        -Label lblTitle
        -Label lblSubtitle
        -Panel pnlSuccess
        -TableLayoutPanel tlpSuccess
        -Label lblCheck
        -TableLayoutPanel tlpSuccessText
        -Label lblPaymentSuccessful
        -TextBox lblSaleMethodTime
        -Panel pnlDivider
        -TableLayoutPanel tlpPaid
        -Label lblPaidCaption
        -Label lblPaidValue
        -Label lblCashCaption
        -Label lblCashValue
        -Label lblChangeCaption
        -Label lblChangeValue
        -FlowLayoutPanel flpActions
        -Button btnPrintReceipt
        -Button btnStartNextSale
        -Label lblPrinterStatus
        -TableLayoutPanel tlpReceiptColumn
        -Label lblReceiptPreview
        -Panel pnlReceipt
        -TableLayoutPanel tlpReceipt
        -PictureBox picReceiptLogo
        -Label lblStoreName
        -Label lblSalesReceipt
        -Label lblReceiptDate
        -Panel pnlReceiptDivider1
        -TableLayoutPanel tlpReceiptMeta
        -Label lblReceiptNumberCaption
        -TextBox lblReceiptNumber
        -Label lblRegisterCaption
        -Label lblRegister
        -Label lblCashierCaption
        -TextBox lblCashier
        -Panel pnlReceiptDivider2
        -FlowLayoutPanel flpReceiptItems
        -Panel pnlReceiptDivider3
        -TableLayoutPanel tlpReceiptTotals
        -Label lblReceiptSubtotalCaption
        -Label lblReceiptSubtotal
        -Label lblReceiptTaxCaption
        -Label lblReceiptTax
        -Label lblReceiptTotalCaption
        -Label lblReceiptTotal
        -Label lblReceiptCashCaption
        -Label lblReceiptCash
        -Label lblReceiptChangeCaption
        -Label lblReceiptChange
        -Panel pnlReceiptDivider4
        -Label lblThankYou
        +event EventHandler StartNextSaleRequested
        +ucPOSReceipt()
        +SetReceipt(String receiptNumber, String cashierName, DateTime completedAt, Decimal subtotal, Decimal tax, Decimal total, Decimal cashReceived, Decimal change, IEnumerable~ReceiptItem~ receiptItems) Void
        -ReceiptItems_SizeChanged(Object sender, EventArgs e) Void
        -BuildReceiptItems() Void
        -PrintReceipt_Click(Object sender, EventArgs e) Void
        -PrintDocument_PrintPage(Object sender, PrintPageEventArgs e) Void
        -Money(Decimal amount) String$
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__13_0(Object s, EventArgs e) Void
    }
    class T111["ReceiptItem"]
    class T111 {
        +String Name
        +Int32 Quantity
        +Decimal UnitPrice
        +ReceiptItem(String name, Int32 quantity, Decimal unitPrice)
    }
    class External_UserControl["UserControl"]
    T109 --|> External_UserControl
    T110 --> T111 : items
    T110 ..> T111 : uses
    T110 --|> External_UserControl
    T111 ..> T110 : nested in
```

## UMVC_Canteen_InventorySystem.UserControls.Clerk

ClerkGridBadges, ClerkInventoryItem, ucClerkInventory, ucClerkReports

```mermaid
classDiagram
    class T101["ClerkGridBadges"]
    class T101 {
        <<static>>
        ~Format(DataGridViewCellFormattingEventArgs e) Void$
        ~Paint(DataGridView grid, DataGridViewCellPaintingEventArgs e) Void$
        -DrawStatusBadge(Graphics graphics, Rectangle bounds, Color fillColor) Void$
    }
    class T102["ClerkInventoryItem"]
    class T102 {
        ~Product Product
        ~String Category
        ~String StockStatus
        ~ClerkInventoryItem(Product product)
        ~ClerkInventoryItem(String name, String code, String category, Decimal sellingPrice, Decimal costPrice, Int32 quantity)
    }
    class T103["ucClerkInventory"]
    class T103 {
        -List~ClerkInventoryItem~ items
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel pnlHeader
        -FlowLayoutPanel flpBreadcrumb
        -Label lblBreadcrumbHome
        -Label lblBreadcrumbSeparator
        -Label lblBreadcrumbCurrent
        -Panel pnlHeaderDivider
        -Panel pnlInventoryContent
        -TableLayoutPanel tlpSections
        -Panel pnlPageHeading
        -Label lblPageTitle
        -Label lblPageDescription
        -Button btnAddProduct
        -TableLayoutPanel tlpInventorySummary
        -Panel pnlActiveProducts
        -Panel pnlActiveProductsSurface
        -Label lblActiveProductsTitle
        -Label lblActiveProductsValue
        -Panel pnlUnitsOnHand
        -Panel pnlUnitsOnHandSurface
        -Label lblUnitsOnHandTitle
        -Label lblUnitsOnHandValue
        -Panel pnlCriticalStock
        -Panel pnlCriticalStockSurface
        -Label lblCriticalStockTitle
        -Label lblCriticalStockValue
        -Panel pnlOutOfStock
        -Panel pnlOutOfStockSurface
        -Label lblOutOfStockTitle
        -Label lblOutOfStockValue
        -Panel pnlFilters
        -TableLayoutPanel tlpFilters
        -Panel pnlSearchContainer
        -TextBox txtSearchProduct
        -Panel pnlCategoryContainer
        -SearchableComboBox cmbCategoryFilter
        -Panel pnlStockContainer
        -SearchableComboBox cmbStockLevelFilter
        -Panel pnlProductTable
        -DataGridView dgvProducts
        -DataGridViewTextBoxColumn colProductName
        -DataGridViewTextBoxColumn colProductCode
        -DataGridViewTextBoxColumn colBarcode
        -DataGridViewTextBoxColumn colCategory
        -DataGridViewTextBoxColumn colSupplier
        -DataGridViewTextBoxColumn colSellingPrice
        -DataGridViewTextBoxColumn colCostPrice
        -DataGridViewTextBoxColumn colStockQuantity
        -DataGridViewTextBoxColumn colCriticalStock
        -DataGridViewTextBoxColumn colStatus
        -DataGridViewButtonColumn colEdit
        -Int32 ProductTableDesignHeight$
        +ucClerkInventory()
        -UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync() Task
        ~LoadItems() List~ClerkInventoryItem~$
        ~ReadCategoryNames() Object[]$
        -LoadProducts(Object[] categoryNames) Void
        -btnAddProduct_Click(Object sender, EventArgs e) Void
        -EditProduct(Object sender, DataGridViewCellEventArgs e) Void
        -ReloadProducts() Void
        -RenderRows() Void
        -AddProductRow(ClerkInventoryItem item) Int32
        -RefreshProductRow(DataGridViewRow row, ClerkInventoryItem item) Void$
        -UpdateInventorySummary() Void
        -dgvProducts_CellFormatting(Object sender, DataGridViewCellFormattingEventArgs e) Void
        -dgvProducts_CellPainting(Object sender, DataGridViewCellPaintingEventArgs e) Void
        -lblActiveProductsTitle_Click(Object sender, EventArgs e) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__1_0(Object sender, EventArgs args) Void
        -<UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync>b__2_0(Object sender, EventArgs args) Void
        -<UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync>b__2_1(Object sender, EventArgs args) Void
        -<UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync>b__2_2(Object sender, EventArgs args) Void
    }
    class T104["ucClerkReports"]
    class T104 {
        -Int32 headingHeight
        -Int32 generateButtonTop
        -Int32 descriptionTop
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel pnlHeader
        -FlowLayoutPanel flpBreadcrumb
        -Label lblBreadcrumbHome
        -Label lblBreadcrumbSeparator
        -Label lblBreadcrumbCurrent
        -Panel pnlHeaderDivider
        -Panel pnlReportsContent
        -TableLayoutPanel tlpSections
        -Panel pnlPageHeading
        -Label lblPageTitle
        -Label lblPageDescription
        -Button btnGenerateReport
        -TableLayoutPanel tlpReportSummary
        -Panel pnlActiveProducts
        -Panel pnlActiveProductsSurface
        -Label lblActiveProductsTitle
        -Label lblActiveProductsValue
        -Panel pnlUnitsOnHand
        -Panel pnlUnitsOnHandSurface
        -Label lblUnitsOnHandTitle
        -Label lblUnitsOnHandValue
        -Panel pnlCriticalStock
        -Panel pnlCriticalStockSurface
        -Label lblCriticalStockTitle
        -Label lblCriticalStockValue
        -Panel pnlTotalStockValue
        -Panel pnlTotalStockValueSurface
        -Label lblTotalStockValueTitle
        -Label lblTotalStockValue
        -Panel pnlReportSettings
        -Panel pnlSettingsSurface
        -Label lblReportSettings
        -TableLayoutPanel tlpReportSettings
        -Label lblReportType
        -Panel pnlReportTypeBorder
        -Panel pnlReportTypeInput
        -SearchableComboBox cmbReportType
        -Label lblSnapshotDate
        -Panel pnlSnapshotDateBorder
        -Panel pnlSnapshotDateInput
        -DateTimePicker dtpSnapshotDate
        -Label lblCategory
        -Panel pnlCategoryBorder
        -Panel pnlCategoryInput
        -SearchableComboBox cmbCategory
        -Panel pnlReportPreviewHeader
        -Label lblReportPreview
        -Button btnDownloadCSV
        -Panel pnlReportTable
        -DataGridView dgvInventoryReport
        -DataGridViewTextBoxColumn colProductName
        -DataGridViewTextBoxColumn colProductCode
        -DataGridViewTextBoxColumn colBarcode
        -DataGridViewTextBoxColumn colCategory
        -DataGridViewTextBoxColumn colStockQuantity
        -DataGridViewTextBoxColumn colCriticalStock
        -DataGridViewTextBoxColumn colUnitCost
        -DataGridViewTextBoxColumn colStockValue
        -DataGridViewTextBoxColumn colStatus
        +ucClerkReports()
        -UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync() Task
        -RenderReport(IEnumerable~ClerkInventoryItem~ inventory) Void
        -UpdateReportSummary(IReadOnlyList~ClerkInventoryItem~ items) Void
        -CalculateStockValue(Product product) Decimal$
        -QueueHeadingResize(Object sender, EventArgs e) Void
        -ResizeHeading() Void
        -ApplyPageFonts() Void
        -dgvInventoryReport_CellFormatting(Object sender, DataGridViewCellFormattingEventArgs e) Void
        -dgvInventoryReport_CellPainting(Object sender, DataGridViewCellPaintingEventArgs e) Void
        -btnGenerateReport_Click(Object sender, EventArgs e) Void
        -btnDownloadCSV_Click(Object sender, EventArgs e) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__3_0(Object sender, EventArgs args) Void
        -<RenderReport>b__5_0(ClerkInventoryItem item) Boolean
        -<RenderReport>b__5_1(ClerkInventoryItem item) Boolean
    }
    class T52["Product"]
    T102 --> T52 : Product
    T102 ..> T52 : uses
    T103 --> T102 : items
    class T130["RoundedCorners"]
    T103 --> T130 : roundedCorners
    class T134["SearchableComboBox"]
    T103 --> T134 : cmbCategoryFilter
    T103 --> T134 : cmbStockLevelFilter
    T103 ..> T102 : uses
    class External_UserControl["UserControl"]
    T103 --|> External_UserControl
    class T118["IPageLoading"]
    T103 ..|> T118
    T104 --> T130 : roundedCorners
    T104 --> T134 : cmbReportType
    T104 --> T134 : cmbCategory
    T104 ..> T102 : uses
    T104 ..> T52 : uses
    T104 --|> External_UserControl
    T104 ..|> T118
```

ucClerkStockLevels

```mermaid
classDiagram
    class T105["ucClerkStockLevels"]
    class T105 {
        -List~ClerkInventoryItem~ products
        -Int32 headingRowHeight
        -Int32 actionTop
        -IContainer components
        -RoundedCorners roundedCorners
        -Panel pnlHeader
        -FlowLayoutPanel flpBreadcrumb
        -Label lblBreadcrumbHome
        -Label lblBreadcrumbSeparator
        -Label lblBreadcrumbCurrent
        -Panel pnlHeaderDivider
        -Panel pnlStockLevelsContent
        -TableLayoutPanel tlpSections
        -Panel pnlPageHeading
        -Label lblPageTitle
        -Label lblPageDescription
        -FlowLayoutPanel flpStockActions
        -Button btnStockIn
        -Button btnStockOut
        -Button btnAdjustStock
        -TableLayoutPanel tlpInventorySummary
        -Panel pnlActiveProducts
        -Panel pnlActiveProductsSurface
        -Label lblActiveProductsTitle
        -Label lblActiveProductsValue
        -Panel pnlUnitsOnHand
        -Panel pnlUnitsOnHandSurface
        -Label lblUnitsOnHandTitle
        -Label lblUnitsOnHandValue
        -Panel pnlCriticalStock
        -Panel pnlCriticalStockSurface
        -Label lblCriticalStockTitle
        -Label lblCriticalStockValue
        -Panel pnlOutOfStock
        -Panel pnlOutOfStockSurface
        -Label lblOutOfStockTitle
        -Label lblOutOfStockValue
        -Panel pnlFilters
        -TableLayoutPanel tlpFilters
        -Panel pnlSearchContainer
        -TextBox txtSearchProduct
        -Panel pnlCategoryContainer
        -SearchableComboBox cmbCategoryFilter
        -Panel pnlStockContainer
        -SearchableComboBox cmbStockLevelFilter
        -Panel pnlStockTable
        -Panel pnlRecentStockMovements
        -Label lblRecentStockMovements
        -Panel pnlStockMovementsTable
        -DataGridView dgvStockLevels
        -DataGridViewTextBoxColumn colProductName
        -DataGridViewTextBoxColumn colProductCode
        -DataGridViewTextBoxColumn colBarcode
        -DataGridViewTextBoxColumn colCategory
        -DataGridViewTextBoxColumn colSupplier
        -DataGridViewTextBoxColumn colStockQuantity
        -DataGridViewTextBoxColumn colCriticalStock
        -DataGridViewTextBoxColumn colStockStatus
        -DataGridViewButtonColumn colEdit
        -DataGridView dgvStockMovements
        -DataGridViewTextBoxColumn colMovementTime
        -DataGridViewTextBoxColumn colMovementProduct
        -DataGridViewTextBoxColumn colMovementType
        -DataGridViewTextBoxColumn colQuantityChange
        -DataGridViewTextBoxColumn colReasonReference
        -DataGridViewTextBoxColumn colRecordedBy
        +ucClerkStockLevels()
        -UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync() Task
        -QueueHeadingResize(Object sender, EventArgs e) Void
        -ResizeHeading() Void
        -ApplyPageFonts() Void
        -btnAdjustStock_Click(Object sender, EventArgs e) Void
        -LoadStockLevels() Void
        -LoadStockMovements(DataTable movements) Void
        -Reload() Void
        -dgvStockLevels_CellFormatting(Object sender, DataGridViewCellFormattingEventArgs e) Void
        -dgvStockMovements_CellFormatting(Object sender, DataGridViewCellFormattingEventArgs e) Void
        -dgvStockLevels_CellPainting(Object sender, DataGridViewCellPaintingEventArgs e) Void
        -dgvStockMovements_CellPainting(Object sender, DataGridViewCellPaintingEventArgs e) Void
        -btnStockIn_Click(Object sender, EventArgs e) Void
        -btnStockOut_Click(Object sender, EventArgs e) Void
        -SelectedStockItem() ClerkInventoryItem
        -ShowStockMovement(Func~ClerkInventoryItem,Form~ createDialog, String title) Void
        -dgvStockLevels_CellContentClick(Object sender, DataGridViewCellEventArgs e) Void
        -dgvStockMovements_CellContentClick(Object sender, DataGridViewCellEventArgs e) Void
        #Dispose(Boolean disposing) Void
        -InitializeComponent() Void
        -<.ctor>b__3_0(Object sender, EventArgs args) Void
        -<UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync>b__4_0(Object sender, EventArgs args) Void
        -<UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync>b__4_1(Object sender, EventArgs args) Void
        -<UMVC_Canteen_InventorySystem.Utilities.IPageLoading.LoadPageAsync>b__4_2(Object sender, EventArgs args) Void
    }
    class T102["ClerkInventoryItem"]
    T105 --> T102 : products
    class T130["RoundedCorners"]
    T105 --> T130 : roundedCorners
    class T134["SearchableComboBox"]
    T105 --> T134 : cmbCategoryFilter
    T105 --> T134 : cmbStockLevelFilter
    T105 ..> T102 : uses
    class External_UserControl["UserControl"]
    T105 --|> External_UserControl
    class T118["IPageLoading"]
    T105 ..|> T118
```

## UMVC_Canteen_InventorySystem.Utilities

BarcodeHelper, ButtonLoading, CanteenDataGridView, ContentOverflow

```mermaid
classDiagram
    class T112["BarcodeHelper"]
    class T112 {
        <<static>>
        ~Int32 MaxLength$
        ~Normalize(String input) String$
        ~MatchesSearch(Product product, String query) Boolean$
        ~ProductChoice(Product product) String$
        +FindMatches(IEnumerable~Product~ catalog, String input, Boolean includeInactive) IReadOnlyList~Product~$
    }
    class T113["ButtonLoading"]
    class T113 {
        <<static>>
        -Size UnboundedText$
        -TextFormatFlags SingleLine$
        -static initializer()$
        ~RunAsync(Button button, String status, Action work) Task$
        ~RunAsync(Button button, String status, Func~T~ work) Task~T~$
        -PaintStatus(Button button, Graphics graphics, String text, Int32 angle) Void$
    }
    class T114["CanteenDataGridView"]
    class T114 {
        +CanteenDataGridView()
        #OnCellPainting(DataGridViewCellPaintingEventArgs e) Void
    }
    class T115["ContentOverflow"]
    class T115 {
        <<static>>
        ~EnableFor(Control root) Void$
        -AddToolTips(Control control, ToolTip toolTip) Void$
    }
    class T52["Product"]
    T112 ..> T52 : uses
    class External_DataGridView["DataGridView"]
    T114 --|> External_DataGridView
```

CredentialDialog, InventoryInputHint, IPageLoading, Logger

```mermaid
classDiagram
    class T116["CredentialDialog"]
    class T116 {
        -TextBox first
        -TextBox second
        ~String First
        ~String Second
        ~CredentialDialog(String title, String firstLabel, String secondLabel, Boolean firstSecret)
    }
    class T117["InventoryInputHint"]
    class T117 {
        <<static>>
        -SendMessage(IntPtr handle, Int32 message, IntPtr parameter, String text) IntPtr$
        ~SetBarcode(TextBox input) Void$
        ~Set(Control control, String hint, Boolean showWhileFocused) Void$
    }
    class T118["IPageLoading"]
    class T118 {
        <<interface>>
        +LoadPageAsync() Task
    }
    class T119["Logger"]
    class T119 {
        +Logger()
    }
    class External_Form["Form"]
    T116 --|> External_Form
```

PageLayout, PageLoading, Placeholder, PasswordHelper

```mermaid
classDiagram
    class T120["PageLayout"]
    class T120 {
        <<enumeration>>
        Table
        Inventory
        Register
        Dashboard
        Suppliers
    }
    class T121["PageLoading"]
    class T121 {
        <<static>>
        ~Show(Control host, UserControl page, String title, PageLayout layout) Void$
    }
    class T122["Placeholder"]
    class T122 {
        -String title
        -PageLayout layout
        -Timer animation
        -String failure
        -Int32 frame
        ~Placeholder(String title, PageLayout layout)
        ~Fail(String message) Void
        #OnPaint(PaintEventArgs e) Void
        -DrawTable(Graphics g, Brush surface, Brush block, Single x, Int32 y, Single width, Int32 height, Int32 padding) Void
        -Bar(Graphics graphics, Brush brush, Single x, Single y, Single width, Single height) Void$
        #Dispose(Boolean disposing) Void
        -<.ctor>b__5_0(Object sender, EventArgs args) Void
    }
    class T123["PasswordHelper"]
    class T123 {
        <<static>>
        -Int32 Iterations$
        ~IsManagerPin(String value) Boolean$
        ~Hash(String secret) String$
        ~Verify(String secret, String encoded) Boolean$
    }
    T121 ..> T120 : uses
    T122 --> T120 : layout
    T122 ..> T120 : uses
    class External_Control["Control"]
    T122 --|> External_Control
    T122 ..> T121 : nested in
```

Peso, PosSearchStyle, PrintReview, ProductCatalogStyle

```mermaid
classDiagram
    class T124["Peso"]
    class T124 {
        <<static>>
        ~CultureInfo Culture$
        ~Decimal MaxProductPrice$
        ~String Symbol$
        -static initializer()$
        ~IsValidProductPrice(Decimal amount) Boolean$
        ~TryParseProductPrice(String value, ref Decimal amount) Boolean$
        -CreateCulture() CultureInfo$
    }
    class T125["PosSearchStyle"]
    class T125 {
        <<static>>
        +Apply(Panel container, TextBox input, RoundedCorners corners, String hint) Void$
    }
    class T126["PrintReview"]
    class T126 {
        <<static>>
        ~PrintAsync(Button button, PrintDocument document, Func~String~ preparePaper) Task~Boolean~$
        -RenderPages(PrintDocument document) PreviewPageInfo[]$
        -Confirm(IWin32Window owner, String printer, PreviewPageInfo[] pages, String paperNotice) Boolean$
        -DisposePages(PreviewPageInfo[] pages) Void$
    }
    class T127["ProductCatalogStyle"]
    class T127 {
        <<static>>
        ~Color ProductColor$
        ~Color DetailColor$
        ~Color DividerColor$
        ~Font ProductFont$
        ~Font DetailFont$
        ~Font PriceFont$
        -Color SelectedRowColor$
        ~Int32 RowHeight$
        -static initializer()$
        ~ProductTitle(String name, String category) String$
        ~EnableBarcodeCopy(Label cell, Func~String~ getBarcode) Void$
        ~WrapBarcode(Label label, String barcode) Int32$
        ~Apply(DataGridView grid, Panel card, DataGridViewColumn product, DataGridViewColumn category, DataGridViewColumn price, DataGridViewColumn stock) Void$
    }
    class T130["RoundedCorners"]
    T125 ..> T130 : uses
```

ProductUnits, ReceiptPrinter, RoundedCorners, SalesReceiptDocument

```mermaid
classDiagram
    class T128["ProductUnits"]
    class T128 {
        <<static>>
        -KeyValuePair~String,String~[] Choices$
        -static initializer()$
        ~IsValid(String unit) Boolean$
        ~Populate(ComboBox picker) Void$
        ~Select(ComboBox picker, String unit) Void$
        ~Selected(ComboBox picker) String$
        ~FormatStockQuantity(Int64 quantity, String unit) String$
        ~FormatQuantity(Int64 quantity, String unit) String$
    }
    class T129["ReceiptPrinter"]
    class T129 {
        <<static>>
        ~PrintReceiptAsync(Button button, PosSaleReceipt receipt) Task$
        ~ExportGrid(IWin32Window owner, String name, DataGridView grid) Void$
        -Csv(Object value) String$
    }
    class T130["RoundedCorners"]
    class T130 {
        -Dictionary~Control,Int32~ radii
        -HashSet~Control~ cards
        -Color CardBorderColor$
        +RoundedCorners(IContainer container)
        -static initializer()$
        +CanExtend(Object target) Boolean
        +GetCornerRadius(Control control) Int32
        +SetCornerRadius(Control control, Int32 radius) Void
        ~SetCardBorder(Control control, Int32 radius) Void
        -ForgetControl(Object sender, EventArgs e) Void
        ~Outline(RectangleF bounds, Single radius) GraphicsPath$
        -RefreshShape(Object sender, EventArgs e) Void
        -PaintCorners(Object sender, PaintEventArgs e) Void
        #Dispose(Boolean disposing) Void
    }
    class T131["SalesReceiptDocument"]
    class T131 {
        -PosSaleReceipt receipt
        -Int32 nextItem
        -Int32 ReceiptRollWidth$
        -Int32 PaperLengthTolerance$
        -Int32 LogPixelsX$
        -Int32 LogPixelsY$
        -Int32 PhysicalWidth$
        -Int32 PhysicalHeight$
        ~SalesReceiptDocument(PosSaleReceipt receipt)
        -GetDeviceCaps(IntPtr deviceContext, Int32 capability) Int32$
        ~FitPaperToReceipt() Boolean
        -TrySetContinuousPaper(PageSettings settings, Graphics measurement, Int32 width) Boolean
        -MeasurePaperLength(Graphics measurement, Int32 width, Margins margins) Int32
        -DriverAcceptedPaper(PageSettings settings, PaperSize paper) Boolean
        -SetPaper(PageSettings settings, PaperSize paper) Void$
        #OnBeginPrint(PrintEventArgs e) Void
        #OnPrintPage(PrintPageEventArgs e) Void
        -LayoutReceipt(Graphics page, Single printableWidth, Single printableHeight, Boolean draw, ref Int32 nextItem, ref Boolean hasMorePages) Single
        -Money(Decimal amount) String$
        -DrawRule(Graphics page, Pen rule, Single x, Single width, ref Single y, Single gap, Boolean draw) Void$
        -MeasureRow(Graphics page, Font font, String label, String value, Single width, Single labelWidth, Single minimum) Single$
        -DrawRow(Graphics page, Font font, Brush ink, String label, String value, Single x, Single width, Single labelWidth, Single minimum, StringFormat left, StringFormat right, ref Single y, Boolean draw) Void$
    }
    class T51["PosSaleReceipt"]
    T129 ..> T51 : uses
    class External_Component["Component"]
    T130 --|> External_Component
    class External_IExtenderProvider["IExtenderProvider"]
    T130 ..|> External_IExtenderProvider
    T131 --> T51 : receipt
    T131 ..> T51 : uses
    class External_PrintDocument["PrintDocument"]
    T131 --|> External_PrintDocument
```

SalesReportDocument, Line, SearchableComboBox, Choice

```mermaid
classDiagram
    class T132["SalesReportDocument"]
    class T132 {
        -String periodLabel
        -String gross
        -String refunds
        -String net
        -IReadOnlyList~Line~ lines
        -Int32 nextLine
        -Int32 pageNumber
        ~SalesReportDocument(DateTime start, DateTime end, String period, String gross, String refunds, String net, IReadOnlyList~Line~ lines)
        #OnBeginPrint(PrintEventArgs e) Void
        #OnPrintPage(PrintPageEventArgs e) Void
        ~DrawPage(Graphics graphics, RectangleF bounds, Int32 firstLine, Int32 page) Int32
    }
    class T133["Line"]
    class T133 {
        ~String Product
        ~String Units
        ~String Sales
        ~Line(String product, String units, String sales)
    }
    class T134["SearchableComboBox"]
    class T134 {
        -ToolStripDropDown popup
        -ToolStripControlHost host
        -TextBox query
        -ListBox matches
        -Label empty
        -Form owner
        -Int32 LeftButtonDown$
        -Int32 ShowDropDown$
        #Boolean IsSearching
        -Int32 ArrowWidth
        +SearchableComboBox()
        #WndProc(ref Message message) Void
        -ClickedArrow(IntPtr location) Boolean
        #ProcessCmdKey(ref Message message, Keys keyData) Boolean
        #OnKeyPress(KeyPressEventArgs e) Void
        #OnTextUpdate(EventArgs e) Void
        -OpenSearch(String initialText) Void
        -CreateInlineEditor() Void
        -ShowMatches(String search) Void
        -CreatePopup() Void
        -RefreshMatches(String search) Void
        -HandleSearchKey(Object sender, KeyEventArgs e) Void
        -MoveHighlight(Keys key) Void
        #CommitChoice() Boolean
        -OwnerDeactivated(Object sender, EventArgs e) Void
        -System.Windows.Forms.IMessageFilter.PreFilterMessage(ref Message message) Boolean
        #CloseSearch(Boolean restoreFocus) Void
        #OnEnabledChanged(EventArgs e) Void
        #OnVisibleChanged(EventArgs e) Void
        #Dispose(Boolean disposing) Void
        -<CreateInlineEditor>b__18_0(Object sender, EventArgs args) Void
        -<CreatePopup>b__20_0(Object sender, ToolStripDropDownClosedEventArgs args) Void
        -<CreatePopup>b__20_1(Object sender, MouseEventArgs args) Void
    }
    class T135["Choice"]
    class T135 {
        -String label
        ~Int32 Index
        ~Object Item
        ~Choice(Int32 index, Object item, String label)
        +ToString() String
    }
    T132 --> T133 : lines
    T132 ..> T133 : uses
    class External_PrintDocument["PrintDocument"]
    T132 --|> External_PrintDocument
    T133 ..> T132 : nested in
    class External_ComboBox["ComboBox"]
    T134 --|> External_ComboBox
    class External_IMessageFilter["IMessageFilter"]
    T134 ..|> External_IMessageFilter
    T135 ..> T134 : nested in
```

SessionManager, TransactionTableStyle, UiTheme, ValidationHelper

```mermaid
classDiagram
    class T136["SessionManager"]
    class T136 {
        +SessionManager()
    }
    class T137["TransactionTableStyle"]
    class T137 {
        <<static>>
        ~Font BoldText$
        ~Color SelectedRowColor$
        -Font BodyText$
        -Color TextColor$
        -Padding CellPadding$
        ~Int32 CardHeight$
        ~Int32 HeaderHeight$
        ~Int32 RowHeight$
        -static initializer()$
        ~FitScrollableSections(Panel viewport, TableLayoutPanel sections, Int32 minimumGridHeight) Void$
        ~Apply(DataGridView grid, Panel card, Color selectionColor) Void$
    }
    class T138["UiTheme"]
    class T138 {
        <<static>>
        +Color PrimaryDark$
        +Color PrimaryYellow$
        +Color AccentBrown$
        +Color MutedBrown$
        +Color MainBackground$
        +Color InputBackground$
        +Color InputBorder$
        +Color LightSecondaryText$
        -static initializer()$
    }
    class T139["ValidationHelper"]
    class T139 {
        +ValidationHelper()
    }
```

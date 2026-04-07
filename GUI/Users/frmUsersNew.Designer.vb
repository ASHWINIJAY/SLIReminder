Imports Insimbi.Entity.Dbo

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUsersNew
    Inherits DevExpress.XtraBars.Ribbon.RibbonForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUsersNew))
        Me.RibbonControl = New DevExpress.XtraBars.Ribbon.RibbonControl()
        Me.btnSave = New DevExpress.XtraBars.BarButtonItem()
        Me.btnCancel = New DevExpress.XtraBars.BarButtonItem()
        Me.RibbonPage1 = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.RibbonPageGroup1 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.RibbonStatusBar = New DevExpress.XtraBars.Ribbon.RibbonStatusBar()
        Me.DataLayoutControl1 = New DevExpress.XtraDataLayout.DataLayoutControl()
        Me.UserNameTextEdit = New DevExpress.XtraEditors.TextEdit()
        Me.FirstNameTextEdit = New DevExpress.XtraEditors.TextEdit()
        Me.PasswordTextEdit = New DevExpress.XtraEditors.TextEdit()
        Me.EmailTextEdit = New DevExpress.XtraEditors.TextEdit()
        Me.MobileNoTextEdit = New DevExpress.XtraEditors.TextEdit()
        Me.RepAddCustLinksTextEdit = New DevExpress.XtraEditors.TextEdit()
        Me.UserBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.DepartmentTextEdit = New DevExpress.XtraEditors.ComboBoxEdit()
        Me.PasswordConfirmTextEdit = New DevExpress.XtraEditors.TextEdit()
        Me.LastNameTextEdit = New DevExpress.XtraEditors.TextEdit()
        Me.StatusImageComboBoxEdit = New DevExpress.XtraEditors.ImageComboBoxEdit()
        Me.ItemForRepAddCustLinks = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlGroup1 = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.LayoutControlGroup2 = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.LayoutControlGroup5 = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.ItemForUserName = New DevExpress.XtraLayout.LayoutControlItem()
        Me.ItemForStatus = New DevExpress.XtraLayout.LayoutControlItem()
        Me.ItemForDepartment = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlGroup6 = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.ItemForFirstName = New DevExpress.XtraLayout.LayoutControlItem()
        Me.ItemForLastName = New DevExpress.XtraLayout.LayoutControlItem()
        Me.ItemForEmail = New DevExpress.XtraLayout.LayoutControlItem()
        Me.ItemForMobileNo = New DevExpress.XtraLayout.LayoutControlItem()
        Me.LayoutControlGroup7 = New DevExpress.XtraLayout.LayoutControlGroup()
        Me.ItemForPassword = New DevExpress.XtraLayout.LayoutControlItem()
        Me.ItemForPasswordConfirm = New DevExpress.XtraLayout.LayoutControlItem()
        Me.PickStationBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataLayoutControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DataLayoutControl1.SuspendLayout()
        CType(Me.UserNameTextEdit.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.FirstNameTextEdit.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PasswordTextEdit.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EmailTextEdit.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.MobileNoTextEdit.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RepAddCustLinksTextEdit.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UserBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DepartmentTextEdit.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PasswordConfirmTextEdit.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LastNameTextEdit.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.StatusImageComboBoxEdit.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemForRepAddCustLinks, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlGroup1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlGroup2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlGroup5, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemForUserName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemForStatus, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemForDepartment, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlGroup6, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemForFirstName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemForLastName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemForEmail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemForMobileNo, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.LayoutControlGroup7, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemForPassword, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.ItemForPasswordConfirm, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PickStationBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RibbonControl
        '
        Me.RibbonControl.ExpandCollapseItem.Id = 0
        Me.RibbonControl.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.RibbonControl.ExpandCollapseItem, Me.RibbonControl.SearchEditItem, Me.btnSave, Me.btnCancel})
        Me.RibbonControl.Location = New System.Drawing.Point(0, 0)
        Me.RibbonControl.MaxItemId = 3
        Me.RibbonControl.Name = "RibbonControl"
        Me.RibbonControl.Pages.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPage() {Me.RibbonPage1})
        Me.RibbonControl.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.[False]
        Me.RibbonControl.Size = New System.Drawing.Size(508, 200)
        Me.RibbonControl.StatusBar = Me.RibbonStatusBar
        '
        'btnSave
        '
        Me.btnSave.Caption = "Save"
        Me.btnSave.Id = 1
        Me.btnSave.ImageOptions.SvgImage = CType(resources.GetObject("btnSave.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnSave.Name = "btnSave"
        '
        'btnCancel
        '
        Me.btnCancel.Caption = "Close"
        Me.btnCancel.Id = 2
        Me.btnCancel.ImageOptions.SvgImage = CType(resources.GetObject("btnCancel.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnCancel.Name = "btnCancel"
        '
        'RibbonPage1
        '
        Me.RibbonPage1.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.RibbonPageGroup1})
        Me.RibbonPage1.Name = "RibbonPage1"
        Me.RibbonPage1.Text = "New User"
        '
        'RibbonPageGroup1
        '
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnSave)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnCancel)
        Me.RibbonPageGroup1.Name = "RibbonPageGroup1"
        Me.RibbonPageGroup1.Text = "Tools"
        '
        'RibbonStatusBar
        '
        Me.RibbonStatusBar.Location = New System.Drawing.Point(0, 519)
        Me.RibbonStatusBar.Name = "RibbonStatusBar"
        Me.RibbonStatusBar.Ribbon = Me.RibbonControl
        Me.RibbonStatusBar.Size = New System.Drawing.Size(508, 41)
        '
        'DataLayoutControl1
        '
        Me.DataLayoutControl1.Controls.Add(Me.UserNameTextEdit)
        Me.DataLayoutControl1.Controls.Add(Me.FirstNameTextEdit)
        Me.DataLayoutControl1.Controls.Add(Me.PasswordTextEdit)
        Me.DataLayoutControl1.Controls.Add(Me.EmailTextEdit)
        Me.DataLayoutControl1.Controls.Add(Me.MobileNoTextEdit)
        Me.DataLayoutControl1.Controls.Add(Me.RepAddCustLinksTextEdit)
        Me.DataLayoutControl1.Controls.Add(Me.DepartmentTextEdit)
        Me.DataLayoutControl1.Controls.Add(Me.PasswordConfirmTextEdit)
        Me.DataLayoutControl1.Controls.Add(Me.LastNameTextEdit)
        Me.DataLayoutControl1.Controls.Add(Me.StatusImageComboBoxEdit)
        Me.DataLayoutControl1.DataSource = Me.UserBindingSource
        Me.DataLayoutControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.DataLayoutControl1.HiddenItems.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.ItemForRepAddCustLinks})
        Me.DataLayoutControl1.Location = New System.Drawing.Point(0, 200)
        Me.DataLayoutControl1.Name = "DataLayoutControl1"
        Me.DataLayoutControl1.OptionsCustomizationForm.DesignTimeCustomizationFormPositionAndSize = New System.Drawing.Rectangle(943, 314, 650, 400)
        Me.DataLayoutControl1.Root = Me.LayoutControlGroup1
        Me.DataLayoutControl1.Size = New System.Drawing.Size(508, 319)
        Me.DataLayoutControl1.TabIndex = 2
        Me.DataLayoutControl1.Text = "DataLayoutControl1"
        '
        'UserNameTextEdit
        '
        Me.UserNameTextEdit.Location = New System.Drawing.Point(113, -73)
        Me.UserNameTextEdit.MenuManager = Me.RibbonControl
        Me.UserNameTextEdit.Name = "UserNameTextEdit"
        Me.UserNameTextEdit.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.UserNameTextEdit.Size = New System.Drawing.Size(345, 26)
        Me.UserNameTextEdit.StyleController = Me.DataLayoutControl1
        Me.UserNameTextEdit.TabIndex = 4
        '
        'FirstNameTextEdit
        '
        Me.FirstNameTextEdit.Location = New System.Drawing.Point(113, 68)
        Me.FirstNameTextEdit.MenuManager = Me.RibbonControl
        Me.FirstNameTextEdit.Name = "FirstNameTextEdit"
        Me.FirstNameTextEdit.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.FirstNameTextEdit.Size = New System.Drawing.Size(345, 26)
        Me.FirstNameTextEdit.StyleController = Me.DataLayoutControl1
        Me.FirstNameTextEdit.TabIndex = 5
        '
        'PasswordTextEdit
        '
        Me.PasswordTextEdit.Location = New System.Drawing.Point(113, 239)
        Me.PasswordTextEdit.MenuManager = Me.RibbonControl
        Me.PasswordTextEdit.Name = "PasswordTextEdit"
        Me.PasswordTextEdit.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.PasswordTextEdit.Size = New System.Drawing.Size(345, 26)
        Me.PasswordTextEdit.StyleController = Me.DataLayoutControl1
        Me.PasswordTextEdit.TabIndex = 7
        '
        'EmailTextEdit
        '
        Me.EmailTextEdit.Location = New System.Drawing.Point(113, 128)
        Me.EmailTextEdit.MenuManager = Me.RibbonControl
        Me.EmailTextEdit.Name = "EmailTextEdit"
        Me.EmailTextEdit.Size = New System.Drawing.Size(345, 26)
        Me.EmailTextEdit.StyleController = Me.DataLayoutControl1
        Me.EmailTextEdit.TabIndex = 9
        '
        'MobileNoTextEdit
        '
        Me.MobileNoTextEdit.Location = New System.Drawing.Point(113, 158)
        Me.MobileNoTextEdit.MenuManager = Me.RibbonControl
        Me.MobileNoTextEdit.Name = "MobileNoTextEdit"
        Me.MobileNoTextEdit.Size = New System.Drawing.Size(345, 26)
        Me.MobileNoTextEdit.StyleController = Me.DataLayoutControl1
        Me.MobileNoTextEdit.TabIndex = 10
        '
        'RepAddCustLinksTextEdit
        '
        Me.RepAddCustLinksTextEdit.DataBindings.Add(New System.Windows.Forms.Binding("EditValue", Me.UserBindingSource, "RepAddCustLinks", True))
        Me.RepAddCustLinksTextEdit.Location = New System.Drawing.Point(0, 0)
        Me.RepAddCustLinksTextEdit.MenuManager = Me.RibbonControl
        Me.RepAddCustLinksTextEdit.Name = "RepAddCustLinksTextEdit"
        Me.RepAddCustLinksTextEdit.Size = New System.Drawing.Size(0, 26)
        Me.RepAddCustLinksTextEdit.StyleController = Me.DataLayoutControl1
        Me.RepAddCustLinksTextEdit.TabIndex = 14
        '
        'DepartmentTextEdit
        '
        Me.DepartmentTextEdit.Location = New System.Drawing.Point(113, -43)
        Me.DepartmentTextEdit.MenuManager = Me.RibbonControl
        Me.DepartmentTextEdit.Name = "DepartmentTextEdit"
        Me.DepartmentTextEdit.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.DepartmentTextEdit.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.DepartmentTextEdit.Properties.Items.AddRange(New Object() {"ADMIN", "LAB"})
        Me.DepartmentTextEdit.Properties.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.DisableTextEditor
        Me.DepartmentTextEdit.Size = New System.Drawing.Size(345, 26)
        Me.DepartmentTextEdit.StyleController = Me.DataLayoutControl1
        Me.DepartmentTextEdit.TabIndex = 8
        '
        'PasswordConfirmTextEdit
        '
        Me.PasswordConfirmTextEdit.Location = New System.Drawing.Point(113, 269)
        Me.PasswordConfirmTextEdit.MenuManager = Me.RibbonControl
        Me.PasswordConfirmTextEdit.Name = "PasswordConfirmTextEdit"
        Me.PasswordConfirmTextEdit.Properties.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.PasswordConfirmTextEdit.Size = New System.Drawing.Size(345, 26)
        Me.PasswordConfirmTextEdit.StyleController = Me.DataLayoutControl1
        Me.PasswordConfirmTextEdit.TabIndex = 17
        '
        'LastNameTextEdit
        '
        Me.LastNameTextEdit.Location = New System.Drawing.Point(113, 98)
        Me.LastNameTextEdit.MenuManager = Me.RibbonControl
        Me.LastNameTextEdit.Name = "LastNameTextEdit"
        Me.LastNameTextEdit.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.LastNameTextEdit.Size = New System.Drawing.Size(345, 26)
        Me.LastNameTextEdit.StyleController = Me.DataLayoutControl1
        Me.LastNameTextEdit.TabIndex = 18
        '
        'StatusImageComboBoxEdit
        '
        Me.StatusImageComboBoxEdit.Location = New System.Drawing.Point(113, -13)
        Me.StatusImageComboBoxEdit.MenuManager = Me.RibbonControl
        Me.StatusImageComboBoxEdit.Name = "StatusImageComboBoxEdit"
        Me.StatusImageComboBoxEdit.Properties.AllowNullInput = DevExpress.Utils.DefaultBoolean.[True]
        Me.StatusImageComboBoxEdit.Properties.Appearance.Options.UseTextOptions = True
        Me.StatusImageComboBoxEdit.Properties.Appearance.TextOptions.HAlignment = DevExpress.Utils.HorzAlignment.Far
        Me.StatusImageComboBoxEdit.Properties.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.StatusImageComboBoxEdit.Properties.Items.AddRange(New DevExpress.XtraEditors.Controls.ImageComboBoxItem() {New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Active", 1, 1), New DevExpress.XtraEditors.Controls.ImageComboBoxItem("Inactive", 0, 2)})
        Me.StatusImageComboBoxEdit.Properties.UseCtrlScroll = True
        Me.StatusImageComboBoxEdit.Size = New System.Drawing.Size(345, 26)
        Me.StatusImageComboBoxEdit.StyleController = Me.DataLayoutControl1
        Me.StatusImageComboBoxEdit.TabIndex = 21
        '
        'ItemForRepAddCustLinks
        '
        Me.ItemForRepAddCustLinks.Control = Me.RepAddCustLinksTextEdit
        Me.ItemForRepAddCustLinks.CustomizationFormText = "Rep Add Cust Links"
        Me.ItemForRepAddCustLinks.Location = New System.Drawing.Point(0, 0)
        Me.ItemForRepAddCustLinks.Name = "ItemForRepAddCustLinks"
        Me.ItemForRepAddCustLinks.Size = New System.Drawing.Size(0, 0)
        Me.ItemForRepAddCustLinks.Text = "Rep Add Cust Links"
        Me.ItemForRepAddCustLinks.TextSize = New System.Drawing.Size(43, 16)
        '
        'LayoutControlGroup1
        '
        Me.LayoutControlGroup1.CustomizationFormText = "LayoutControlGroup1"
        Me.LayoutControlGroup1.EnableIndentsWithoutBorders = DevExpress.Utils.DefaultBoolean.[True]
        Me.LayoutControlGroup1.GroupBordersVisible = False
        Me.LayoutControlGroup1.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.LayoutControlGroup2})
        Me.LayoutControlGroup1.Name = "Root"
        Me.LayoutControlGroup1.Size = New System.Drawing.Size(482, 443)
        Me.LayoutControlGroup1.TextVisible = False
        '
        'LayoutControlGroup2
        '
        Me.LayoutControlGroup2.AllowDrawBackground = False
        Me.LayoutControlGroup2.CustomizationFormText = "autoGeneratedGroup0"
        Me.LayoutControlGroup2.GroupBordersVisible = False
        Me.LayoutControlGroup2.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.LayoutControlGroup5, Me.LayoutControlGroup6, Me.LayoutControlGroup7})
        Me.LayoutControlGroup2.Location = New System.Drawing.Point(0, 0)
        Me.LayoutControlGroup2.Name = "autoGeneratedGroup0"
        Me.LayoutControlGroup2.Size = New System.Drawing.Size(462, 423)
        '
        'LayoutControlGroup5
        '
        Me.LayoutControlGroup5.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.ItemForUserName, Me.ItemForStatus, Me.ItemForDepartment})
        Me.LayoutControlGroup5.Location = New System.Drawing.Point(0, 0)
        Me.LayoutControlGroup5.Name = "LayoutControlGroup5"
        Me.LayoutControlGroup5.Size = New System.Drawing.Size(462, 141)
        Me.LayoutControlGroup5.Text = "User Account"
        '
        'ItemForUserName
        '
        Me.ItemForUserName.Control = Me.UserNameTextEdit
        Me.ItemForUserName.CustomizationFormText = "User Name"
        Me.ItemForUserName.Location = New System.Drawing.Point(0, 0)
        Me.ItemForUserName.Name = "ItemForUserName"
        Me.ItemForUserName.Size = New System.Drawing.Size(438, 30)
        Me.ItemForUserName.Text = "User Name"
        Me.ItemForUserName.TextSize = New System.Drawing.Size(86, 13)
        '
        'ItemForStatus
        '
        Me.ItemForStatus.Control = Me.StatusImageComboBoxEdit
        Me.ItemForStatus.Location = New System.Drawing.Point(0, 60)
        Me.ItemForStatus.Name = "ItemForStatus"
        Me.ItemForStatus.Size = New System.Drawing.Size(438, 30)
        Me.ItemForStatus.Text = "Status"
        Me.ItemForStatus.TextSize = New System.Drawing.Size(86, 13)
        '
        'ItemForDepartment
        '
        Me.ItemForDepartment.Control = Me.DepartmentTextEdit
        Me.ItemForDepartment.CustomizationFormText = "Department"
        Me.ItemForDepartment.Location = New System.Drawing.Point(0, 30)
        Me.ItemForDepartment.Name = "ItemForDepartment"
        Me.ItemForDepartment.Size = New System.Drawing.Size(438, 30)
        Me.ItemForDepartment.Text = "Roles"
        Me.ItemForDepartment.TextSize = New System.Drawing.Size(86, 13)
        '
        'LayoutControlGroup6
        '
        Me.LayoutControlGroup6.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.ItemForFirstName, Me.ItemForLastName, Me.ItemForEmail, Me.ItemForMobileNo})
        Me.LayoutControlGroup6.Location = New System.Drawing.Point(0, 141)
        Me.LayoutControlGroup6.Name = "LayoutControlGroup6"
        Me.LayoutControlGroup6.Size = New System.Drawing.Size(462, 171)
        Me.LayoutControlGroup6.Text = "User Personal Info"
        '
        'ItemForFirstName
        '
        Me.ItemForFirstName.Control = Me.FirstNameTextEdit
        Me.ItemForFirstName.CustomizationFormText = "First Name"
        Me.ItemForFirstName.Location = New System.Drawing.Point(0, 0)
        Me.ItemForFirstName.Name = "ItemForFirstName"
        Me.ItemForFirstName.Size = New System.Drawing.Size(438, 30)
        Me.ItemForFirstName.Text = "First Name"
        Me.ItemForFirstName.TextSize = New System.Drawing.Size(86, 13)
        '
        'ItemForLastName
        '
        Me.ItemForLastName.Control = Me.LastNameTextEdit
        Me.ItemForLastName.Location = New System.Drawing.Point(0, 30)
        Me.ItemForLastName.Name = "ItemForLastName"
        Me.ItemForLastName.Size = New System.Drawing.Size(438, 30)
        Me.ItemForLastName.Text = "Last Name"
        Me.ItemForLastName.TextSize = New System.Drawing.Size(86, 13)
        '
        'ItemForEmail
        '
        Me.ItemForEmail.Control = Me.EmailTextEdit
        Me.ItemForEmail.CustomizationFormText = "Email"
        Me.ItemForEmail.Location = New System.Drawing.Point(0, 60)
        Me.ItemForEmail.Name = "ItemForEmail"
        Me.ItemForEmail.Size = New System.Drawing.Size(438, 30)
        Me.ItemForEmail.Text = "Email"
        Me.ItemForEmail.TextSize = New System.Drawing.Size(86, 13)
        '
        'ItemForMobileNo
        '
        Me.ItemForMobileNo.Control = Me.MobileNoTextEdit
        Me.ItemForMobileNo.CustomizationFormText = "Mobile No"
        Me.ItemForMobileNo.Location = New System.Drawing.Point(0, 90)
        Me.ItemForMobileNo.Name = "ItemForMobileNo"
        Me.ItemForMobileNo.Size = New System.Drawing.Size(438, 30)
        Me.ItemForMobileNo.Text = "Mobile No"
        Me.ItemForMobileNo.TextSize = New System.Drawing.Size(86, 13)
        '
        'LayoutControlGroup7
        '
        Me.LayoutControlGroup7.Items.AddRange(New DevExpress.XtraLayout.BaseLayoutItem() {Me.ItemForPassword, Me.ItemForPasswordConfirm})
        Me.LayoutControlGroup7.Location = New System.Drawing.Point(0, 312)
        Me.LayoutControlGroup7.Name = "LayoutControlGroup7"
        Me.LayoutControlGroup7.Size = New System.Drawing.Size(462, 111)
        Me.LayoutControlGroup7.Text = "User Password"
        '
        'ItemForPassword
        '
        Me.ItemForPassword.Control = Me.PasswordTextEdit
        Me.ItemForPassword.CustomizationFormText = "Password"
        Me.ItemForPassword.Location = New System.Drawing.Point(0, 0)
        Me.ItemForPassword.Name = "ItemForPassword"
        Me.ItemForPassword.Size = New System.Drawing.Size(438, 30)
        Me.ItemForPassword.Text = "Password"
        Me.ItemForPassword.TextSize = New System.Drawing.Size(86, 13)
        '
        'ItemForPasswordConfirm
        '
        Me.ItemForPasswordConfirm.Control = Me.PasswordConfirmTextEdit
        Me.ItemForPasswordConfirm.Location = New System.Drawing.Point(0, 30)
        Me.ItemForPasswordConfirm.Name = "ItemForPasswordConfirm"
        Me.ItemForPasswordConfirm.Size = New System.Drawing.Size(438, 30)
        Me.ItemForPasswordConfirm.Text = "Password Confirm"
        Me.ItemForPasswordConfirm.TextSize = New System.Drawing.Size(86, 13)
        '
        'frmUsersNew
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(508, 560)
        Me.Controls.Add(Me.DataLayoutControl1)
        Me.Controls.Add(Me.RibbonStatusBar)
        Me.Controls.Add(Me.RibbonControl)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmUsersNew"
        Me.Ribbon = Me.RibbonControl
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.StatusBar = Me.RibbonStatusBar
        Me.Text = "New User"
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataLayoutControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DataLayoutControl1.ResumeLayout(False)
        CType(Me.UserNameTextEdit.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.FirstNameTextEdit.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PasswordTextEdit.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EmailTextEdit.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.MobileNoTextEdit.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RepAddCustLinksTextEdit.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UserBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DepartmentTextEdit.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PasswordConfirmTextEdit.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LastNameTextEdit.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.StatusImageComboBoxEdit.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemForRepAddCustLinks, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlGroup1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlGroup2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlGroup5, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemForUserName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemForStatus, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemForDepartment, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlGroup6, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemForFirstName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemForLastName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemForEmail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemForMobileNo, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.LayoutControlGroup7, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemForPassword, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.ItemForPasswordConfirm, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PickStationBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents RibbonControl As DevExpress.XtraBars.Ribbon.RibbonControl
    Friend WithEvents RibbonPage1 As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents RibbonPageGroup1 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents RibbonStatusBar As DevExpress.XtraBars.Ribbon.RibbonStatusBar
    Friend WithEvents DataLayoutControl1 As DevExpress.XtraDataLayout.DataLayoutControl
    Friend WithEvents UserNameTextEdit As DevExpress.XtraEditors.TextEdit
    Friend WithEvents UserBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents FirstNameTextEdit As DevExpress.XtraEditors.TextEdit
    Friend WithEvents PasswordTextEdit As DevExpress.XtraEditors.TextEdit
    Friend WithEvents EmailTextEdit As DevExpress.XtraEditors.TextEdit
    Friend WithEvents MobileNoTextEdit As DevExpress.XtraEditors.TextEdit
    Friend WithEvents RepAddCustLinksTextEdit As DevExpress.XtraEditors.TextEdit
    Friend WithEvents ItemForRepAddCustLinks As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlGroup1 As DevExpress.XtraLayout.LayoutControlGroup
    Friend WithEvents LayoutControlGroup2 As DevExpress.XtraLayout.LayoutControlGroup
    Friend WithEvents ItemForUserName As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents ItemForFirstName As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents ItemForDepartment As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents ItemForEmail As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents ItemForMobileNo As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents btnSave As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnCancel As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents ItemForPassword As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents DepartmentTextEdit As DevExpress.XtraEditors.ComboBoxEdit
    Friend WithEvents PasswordConfirmTextEdit As DevExpress.XtraEditors.TextEdit
    Friend WithEvents LastNameTextEdit As DevExpress.XtraEditors.TextEdit
    Friend WithEvents StatusImageComboBoxEdit As DevExpress.XtraEditors.ImageComboBoxEdit
    Friend WithEvents LayoutControlGroup5 As DevExpress.XtraLayout.LayoutControlGroup
    Friend WithEvents ItemForStatus As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlGroup6 As DevExpress.XtraLayout.LayoutControlGroup
    Friend WithEvents ItemForLastName As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents LayoutControlGroup7 As DevExpress.XtraLayout.LayoutControlGroup
    Friend WithEvents ItemForPasswordConfirm As DevExpress.XtraLayout.LayoutControlItem
    Friend WithEvents PickStationBindingSource As BindingSource
End Class

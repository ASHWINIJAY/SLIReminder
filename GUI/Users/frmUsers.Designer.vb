


<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmUsers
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmUsers))
        Me.RibbonControl = New DevExpress.XtraBars.Ribbon.RibbonControl()
        Me.btnRefresh = New DevExpress.XtraBars.BarButtonItem()
        Me.btnAddNew = New DevExpress.XtraBars.BarButtonItem()
        Me.btnResetPassword = New DevExpress.XtraBars.BarButtonItem()
        Me.btnEditUser = New DevExpress.XtraBars.BarButtonItem()
        Me.btnActivate = New DevExpress.XtraBars.BarButtonItem()
        Me.btnSelect = New DevExpress.XtraBars.BarButtonItem()
        Me.btnCancel = New DevExpress.XtraBars.BarButtonItem()
        Me.BarStaticItem1 = New DevExpress.XtraBars.BarStaticItem()
        Me.BarStaticItem2 = New DevExpress.XtraBars.BarStaticItem()
        Me.BarStaticItem3 = New DevExpress.XtraBars.BarStaticItem()
        Me.lblUserName = New DevExpress.XtraBars.BarStaticItem()
        Me.lblFirstName = New DevExpress.XtraBars.BarStaticItem()
        Me.lblLastName = New DevExpress.XtraBars.BarStaticItem()
        Me.btnExcelExport = New DevExpress.XtraBars.BarButtonItem()
        Me.btnDeleteUser = New DevExpress.XtraBars.BarButtonItem()
        Me.RibbonPage1 = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.rpgTools = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.RibbonPageGroup1 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.rpgSelect = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.rpgSelectedUser = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.RibbonStatusBar = New DevExpress.XtraBars.Ribbon.RibbonStatusBar()
        Me.GridControl1 = New DevExpress.XtraGrid.GridControl()
        Me.UserBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colUserName = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colFirstName = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colSurname = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDepartment = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colEmail = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colMobileNo = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.repUserStatus = New DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox()
        Me.repUserPicture = New DevExpress.XtraEditors.Repository.RepositoryItemPictureEdit()
        Me.repPickStations = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.PickStationBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.GridColumn1 = New DevExpress.XtraGrid.Columns.GridColumn()
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.UserBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repUserStatus, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repUserPicture, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repPickStations, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.PickStationBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RibbonControl
        '
        Me.RibbonControl.ExpandCollapseItem.Id = 0
        Me.RibbonControl.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.RibbonControl.ExpandCollapseItem, Me.RibbonControl.SearchEditItem, Me.btnRefresh, Me.btnAddNew, Me.btnResetPassword, Me.btnEditUser, Me.btnActivate, Me.btnSelect, Me.btnCancel, Me.BarStaticItem1, Me.BarStaticItem2, Me.BarStaticItem3, Me.lblUserName, Me.lblFirstName, Me.lblLastName, Me.btnExcelExport, Me.btnDeleteUser})
        Me.RibbonControl.Location = New System.Drawing.Point(0, 0)
        Me.RibbonControl.MaxItemId = 16
        Me.RibbonControl.Name = "RibbonControl"
        Me.RibbonControl.Pages.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPage() {Me.RibbonPage1})
        Me.RibbonControl.Size = New System.Drawing.Size(781, 200)
        Me.RibbonControl.StatusBar = Me.RibbonStatusBar
        '
        'btnRefresh
        '
        Me.btnRefresh.Caption = "Refresh"
        Me.btnRefresh.Id = 1
        Me.btnRefresh.ImageOptions.SvgImage = CType(resources.GetObject("btnRefresh.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnRefresh.Name = "btnRefresh"
        '
        'btnAddNew
        '
        Me.btnAddNew.Caption = "New & User"
        Me.btnAddNew.Id = 2
        Me.btnAddNew.ImageOptions.SvgImage = CType(resources.GetObject("btnAddNew.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnAddNew.Name = "btnAddNew"
        '
        'btnResetPassword
        '
        Me.btnResetPassword.Caption = "Reset Password"
        Me.btnResetPassword.Id = 3
        Me.btnResetPassword.ImageOptions.SvgImage = CType(resources.GetObject("btnResetPassword.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnResetPassword.Name = "btnResetPassword"
        Me.btnResetPassword.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btnEditUser
        '
        Me.btnEditUser.Caption = "Edit & User"
        Me.btnEditUser.Id = 4
        Me.btnEditUser.ImageOptions.SvgImage = CType(resources.GetObject("btnEditUser.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnEditUser.Name = "btnEditUser"
        '
        'btnActivate
        '
        Me.btnActivate.Caption = "Activate / Deactivate"
        Me.btnActivate.Id = 5
        Me.btnActivate.ImageOptions.SvgImage = CType(resources.GetObject("btnActivate.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnActivate.Name = "btnActivate"
        Me.btnActivate.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btnSelect
        '
        Me.btnSelect.Caption = "Select"
        Me.btnSelect.Id = 6
        Me.btnSelect.ImageOptions.SvgImage = CType(resources.GetObject("btnSelect.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnSelect.Name = "btnSelect"
        '
        'btnCancel
        '
        Me.btnCancel.Caption = "Cancel"
        Me.btnCancel.Id = 7
        Me.btnCancel.ImageOptions.SvgImage = CType(resources.GetObject("btnCancel.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnCancel.Name = "btnCancel"
        '
        'BarStaticItem1
        '
        Me.BarStaticItem1.Caption = "User Name:"
        Me.BarStaticItem1.Id = 8
        Me.BarStaticItem1.Name = "BarStaticItem1"
        '
        'BarStaticItem2
        '
        Me.BarStaticItem2.Caption = "First Name:"
        Me.BarStaticItem2.Id = 9
        Me.BarStaticItem2.Name = "BarStaticItem2"
        '
        'BarStaticItem3
        '
        Me.BarStaticItem3.Caption = "Last Name:"
        Me.BarStaticItem3.Id = 10
        Me.BarStaticItem3.Name = "BarStaticItem3"
        '
        'lblUserName
        '
        Me.lblUserName.Caption = "USERNAME"
        Me.lblUserName.Id = 11
        Me.lblUserName.Name = "lblUserName"
        '
        'lblFirstName
        '
        Me.lblFirstName.Caption = "FIRSTNAME"
        Me.lblFirstName.Id = 12
        Me.lblFirstName.Name = "lblFirstName"
        '
        'lblLastName
        '
        Me.lblLastName.Caption = "LASTNAME"
        Me.lblLastName.Id = 13
        Me.lblLastName.Name = "lblLastName"
        '
        'btnExcelExport
        '
        Me.btnExcelExport.Caption = "Excel Export"
        Me.btnExcelExport.Id = 14
        Me.btnExcelExport.ImageOptions.SvgImage = CType(resources.GetObject("btnExcelExport.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnExcelExport.Name = "btnExcelExport"
        '
        'btnDeleteUser
        '
        Me.btnDeleteUser.Caption = "Delete User"
        Me.btnDeleteUser.Id = 15
        Me.btnDeleteUser.ImageOptions.SvgImage = Global.SLI.My.Resources.Resources.delete
        Me.btnDeleteUser.Name = "btnDeleteUser"
        '
        'RibbonPage1
        '
        Me.RibbonPage1.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.rpgTools, Me.RibbonPageGroup1, Me.rpgSelect, Me.rpgSelectedUser})
        Me.RibbonPage1.Name = "RibbonPage1"
        Me.RibbonPage1.Text = "Users"
        '
        'rpgTools
        '
        Me.rpgTools.ItemLinks.Add(Me.btnRefresh)
        Me.rpgTools.ItemLinks.Add(Me.btnExcelExport)
        Me.rpgTools.Name = "rpgTools"
        Me.rpgTools.Text = "Tools"
        '
        'RibbonPageGroup1
        '
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnAddNew)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnEditUser)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnActivate)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnResetPassword)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnDeleteUser)
        Me.RibbonPageGroup1.Name = "RibbonPageGroup1"
        Me.RibbonPageGroup1.Text = "User"
        '
        'rpgSelect
        '
        Me.rpgSelect.ItemLinks.Add(Me.btnSelect)
        Me.rpgSelect.ItemLinks.Add(Me.btnCancel)
        Me.rpgSelect.Name = "rpgSelect"
        Me.rpgSelect.Text = "Select"
        '
        'rpgSelectedUser
        '
        Me.rpgSelectedUser.ItemLinks.Add(Me.BarStaticItem1)
        Me.rpgSelectedUser.ItemLinks.Add(Me.BarStaticItem2)
        Me.rpgSelectedUser.ItemLinks.Add(Me.BarStaticItem3)
        Me.rpgSelectedUser.ItemLinks.Add(Me.lblUserName)
        Me.rpgSelectedUser.ItemLinks.Add(Me.lblFirstName)
        Me.rpgSelectedUser.ItemLinks.Add(Me.lblLastName)
        Me.rpgSelectedUser.Name = "rpgSelectedUser"
        Me.rpgSelectedUser.Text = "Selected User"
        '
        'RibbonStatusBar
        '
        Me.RibbonStatusBar.Location = New System.Drawing.Point(0, 524)
        Me.RibbonStatusBar.Name = "RibbonStatusBar"
        Me.RibbonStatusBar.Ribbon = Me.RibbonControl
        Me.RibbonStatusBar.Size = New System.Drawing.Size(781, 41)
        '
        'GridControl1
        '
        Me.GridControl1.DataSource = Me.UserBindingSource
        Me.GridControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridControl1.Location = New System.Drawing.Point(0, 200)
        Me.GridControl1.MainView = Me.GridView1
        Me.GridControl1.MenuManager = Me.RibbonControl
        Me.GridControl1.Name = "GridControl1"
        Me.GridControl1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.repUserPicture, Me.repPickStations, Me.repUserStatus})
        Me.GridControl1.Size = New System.Drawing.Size(781, 324)
        Me.GridControl1.TabIndex = 2
        Me.GridControl1.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView1})
        '
        'UserBindingSource
        '
        Me.UserBindingSource.DataSource = GetType(SLI.User)
        '
        'GridView1
        '
        Me.GridView1.Appearance.HeaderPanel.Options.UseTextOptions = True
        Me.GridView1.Appearance.HeaderPanel.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
        Me.GridView1.ColumnPanelRowHeight = 16
        Me.GridView1.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colUserName, Me.colFirstName, Me.colSurname, Me.colDepartment, Me.colEmail, Me.colMobileNo, Me.GridColumn1})
        Me.GridView1.DetailHeight = 284
        Me.GridView1.GridControl = Me.GridControl1
        Me.GridView1.Name = "GridView1"
        Me.GridView1.OptionsBehavior.Editable = False
        Me.GridView1.OptionsBehavior.ReadOnly = True
        Me.GridView1.OptionsFind.AlwaysVisible = True
        Me.GridView1.OptionsView.ColumnAutoWidth = False
        Me.GridView1.OptionsView.RowAutoHeight = True
        Me.GridView1.OptionsView.ShowAutoFilterRow = True
        Me.GridView1.OptionsView.ShowGroupPanel = False
        '
        'colUserName
        '
        Me.colUserName.FieldName = "Username"
        Me.colUserName.Name = "colUserName"
        Me.colUserName.Visible = True
        Me.colUserName.VisibleIndex = 0
        '
        'colFirstName
        '
        Me.colFirstName.FieldName = "FirstName"
        Me.colFirstName.Name = "colFirstName"
        Me.colFirstName.Visible = True
        Me.colFirstName.VisibleIndex = 1
        '
        'colSurname
        '
        Me.colSurname.FieldName = "Lastname"
        Me.colSurname.Name = "colSurname"
        Me.colSurname.Visible = True
        Me.colSurname.VisibleIndex = 2
        '
        'colDepartment
        '
        Me.colDepartment.FieldName = "Roles"
        Me.colDepartment.Name = "colDepartment"
        Me.colDepartment.Visible = True
        Me.colDepartment.VisibleIndex = 3
        '
        'colEmail
        '
        Me.colEmail.FieldName = "Email"
        Me.colEmail.Name = "colEmail"
        Me.colEmail.Visible = True
        Me.colEmail.VisibleIndex = 4
        '
        'colMobileNo
        '
        Me.colMobileNo.FieldName = "Mobile"
        Me.colMobileNo.Name = "colMobileNo"
        Me.colMobileNo.Visible = True
        Me.colMobileNo.VisibleIndex = 5
        '
        'repUserStatus
        '
        Me.repUserStatus.AutoHeight = False
        Me.repUserStatus.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.repUserStatus.Name = "repUserStatus"
        '
        'repUserPicture
        '
        Me.repUserPicture.Name = "repUserPicture"
        '
        'repPickStations
        '
        Me.repPickStations.AutoHeight = False
        Me.repPickStations.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.repPickStations.Columns.AddRange(New DevExpress.XtraEditors.Controls.LookUpColumnInfo() {New DevExpress.XtraEditors.Controls.LookUpColumnInfo("PickStationID", "Pick Station ID", 92, DevExpress.Utils.FormatType.Numeric, "", True, DevExpress.Utils.HorzAlignment.Far, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.[Default]), New DevExpress.XtraEditors.Controls.LookUpColumnInfo("WorkstationName", "Workstation Name", 98, DevExpress.Utils.FormatType.None, "", True, DevExpress.Utils.HorzAlignment.Near, DevExpress.Data.ColumnSortOrder.None, DevExpress.Utils.DefaultBoolean.[Default])})
        Me.repPickStations.DataSource = Me.PickStationBindingSource
        Me.repPickStations.DisplayMember = "WorkstationName"
        Me.repPickStations.Name = "repPickStations"
        Me.repPickStations.NullText = ""
        Me.repPickStations.ValueMember = "PickStationID"
        '
        'GridColumn1
        '
        Me.GridColumn1.Caption = "Active"
        Me.GridColumn1.FieldName = "Active"
        Me.GridColumn1.MinWidth = 30
        Me.GridColumn1.Name = "GridColumn1"
        Me.GridColumn1.Visible = True
        Me.GridColumn1.VisibleIndex = 6
        Me.GridColumn1.Width = 112
        '
        'frmUsers
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(781, 565)
        Me.Controls.Add(Me.GridControl1)
        Me.Controls.Add(Me.RibbonStatusBar)
        Me.Controls.Add(Me.RibbonControl)
        Me.Name = "frmUsers"
        Me.Ribbon = Me.RibbonControl
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.StatusBar = Me.RibbonStatusBar
        Me.Text = "Users"
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridControl1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.UserBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repUserStatus, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repUserPicture, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repPickStations, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.PickStationBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents RibbonControl As DevExpress.XtraBars.Ribbon.RibbonControl
    Friend WithEvents RibbonPage1 As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents rpgTools As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents RibbonStatusBar As DevExpress.XtraBars.Ribbon.RibbonStatusBar
    Friend WithEvents btnRefresh As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnAddNew As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnResetPassword As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents GridControl1 As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents UserBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents btnEditUser As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnActivate As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents repUserPicture As DevExpress.XtraEditors.Repository.RepositoryItemPictureEdit
    Friend WithEvents repPickStations As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Friend WithEvents PickStationBindingSource As BindingSource
    Friend WithEvents btnSelect As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnCancel As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents rpgSelect As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents BarStaticItem1 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents BarStaticItem2 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents BarStaticItem3 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents lblUserName As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents lblFirstName As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents lblLastName As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents rpgSelectedUser As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents colUserName As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colFirstName As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colSurname As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDepartment As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colEmail As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colMobileNo As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents repUserStatus As DevExpress.XtraEditors.Repository.RepositoryItemImageComboBox
    Friend WithEvents btnExcelExport As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents RibbonPageGroup1 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents btnDeleteUser As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents GridColumn1 As DevExpress.XtraGrid.Columns.GridColumn
End Class

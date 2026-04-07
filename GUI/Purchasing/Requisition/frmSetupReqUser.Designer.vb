

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmSetupReqUser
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmSetupReqUser))
        Me.RibbonControl = New DevExpress.XtraBars.Ribbon.RibbonControl()
        Me.btnNewUser = New DevExpress.XtraBars.BarButtonItem()
        Me.btnRefresh = New DevExpress.XtraBars.BarButtonItem()
        Me.btnSave = New DevExpress.XtraBars.BarButtonItem()
        Me.RibbonPage1 = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.RibbonPageGroup1 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.RibbonStatusBar = New DevExpress.XtraBars.Ribbon.RibbonStatusBar()
        Me.GridControl1 = New DevExpress.XtraGrid.GridControl()
        Me.BindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colReqUserCode = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colUserName = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colReqUserGroup = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDepartment = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colAuthorityLevel = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colMaxLineValue = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNextUser = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colMandatoryChkReqd = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colMaintainReqnFlag = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colEmail = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCanAddReqn = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCanAddReqnDetails = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCanChgReqnDetails = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCanApproveReqn = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCanAuthoriseReqn = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCanCreateOrder = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colMaxApproveValue = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colOnHoldFlag = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colForwardToUser = New DevExpress.XtraGrid.Columns.GridColumn()
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'RibbonControl
        '
        Me.RibbonControl.ExpandCollapseItem.Id = 0
        Me.RibbonControl.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.RibbonControl.ExpandCollapseItem, Me.RibbonControl.SearchEditItem, Me.btnNewUser, Me.btnRefresh, Me.btnSave})
        Me.RibbonControl.Location = New System.Drawing.Point(0, 0)
        Me.RibbonControl.MaxItemId = 4
        Me.RibbonControl.Name = "RibbonControl"
        Me.RibbonControl.Pages.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPage() {Me.RibbonPage1})
        Me.RibbonControl.Size = New System.Drawing.Size(1048, 202)
        Me.RibbonControl.StatusBar = Me.RibbonStatusBar
        '
        'btnNewUser
        '
        Me.btnNewUser.Caption = "New User"
        Me.btnNewUser.Id = 1
        Me.btnNewUser.ImageOptions.SvgImage = CType(resources.GetObject("btnNewUser.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnNewUser.Name = "btnNewUser"
        '
        'btnRefresh
        '
        Me.btnRefresh.Caption = "Refresh"
        Me.btnRefresh.Id = 2
        Me.btnRefresh.ImageOptions.SvgImage = CType(resources.GetObject("btnRefresh.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnRefresh.Name = "btnRefresh"
        '
        'btnSave
        '
        Me.btnSave.Caption = "Save"
        Me.btnSave.Id = 3
        Me.btnSave.ImageOptions.SvgImage = CType(resources.GetObject("btnSave.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnSave.Name = "btnSave"
        '
        'RibbonPage1
        '
        Me.RibbonPage1.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.RibbonPageGroup1})
        Me.RibbonPage1.Name = "RibbonPage1"
        '
        'RibbonPageGroup1
        '
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnRefresh)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnNewUser)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnSave)
        Me.RibbonPageGroup1.Name = "RibbonPageGroup1"
        '
        'RibbonStatusBar
        '
        Me.RibbonStatusBar.Location = New System.Drawing.Point(0, 583)
        Me.RibbonStatusBar.Name = "RibbonStatusBar"
        Me.RibbonStatusBar.Ribbon = Me.RibbonControl
        Me.RibbonStatusBar.Size = New System.Drawing.Size(1048, 31)
        '
        'GridControl1
        '
        Me.GridControl1.DataSource = Me.BindingSource1
        Me.GridControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridControl1.Location = New System.Drawing.Point(0, 202)
        Me.GridControl1.MainView = Me.GridView1
        Me.GridControl1.MenuManager = Me.RibbonControl
        Me.GridControl1.Name = "GridControl1"
        Me.GridControl1.Size = New System.Drawing.Size(1048, 381)
        Me.GridControl1.TabIndex = 2
        Me.GridControl1.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView1})
        '
        'GridView1
        '
        Me.GridView1.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colReqUserCode, Me.colUserName, Me.colReqUserGroup, Me.colDepartment, Me.colAuthorityLevel, Me.colMaxLineValue, Me.colNextUser, Me.colMandatoryChkReqd, Me.colMaintainReqnFlag, Me.colEmail, Me.colCanAddReqn, Me.colCanAddReqnDetails, Me.colCanChgReqnDetails, Me.colCanApproveReqn, Me.colCanAuthoriseReqn, Me.colCanCreateOrder, Me.colMaxApproveValue, Me.colOnHoldFlag, Me.colForwardToUser})
        Me.GridView1.GridControl = Me.GridControl1
        Me.GridView1.Name = "GridView1"
        '
        'colReqUserCode
        '
        Me.colReqUserCode.FieldName = "ReqUserCode"
        Me.colReqUserCode.Name = "colReqUserCode"
        Me.colReqUserCode.Visible = True
        Me.colReqUserCode.VisibleIndex = 0
        '
        'colUserName
        '
        Me.colUserName.FieldName = "UserName"
        Me.colUserName.Name = "colUserName"
        Me.colUserName.Visible = True
        Me.colUserName.VisibleIndex = 1
        '
        'colReqUserGroup
        '
        Me.colReqUserGroup.FieldName = "ReqUserGroup"
        Me.colReqUserGroup.Name = "colReqUserGroup"
        Me.colReqUserGroup.Visible = True
        Me.colReqUserGroup.VisibleIndex = 2
        '
        'colDepartment
        '
        Me.colDepartment.FieldName = "Department"
        Me.colDepartment.Name = "colDepartment"
        Me.colDepartment.Visible = True
        Me.colDepartment.VisibleIndex = 3
        '
        'colAuthorityLevel
        '
        Me.colAuthorityLevel.FieldName = "AuthorityLevel"
        Me.colAuthorityLevel.Name = "colAuthorityLevel"
        Me.colAuthorityLevel.Visible = True
        Me.colAuthorityLevel.VisibleIndex = 4
        '
        'colMaxLineValue
        '
        Me.colMaxLineValue.FieldName = "MaxLineValue"
        Me.colMaxLineValue.Name = "colMaxLineValue"
        Me.colMaxLineValue.Visible = True
        Me.colMaxLineValue.VisibleIndex = 5
        '
        'colNextUser
        '
        Me.colNextUser.FieldName = "NextUser"
        Me.colNextUser.Name = "colNextUser"
        Me.colNextUser.Visible = True
        Me.colNextUser.VisibleIndex = 6
        '
        'colMandatoryChkReqd
        '
        Me.colMandatoryChkReqd.FieldName = "MandatoryChkReqd"
        Me.colMandatoryChkReqd.Name = "colMandatoryChkReqd"
        Me.colMandatoryChkReqd.Visible = True
        Me.colMandatoryChkReqd.VisibleIndex = 7
        '
        'colMaintainReqnFlag
        '
        Me.colMaintainReqnFlag.FieldName = "MaintainReqnFlag"
        Me.colMaintainReqnFlag.Name = "colMaintainReqnFlag"
        Me.colMaintainReqnFlag.Visible = True
        Me.colMaintainReqnFlag.VisibleIndex = 8
        '
        'colEmail
        '
        Me.colEmail.FieldName = "Email"
        Me.colEmail.Name = "colEmail"
        Me.colEmail.Visible = True
        Me.colEmail.VisibleIndex = 9
        '
        'colCanAddReqn
        '
        Me.colCanAddReqn.FieldName = "CanAddReqn"
        Me.colCanAddReqn.Name = "colCanAddReqn"
        Me.colCanAddReqn.Visible = True
        Me.colCanAddReqn.VisibleIndex = 10
        '
        'colCanAddReqnDetails
        '
        Me.colCanAddReqnDetails.FieldName = "CanAddReqnDetails"
        Me.colCanAddReqnDetails.Name = "colCanAddReqnDetails"
        Me.colCanAddReqnDetails.Visible = True
        Me.colCanAddReqnDetails.VisibleIndex = 11
        '
        'colCanChgReqnDetails
        '
        Me.colCanChgReqnDetails.FieldName = "CanChgReqnDetails"
        Me.colCanChgReqnDetails.Name = "colCanChgReqnDetails"
        Me.colCanChgReqnDetails.Visible = True
        Me.colCanChgReqnDetails.VisibleIndex = 12
        '
        'colCanApproveReqn
        '
        Me.colCanApproveReqn.FieldName = "CanApproveReqn"
        Me.colCanApproveReqn.Name = "colCanApproveReqn"
        Me.colCanApproveReqn.Visible = True
        Me.colCanApproveReqn.VisibleIndex = 13
        '
        'colCanAuthoriseReqn
        '
        Me.colCanAuthoriseReqn.FieldName = "CanAuthoriseReqn"
        Me.colCanAuthoriseReqn.Name = "colCanAuthoriseReqn"
        Me.colCanAuthoriseReqn.Visible = True
        Me.colCanAuthoriseReqn.VisibleIndex = 14
        '
        'colCanCreateOrder
        '
        Me.colCanCreateOrder.FieldName = "CanCreateOrder"
        Me.colCanCreateOrder.Name = "colCanCreateOrder"
        Me.colCanCreateOrder.Visible = True
        Me.colCanCreateOrder.VisibleIndex = 15
        '
        'colMaxApproveValue
        '
        Me.colMaxApproveValue.FieldName = "MaxApproveValue"
        Me.colMaxApproveValue.Name = "colMaxApproveValue"
        Me.colMaxApproveValue.Visible = True
        Me.colMaxApproveValue.VisibleIndex = 16
        '
        'colOnHoldFlag
        '
        Me.colOnHoldFlag.FieldName = "OnHoldFlag"
        Me.colOnHoldFlag.Name = "colOnHoldFlag"
        Me.colOnHoldFlag.Visible = True
        Me.colOnHoldFlag.VisibleIndex = 17
        '
        'colForwardToUser
        '
        Me.colForwardToUser.FieldName = "ForwardToUser"
        Me.colForwardToUser.Name = "colForwardToUser"
        Me.colForwardToUser.Visible = True
        Me.colForwardToUser.VisibleIndex = 18
        '
        'frmSetupReqUser
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1048, 614)
        Me.Controls.Add(Me.GridControl1)
        Me.Controls.Add(Me.RibbonStatusBar)
        Me.Controls.Add(Me.RibbonControl)
        Me.Name = "frmSetupReqUser"
        Me.Ribbon = Me.RibbonControl
        Me.StatusBar = Me.RibbonStatusBar
        Me.Text = "Requisition User Setup"
        CType(Me.RibbonControl, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridControl1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents RibbonControl As DevExpress.XtraBars.Ribbon.RibbonControl
    Friend WithEvents RibbonPage1 As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents RibbonPageGroup1 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents RibbonStatusBar As DevExpress.XtraBars.Ribbon.RibbonStatusBar
    Friend WithEvents btnNewUser As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnRefresh As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnSave As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents GridControl1 As DevExpress.XtraGrid.GridControl
    Friend WithEvents BindingSource1 As BindingSource
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents colReqUserCode As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colUserName As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colReqUserGroup As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDepartment As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colAuthorityLevel As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colMaxLineValue As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNextUser As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colMandatoryChkReqd As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colMaintainReqnFlag As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colEmail As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCanAddReqn As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCanAddReqnDetails As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCanChgReqnDetails As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCanApproveReqn As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCanAuthoriseReqn As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCanCreateOrder As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colMaxApproveValue As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colOnHoldFlag As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colForwardToUser As DevExpress.XtraGrid.Columns.GridColumn

End Class

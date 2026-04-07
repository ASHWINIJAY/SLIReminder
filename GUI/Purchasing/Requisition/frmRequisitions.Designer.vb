


<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class frmRequisitions
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim EditorButtonImageOptions1 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim SerializableAppearanceObject1 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject2 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject3 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject4 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim EditorButtonImageOptions2 As DevExpress.XtraEditors.Controls.EditorButtonImageOptions = New DevExpress.XtraEditors.Controls.EditorButtonImageOptions()
        Dim SerializableAppearanceObject5 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject6 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject7 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SerializableAppearanceObject8 As DevExpress.Utils.SerializableAppearanceObject = New DevExpress.Utils.SerializableAppearanceObject()
        Dim SuperToolTip3 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipTitleItem1 As DevExpress.Utils.ToolTipTitleItem = New DevExpress.Utils.ToolTipTitleItem()
        Dim ToolTipItem3 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim ButtonImageOptions1 As DevExpress.XtraEditors.ButtonsPanelControl.ButtonImageOptions = New DevExpress.XtraEditors.ButtonsPanelControl.ButtonImageOptions()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmRequisitions))
        Dim SuperToolTip1 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem1 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Dim ButtonImageOptions2 As DevExpress.XtraEditors.ButtonsPanelControl.ButtonImageOptions = New DevExpress.XtraEditors.ButtonsPanelControl.ButtonImageOptions()
        Dim SuperToolTip2 As DevExpress.Utils.SuperToolTip = New DevExpress.Utils.SuperToolTip()
        Dim ToolTipItem2 As DevExpress.Utils.ToolTipItem = New DevExpress.Utils.ToolTipItem()
        Me.DockManager1 = New DevExpress.XtraBars.Docking.DockManager(Me.components)
        Me.bsReqDetail = New System.Windows.Forms.BindingSource(Me.components)
        Me.DockPanel2 = New DevExpress.XtraBars.Docking.DockPanel()
        Me.ControlContainer1 = New DevExpress.XtraBars.Docking.ControlContainer()
        Me.DockPanel1 = New DevExpress.XtraBars.Docking.DockPanel()
        Me.DockPanel1_Container = New DevExpress.XtraBars.Docking.ControlContainer()
        Me.dpRequisition = New DevExpress.XtraBars.Docking.DockPanel()
        Me.DockPanel2_Container = New DevExpress.XtraBars.Docking.ControlContainer()
        Me.hideContainerLeft = New DevExpress.XtraBars.Docking.AutoHideContainer()
        Me.panelContainer1 = New DevExpress.XtraBars.Docking.DockPanel()
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.GridView3 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colMasterID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colParentID = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colAssemblyQty = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colGrade1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colGauge1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colFinish1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colProductType = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colRouteCode = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colRoute = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colIntDRGNo = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colExtDRGNo = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNote = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colExpectedDelivery = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDropOut = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colFreeIssue = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colBuyOut = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colStock = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colThirdPartyInspection = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colShowOnQuote = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colAssemblyOpUnitCost = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colAssemblyOpTotalCost = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colSubItemUnitPrice = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colSubItemTotalPrice = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colUnitArea = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colUnitWeight = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDXFLocation = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colMaterialPricePerKG = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colItemPricePerKG = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colVaultDXF = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colVaultGEO = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDrawingDone = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDrawingDoneUser = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDrawingDoneTimestamp = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDrawingChecked = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDrawingCheckedUser = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDrawingCheckedTimestamp = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colProgramNumber = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colHeatNumber = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCommonCut = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCommonCutFactor = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colItemWeightIncludingSlugs = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colItemWeightExcludingSlugs = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colItemWeightSlugs = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colItemAreaIncludingSlugs = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colItemAreaExcludingSlugs = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colItemAreaSlugs = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colItemTotalWeightIncluding = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colItemTotalWeightExcluding = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colItemTotalWeightSlugs = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colItemTotalAreaIncluding = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colItemTotalAreaExcluding = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colItemTotalAreaSlugs = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colTopsXMLFilePath = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colGradeConfirm = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colGaugeConfirm = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colRequirementDone = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colRequirementUser = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colRequirementTimestamp = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colJob = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colPDFFilePath = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCustFile = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDXFFile = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colGEOFile = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colPDFFile = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colFinishConfirm = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colVaultDXFFilePath = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colVaultGEOFilePath = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colVaultPDFFilePath = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colInspection = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colQtyShipped = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colQtyToShip = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colQtyInvoiced = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridControl2 = New DevExpress.XtraGrid.GridControl()
        Me.gvReqDetail = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.colRequisition = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colJobno = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colLine = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colOriginator = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colReqnDate = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colType = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.repStockType = New DevExpress.XtraEditors.Repository.RepositoryItemComboBox()
        Me.colDescription = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.repNote = New DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit()
        Me.colQty = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colReqnReason = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colNotes = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colSupplier = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.repSupplier = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit()
        Me.colSupplierName = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.repSupplierName = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.colPurchaseOrder = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colPurchaseOrderLine = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colLineDiscPercent = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colUnitPrice = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.repUnitPrice = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.colTotalPrice = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colApproved = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colApprovedBy = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colApprovedDate = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colAuthorised = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colAuthorisedBy = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colAuthorisedDate = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colRouteTo = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colRouted = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDecline = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDeclineBy = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colDeclineTime = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colOrderUom = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.repOrderUom = New DevExpress.XtraEditors.Repository.RepositoryItemComboBox()
        Me.colCostingMethod = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.repCostingMethod = New DevExpress.XtraEditors.Repository.RepositoryItemComboBox()
        Me.colTaxCode = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.repTaxCodeLkp = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.colStockCode = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.repStockCode = New DevExpress.XtraEditors.Repository.RepositoryItemComboBox()
        Me.colReqnStatus = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colLinkFiles = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.repBtnLinkFiles = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit()
        Me.colCurrency = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colLocalValue = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn1 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn2 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colApproved2 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colStatusName = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colOrderStatus = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.repOrderStatus = New DevExpress.XtraEditors.Repository.RepositoryItemComboBox()
        Me.colReceivedDate = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colExpected = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn3 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn5 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn6 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn7 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.GridColumn4 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.btnAttachPO = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit()
        Me.GridColumn8 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.btnViewPO = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit()
        Me.GridColumn9 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.btnViewQuote = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit()
        Me.colLinkBuyer = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.repBuyerLink = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit()
        Me.GridColumn11 = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.repBuyerView = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit()
        Me.repBtnCompany = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit()
        Me.repLkpBuyers = New DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit()
        Me.imgViewPDF = New DevExpress.XtraEditors.Repository.RepositoryItemImageEdit()
        Me.GridView4 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.repProductClass = New DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit()
        Me.colDepartment = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colSysproProductClass = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colWarehouse = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.BarListItem1 = New DevExpress.XtraBars.BarListItem()
        Me.RibbonPage1 = New DevExpress.XtraBars.Ribbon.RibbonPage()
        Me.RibbonPageGroup5 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.beViewType = New DevExpress.XtraBars.BarEditItem()
        Me.repViewType = New DevExpress.XtraEditors.Repository.RepositoryItemRadioGroup()
        Me.beReqStatus = New DevExpress.XtraBars.BarEditItem()
        Me.repReqStatus = New DevExpress.XtraEditors.Repository.RepositoryItemRadioGroup()
        Me.BarStaticItem9 = New DevExpress.XtraBars.BarStaticItem()
        Me.lblRouted = New DevExpress.XtraBars.BarStaticItem()
        Me.lblApp1 = New DevExpress.XtraBars.BarStaticItem()
        Me.Samantha = New DevExpress.XtraBars.BarButtonItem()
        Me.lblFinalApp = New DevExpress.XtraBars.BarStaticItem()
        Me.lblApproved = New DevExpress.XtraBars.BarStaticItem()
        Me.lblDecline = New DevExpress.XtraBars.BarStaticItem()
        Me.lblCancelled = New DevExpress.XtraBars.BarStaticItem()
        Me.lblPOCreated = New DevExpress.XtraBars.BarStaticItem()
        Me.BarStaticItem10 = New DevExpress.XtraBars.BarStaticItem()
        Me.btnShowAll = New DevExpress.XtraBars.BarButtonItem()
        Me.btnClearFilter = New DevExpress.XtraBars.BarButtonItem()
        Me.RibbonPageGroup6 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.BarStaticItem14 = New DevExpress.XtraBars.BarStaticItem()
        Me.BarStaticItem15 = New DevExpress.XtraBars.BarStaticItem()
        Me.BarStaticItem16 = New DevExpress.XtraBars.BarStaticItem()
        Me.BarStaticItem17 = New DevExpress.XtraBars.BarStaticItem()
        Me.BarStaticItem18 = New DevExpress.XtraBars.BarStaticItem()
        Me.RibbonPageGroup3 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.btnRefresh = New DevExpress.XtraBars.BarButtonItem()
        Me.btnSave = New DevExpress.XtraBars.BarButtonItem()
        Me.btnExport = New DevExpress.XtraBars.BarButtonItem()
        Me.txtSysproComp = New DevExpress.XtraBars.BarStaticItem()
        Me.RibbonPageGroup1 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.btnRequestMaterial = New DevExpress.XtraBars.BarButtonItem()
        Me.btnApprove = New DevExpress.XtraBars.BarButtonItem()
        Me.btnRouteTo = New DevExpress.XtraBars.BarButtonItem()
        Me.btnRouteToAttach = New DevExpress.XtraBars.BarButtonItem()
        Me.btnMail = New DevExpress.XtraBars.BarButtonItem()
        Me.btnAuthorise = New DevExpress.XtraBars.BarButtonItem()
        Me.btnDecline = New DevExpress.XtraBars.BarButtonItem()
        Me.btnEditRequisition = New DevExpress.XtraBars.BarButtonItem()
        Me.btnEditReqLLine = New DevExpress.XtraBars.BarButtonItem()
        Me.btnOnHold = New DevExpress.XtraBars.BarButtonItem()
        Me.btnOffHold = New DevExpress.XtraBars.BarButtonItem()
        Me.btnCancelRequisition = New DevExpress.XtraBars.BarButtonItem()
        Me.btnDeleteLine = New DevExpress.XtraBars.BarButtonItem()
        Me.btnPrintRequisition = New DevExpress.XtraBars.BarButtonItem()
        Me.btnPrintJob = New DevExpress.XtraBars.BarButtonItem()
        Me.btnArchive = New DevExpress.XtraBars.BarButtonItem()
        Me.btnViewArchive = New DevExpress.XtraBars.BarButtonItem()
        Me.btnPOCreate = New DevExpress.XtraBars.BarButtonItem()
        Me.RibbonPageGroup4 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.beGroupBy = New DevExpress.XtraBars.BarEditItem()
        Me.repGroupBy = New DevExpress.XtraEditors.Repository.RepositoryItemRadioGroup()
        Me.btnExpand = New DevExpress.XtraBars.BarButtonItem()
        Me.btnCollapse = New DevExpress.XtraBars.BarButtonItem()
        Me.RibbonPageGroup8 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.btnResetGridLayout = New DevExpress.XtraBars.BarButtonItem()
        Me.BarButtonItem1 = New DevExpress.XtraBars.BarButtonItem()
        Me.RibbonPageGroup2 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.btnAdmin = New DevExpress.XtraBars.BarSubItem()
        Me.btnNewUser = New DevExpress.XtraBars.BarButtonItem()
        Me.BarStaticItem2 = New DevExpress.XtraBars.BarStaticItem()
        Me.BarStaticItem3 = New DevExpress.XtraBars.BarStaticItem()
        Me.BarStaticItem1 = New DevExpress.XtraBars.BarStaticItem()
        Me.lblOrderQty01 = New DevExpress.XtraBars.BarStaticItem()
        Me.lblGrnQty02 = New DevExpress.XtraBars.BarStaticItem()
        Me.BarStaticItem4 = New DevExpress.XtraBars.BarStaticItem()
        Me.BarStaticItem5 = New DevExpress.XtraBars.BarStaticItem()
        Me.btnLineAdd = New DevExpress.XtraBars.BarButtonItem()
        Me.btnRequestCons = New DevExpress.XtraBars.BarButtonItem()
        Me.RibbonControl1 = New DevExpress.XtraBars.Ribbon.RibbonControl()
        Me.RibbonPageCategory1 = New DevExpress.XtraBars.Ribbon.RibbonPageCategory()
        Me.RibbonPageGroup9 = New DevExpress.XtraBars.Ribbon.RibbonPageGroup()
        Me.AlertControl1 = New DevExpress.XtraBars.Alerter.AlertControl(Me.components)
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.XtraOpenFileDialog1 = New DevExpress.XtraEditors.XtraOpenFileDialog(Me.components)
        CType(Me.DockManager1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.bsReqDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.DockPanel2.SuspendLayout()
        Me.DockPanel1.SuspendLayout()
        Me.dpRequisition.SuspendLayout()
        Me.panelContainer1.SuspendLayout()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.gvReqDetail, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repStockType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repNote, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repSupplier, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repSupplierName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repUnitPrice, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repOrderUom, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repCostingMethod, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repTaxCodeLkp, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repStockCode, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repBtnLinkFiles, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repOrderStatus, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnAttachPO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnViewPO, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.btnViewQuote, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repBuyerLink, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repBuyerView, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repBtnCompany, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repLkpBuyers, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.imgViewPDF, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repProductClass, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repViewType, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repReqStatus, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repGroupBy, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.RibbonControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        Me.SuspendLayout()
        '
        'DockManager1
        '
        Me.DockManager1.Form = Me
        Me.DockManager1.TopZIndexControls.AddRange(New String() {"DevExpress.XtraBars.BarDockControl", "DevExpress.XtraBars.StandaloneBarDockControl", "System.Windows.Forms.StatusBar", "DevExpress.XtraBars.Ribbon.RibbonStatusBar", "DevExpress.XtraBars.Ribbon.RibbonControl"})
        '
        'bsReqDetail
        '
        Me.bsReqDetail.DataSource = GetType(SLI.ReqDetail)
        '
        'DockPanel2
        '
        Me.DockPanel2.Controls.Add(Me.ControlContainer1)
        Me.DockPanel2.Dock = DevExpress.XtraBars.Docking.DockingStyle.Fill
        Me.DockPanel2.ID = New System.Guid("77a2774d-5397-49bd-a3cd-560c2f316594")
        Me.DockPanel2.Location = New System.Drawing.Point(4, 23)
        Me.DockPanel2.Name = "DockPanel2"
        Me.DockPanel2.OriginalSize = New System.Drawing.Size(255, 479)
        Me.DockPanel2.Size = New System.Drawing.Size(255, 506)
        Me.DockPanel2.Text = "Requirements"
        '
        'ControlContainer1
        '
        Me.ControlContainer1.Location = New System.Drawing.Point(0, 0)
        Me.ControlContainer1.Name = "ControlContainer1"
        Me.ControlContainer1.Size = New System.Drawing.Size(255, 506)
        Me.ControlContainer1.TabIndex = 0
        '
        'DockPanel1
        '
        Me.DockPanel1.Controls.Add(Me.DockPanel1_Container)
        Me.DockPanel1.Dock = DevExpress.XtraBars.Docking.DockingStyle.Fill
        Me.DockPanel1.FloatVertical = True
        Me.DockPanel1.ID = New System.Guid("309bb3c9-516e-481f-b004-a9930689e1a1")
        Me.DockPanel1.Location = New System.Drawing.Point(4, 23)
        Me.DockPanel1.Name = "DockPanel1"
        Me.DockPanel1.OriginalSize = New System.Drawing.Size(255, 479)
        Me.DockPanel1.Size = New System.Drawing.Size(255, 506)
        Me.DockPanel1.Text = "Purchase Orders"
        '
        'DockPanel1_Container
        '
        Me.DockPanel1_Container.Location = New System.Drawing.Point(0, 0)
        Me.DockPanel1_Container.Name = "DockPanel1_Container"
        Me.DockPanel1_Container.Size = New System.Drawing.Size(255, 506)
        Me.DockPanel1_Container.TabIndex = 0
        '
        'dpRequisition
        '
        Me.dpRequisition.Controls.Add(Me.DockPanel2_Container)
        Me.dpRequisition.Dock = DevExpress.XtraBars.Docking.DockingStyle.Fill
        Me.dpRequisition.ID = New System.Guid("cb56d42f-82b9-4c0c-bcb7-ae1f73b11015")
        Me.dpRequisition.Location = New System.Drawing.Point(4, 23)
        Me.dpRequisition.Name = "dpRequisition"
        Me.dpRequisition.OriginalSize = New System.Drawing.Size(255, 479)
        Me.dpRequisition.Size = New System.Drawing.Size(255, 506)
        Me.dpRequisition.Text = "Requisitions"
        '
        'DockPanel2_Container
        '
        Me.DockPanel2_Container.Location = New System.Drawing.Point(0, 0)
        Me.DockPanel2_Container.Name = "DockPanel2_Container"
        Me.DockPanel2_Container.Size = New System.Drawing.Size(255, 506)
        Me.DockPanel2_Container.TabIndex = 0
        '
        'hideContainerLeft
        '
        Me.hideContainerLeft.BackColor = System.Drawing.Color.FromArgb(CType(CType(235, Byte), Integer), CType(CType(236, Byte), Integer), CType(CType(239, Byte), Integer))
        Me.hideContainerLeft.Dock = System.Windows.Forms.DockStyle.Left
        Me.hideContainerLeft.Location = New System.Drawing.Point(0, 29)
        Me.hideContainerLeft.Name = "hideContainerLeft"
        Me.hideContainerLeft.Size = New System.Drawing.Size(19, 533)
        '
        'panelContainer1
        '
        Me.panelContainer1.ActiveChild = Me.DockPanel2
        Me.panelContainer1.Controls.Add(Me.dpRequisition)
        Me.panelContainer1.Controls.Add(Me.DockPanel1)
        Me.panelContainer1.Controls.Add(Me.DockPanel2)
        Me.panelContainer1.Dock = DevExpress.XtraBars.Docking.DockingStyle.Left
        Me.panelContainer1.FloatVertical = True
        Me.panelContainer1.ID = New System.Guid("70423e59-df8c-47c5-b0f1-6a7f05ec0336")
        Me.panelContainer1.Location = New System.Drawing.Point(0, 0)
        Me.panelContainer1.Name = "panelContainer1"
        Me.panelContainer1.OriginalSize = New System.Drawing.Size(263, 200)
        Me.panelContainer1.SavedDock = DevExpress.XtraBars.Docking.DockingStyle.Left
        Me.panelContainer1.SavedIndex = 0
        Me.panelContainer1.Size = New System.Drawing.Size(263, 533)
        Me.panelContainer1.Tabbed = True
        Me.panelContainer1.Text = "panelContainer1"
        Me.panelContainer1.Visibility = DevExpress.XtraBars.Docking.DockVisibility.AutoHide
        '
        'GridView1
        '
        Me.GridView1.Name = "GridView1"
        '
        'GridView3
        '
        Me.GridView3.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colID, Me.colMasterID, Me.colParentID, Me.colAssemblyQty, Me.colGrade1, Me.colGauge1, Me.colFinish1, Me.colProductType, Me.colRouteCode, Me.colRoute, Me.colIntDRGNo, Me.colExtDRGNo, Me.colNote, Me.colExpectedDelivery, Me.colDropOut, Me.colFreeIssue, Me.colBuyOut, Me.colStock, Me.colThirdPartyInspection, Me.colShowOnQuote, Me.colAssemblyOpUnitCost, Me.colAssemblyOpTotalCost, Me.colSubItemUnitPrice, Me.colSubItemTotalPrice, Me.colUnitArea, Me.colUnitWeight, Me.colDXFLocation, Me.colMaterialPricePerKG, Me.colItemPricePerKG, Me.colVaultDXF, Me.colVaultGEO, Me.colDrawingDone, Me.colDrawingDoneUser, Me.colDrawingDoneTimestamp, Me.colDrawingChecked, Me.colDrawingCheckedUser, Me.colDrawingCheckedTimestamp, Me.colProgramNumber, Me.colHeatNumber, Me.colCommonCut, Me.colCommonCutFactor, Me.colItemWeightIncludingSlugs, Me.colItemWeightExcludingSlugs, Me.colItemWeightSlugs, Me.colItemAreaIncludingSlugs, Me.colItemAreaExcludingSlugs, Me.colItemAreaSlugs, Me.colItemTotalWeightIncluding, Me.colItemTotalWeightExcluding, Me.colItemTotalWeightSlugs, Me.colItemTotalAreaIncluding, Me.colItemTotalAreaExcluding, Me.colItemTotalAreaSlugs, Me.colTopsXMLFilePath, Me.colGradeConfirm, Me.colGaugeConfirm, Me.colRequirementDone, Me.colRequirementUser, Me.colRequirementTimestamp, Me.colJob, Me.colPDFFilePath, Me.colCustFile, Me.colDXFFile, Me.colGEOFile, Me.colPDFFile, Me.colFinishConfirm, Me.colVaultDXFFilePath, Me.colVaultGEOFilePath, Me.colVaultPDFFilePath, Me.colInspection, Me.colQtyShipped, Me.colQtyToShip, Me.colQtyInvoiced})
        Me.GridView3.Name = "GridView3"
        '
        'colID
        '
        Me.colID.FieldName = "ID"
        Me.colID.Name = "colID"
        Me.colID.OptionsColumn.ReadOnly = True
        Me.colID.Visible = True
        Me.colID.VisibleIndex = 9
        '
        'colMasterID
        '
        Me.colMasterID.FieldName = "MasterID"
        Me.colMasterID.Name = "colMasterID"
        Me.colMasterID.Visible = True
        Me.colMasterID.VisibleIndex = 10
        '
        'colParentID
        '
        Me.colParentID.FieldName = "ParentID"
        Me.colParentID.Name = "colParentID"
        Me.colParentID.Visible = True
        Me.colParentID.VisibleIndex = 11
        '
        'colAssemblyQty
        '
        Me.colAssemblyQty.FieldName = "AssemblyQty"
        Me.colAssemblyQty.Name = "colAssemblyQty"
        Me.colAssemblyQty.Visible = True
        Me.colAssemblyQty.VisibleIndex = 12
        '
        'colGrade1
        '
        Me.colGrade1.FieldName = "Grade"
        Me.colGrade1.Name = "colGrade1"
        Me.colGrade1.Visible = True
        Me.colGrade1.VisibleIndex = 13
        '
        'colGauge1
        '
        Me.colGauge1.FieldName = "Gauge"
        Me.colGauge1.Name = "colGauge1"
        Me.colGauge1.Visible = True
        Me.colGauge1.VisibleIndex = 14
        '
        'colFinish1
        '
        Me.colFinish1.FieldName = "Finish"
        Me.colFinish1.Name = "colFinish1"
        Me.colFinish1.Visible = True
        Me.colFinish1.VisibleIndex = 15
        '
        'colProductType
        '
        Me.colProductType.FieldName = "ProductType"
        Me.colProductType.Name = "colProductType"
        Me.colProductType.Visible = True
        Me.colProductType.VisibleIndex = 16
        '
        'colRouteCode
        '
        Me.colRouteCode.FieldName = "RouteCode"
        Me.colRouteCode.Name = "colRouteCode"
        Me.colRouteCode.Visible = True
        Me.colRouteCode.VisibleIndex = 17
        '
        'colRoute
        '
        Me.colRoute.FieldName = "Route"
        Me.colRoute.Name = "colRoute"
        Me.colRoute.Visible = True
        Me.colRoute.VisibleIndex = 20
        '
        'colIntDRGNo
        '
        Me.colIntDRGNo.FieldName = "IntDRGNo"
        Me.colIntDRGNo.Name = "colIntDRGNo"
        Me.colIntDRGNo.Visible = True
        Me.colIntDRGNo.VisibleIndex = 21
        '
        'colExtDRGNo
        '
        Me.colExtDRGNo.FieldName = "ExtDRGNo"
        Me.colExtDRGNo.Name = "colExtDRGNo"
        Me.colExtDRGNo.Visible = True
        Me.colExtDRGNo.VisibleIndex = 22
        '
        'colNote
        '
        Me.colNote.FieldName = "Note"
        Me.colNote.Name = "colNote"
        Me.colNote.Visible = True
        Me.colNote.VisibleIndex = 23
        '
        'colExpectedDelivery
        '
        Me.colExpectedDelivery.FieldName = "ExpectedDelivery"
        Me.colExpectedDelivery.Name = "colExpectedDelivery"
        Me.colExpectedDelivery.Visible = True
        Me.colExpectedDelivery.VisibleIndex = 24
        '
        'colDropOut
        '
        Me.colDropOut.FieldName = "DropOut"
        Me.colDropOut.Name = "colDropOut"
        Me.colDropOut.Visible = True
        Me.colDropOut.VisibleIndex = 25
        '
        'colFreeIssue
        '
        Me.colFreeIssue.FieldName = "FreeIssue"
        Me.colFreeIssue.Name = "colFreeIssue"
        Me.colFreeIssue.Visible = True
        Me.colFreeIssue.VisibleIndex = 26
        '
        'colBuyOut
        '
        Me.colBuyOut.FieldName = "BuyOut"
        Me.colBuyOut.Name = "colBuyOut"
        Me.colBuyOut.Visible = True
        Me.colBuyOut.VisibleIndex = 27
        '
        'colStock
        '
        Me.colStock.FieldName = "Stock"
        Me.colStock.Name = "colStock"
        Me.colStock.Visible = True
        Me.colStock.VisibleIndex = 28
        '
        'colThirdPartyInspection
        '
        Me.colThirdPartyInspection.FieldName = "ThirdPartyInspection"
        Me.colThirdPartyInspection.Name = "colThirdPartyInspection"
        Me.colThirdPartyInspection.Visible = True
        Me.colThirdPartyInspection.VisibleIndex = 29
        '
        'colShowOnQuote
        '
        Me.colShowOnQuote.FieldName = "ShowOnQuote"
        Me.colShowOnQuote.Name = "colShowOnQuote"
        Me.colShowOnQuote.Visible = True
        Me.colShowOnQuote.VisibleIndex = 30
        '
        'colAssemblyOpUnitCost
        '
        Me.colAssemblyOpUnitCost.FieldName = "AssemblyOpUnitCost"
        Me.colAssemblyOpUnitCost.Name = "colAssemblyOpUnitCost"
        Me.colAssemblyOpUnitCost.Visible = True
        Me.colAssemblyOpUnitCost.VisibleIndex = 31
        '
        'colAssemblyOpTotalCost
        '
        Me.colAssemblyOpTotalCost.FieldName = "AssemblyOpTotalCost"
        Me.colAssemblyOpTotalCost.Name = "colAssemblyOpTotalCost"
        Me.colAssemblyOpTotalCost.Visible = True
        Me.colAssemblyOpTotalCost.VisibleIndex = 32
        '
        'colSubItemUnitPrice
        '
        Me.colSubItemUnitPrice.FieldName = "SubItemUnitPrice"
        Me.colSubItemUnitPrice.Name = "colSubItemUnitPrice"
        Me.colSubItemUnitPrice.Visible = True
        Me.colSubItemUnitPrice.VisibleIndex = 33
        '
        'colSubItemTotalPrice
        '
        Me.colSubItemTotalPrice.FieldName = "SubItemTotalPrice"
        Me.colSubItemTotalPrice.Name = "colSubItemTotalPrice"
        Me.colSubItemTotalPrice.Visible = True
        Me.colSubItemTotalPrice.VisibleIndex = 34
        '
        'colUnitArea
        '
        Me.colUnitArea.FieldName = "UnitArea"
        Me.colUnitArea.Name = "colUnitArea"
        Me.colUnitArea.Visible = True
        Me.colUnitArea.VisibleIndex = 35
        '
        'colUnitWeight
        '
        Me.colUnitWeight.FieldName = "UnitWeight"
        Me.colUnitWeight.Name = "colUnitWeight"
        Me.colUnitWeight.Visible = True
        Me.colUnitWeight.VisibleIndex = 36
        '
        'colDXFLocation
        '
        Me.colDXFLocation.FieldName = "DXFLocation"
        Me.colDXFLocation.Name = "colDXFLocation"
        Me.colDXFLocation.Visible = True
        Me.colDXFLocation.VisibleIndex = 37
        '
        'colMaterialPricePerKG
        '
        Me.colMaterialPricePerKG.FieldName = "MaterialPricePerKG"
        Me.colMaterialPricePerKG.Name = "colMaterialPricePerKG"
        Me.colMaterialPricePerKG.Visible = True
        Me.colMaterialPricePerKG.VisibleIndex = 38
        '
        'colItemPricePerKG
        '
        Me.colItemPricePerKG.FieldName = "ItemPricePerKG"
        Me.colItemPricePerKG.Name = "colItemPricePerKG"
        Me.colItemPricePerKG.Visible = True
        Me.colItemPricePerKG.VisibleIndex = 39
        '
        'colVaultDXF
        '
        Me.colVaultDXF.FieldName = "VaultDXF"
        Me.colVaultDXF.Name = "colVaultDXF"
        Me.colVaultDXF.Visible = True
        Me.colVaultDXF.VisibleIndex = 40
        '
        'colVaultGEO
        '
        Me.colVaultGEO.FieldName = "VaultGEO"
        Me.colVaultGEO.Name = "colVaultGEO"
        Me.colVaultGEO.Visible = True
        Me.colVaultGEO.VisibleIndex = 41
        '
        'colDrawingDone
        '
        Me.colDrawingDone.FieldName = "DrawingDone"
        Me.colDrawingDone.Name = "colDrawingDone"
        Me.colDrawingDone.Visible = True
        Me.colDrawingDone.VisibleIndex = 42
        '
        'colDrawingDoneUser
        '
        Me.colDrawingDoneUser.FieldName = "DrawingDoneUser"
        Me.colDrawingDoneUser.Name = "colDrawingDoneUser"
        Me.colDrawingDoneUser.Visible = True
        Me.colDrawingDoneUser.VisibleIndex = 43
        '
        'colDrawingDoneTimestamp
        '
        Me.colDrawingDoneTimestamp.FieldName = "DrawingDoneTimestamp"
        Me.colDrawingDoneTimestamp.Name = "colDrawingDoneTimestamp"
        Me.colDrawingDoneTimestamp.Visible = True
        Me.colDrawingDoneTimestamp.VisibleIndex = 44
        '
        'colDrawingChecked
        '
        Me.colDrawingChecked.FieldName = "DrawingChecked"
        Me.colDrawingChecked.Name = "colDrawingChecked"
        Me.colDrawingChecked.Visible = True
        Me.colDrawingChecked.VisibleIndex = 45
        '
        'colDrawingCheckedUser
        '
        Me.colDrawingCheckedUser.FieldName = "DrawingCheckedUser"
        Me.colDrawingCheckedUser.Name = "colDrawingCheckedUser"
        Me.colDrawingCheckedUser.Visible = True
        Me.colDrawingCheckedUser.VisibleIndex = 46
        '
        'colDrawingCheckedTimestamp
        '
        Me.colDrawingCheckedTimestamp.FieldName = "DrawingCheckedTimestamp"
        Me.colDrawingCheckedTimestamp.Name = "colDrawingCheckedTimestamp"
        Me.colDrawingCheckedTimestamp.Visible = True
        Me.colDrawingCheckedTimestamp.VisibleIndex = 47
        '
        'colProgramNumber
        '
        Me.colProgramNumber.FieldName = "ProgramNumber"
        Me.colProgramNumber.Name = "colProgramNumber"
        Me.colProgramNumber.Visible = True
        Me.colProgramNumber.VisibleIndex = 48
        '
        'colHeatNumber
        '
        Me.colHeatNumber.FieldName = "HeatNumber"
        Me.colHeatNumber.Name = "colHeatNumber"
        Me.colHeatNumber.Visible = True
        Me.colHeatNumber.VisibleIndex = 49
        '
        'colCommonCut
        '
        Me.colCommonCut.FieldName = "CommonCut"
        Me.colCommonCut.Name = "colCommonCut"
        Me.colCommonCut.Visible = True
        Me.colCommonCut.VisibleIndex = 50
        '
        'colCommonCutFactor
        '
        Me.colCommonCutFactor.FieldName = "CommonCutFactor"
        Me.colCommonCutFactor.Name = "colCommonCutFactor"
        Me.colCommonCutFactor.Visible = True
        Me.colCommonCutFactor.VisibleIndex = 51
        '
        'colItemWeightIncludingSlugs
        '
        Me.colItemWeightIncludingSlugs.FieldName = "ItemWeightIncludingSlugs"
        Me.colItemWeightIncludingSlugs.Name = "colItemWeightIncludingSlugs"
        Me.colItemWeightIncludingSlugs.Visible = True
        Me.colItemWeightIncludingSlugs.VisibleIndex = 52
        '
        'colItemWeightExcludingSlugs
        '
        Me.colItemWeightExcludingSlugs.FieldName = "ItemWeightExcludingSlugs"
        Me.colItemWeightExcludingSlugs.Name = "colItemWeightExcludingSlugs"
        Me.colItemWeightExcludingSlugs.Visible = True
        Me.colItemWeightExcludingSlugs.VisibleIndex = 53
        '
        'colItemWeightSlugs
        '
        Me.colItemWeightSlugs.FieldName = "ItemWeightSlugs"
        Me.colItemWeightSlugs.Name = "colItemWeightSlugs"
        Me.colItemWeightSlugs.Visible = True
        Me.colItemWeightSlugs.VisibleIndex = 54
        '
        'colItemAreaIncludingSlugs
        '
        Me.colItemAreaIncludingSlugs.FieldName = "ItemAreaIncludingSlugs"
        Me.colItemAreaIncludingSlugs.Name = "colItemAreaIncludingSlugs"
        Me.colItemAreaIncludingSlugs.Visible = True
        Me.colItemAreaIncludingSlugs.VisibleIndex = 55
        '
        'colItemAreaExcludingSlugs
        '
        Me.colItemAreaExcludingSlugs.FieldName = "ItemAreaExcludingSlugs"
        Me.colItemAreaExcludingSlugs.Name = "colItemAreaExcludingSlugs"
        Me.colItemAreaExcludingSlugs.Visible = True
        Me.colItemAreaExcludingSlugs.VisibleIndex = 56
        '
        'colItemAreaSlugs
        '
        Me.colItemAreaSlugs.FieldName = "ItemAreaSlugs"
        Me.colItemAreaSlugs.Name = "colItemAreaSlugs"
        Me.colItemAreaSlugs.Visible = True
        Me.colItemAreaSlugs.VisibleIndex = 57
        '
        'colItemTotalWeightIncluding
        '
        Me.colItemTotalWeightIncluding.FieldName = "ItemTotalWeightIncluding"
        Me.colItemTotalWeightIncluding.Name = "colItemTotalWeightIncluding"
        Me.colItemTotalWeightIncluding.Visible = True
        Me.colItemTotalWeightIncluding.VisibleIndex = 58
        '
        'colItemTotalWeightExcluding
        '
        Me.colItemTotalWeightExcluding.FieldName = "ItemTotalWeightExcluding"
        Me.colItemTotalWeightExcluding.Name = "colItemTotalWeightExcluding"
        Me.colItemTotalWeightExcluding.Visible = True
        Me.colItemTotalWeightExcluding.VisibleIndex = 59
        '
        'colItemTotalWeightSlugs
        '
        Me.colItemTotalWeightSlugs.FieldName = "ItemTotalWeightSlugs"
        Me.colItemTotalWeightSlugs.Name = "colItemTotalWeightSlugs"
        Me.colItemTotalWeightSlugs.Visible = True
        Me.colItemTotalWeightSlugs.VisibleIndex = 60
        '
        'colItemTotalAreaIncluding
        '
        Me.colItemTotalAreaIncluding.FieldName = "ItemTotalAreaIncluding"
        Me.colItemTotalAreaIncluding.Name = "colItemTotalAreaIncluding"
        Me.colItemTotalAreaIncluding.Visible = True
        Me.colItemTotalAreaIncluding.VisibleIndex = 61
        '
        'colItemTotalAreaExcluding
        '
        Me.colItemTotalAreaExcluding.FieldName = "ItemTotalAreaExcluding"
        Me.colItemTotalAreaExcluding.Name = "colItemTotalAreaExcluding"
        Me.colItemTotalAreaExcluding.Visible = True
        Me.colItemTotalAreaExcluding.VisibleIndex = 62
        '
        'colItemTotalAreaSlugs
        '
        Me.colItemTotalAreaSlugs.FieldName = "ItemTotalAreaSlugs"
        Me.colItemTotalAreaSlugs.Name = "colItemTotalAreaSlugs"
        Me.colItemTotalAreaSlugs.Visible = True
        Me.colItemTotalAreaSlugs.VisibleIndex = 63
        '
        'colTopsXMLFilePath
        '
        Me.colTopsXMLFilePath.FieldName = "TopsXMLFilePath"
        Me.colTopsXMLFilePath.Name = "colTopsXMLFilePath"
        Me.colTopsXMLFilePath.Visible = True
        Me.colTopsXMLFilePath.VisibleIndex = 64
        '
        'colGradeConfirm
        '
        Me.colGradeConfirm.FieldName = "GradeConfirm"
        Me.colGradeConfirm.Name = "colGradeConfirm"
        Me.colGradeConfirm.Visible = True
        Me.colGradeConfirm.VisibleIndex = 65
        '
        'colGaugeConfirm
        '
        Me.colGaugeConfirm.FieldName = "GaugeConfirm"
        Me.colGaugeConfirm.Name = "colGaugeConfirm"
        Me.colGaugeConfirm.Visible = True
        Me.colGaugeConfirm.VisibleIndex = 66
        '
        'colRequirementDone
        '
        Me.colRequirementDone.FieldName = "RequirementDone"
        Me.colRequirementDone.Name = "colRequirementDone"
        Me.colRequirementDone.Visible = True
        Me.colRequirementDone.VisibleIndex = 67
        '
        'colRequirementUser
        '
        Me.colRequirementUser.FieldName = "RequirementUser"
        Me.colRequirementUser.Name = "colRequirementUser"
        Me.colRequirementUser.Visible = True
        Me.colRequirementUser.VisibleIndex = 68
        '
        'colRequirementTimestamp
        '
        Me.colRequirementTimestamp.FieldName = "RequirementTimestamp"
        Me.colRequirementTimestamp.Name = "colRequirementTimestamp"
        Me.colRequirementTimestamp.Visible = True
        Me.colRequirementTimestamp.VisibleIndex = 69
        '
        'colJob
        '
        Me.colJob.FieldName = "Job"
        Me.colJob.Name = "colJob"
        Me.colJob.Visible = True
        Me.colJob.VisibleIndex = 70
        '
        'colPDFFilePath
        '
        Me.colPDFFilePath.FieldName = "PDFFilePath"
        Me.colPDFFilePath.Name = "colPDFFilePath"
        Me.colPDFFilePath.Visible = True
        Me.colPDFFilePath.VisibleIndex = 71
        '
        'colCustFile
        '
        Me.colCustFile.FieldName = "CustFile"
        Me.colCustFile.Name = "colCustFile"
        Me.colCustFile.Visible = True
        Me.colCustFile.VisibleIndex = 72
        '
        'colDXFFile
        '
        Me.colDXFFile.FieldName = "DXFFile"
        Me.colDXFFile.Name = "colDXFFile"
        Me.colDXFFile.Visible = True
        Me.colDXFFile.VisibleIndex = 73
        '
        'colGEOFile
        '
        Me.colGEOFile.FieldName = "GEOFile"
        Me.colGEOFile.Name = "colGEOFile"
        Me.colGEOFile.Visible = True
        Me.colGEOFile.VisibleIndex = 74
        '
        'colPDFFile
        '
        Me.colPDFFile.FieldName = "PDFFile"
        Me.colPDFFile.Name = "colPDFFile"
        Me.colPDFFile.Visible = True
        Me.colPDFFile.VisibleIndex = 75
        '
        'colFinishConfirm
        '
        Me.colFinishConfirm.FieldName = "FinishConfirm"
        Me.colFinishConfirm.Name = "colFinishConfirm"
        Me.colFinishConfirm.Visible = True
        Me.colFinishConfirm.VisibleIndex = 76
        '
        'colVaultDXFFilePath
        '
        Me.colVaultDXFFilePath.FieldName = "VaultDXFFilePath"
        Me.colVaultDXFFilePath.Name = "colVaultDXFFilePath"
        Me.colVaultDXFFilePath.Visible = True
        Me.colVaultDXFFilePath.VisibleIndex = 77
        '
        'colVaultGEOFilePath
        '
        Me.colVaultGEOFilePath.FieldName = "VaultGEOFilePath"
        Me.colVaultGEOFilePath.Name = "colVaultGEOFilePath"
        Me.colVaultGEOFilePath.Visible = True
        Me.colVaultGEOFilePath.VisibleIndex = 78
        '
        'colVaultPDFFilePath
        '
        Me.colVaultPDFFilePath.FieldName = "VaultPDFFilePath"
        Me.colVaultPDFFilePath.Name = "colVaultPDFFilePath"
        Me.colVaultPDFFilePath.Visible = True
        Me.colVaultPDFFilePath.VisibleIndex = 79
        '
        'colInspection
        '
        Me.colInspection.FieldName = "Inspection"
        Me.colInspection.Name = "colInspection"
        Me.colInspection.Visible = True
        Me.colInspection.VisibleIndex = 80
        '
        'colQtyShipped
        '
        Me.colQtyShipped.FieldName = "QtyShipped"
        Me.colQtyShipped.Name = "colQtyShipped"
        Me.colQtyShipped.Visible = True
        Me.colQtyShipped.VisibleIndex = 81
        '
        'colQtyToShip
        '
        Me.colQtyToShip.FieldName = "QtyToShip"
        Me.colQtyToShip.Name = "colQtyToShip"
        Me.colQtyToShip.Visible = True
        Me.colQtyToShip.VisibleIndex = 82
        '
        'colQtyInvoiced
        '
        Me.colQtyInvoiced.FieldName = "QtyInvoiced"
        Me.colQtyInvoiced.Name = "colQtyInvoiced"
        Me.colQtyInvoiced.Visible = True
        Me.colQtyInvoiced.VisibleIndex = 83
        '
        'GridControl2
        '
        Me.GridControl2.DataSource = Me.bsReqDetail
        Me.GridControl2.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridControl2.EmbeddedNavigator.Margin = New System.Windows.Forms.Padding(5)
        Me.GridControl2.Location = New System.Drawing.Point(2, 33)
        Me.GridControl2.MainView = Me.gvReqDetail
        Me.GridControl2.Margin = New System.Windows.Forms.Padding(5)
        Me.GridControl2.Name = "GridControl2"
        Me.GridControl2.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.repUnitPrice, Me.repNote, Me.repSupplier, Me.repOrderUom, Me.repTaxCodeLkp, Me.repBtnCompany, Me.repLkpBuyers, Me.repBtnLinkFiles, Me.repSupplierName, Me.repStockCode, Me.repOrderStatus, Me.repStockType, Me.btnAttachPO, Me.imgViewPDF, Me.btnViewPO, Me.btnViewQuote, Me.repBuyerLink, Me.repBuyerView})
        Me.GridControl2.Size = New System.Drawing.Size(1859, 673)
        Me.GridControl2.TabIndex = 0
        Me.GridControl2.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.gvReqDetail, Me.GridView4})
        '
        'gvReqDetail
        '
        Me.gvReqDetail.Appearance.HeaderPanel.Font = New System.Drawing.Font("Segoe UI", 12.0!)
        Me.gvReqDetail.Appearance.HeaderPanel.Options.UseFont = True
        Me.gvReqDetail.Appearance.Row.Font = New System.Drawing.Font("Arial", 9.0!)
        Me.gvReqDetail.Appearance.Row.Options.UseFont = True
        Me.gvReqDetail.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.colRequisition, Me.colJobno, Me.colLine, Me.colOriginator, Me.colReqnDate, Me.colType, Me.colDescription, Me.colQty, Me.colReqnReason, Me.colNotes, Me.colSupplier, Me.colSupplierName, Me.colPurchaseOrder, Me.colPurchaseOrderLine, Me.colLineDiscPercent, Me.colUnitPrice, Me.colTotalPrice, Me.colApproved, Me.colApprovedBy, Me.colApprovedDate, Me.colAuthorised, Me.colAuthorisedBy, Me.colAuthorisedDate, Me.colRouteTo, Me.colRouted, Me.colDecline, Me.colDeclineBy, Me.colDeclineTime, Me.colOrderUom, Me.colCostingMethod, Me.colTaxCode, Me.colStockCode, Me.colReqnStatus, Me.colLinkFiles, Me.colCurrency, Me.colLocalValue, Me.GridColumn1, Me.GridColumn2, Me.colApproved2, Me.colStatusName, Me.colOrderStatus, Me.colReceivedDate, Me.colExpected, Me.GridColumn3, Me.GridColumn5, Me.GridColumn6, Me.GridColumn7, Me.GridColumn4, Me.GridColumn8, Me.GridColumn9, Me.colLinkBuyer, Me.GridColumn11})
        Me.gvReqDetail.DetailHeight = 524
        Me.gvReqDetail.GridControl = Me.GridControl2
        Me.gvReqDetail.GroupSummary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridGroupSummaryItem(DevExpress.Data.SummaryItemType.None, "Requisition", Nothing, "")})
        Me.gvReqDetail.Name = "gvReqDetail"
        Me.gvReqDetail.OptionsFind.AlwaysVisible = True
        Me.gvReqDetail.OptionsSelection.MultiSelect = True
        Me.gvReqDetail.OptionsSelection.MultiSelectMode = DevExpress.XtraGrid.Views.Grid.GridMultiSelectMode.CheckBoxRowSelect
        Me.gvReqDetail.OptionsSelection.ShowCheckBoxSelectorInGroupRow = DevExpress.Utils.DefaultBoolean.[True]
        Me.gvReqDetail.OptionsView.ColumnAutoWidth = False
        Me.gvReqDetail.OptionsView.RowAutoHeight = True
        Me.gvReqDetail.OptionsView.ShowAutoFilterRow = True
        Me.gvReqDetail.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Never
        Me.gvReqDetail.OptionsView.ShowFooter = True
        Me.gvReqDetail.OptionsView.ShowGroupPanel = False
        Me.gvReqDetail.SortInfo.AddRange(New DevExpress.XtraGrid.Columns.GridColumnSortInfo() {New DevExpress.XtraGrid.Columns.GridColumnSortInfo(Me.colOrderUom, DevExpress.Data.ColumnSortOrder.Ascending)})
        '
        'colRequisition
        '
        Me.colRequisition.Caption = "Req #"
        Me.colRequisition.FieldName = "Requisition"
        Me.colRequisition.MinWidth = 30
        Me.colRequisition.Name = "colRequisition"
        Me.colRequisition.OptionsColumn.ReadOnly = True
        Me.colRequisition.Summary.AddRange(New DevExpress.XtraGrid.GridSummaryItem() {New DevExpress.XtraGrid.GridColumnSummaryItem(DevExpress.Data.SummaryItemType.Count, "Requisition", "{0} records")})
        Me.colRequisition.Visible = True
        Me.colRequisition.VisibleIndex = 2
        Me.colRequisition.Width = 94
        '
        'colJobno
        '
        Me.colJobno.Caption = "Job No"
        Me.colJobno.FieldName = "JobNo"
        Me.colJobno.MinWidth = 30
        Me.colJobno.Name = "colJobno"
        Me.colJobno.Visible = True
        Me.colJobno.VisibleIndex = 1
        Me.colJobno.Width = 68
        '
        'colLine
        '
        Me.colLine.FieldName = "Line"
        Me.colLine.MinWidth = 30
        Me.colLine.Name = "colLine"
        Me.colLine.OptionsColumn.ReadOnly = True
        Me.colLine.Visible = True
        Me.colLine.VisibleIndex = 4
        Me.colLine.Width = 74
        '
        'colOriginator
        '
        Me.colOriginator.FieldName = "Originator"
        Me.colOriginator.MinWidth = 30
        Me.colOriginator.Name = "colOriginator"
        Me.colOriginator.OptionsColumn.ReadOnly = True
        Me.colOriginator.Visible = True
        Me.colOriginator.VisibleIndex = 11
        Me.colOriginator.Width = 114
        '
        'colReqnDate
        '
        Me.colReqnDate.Caption = "Reqn Date"
        Me.colReqnDate.DisplayFormat.FormatString = "dd/MM/yyyy"
        Me.colReqnDate.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.colReqnDate.FieldName = "ReqnDate"
        Me.colReqnDate.MinWidth = 30
        Me.colReqnDate.Name = "colReqnDate"
        Me.colReqnDate.Visible = True
        Me.colReqnDate.VisibleIndex = 3
        Me.colReqnDate.Width = 100
        '
        'colType
        '
        Me.colType.ColumnEdit = Me.repStockType
        Me.colType.FieldName = "Type"
        Me.colType.MinWidth = 30
        Me.colType.Name = "colType"
        Me.colType.Visible = True
        Me.colType.VisibleIndex = 14
        Me.colType.Width = 80
        '
        'repStockType
        '
        Me.repStockType.AutoHeight = False
        Me.repStockType.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.repStockType.Name = "repStockType"
        '
        'colDescription
        '
        Me.colDescription.ColumnEdit = Me.repNote
        Me.colDescription.FieldName = "Description"
        Me.colDescription.MinWidth = 30
        Me.colDescription.Name = "colDescription"
        Me.colDescription.OptionsColumn.FixedWidth = True
        Me.colDescription.Visible = True
        Me.colDescription.VisibleIndex = 16
        Me.colDescription.Width = 139
        '
        'repNote
        '
        Me.repNote.AppearanceReadOnly.BackColor = System.Drawing.Color.LightGray
        Me.repNote.AppearanceReadOnly.BackColor2 = System.Drawing.Color.LightGray
        Me.repNote.AppearanceReadOnly.Options.UseBackColor = True
        Me.repNote.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.repNote.Name = "repNote"
        Me.repNote.ScrollBars = System.Windows.Forms.ScrollBars.None
        '
        'colQty
        '
        Me.colQty.DisplayFormat.FormatString = "{0:n0}"
        Me.colQty.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.colQty.FieldName = "Qty"
        Me.colQty.MinWidth = 30
        Me.colQty.Name = "colQty"
        Me.colQty.Visible = True
        Me.colQty.VisibleIndex = 18
        Me.colQty.Width = 77
        '
        'colReqnReason
        '
        Me.colReqnReason.AppearanceHeader.Options.UseTextOptions = True
        Me.colReqnReason.AppearanceHeader.TextOptions.WordWrap = DevExpress.Utils.WordWrap.Wrap
        Me.colReqnReason.ColumnEdit = Me.repNote
        Me.colReqnReason.FieldName = "ReqnReason"
        Me.colReqnReason.MinWidth = 30
        Me.colReqnReason.Name = "colReqnReason"
        Me.colReqnReason.Visible = True
        Me.colReqnReason.VisibleIndex = 22
        Me.colReqnReason.Width = 116
        '
        'colNotes
        '
        Me.colNotes.Caption = "Line Notes"
        Me.colNotes.ColumnEdit = Me.repNote
        Me.colNotes.FieldName = "Notes"
        Me.colNotes.MinWidth = 30
        Me.colNotes.Name = "colNotes"
        Me.colNotes.OptionsColumn.FixedWidth = True
        Me.colNotes.Visible = True
        Me.colNotes.VisibleIndex = 21
        Me.colNotes.Width = 133
        '
        'colSupplier
        '
        Me.colSupplier.Caption = "SUP"
        Me.colSupplier.ColumnEdit = Me.repSupplier
        Me.colSupplier.FieldName = "Supplier"
        Me.colSupplier.MaxWidth = 80
        Me.colSupplier.MinWidth = 10
        Me.colSupplier.Name = "colSupplier"
        Me.colSupplier.Visible = True
        Me.colSupplier.VisibleIndex = 12
        Me.colSupplier.Width = 78
        '
        'repSupplier
        '
        Me.repSupplier.AutoHeight = False
        Me.repSupplier.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.repSupplier.Name = "repSupplier"
        '
        'colSupplierName
        '
        Me.colSupplierName.ColumnEdit = Me.repSupplierName
        Me.colSupplierName.FieldName = "SupplierName"
        Me.colSupplierName.MinWidth = 30
        Me.colSupplierName.Name = "colSupplierName"
        Me.colSupplierName.OptionsColumn.ReadOnly = True
        Me.colSupplierName.Visible = True
        Me.colSupplierName.VisibleIndex = 13
        Me.colSupplierName.Width = 197
        '
        'repSupplierName
        '
        Me.repSupplierName.AutoHeight = False
        Me.repSupplierName.Name = "repSupplierName"
        '
        'colPurchaseOrder
        '
        Me.colPurchaseOrder.Caption = "PO Number"
        Me.colPurchaseOrder.FieldName = "PurchaseOrder"
        Me.colPurchaseOrder.MinWidth = 30
        Me.colPurchaseOrder.Name = "colPurchaseOrder"
        Me.colPurchaseOrder.OptionsColumn.FixedWidth = True
        Me.colPurchaseOrder.Visible = True
        Me.colPurchaseOrder.VisibleIndex = 5
        Me.colPurchaseOrder.Width = 94
        '
        'colPurchaseOrderLine
        '
        Me.colPurchaseOrderLine.Caption = "Po Line"
        Me.colPurchaseOrderLine.FieldName = "PurchaseOrderLine"
        Me.colPurchaseOrderLine.MinWidth = 30
        Me.colPurchaseOrderLine.Name = "colPurchaseOrderLine"
        Me.colPurchaseOrderLine.Width = 103
        '
        'colLineDiscPercent
        '
        Me.colLineDiscPercent.Caption = "Disc %"
        Me.colLineDiscPercent.FieldName = "LineDiscPercent"
        Me.colLineDiscPercent.MinWidth = 30
        Me.colLineDiscPercent.Name = "colLineDiscPercent"
        Me.colLineDiscPercent.OptionsColumn.FixedWidth = True
        Me.colLineDiscPercent.Width = 128
        '
        'colUnitPrice
        '
        Me.colUnitPrice.ColumnEdit = Me.repUnitPrice
        Me.colUnitPrice.FieldName = "UnitPrice"
        Me.colUnitPrice.MinWidth = 30
        Me.colUnitPrice.Name = "colUnitPrice"
        Me.colUnitPrice.Visible = True
        Me.colUnitPrice.VisibleIndex = 19
        Me.colUnitPrice.Width = 88
        '
        'repUnitPrice
        '
        Me.repUnitPrice.AutoHeight = False
        Me.repUnitPrice.DisplayFormat.FormatString = "{0:n3}"
        Me.repUnitPrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.repUnitPrice.Name = "repUnitPrice"
        '
        'colTotalPrice
        '
        Me.colTotalPrice.DisplayFormat.FormatString = "{0:n3}"
        Me.colTotalPrice.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.colTotalPrice.FieldName = "TotalPrice"
        Me.colTotalPrice.MinWidth = 30
        Me.colTotalPrice.Name = "colTotalPrice"
        Me.colTotalPrice.OptionsColumn.ReadOnly = True
        Me.colTotalPrice.Visible = True
        Me.colTotalPrice.VisibleIndex = 20
        Me.colTotalPrice.Width = 122
        '
        'colApproved
        '
        Me.colApproved.Caption = "Approved1"
        Me.colApproved.FieldName = "Approved"
        Me.colApproved.MinWidth = 30
        Me.colApproved.Name = "colApproved"
        Me.colApproved.OptionsColumn.ReadOnly = True
        Me.colApproved.Visible = True
        Me.colApproved.VisibleIndex = 25
        Me.colApproved.Width = 65
        '
        'colApprovedBy
        '
        Me.colApprovedBy.Caption = "Approved1By"
        Me.colApprovedBy.FieldName = "ApprovedBy"
        Me.colApprovedBy.MinWidth = 30
        Me.colApprovedBy.Name = "colApprovedBy"
        Me.colApprovedBy.OptionsColumn.ReadOnly = True
        Me.colApprovedBy.Visible = True
        Me.colApprovedBy.VisibleIndex = 29
        Me.colApprovedBy.Width = 91
        '
        'colApprovedDate
        '
        Me.colApprovedDate.FieldName = "ApprovedDate"
        Me.colApprovedDate.MinWidth = 30
        Me.colApprovedDate.Name = "colApprovedDate"
        Me.colApprovedDate.OptionsColumn.ReadOnly = True
        Me.colApprovedDate.Width = 113
        '
        'colAuthorised
        '
        Me.colAuthorised.FieldName = "Authorised"
        Me.colAuthorised.MinWidth = 30
        Me.colAuthorised.Name = "colAuthorised"
        Me.colAuthorised.OptionsColumn.ReadOnly = True
        Me.colAuthorised.Width = 158
        '
        'colAuthorisedBy
        '
        Me.colAuthorisedBy.FieldName = "AuthorisedBy"
        Me.colAuthorisedBy.MinWidth = 30
        Me.colAuthorisedBy.Name = "colAuthorisedBy"
        Me.colAuthorisedBy.OptionsColumn.ReadOnly = True
        Me.colAuthorisedBy.Width = 179
        '
        'colAuthorisedDate
        '
        Me.colAuthorisedDate.FieldName = "AuthorisedDate"
        Me.colAuthorisedDate.MinWidth = 30
        Me.colAuthorisedDate.Name = "colAuthorisedDate"
        Me.colAuthorisedDate.OptionsColumn.ReadOnly = True
        Me.colAuthorisedDate.Width = 193
        '
        'colRouteTo
        '
        Me.colRouteTo.Caption = "Holder"
        Me.colRouteTo.FieldName = "RouteTo"
        Me.colRouteTo.MinWidth = 30
        Me.colRouteTo.Name = "colRouteTo"
        Me.colRouteTo.OptionsColumn.ReadOnly = True
        Me.colRouteTo.Width = 145
        '
        'colRouted
        '
        Me.colRouted.Caption = "Routed"
        Me.colRouted.FieldName = "Routed"
        Me.colRouted.MinWidth = 30
        Me.colRouted.Name = "colRouted"
        Me.colRouted.OptionsColumn.ReadOnly = True
        Me.colRouted.Visible = True
        Me.colRouted.VisibleIndex = 24
        Me.colRouted.Width = 71
        '
        'colDecline
        '
        Me.colDecline.Caption = "Decline"
        Me.colDecline.FieldName = "Decline"
        Me.colDecline.MinWidth = 30
        Me.colDecline.Name = "colDecline"
        Me.colDecline.OptionsColumn.ReadOnly = True
        Me.colDecline.Visible = True
        Me.colDecline.VisibleIndex = 27
        Me.colDecline.Width = 71
        '
        'colDeclineBy
        '
        Me.colDeclineBy.FieldName = "DeclineBy"
        Me.colDeclineBy.MinWidth = 30
        Me.colDeclineBy.Name = "colDeclineBy"
        Me.colDeclineBy.OptionsColumn.ReadOnly = True
        Me.colDeclineBy.Visible = True
        Me.colDeclineBy.VisibleIndex = 31
        Me.colDeclineBy.Width = 82
        '
        'colDeclineTime
        '
        Me.colDeclineTime.FieldName = "DeclineTime"
        Me.colDeclineTime.MinWidth = 30
        Me.colDeclineTime.Name = "colDeclineTime"
        Me.colDeclineTime.OptionsColumn.ReadOnly = True
        Me.colDeclineTime.Visible = True
        Me.colDeclineTime.VisibleIndex = 32
        Me.colDeclineTime.Width = 86
        '
        'colOrderUom
        '
        Me.colOrderUom.Caption = "UOM"
        Me.colOrderUom.ColumnEdit = Me.repOrderUom
        Me.colOrderUom.FieldName = "OrderUom"
        Me.colOrderUom.MinWidth = 30
        Me.colOrderUom.Name = "colOrderUom"
        Me.colOrderUom.Visible = True
        Me.colOrderUom.VisibleIndex = 17
        Me.colOrderUom.Width = 91
        '
        'repOrderUom
        '
        Me.repOrderUom.AutoHeight = False
        Me.repOrderUom.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.repOrderUom.Name = "repOrderUom"
        '
        'colCostingMethod
        '
        Me.colCostingMethod.ColumnEdit = Me.repCostingMethod
        Me.colCostingMethod.FieldName = "CostingMethod"
        Me.colCostingMethod.MinWidth = 30
        Me.colCostingMethod.Name = "colCostingMethod"
        Me.colCostingMethod.Width = 210
        '
        'repCostingMethod
        '
        Me.repCostingMethod.AutoHeight = False
        Me.repCostingMethod.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.repCostingMethod.Name = "repCostingMethod"
        '
        'colTaxCode
        '
        Me.colTaxCode.ColumnEdit = Me.repTaxCodeLkp
        Me.colTaxCode.FieldName = "TaxCode"
        Me.colTaxCode.MinWidth = 30
        Me.colTaxCode.Name = "colTaxCode"
        Me.colTaxCode.Width = 137
        '
        'repTaxCodeLkp
        '
        Me.repTaxCodeLkp.AutoHeight = False
        Me.repTaxCodeLkp.BestFitMode = DevExpress.XtraEditors.Controls.BestFitMode.BestFit
        Me.repTaxCodeLkp.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.repTaxCodeLkp.ImmediatePopup = True
        Me.repTaxCodeLkp.Name = "repTaxCodeLkp"
        '
        'colStockCode
        '
        Me.colStockCode.Caption = "STK"
        Me.colStockCode.ColumnEdit = Me.repStockCode
        Me.colStockCode.FieldName = "StockCode"
        Me.colStockCode.MinWidth = 30
        Me.colStockCode.Name = "colStockCode"
        Me.colStockCode.OptionsColumn.ReadOnly = True
        Me.colStockCode.Visible = True
        Me.colStockCode.VisibleIndex = 15
        Me.colStockCode.Width = 91
        '
        'repStockCode
        '
        Me.repStockCode.AutoHeight = False
        Me.repStockCode.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.repStockCode.Name = "repStockCode"
        '
        'colReqnStatus
        '
        Me.colReqnStatus.FieldName = "ReqnStatus"
        Me.colReqnStatus.MinWidth = 30
        Me.colReqnStatus.Name = "colReqnStatus"
        Me.colReqnStatus.Width = 113
        '
        'colLinkFiles
        '
        Me.colLinkFiles.Caption = "Link Files"
        Me.colLinkFiles.ColumnEdit = Me.repBtnLinkFiles
        Me.colLinkFiles.FieldName = "LinkFiles"
        Me.colLinkFiles.MinWidth = 30
        Me.colLinkFiles.Name = "colLinkFiles"
        Me.colLinkFiles.Width = 180
        '
        'repBtnLinkFiles
        '
        Me.repBtnLinkFiles.AutoHeight = False
        Me.repBtnLinkFiles.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.repBtnLinkFiles.Name = "repBtnLinkFiles"
        '
        'colCurrency
        '
        Me.colCurrency.FieldName = "Currency"
        Me.colCurrency.MinWidth = 30
        Me.colCurrency.Name = "colCurrency"
        Me.colCurrency.OptionsColumn.ReadOnly = True
        Me.colCurrency.Width = 127
        '
        'colLocalValue
        '
        Me.colLocalValue.DisplayFormat.FormatString = "{0:n3}"
        Me.colLocalValue.DisplayFormat.FormatType = DevExpress.Utils.FormatType.Numeric
        Me.colLocalValue.FieldName = "LocalValue"
        Me.colLocalValue.MinWidth = 30
        Me.colLocalValue.Name = "colLocalValue"
        Me.colLocalValue.Width = 150
        '
        'GridColumn1
        '
        Me.GridColumn1.Caption = "Holder"
        Me.GridColumn1.FieldName = "Holder"
        Me.GridColumn1.MinWidth = 30
        Me.GridColumn1.Name = "GridColumn1"
        Me.GridColumn1.OptionsColumn.ReadOnly = True
        Me.GridColumn1.Visible = True
        Me.GridColumn1.VisibleIndex = 23
        Me.GridColumn1.Width = 84
        '
        'GridColumn2
        '
        Me.GridColumn2.Caption = "Approved2"
        Me.GridColumn2.FieldName = "Approved2"
        Me.GridColumn2.MinWidth = 30
        Me.GridColumn2.Name = "GridColumn2"
        Me.GridColumn2.Visible = True
        Me.GridColumn2.VisibleIndex = 26
        Me.GridColumn2.Width = 79
        '
        'colApproved2
        '
        Me.colApproved2.Caption = "Approved2"
        Me.colApproved2.FieldName = "Approved2By"
        Me.colApproved2.MinWidth = 30
        Me.colApproved2.Name = "colApproved2"
        Me.colApproved2.Visible = True
        Me.colApproved2.VisibleIndex = 30
        Me.colApproved2.Width = 79
        '
        'colStatusName
        '
        Me.colStatusName.Caption = "Status"
        Me.colStatusName.FieldName = "ReqnStatusDesc"
        Me.colStatusName.MinWidth = 30
        Me.colStatusName.Name = "colStatusName"
        Me.colStatusName.Visible = True
        Me.colStatusName.VisibleIndex = 6
        Me.colStatusName.Width = 105
        '
        'colOrderStatus
        '
        Me.colOrderStatus.Caption = "Order Status"
        Me.colOrderStatus.ColumnEdit = Me.repOrderStatus
        Me.colOrderStatus.FieldName = "ReqnOverallStatus"
        Me.colOrderStatus.MinWidth = 30
        Me.colOrderStatus.Name = "colOrderStatus"
        Me.colOrderStatus.Visible = True
        Me.colOrderStatus.VisibleIndex = 7
        Me.colOrderStatus.Width = 117
        '
        'repOrderStatus
        '
        Me.repOrderStatus.AutoHeight = False
        Me.repOrderStatus.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.repOrderStatus.Name = "repOrderStatus"
        '
        'colReceivedDate
        '
        Me.colReceivedDate.Caption = "Received Date"
        Me.colReceivedDate.FieldName = "ReceivedDate"
        Me.colReceivedDate.MinWidth = 30
        Me.colReceivedDate.Name = "colReceivedDate"
        Me.colReceivedDate.Visible = True
        Me.colReceivedDate.VisibleIndex = 8
        Me.colReceivedDate.Width = 115
        '
        'colExpected
        '
        Me.colExpected.Caption = "ExpectedDeliveryDate"
        Me.colExpected.FieldName = "ExpectedDeliveryDate"
        Me.colExpected.MinWidth = 30
        Me.colExpected.Name = "colExpected"
        Me.colExpected.Visible = True
        Me.colExpected.VisibleIndex = 9
        Me.colExpected.Width = 128
        '
        'GridColumn3
        '
        Me.GridColumn3.Caption = "DueDate"
        Me.GridColumn3.DisplayFormat.FormatString = "dd/MM/yyyy"
        Me.GridColumn3.DisplayFormat.FormatType = DevExpress.Utils.FormatType.DateTime
        Me.GridColumn3.FieldName = "DueDate"
        Me.GridColumn3.MinWidth = 30
        Me.GridColumn3.Name = "GridColumn3"
        Me.GridColumn3.Visible = True
        Me.GridColumn3.VisibleIndex = 10
        Me.GridColumn3.Width = 121
        '
        'GridColumn5
        '
        Me.GridColumn5.Caption = "Cancelled"
        Me.GridColumn5.FieldName = "Canceled"
        Me.GridColumn5.MinWidth = 30
        Me.GridColumn5.Name = "GridColumn5"
        Me.GridColumn5.Visible = True
        Me.GridColumn5.VisibleIndex = 28
        Me.GridColumn5.Width = 66
        '
        'GridColumn6
        '
        Me.GridColumn6.Caption = "Cancelled By"
        Me.GridColumn6.FieldName = "CanceledBy"
        Me.GridColumn6.MinWidth = 30
        Me.GridColumn6.Name = "GridColumn6"
        Me.GridColumn6.Visible = True
        Me.GridColumn6.VisibleIndex = 33
        Me.GridColumn6.Width = 76
        '
        'GridColumn7
        '
        Me.GridColumn7.Caption = "Cancelled DateTime"
        Me.GridColumn7.FieldName = "CanceledDateTime"
        Me.GridColumn7.MinWidth = 30
        Me.GridColumn7.Name = "GridColumn7"
        Me.GridColumn7.Visible = True
        Me.GridColumn7.VisibleIndex = 34
        Me.GridColumn7.Width = 112
        '
        'GridColumn4
        '
        Me.GridColumn4.Caption = "AttachPO"
        Me.GridColumn4.ColumnEdit = Me.btnAttachPO
        Me.GridColumn4.ImageOptions.Image = Global.SLI.My.Resources.Resources.attachment_32x32
        Me.GridColumn4.Name = "GridColumn4"
        Me.GridColumn4.Visible = True
        Me.GridColumn4.VisibleIndex = 38
        Me.GridColumn4.Width = 116
        '
        'btnAttachPO
        '
        Me.btnAttachPO.AutoHeight = False
        EditorButtonImageOptions1.Image = Global.SLI.My.Resources.Resources.attachment_32x32
        Me.btnAttachPO.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis, "", 20, True, True, False, EditorButtonImageOptions1, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject1, SerializableAppearanceObject2, SerializableAppearanceObject3, SerializableAppearanceObject4, "Browse PO", Nothing, Nothing, DevExpress.Utils.ToolTipAnchor.[Default])})
        Me.btnAttachPO.Name = "btnAttachPO"
        Me.btnAttachPO.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor
        '
        'GridColumn8
        '
        Me.GridColumn8.Caption = "View PO"
        Me.GridColumn8.ColumnEdit = Me.btnViewPO
        Me.GridColumn8.FieldName = "PoDocument"
        Me.GridColumn8.ImageOptions.Image = Global.SLI.My.Resources.Resources.attachment_32x32
        Me.GridColumn8.MinWidth = 30
        Me.GridColumn8.Name = "GridColumn8"
        Me.GridColumn8.Visible = True
        Me.GridColumn8.VisibleIndex = 39
        Me.GridColumn8.Width = 114
        '
        'btnViewPO
        '
        Me.btnViewPO.AutoHeight = False
        Me.btnViewPO.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.btnViewPO.Name = "btnViewPO"
        Me.btnViewPO.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor
        '
        'GridColumn9
        '
        Me.GridColumn9.Caption = "View Ori.Quote"
        Me.GridColumn9.ColumnEdit = Me.btnViewQuote
        Me.GridColumn9.FieldName = "QuoteDocument"
        Me.GridColumn9.ImageOptions.Image = Global.SLI.My.Resources.Resources.attachment_32x32
        Me.GridColumn9.MinWidth = 30
        Me.GridColumn9.Name = "GridColumn9"
        Me.GridColumn9.Visible = True
        Me.GridColumn9.VisibleIndex = 37
        Me.GridColumn9.Width = 158
        '
        'btnViewQuote
        '
        Me.btnViewQuote.AutoHeight = False
        Me.btnViewQuote.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.btnViewQuote.Name = "btnViewQuote"
        Me.btnViewQuote.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor
        '
        'colLinkBuyer
        '
        Me.colLinkBuyer.Caption = "Link Buyer Quote"
        Me.colLinkBuyer.ColumnEdit = Me.repBuyerLink
        Me.colLinkBuyer.MinWidth = 30
        Me.colLinkBuyer.Name = "colLinkBuyer"
        Me.colLinkBuyer.Visible = True
        Me.colLinkBuyer.VisibleIndex = 35
        Me.colLinkBuyer.Width = 123
        '
        'repBuyerLink
        '
        Me.repBuyerLink.AutoHeight = False
        Me.repBuyerLink.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.repBuyerLink.Name = "repBuyerLink"
        Me.repBuyerLink.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor
        '
        'GridColumn11
        '
        Me.GridColumn11.Caption = "View Buyer Quote"
        Me.GridColumn11.ColumnEdit = Me.repBuyerView
        Me.GridColumn11.FieldName = "BuyerDocument"
        Me.GridColumn11.MinWidth = 30
        Me.GridColumn11.Name = "GridColumn11"
        Me.GridColumn11.Visible = True
        Me.GridColumn11.VisibleIndex = 36
        Me.GridColumn11.Width = 132
        '
        'repBuyerView
        '
        Me.repBuyerView.AutoHeight = False
        Me.repBuyerView.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton()})
        Me.repBuyerView.Name = "repBuyerView"
        Me.repBuyerView.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor
        '
        'repBtnCompany
        '
        Me.repBtnCompany.AppearanceReadOnly.BackColor = System.Drawing.Color.LightGray
        Me.repBtnCompany.AppearanceReadOnly.BackColor2 = System.Drawing.Color.LightGray
        Me.repBtnCompany.AppearanceReadOnly.Options.UseBackColor = True
        Me.repBtnCompany.AutoHeight = False
        Me.repBtnCompany.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.DropDown)})
        Me.repBtnCompany.Name = "repBtnCompany"
        '
        'repLkpBuyers
        '
        Me.repLkpBuyers.AutoHeight = False
        Me.repLkpBuyers.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.repLkpBuyers.Name = "repLkpBuyers"
        '
        'imgViewPDF
        '
        Me.imgViewPDF.Appearance.Options.UseImage = True
        Me.imgViewPDF.AutoHeight = False
        SerializableAppearanceObject5.Options.UseImage = True
        Me.imgViewPDF.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Ellipsis, "", -1, True, True, False, EditorButtonImageOptions2, New DevExpress.Utils.KeyShortcut(System.Windows.Forms.Keys.None), SerializableAppearanceObject5, SerializableAppearanceObject6, SerializableAppearanceObject7, SerializableAppearanceObject8, "", Nothing, Nothing, DevExpress.Utils.ToolTipAnchor.[Default])})
        Me.imgViewPDF.ButtonsStyle = DevExpress.XtraEditors.Controls.BorderStyles.Simple
        Me.imgViewPDF.Name = "imgViewPDF"
        Me.imgViewPDF.TextEditStyle = DevExpress.XtraEditors.Controls.TextEditStyles.HideTextEditor
        '
        'GridView4
        '
        Me.GridView4.DetailHeight = 524
        Me.GridView4.GridControl = Me.GridControl2
        Me.GridView4.Name = "GridView4"
        '
        'repProductClass
        '
        Me.repProductClass.AutoHeight = False
        Me.repProductClass.Buttons.AddRange(New DevExpress.XtraEditors.Controls.EditorButton() {New DevExpress.XtraEditors.Controls.EditorButton(DevExpress.XtraEditors.Controls.ButtonPredefines.Combo)})
        Me.repProductClass.Name = "repProductClass"
        '
        'colDepartment
        '
        Me.colDepartment.FieldName = "Department"
        Me.colDepartment.MinWidth = 25
        Me.colDepartment.Name = "colDepartment"
        Me.colDepartment.Visible = True
        Me.colDepartment.VisibleIndex = 19
        Me.colDepartment.Width = 149
        '
        'colSysproProductClass
        '
        Me.colSysproProductClass.ColumnEdit = Me.repProductClass
        Me.colSysproProductClass.FieldName = "SysproProductClass"
        Me.colSysproProductClass.MinWidth = 25
        Me.colSysproProductClass.Name = "colSysproProductClass"
        Me.colSysproProductClass.Visible = True
        Me.colSysproProductClass.VisibleIndex = 18
        Me.colSysproProductClass.Width = 226
        '
        'colWarehouse
        '
        Me.colWarehouse.ColumnEdit = Me.repBtnCompany
        Me.colWarehouse.FieldName = "Warehouse"
        Me.colWarehouse.MinWidth = 25
        Me.colWarehouse.Name = "colWarehouse"
        Me.colWarehouse.Visible = True
        Me.colWarehouse.VisibleIndex = 28
        Me.colWarehouse.Width = 135
        '
        'BarListItem1
        '
        Me.BarListItem1.Caption = "BarListItem1"
        Me.BarListItem1.Id = 21
        Me.BarListItem1.Name = "BarListItem1"
        '
        'RibbonPage1
        '
        Me.RibbonPage1.Groups.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageGroup() {Me.RibbonPageGroup5, Me.RibbonPageGroup6, Me.RibbonPageGroup3, Me.RibbonPageGroup1, Me.RibbonPageGroup4, Me.RibbonPageGroup8, Me.RibbonPageGroup2})
        Me.RibbonPage1.Name = "RibbonPage1"
        Me.RibbonPage1.Text = "Requistions"
        '
        'RibbonPageGroup5
        '
        Me.RibbonPageGroup5.ItemLinks.Add(Me.beViewType)
        Me.RibbonPageGroup5.ItemLinks.Add(Me.beReqStatus)
        Me.RibbonPageGroup5.ItemLinks.Add(Me.BarStaticItem9)
        Me.RibbonPageGroup5.ItemLinks.Add(Me.lblRouted)
        Me.RibbonPageGroup5.ItemLinks.Add(Me.lblApp1)
        Me.RibbonPageGroup5.ItemLinks.Add(Me.Samantha)
        Me.RibbonPageGroup5.ItemLinks.Add(Me.lblFinalApp)
        Me.RibbonPageGroup5.ItemLinks.Add(Me.lblApproved)
        Me.RibbonPageGroup5.ItemLinks.Add(Me.lblDecline)
        Me.RibbonPageGroup5.ItemLinks.Add(Me.lblCancelled)
        Me.RibbonPageGroup5.ItemLinks.Add(Me.lblPOCreated)
        Me.RibbonPageGroup5.ItemLinks.Add(Me.BarStaticItem10)
        Me.RibbonPageGroup5.ItemLinks.Add(Me.BarStaticItem10)
        Me.RibbonPageGroup5.ItemLinks.Add(Me.btnShowAll)
        Me.RibbonPageGroup5.ItemLinks.Add(Me.btnClearFilter)
        Me.RibbonPageGroup5.Name = "RibbonPageGroup5"
        Me.RibbonPageGroup5.Text = "View"
        '
        'beViewType
        '
        Me.beViewType.Edit = Me.repViewType
        Me.beViewType.EditHeight = 100
        Me.beViewType.EditValue = CType(0, Short)
        Me.beViewType.EditWidth = 125
        Me.beViewType.Id = 7
        Me.beViewType.Name = "beViewType"
        Me.beViewType.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'repViewType
        '
        Me.repViewType.Columns = 1
        Me.repViewType.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem(CType(0, Short), "Requisitions")})
        Me.repViewType.Name = "repViewType"
        '
        'beReqStatus
        '
        Me.beReqStatus.Edit = Me.repReqStatus
        Me.beReqStatus.EditHeight = 100
        Me.beReqStatus.EditWidth = 200
        Me.beReqStatus.Id = 39
        Me.beReqStatus.Name = "beReqStatus"
        Me.beReqStatus.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'repReqStatus
        '
        Me.repReqStatus.Columns = 2
        Me.repReqStatus.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem("Non", "All", True, "Non"), New DevExpress.XtraEditors.Controls.RadioGroupItem("Created", "Created ", True, "Created"), New DevExpress.XtraEditors.Controls.RadioGroupItem("ByMe", "Created by me", True, "ByMe"), New DevExpress.XtraEditors.Controls.RadioGroupItem("ToMe", "Routed to me", True, "ToMe"), New DevExpress.XtraEditors.Controls.RadioGroupItem("Declined", "Declined", True, "Declined"), New DevExpress.XtraEditors.Controls.RadioGroupItem("Approved", "Approved", True, "Approved"), New DevExpress.XtraEditors.Controls.RadioGroupItem("ToAuthorise", "To Authorise", True, "ToAuthorise"), New DevExpress.XtraEditors.Controls.RadioGroupItem("CreatePO", "Create PO", True, "CreatePO")})
        Me.repReqStatus.Name = "repReqStatus"
        '
        'BarStaticItem9
        '
        Me.BarStaticItem9.Caption = "Created"
        Me.BarStaticItem9.Id = 54
        Me.BarStaticItem9.ImageOptions.Image = CType(resources.GetObject("BarStaticItem9.ImageOptions.Image"), System.Drawing.Image)
        Me.BarStaticItem9.Name = "BarStaticItem9"
        Me.BarStaticItem9.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'lblRouted
        '
        Me.lblRouted.Caption = "Routed"
        Me.lblRouted.Id = 51
        Me.lblRouted.ImageOptions.Image = CType(resources.GetObject("lblRouted.ImageOptions.Image"), System.Drawing.Image)
        Me.lblRouted.Name = "lblRouted"
        Me.lblRouted.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'lblApp1
        '
        Me.lblApp1.Caption = "Approvel 1"
        Me.lblApp1.Id = 64
        Me.lblApp1.ImageOptions.Image = CType(resources.GetObject("lblApp1.ImageOptions.Image"), System.Drawing.Image)
        Me.lblApp1.Name = "lblApp1"
        Me.lblApp1.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'Samantha
        '
        Me.Samantha.Caption = "Samantha"
        Me.Samantha.Id = 66
        Me.Samantha.ImageOptions.Image = CType(resources.GetObject("Samantha.ImageOptions.Image"), System.Drawing.Image)
        Me.Samantha.Name = "Samantha"
        '
        'lblFinalApp
        '
        Me.lblFinalApp.Caption = "Final Approval"
        Me.lblFinalApp.Id = 52
        Me.lblFinalApp.ImageOptions.Image = Global.SLI.My.Resources.Resources.dot_green
        Me.lblFinalApp.Name = "lblFinalApp"
        Me.lblFinalApp.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'lblApproved
        '
        Me.lblApproved.Caption = "Closed But PO Not Entered"
        Me.lblApproved.Id = 50
        Me.lblApproved.ImageOptions.Image = Global.SLI.My.Resources.Resources.dot_blue
        Me.lblApproved.Name = "lblApproved"
        Me.lblApproved.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'lblDecline
        '
        Me.lblDecline.Caption = "Declined"
        Me.lblDecline.Id = 65
        Me.lblDecline.ImageOptions.Image = Global.SLI.My.Resources.Resources.dot_red
        Me.lblDecline.Name = "lblDecline"
        Me.lblDecline.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'lblCancelled
        '
        Me.lblCancelled.Caption = "Cancelled"
        Me.lblCancelled.Id = 67
        Me.lblCancelled.ImageOptions.Image = CType(resources.GetObject("lblCancelled.ImageOptions.Image"), System.Drawing.Image)
        Me.lblCancelled.Name = "lblCancelled"
        Me.lblCancelled.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'lblPOCreated
        '
        Me.lblPOCreated.Caption = "PO Created"
        Me.lblPOCreated.Id = 79
        Me.lblPOCreated.ImageOptions.Image = CType(resources.GetObject("lblPOCreated.ImageOptions.Image"), System.Drawing.Image)
        Me.lblPOCreated.Name = "lblPOCreated"
        Me.lblPOCreated.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'BarStaticItem10
        '
        Me.BarStaticItem10.Id = 56
        Me.BarStaticItem10.Name = "BarStaticItem10"
        '
        'btnShowAll
        '
        Me.btnShowAll.Caption = "Show All"
        Me.btnShowAll.Id = 74
        Me.btnShowAll.ImageOptions.SvgImage = Global.SLI.My.Resources.Resources.tasks
        Me.btnShowAll.Name = "btnShowAll"
        '
        'btnClearFilter
        '
        Me.btnClearFilter.Caption = "Clear Filter"
        Me.btnClearFilter.Id = 75
        Me.btnClearFilter.ImageOptions.SvgImage = Global.SLI.My.Resources.Resources.clearfilter
        Me.btnClearFilter.Name = "btnClearFilter"
        '
        'RibbonPageGroup6
        '
        Me.RibbonPageGroup6.ItemLinks.Add(Me.BarStaticItem14)
        Me.RibbonPageGroup6.ItemLinks.Add(Me.BarStaticItem15)
        Me.RibbonPageGroup6.ItemLinks.Add(Me.BarStaticItem16)
        Me.RibbonPageGroup6.ItemLinks.Add(Me.BarStaticItem17)
        Me.RibbonPageGroup6.ItemLinks.Add(Me.BarStaticItem18)
        Me.RibbonPageGroup6.ItemsLayout = DevExpress.XtraBars.Ribbon.RibbonPageGroupItemsLayout.ThreeRows
        Me.RibbonPageGroup6.Name = "RibbonPageGroup6"
        Me.RibbonPageGroup6.Text = "Status"
        '
        'BarStaticItem14
        '
        Me.BarStaticItem14.Caption = "Ordered"
        Me.BarStaticItem14.Id = 68
        Me.BarStaticItem14.ImageOptions.Image = CType(resources.GetObject("BarStaticItem14.ImageOptions.Image"), System.Drawing.Image)
        Me.BarStaticItem14.Name = "BarStaticItem14"
        Me.BarStaticItem14.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'BarStaticItem15
        '
        Me.BarStaticItem15.Caption = "Expected Delivery Date"
        Me.BarStaticItem15.Id = 69
        Me.BarStaticItem15.ImageOptions.Image = CType(resources.GetObject("BarStaticItem15.ImageOptions.Image"), System.Drawing.Image)
        Me.BarStaticItem15.Name = "BarStaticItem15"
        Me.BarStaticItem15.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'BarStaticItem16
        '
        Me.BarStaticItem16.Caption = "Date Received"
        Me.BarStaticItem16.Id = 70
        Me.BarStaticItem16.ImageOptions.Image = CType(resources.GetObject("BarStaticItem16.ImageOptions.Image"), System.Drawing.Image)
        Me.BarStaticItem16.Name = "BarStaticItem16"
        Me.BarStaticItem16.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'BarStaticItem17
        '
        Me.BarStaticItem17.Caption = "Delayed"
        Me.BarStaticItem17.Id = 71
        Me.BarStaticItem17.ImageOptions.Image = CType(resources.GetObject("BarStaticItem17.ImageOptions.Image"), System.Drawing.Image)
        Me.BarStaticItem17.Name = "BarStaticItem17"
        Me.BarStaticItem17.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'BarStaticItem18
        '
        Me.BarStaticItem18.Caption = "Received"
        Me.BarStaticItem18.Id = 72
        Me.BarStaticItem18.ImageOptions.Image = CType(resources.GetObject("BarStaticItem18.ImageOptions.Image"), System.Drawing.Image)
        Me.BarStaticItem18.Name = "BarStaticItem18"
        Me.BarStaticItem18.PaintStyle = DevExpress.XtraBars.BarItemPaintStyle.CaptionGlyph
        '
        'RibbonPageGroup3
        '
        Me.RibbonPageGroup3.ItemLinks.Add(Me.btnRefresh)
        Me.RibbonPageGroup3.ItemLinks.Add(Me.btnSave)
        Me.RibbonPageGroup3.ItemLinks.Add(Me.btnExport)
        Me.RibbonPageGroup3.ItemLinks.Add(Me.txtSysproComp)
        Me.RibbonPageGroup3.Name = "RibbonPageGroup3"
        Me.RibbonPageGroup3.Text = "Tools"
        '
        'btnRefresh
        '
        Me.btnRefresh.Caption = "Refresh"
        Me.btnRefresh.Id = 3
        Me.btnRefresh.ImageOptions.SvgImage = CType(resources.GetObject("btnRefresh.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnRefresh.Name = "btnRefresh"
        '
        'btnSave
        '
        Me.btnSave.Caption = "Save"
        Me.btnSave.Id = 9
        Me.btnSave.ImageOptions.SvgImage = CType(resources.GetObject("btnSave.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnSave.Name = "btnSave"
        Me.btnSave.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btnExport
        '
        Me.btnExport.Caption = "Export"
        Me.btnExport.Id = 42
        Me.btnExport.ImageOptions.SvgImage = CType(resources.GetObject("btnExport.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnExport.Name = "btnExport"
        Me.btnExport.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'txtSysproComp
        '
        Me.txtSysproComp.Id = 48
        Me.txtSysproComp.ItemAppearance.Normal.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.txtSysproComp.ItemAppearance.Normal.Options.UseFont = True
        Me.txtSysproComp.Name = "txtSysproComp"
        '
        'RibbonPageGroup1
        '
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnRequestMaterial)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnApprove)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnRouteTo)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnRouteToAttach)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnMail)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnAuthorise)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnDecline)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnEditRequisition)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnEditReqLLine)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnOnHold)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnOffHold)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnCancelRequisition)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnDeleteLine)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnPrintRequisition)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnPrintJob)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnArchive)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnViewArchive)
        Me.RibbonPageGroup1.ItemLinks.Add(Me.btnPOCreate)
        Me.RibbonPageGroup1.Name = "RibbonPageGroup1"
        Me.RibbonPageGroup1.Text = "Request"
        '
        'btnRequestMaterial
        '
        Me.btnRequestMaterial.Caption = "New Requisition"
        Me.btnRequestMaterial.Id = 1
        Me.btnRequestMaterial.ImageOptions.SvgImage = CType(resources.GetObject("btnRequestMaterial.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnRequestMaterial.Name = "btnRequestMaterial"
        '
        'btnApprove
        '
        Me.btnApprove.Caption = "Approve"
        Me.btnApprove.Id = 38
        Me.btnApprove.ImageOptions.SvgImage = CType(resources.GetObject("btnApprove.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnApprove.Name = "btnApprove"
        Me.btnApprove.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btnRouteTo
        '
        Me.btnRouteTo.Caption = "Route To.."
        Me.btnRouteTo.Id = 37
        Me.btnRouteTo.ImageOptions.SvgImage = CType(resources.GetObject("btnRouteTo.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnRouteTo.Name = "btnRouteTo"
        '
        'btnRouteToAttach
        '
        Me.btnRouteToAttach.Caption = "Route To Attach"
        Me.btnRouteToAttach.Id = 58
        Me.btnRouteToAttach.ImageOptions.SvgImage = CType(resources.GetObject("btnRouteToAttach.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnRouteToAttach.Name = "btnRouteToAttach"
        Me.btnRouteToAttach.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btnMail
        '
        Me.btnMail.Caption = "Mail Send"
        Me.btnMail.Id = 61
        Me.btnMail.ImageOptions.SvgImage = CType(resources.GetObject("btnMail.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnMail.Name = "btnMail"
        Me.btnMail.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btnAuthorise
        '
        Me.btnAuthorise.Caption = "Authorise"
        Me.btnAuthorise.Id = 40
        Me.btnAuthorise.ImageOptions.SvgImage = CType(resources.GetObject("btnAuthorise.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnAuthorise.Name = "btnAuthorise"
        Me.btnAuthorise.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btnDecline
        '
        Me.btnDecline.Caption = "Decline"
        Me.btnDecline.Id = 41
        Me.btnDecline.ImageOptions.SvgImage = CType(resources.GetObject("btnDecline.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnDecline.Name = "btnDecline"
        '
        'btnEditRequisition
        '
        Me.btnEditRequisition.Caption = "Edit Requisition"
        Me.btnEditRequisition.Id = 55
        Me.btnEditRequisition.ImageOptions.SvgImage = CType(resources.GetObject("btnEditRequisition.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnEditRequisition.Name = "btnEditRequisition"
        Me.btnEditRequisition.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btnEditReqLLine
        '
        Me.btnEditReqLLine.Caption = "Edit Line"
        Me.btnEditReqLLine.Id = 46
        Me.btnEditReqLLine.ImageOptions.SvgImage = CType(resources.GetObject("btnEditReqLLine.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnEditReqLLine.Name = "btnEditReqLLine"
        Me.btnEditReqLLine.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btnOnHold
        '
        Me.btnOnHold.Caption = "OnHold"
        Me.btnOnHold.Id = 44
        Me.btnOnHold.ImageOptions.SvgImage = CType(resources.GetObject("btnOnHold.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnOnHold.Name = "btnOnHold"
        Me.btnOnHold.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btnOffHold
        '
        Me.btnOffHold.Caption = "Off Hold"
        Me.btnOffHold.Id = 45
        Me.btnOffHold.ImageOptions.SvgImage = CType(resources.GetObject("btnOffHold.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnOffHold.Name = "btnOffHold"
        Me.btnOffHold.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btnCancelRequisition
        '
        Me.btnCancelRequisition.Caption = "Cancel Requisition"
        Me.btnCancelRequisition.Id = 35
        Me.btnCancelRequisition.ImageOptions.SvgImage = CType(resources.GetObject("btnCancelRequisition.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnCancelRequisition.Name = "btnCancelRequisition"
        '
        'btnDeleteLine
        '
        Me.btnDeleteLine.Caption = "Delete Lines"
        Me.btnDeleteLine.Id = 15
        Me.btnDeleteLine.ImageOptions.SvgImage = CType(resources.GetObject("btnDeleteLine.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnDeleteLine.Name = "btnDeleteLine"
        Me.btnDeleteLine.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btnPrintRequisition
        '
        Me.btnPrintRequisition.Caption = "Print Requisition"
        Me.btnPrintRequisition.Id = 11
        Me.btnPrintRequisition.ImageOptions.SvgImage = CType(resources.GetObject("btnPrintRequisition.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnPrintRequisition.Name = "btnPrintRequisition"
        '
        'btnPrintJob
        '
        Me.btnPrintJob.Caption = "Print Full Requisition For Single Job"
        Me.btnPrintJob.Id = 73
        Me.btnPrintJob.ImageOptions.SvgImage = Global.SLI.My.Resources.Resources.print
        Me.btnPrintJob.Name = "btnPrintJob"
        '
        'btnArchive
        '
        Me.btnArchive.Caption = "Archive"
        Me.btnArchive.Id = 76
        Me.btnArchive.ImageOptions.Image = CType(resources.GetObject("btnArchive.ImageOptions.Image"), System.Drawing.Image)
        Me.btnArchive.Name = "btnArchive"
        Me.btnArchive.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'btnViewArchive
        '
        Me.btnViewArchive.Caption = "View Archive"
        Me.btnViewArchive.Id = 78
        Me.btnViewArchive.ImageOptions.Image = CType(resources.GetObject("btnViewArchive.ImageOptions.Image"), System.Drawing.Image)
        Me.btnViewArchive.Name = "btnViewArchive"
        '
        'btnPOCreate
        '
        Me.btnPOCreate.Caption = "Mark as PO Created"
        Me.btnPOCreate.Id = 80
        Me.btnPOCreate.ImageOptions.Image = CType(resources.GetObject("btnPOCreate.ImageOptions.Image"), System.Drawing.Image)
        Me.btnPOCreate.Name = "btnPOCreate"
        '
        'RibbonPageGroup4
        '
        Me.RibbonPageGroup4.ItemLinks.Add(Me.beGroupBy)
        Me.RibbonPageGroup4.ItemLinks.Add(Me.btnExpand)
        Me.RibbonPageGroup4.ItemLinks.Add(Me.btnCollapse)
        Me.RibbonPageGroup4.Name = "RibbonPageGroup4"
        Me.RibbonPageGroup4.Text = "Group By"
        Me.RibbonPageGroup4.Visible = False
        '
        'beGroupBy
        '
        Me.beGroupBy.Edit = Me.repGroupBy
        Me.beGroupBy.EditHeight = 80
        Me.beGroupBy.EditWidth = 95
        Me.beGroupBy.Id = 4
        Me.beGroupBy.Name = "beGroupBy"
        '
        'repGroupBy
        '
        Me.repGroupBy.Items.AddRange(New DevExpress.XtraEditors.Controls.RadioGroupItem() {New DevExpress.XtraEditors.Controls.RadioGroupItem("REQN", "Requisition"), New DevExpress.XtraEditors.Controls.RadioGroupItem("None", "None")})
        Me.repGroupBy.Name = "repGroupBy"
        '
        'btnExpand
        '
        Me.btnExpand.Caption = "Expand"
        Me.btnExpand.Id = 5
        Me.btnExpand.Name = "btnExpand"
        '
        'btnCollapse
        '
        Me.btnCollapse.Caption = "Collapse"
        Me.btnCollapse.Id = 6
        Me.btnCollapse.Name = "btnCollapse"
        '
        'RibbonPageGroup8
        '
        Me.RibbonPageGroup8.ItemLinks.Add(Me.btnResetGridLayout)
        Me.RibbonPageGroup8.ItemLinks.Add(Me.BarButtonItem1)
        Me.RibbonPageGroup8.Name = "RibbonPageGroup8"
        Me.RibbonPageGroup8.Text = "Settings"
        '
        'btnResetGridLayout
        '
        Me.btnResetGridLayout.Caption = "Restore GridLayout"
        Me.btnResetGridLayout.Id = 49
        Me.btnResetGridLayout.ImageOptions.Image = CType(resources.GetObject("btnResetGridLayout.ImageOptions.Image"), System.Drawing.Image)
        Me.btnResetGridLayout.ImageOptions.LargeImage = CType(resources.GetObject("btnResetGridLayout.ImageOptions.LargeImage"), System.Drawing.Image)
        Me.btnResetGridLayout.Name = "btnResetGridLayout"
        ToolTipTitleItem1.Text = "Reset Grid Layout"
        ToolTipItem3.LeftIndent = 6
        ToolTipItem3.Text = "This resets the grid's layout to the original layout design from the the current " &
    "adapted custom layout."
        SuperToolTip3.Items.Add(ToolTipTitleItem1)
        SuperToolTip3.Items.Add(ToolTipItem3)
        Me.btnResetGridLayout.SuperTip = SuperToolTip3
        '
        'BarButtonItem1
        '
        Me.BarButtonItem1.Caption = "Test Mail"
        Me.BarButtonItem1.Id = 57
        Me.BarButtonItem1.Name = "BarButtonItem1"
        Me.BarButtonItem1.Visibility = DevExpress.XtraBars.BarItemVisibility.Never
        '
        'RibbonPageGroup2
        '
        Me.RibbonPageGroup2.ItemLinks.Add(Me.btnAdmin)
        Me.RibbonPageGroup2.Name = "RibbonPageGroup2"
        Me.RibbonPageGroup2.Text = "Admin"
        Me.RibbonPageGroup2.Visible = False
        '
        'btnAdmin
        '
        Me.btnAdmin.Caption = "Admin"
        Me.btnAdmin.Id = 62
        Me.btnAdmin.LinksPersistInfo.AddRange(New DevExpress.XtraBars.LinkPersistInfo() {New DevExpress.XtraBars.LinkPersistInfo(Me.btnNewUser)})
        Me.btnAdmin.Name = "btnAdmin"
        '
        'btnNewUser
        '
        Me.btnNewUser.Caption = "User Creation"
        Me.btnNewUser.Id = 63
        Me.btnNewUser.ImageOptions.Image = CType(resources.GetObject("btnNewUser.ImageOptions.Image"), System.Drawing.Image)
        Me.btnNewUser.Name = "btnNewUser"
        '
        'BarStaticItem2
        '
        Me.BarStaticItem2.Caption = "Order Quantity:"
        Me.BarStaticItem2.Id = 29
        Me.BarStaticItem2.ItemAppearance.Normal.Font = New System.Drawing.Font("Segoe UI", 7.8!)
        Me.BarStaticItem2.ItemAppearance.Normal.Options.UseFont = True
        Me.BarStaticItem2.Name = "BarStaticItem2"
        '
        'BarStaticItem3
        '
        Me.BarStaticItem3.Caption = "GRN Quantity:"
        Me.BarStaticItem3.Id = 30
        Me.BarStaticItem3.ItemAppearance.Normal.Font = New System.Drawing.Font("Segoe UI", 7.8!)
        Me.BarStaticItem3.ItemAppearance.Normal.Options.UseFont = True
        Me.BarStaticItem3.Name = "BarStaticItem3"
        '
        'BarStaticItem1
        '
        Me.BarStaticItem1.Caption = " "
        Me.BarStaticItem1.Id = 28
        Me.BarStaticItem1.Name = "BarStaticItem1"
        '
        'lblOrderQty01
        '
        Me.lblOrderQty01.Caption = "0"
        Me.lblOrderQty01.Id = 32
        Me.lblOrderQty01.ItemAppearance.Normal.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Bold)
        Me.lblOrderQty01.ItemAppearance.Normal.Options.UseFont = True
        Me.lblOrderQty01.Name = "lblOrderQty01"
        '
        'lblGrnQty02
        '
        Me.lblGrnQty02.Caption = "0"
        Me.lblGrnQty02.Id = 33
        Me.lblGrnQty02.ItemAppearance.Normal.Font = New System.Drawing.Font("Segoe UI", 7.8!, System.Drawing.FontStyle.Bold)
        Me.lblGrnQty02.ItemAppearance.Normal.Options.UseFont = True
        Me.lblGrnQty02.Name = "lblGrnQty02"
        '
        'BarStaticItem4
        '
        Me.BarStaticItem4.Caption = " "
        Me.BarStaticItem4.Id = 31
        Me.BarStaticItem4.Name = "BarStaticItem4"
        '
        'BarStaticItem5
        '
        Me.BarStaticItem5.Caption = " "
        Me.BarStaticItem5.Id = 36
        Me.BarStaticItem5.Name = "BarStaticItem5"
        '
        'btnLineAdd
        '
        Me.btnLineAdd.Caption = "Add Line"
        Me.btnLineAdd.Id = 14
        Me.btnLineAdd.Name = "btnLineAdd"
        '
        'btnRequestCons
        '
        Me.btnRequestCons.Caption = "Consumables"
        Me.btnRequestCons.Id = 5
        Me.btnRequestCons.Name = "btnRequestCons"
        '
        'RibbonControl1
        '
        Me.RibbonControl1.ApplicationButtonText = Nothing
        Me.RibbonControl1.ExpandCollapseItem.Id = 0
        Me.RibbonControl1.Items.AddRange(New DevExpress.XtraBars.BarItem() {Me.RibbonControl1.ExpandCollapseItem, Me.RibbonControl1.SearchEditItem, Me.btnRequestCons, Me.btnRequestMaterial, Me.btnRefresh, Me.beGroupBy, Me.btnExpand, Me.btnCollapse, Me.beViewType, Me.btnSave, Me.btnPrintRequisition, Me.btnLineAdd, Me.btnDeleteLine, Me.BarStaticItem1, Me.BarStaticItem2, Me.BarStaticItem3, Me.BarStaticItem4, Me.lblOrderQty01, Me.lblGrnQty02, Me.btnCancelRequisition, Me.BarStaticItem5, Me.btnRouteTo, Me.btnApprove, Me.beReqStatus, Me.btnAuthorise, Me.btnDecline, Me.btnExport, Me.btnOnHold, Me.btnOffHold, Me.btnEditReqLLine, Me.txtSysproComp, Me.btnResetGridLayout, Me.lblApproved, Me.lblRouted, Me.lblFinalApp, Me.BarStaticItem9, Me.btnEditRequisition, Me.BarStaticItem10, Me.BarButtonItem1, Me.btnRouteToAttach, Me.btnMail, Me.btnAdmin, Me.btnNewUser, Me.lblApp1, Me.lblDecline, Me.Samantha, Me.lblCancelled, Me.BarStaticItem14, Me.BarStaticItem15, Me.BarStaticItem16, Me.BarStaticItem17, Me.BarStaticItem18, Me.btnPrintJob, Me.btnShowAll, Me.btnClearFilter, Me.btnArchive, Me.btnViewArchive, Me.lblPOCreated, Me.btnPOCreate})
        Me.RibbonControl1.Location = New System.Drawing.Point(0, 0)
        Me.RibbonControl1.Margin = New System.Windows.Forms.Padding(5)
        Me.RibbonControl1.MaxItemId = 81
        Me.RibbonControl1.Name = "RibbonControl1"
        Me.RibbonControl1.PageCategories.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPageCategory() {Me.RibbonPageCategory1})
        Me.RibbonControl1.Pages.AddRange(New DevExpress.XtraBars.Ribbon.RibbonPage() {Me.RibbonPage1})
        Me.RibbonControl1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.repGroupBy, Me.repViewType, Me.repReqStatus})
        Me.RibbonControl1.ShowApplicationButton = DevExpress.Utils.DefaultBoolean.[False]
        Me.RibbonControl1.ShowExpandCollapseButton = DevExpress.Utils.DefaultBoolean.[False]
        Me.RibbonControl1.ShowPageHeadersMode = DevExpress.XtraBars.Ribbon.ShowPageHeadersMode.Show
        Me.RibbonControl1.ShowToolbarCustomizeItem = False
        Me.RibbonControl1.Size = New System.Drawing.Size(1863, 196)
        Me.RibbonControl1.Toolbar.ShowCustomizeItem = False
        Me.RibbonControl1.ToolbarLocation = DevExpress.XtraBars.Ribbon.RibbonQuickAccessToolbarLocation.Above
        '
        'RibbonPageCategory1
        '
        Me.RibbonPageCategory1.Name = "RibbonPageCategory1"
        '
        'RibbonPageGroup9
        '
        Me.RibbonPageGroup9.Name = "RibbonPageGroup9"
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.GridControl2)
        ButtonImageOptions1.Image = CType(resources.GetObject("ButtonImageOptions1.Image"), System.Drawing.Image)
        ToolTipItem1.Text = "Click to collapse all group rows"
        SuperToolTip1.Items.Add(ToolTipItem1)
        ButtonImageOptions2.Image = CType(resources.GetObject("ButtonImageOptions2.Image"), System.Drawing.Image)
        ToolTipItem2.Text = "Click to expand all the group rows"
        SuperToolTip2.Items.Add(ToolTipItem2)
        Me.GroupControl1.CustomHeaderButtons.AddRange(New DevExpress.XtraEditors.ButtonPanel.IBaseButton() {New DevExpress.XtraEditors.ButtonsPanelControl.GroupBoxButton("", False, ButtonImageOptions1, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, SuperToolTip1, True, False, True, CType(0, Short), -1), New DevExpress.XtraEditors.ButtonsPanelControl.GroupBoxButton("", False, ButtonImageOptions2, DevExpress.XtraBars.Docking2010.ButtonStyle.PushButton, "", -1, True, SuperToolTip2, True, False, True, CType(1, Short), -1)})
        Me.GroupControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GroupControl1.Location = New System.Drawing.Point(0, 196)
        Me.GroupControl1.Margin = New System.Windows.Forms.Padding(5)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(1863, 708)
        Me.GroupControl1.TabIndex = 2
        '
        'XtraOpenFileDialog1
        '
        Me.XtraOpenFileDialog1.FileName = "XtraOpenFileDialog1"
        Me.XtraOpenFileDialog1.Title = "Attach PDF"
        '
        'frmRequisitions
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(144.0!, 144.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi
        Me.AutoSize = True
        Me.ClientSize = New System.Drawing.Size(1863, 904)
        Me.Controls.Add(Me.GroupControl1)
        Me.Controls.Add(Me.RibbonControl1)
        Me.Margin = New System.Windows.Forms.Padding(5)
        Me.Name = "frmRequisitions"
        Me.Text = "Requisitions"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.DockManager1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.bsReqDetail, System.ComponentModel.ISupportInitialize).EndInit()
        Me.DockPanel2.ResumeLayout(False)
        Me.DockPanel1.ResumeLayout(False)
        Me.dpRequisition.ResumeLayout(False)
        Me.panelContainer1.ResumeLayout(False)
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridControl2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.gvReqDetail, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repStockType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repNote, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repSupplier, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repSupplierName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repUnitPrice, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repOrderUom, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repCostingMethod, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repTaxCodeLkp, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repStockCode, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repBtnLinkFiles, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repOrderStatus, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnAttachPO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnViewPO, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.btnViewQuote, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repBuyerLink, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repBuyerView, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repBtnCompany, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repLkpBuyers, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.imgViewPDF, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView4, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repProductClass, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repViewType, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repReqStatus, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repGroupBy, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.RibbonControl1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents DockManager1 As DevExpress.XtraBars.Docking.DockManager
    Friend WithEvents DockPanel2 As DevExpress.XtraBars.Docking.DockPanel
    Friend WithEvents ControlContainer1 As DevExpress.XtraBars.Docking.ControlContainer
    Friend WithEvents DockPanel1 As DevExpress.XtraBars.Docking.DockPanel
    Friend WithEvents DockPanel1_Container As DevExpress.XtraBars.Docking.ControlContainer
    Friend WithEvents dpRequisition As DevExpress.XtraBars.Docking.DockPanel
    Friend WithEvents DockPanel2_Container As DevExpress.XtraBars.Docking.ControlContainer
    Friend WithEvents hideContainerLeft As DevExpress.XtraBars.Docking.AutoHideContainer
    Friend WithEvents panelContainer1 As DevExpress.XtraBars.Docking.DockPanel
    Friend WithEvents bsReqDetail As System.Windows.Forms.BindingSource
    Friend WithEvents GridControl2 As DevExpress.XtraGrid.GridControl
    Friend WithEvents gvReqDetail As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents GridView3 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents colID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colMasterID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colParentID As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colAssemblyQty As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colGrade1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colGauge1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colFinish1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colProductType As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colRouteCode As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colRoute As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colIntDRGNo As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colExtDRGNo As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNote As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colExpectedDelivery As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDropOut As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colFreeIssue As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colBuyOut As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colStock As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colThirdPartyInspection As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colShowOnQuote As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colAssemblyOpUnitCost As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colAssemblyOpTotalCost As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colSubItemUnitPrice As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colSubItemTotalPrice As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colUnitArea As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colUnitWeight As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDXFLocation As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colMaterialPricePerKG As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colItemPricePerKG As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colVaultDXF As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colVaultGEO As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDrawingDone As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDrawingDoneUser As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDrawingDoneTimestamp As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDrawingChecked As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDrawingCheckedUser As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDrawingCheckedTimestamp As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colProgramNumber As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colHeatNumber As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCommonCut As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCommonCutFactor As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colItemWeightIncludingSlugs As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colItemWeightExcludingSlugs As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colItemWeightSlugs As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colItemAreaIncludingSlugs As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colItemAreaExcludingSlugs As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colItemAreaSlugs As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colItemTotalWeightIncluding As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colItemTotalWeightExcluding As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colItemTotalWeightSlugs As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colItemTotalAreaIncluding As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colItemTotalAreaExcluding As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colItemTotalAreaSlugs As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTopsXMLFilePath As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colGradeConfirm As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colGaugeConfirm As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colRequirementDone As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colRequirementUser As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colRequirementTimestamp As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colJob As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colPDFFilePath As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colCustFile As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDXFFile As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colGEOFile As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colPDFFile As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colFinishConfirm As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colVaultDXFFilePath As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colVaultGEOFilePath As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colVaultPDFFilePath As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colInspection As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colQtyShipped As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colQtyToShip As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colQtyInvoiced As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridView4 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents repProductClass As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents BarListItem1 As DevExpress.XtraBars.BarListItem
    Friend WithEvents RibbonControl1 As DevExpress.XtraBars.Ribbon.RibbonControl
    Friend WithEvents btnRequestCons As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnRequestMaterial As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnRefresh As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents beGroupBy As DevExpress.XtraBars.BarEditItem
    Friend WithEvents repGroupBy As DevExpress.XtraEditors.Repository.RepositoryItemRadioGroup
    Friend WithEvents btnExpand As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnCollapse As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents beViewType As DevExpress.XtraBars.BarEditItem
    Friend WithEvents repViewType As DevExpress.XtraEditors.Repository.RepositoryItemRadioGroup
    Friend WithEvents btnSave As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnPrintRequisition As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnLineAdd As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnDeleteLine As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarStaticItem1 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents BarStaticItem2 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents BarStaticItem3 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents BarStaticItem4 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents lblOrderQty01 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents lblGrnQty02 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents RibbonPage1 As DevExpress.XtraBars.Ribbon.RibbonPage
    Friend WithEvents RibbonPageGroup3 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents RibbonPageGroup1 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents RibbonPageGroup5 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents RibbonPageGroup4 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents btnCancelRequisition As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarStaticItem5 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents repUnitPrice As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents colRequisition As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colLine As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colOriginator As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colType As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDescription As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colQty As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDepartment As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colReqnReason As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colSupplier As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colSupplierName As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colPurchaseOrder As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colPurchaseOrderLine As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colLineDiscPercent As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colUnitPrice As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTotalPrice As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colSysproProductClass As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colNotes As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents repNote As DevExpress.XtraEditors.Repository.RepositoryItemMemoEdit
    Friend WithEvents colReqnDate As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents btnRouteTo As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnApprove As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents beReqStatus As DevExpress.XtraBars.BarEditItem
    Friend WithEvents repReqStatus As DevExpress.XtraEditors.Repository.RepositoryItemRadioGroup
    Friend WithEvents btnAuthorise As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents colApproved As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colApprovedBy As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colApprovedDate As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colAuthorised As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colAuthorisedBy As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colAuthorisedDate As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colRouteTo As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colRouted As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDecline As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDeclineBy As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colDeclineTime As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents repSupplier As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents btnDecline As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnExport As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents colOrderUom As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents repOrderUom As DevExpress.XtraEditors.Repository.RepositoryItemComboBox
    Friend WithEvents colCostingMethod As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colTaxCode As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents repTaxCodeLkp As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Friend WithEvents repCostingMethod As DevExpress.XtraEditors.Repository.RepositoryItemComboBox
    Friend WithEvents colStockCode As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colWarehouse As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents repBtnCompany As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents repLkpBuyers As DevExpress.XtraEditors.Repository.RepositoryItemLookUpEdit
    Friend WithEvents AlertControl1 As DevExpress.XtraBars.Alerter.AlertControl
    Friend WithEvents btnOnHold As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnOffHold As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnEditReqLLine As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents txtSysproComp As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents colLinkFiles As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents repBtnLinkFiles As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents colCurrency As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colLocalValue As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents repSupplierName As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
    Friend WithEvents btnResetGridLayout As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents RibbonPageGroup8 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents colReqnStatus As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents lblApproved As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents lblRouted As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents lblFinalApp As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents BarStaticItem9 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents btnEditRequisition As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents BarStaticItem10 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents BarButtonItem1 As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents RibbonPageCategory1 As DevExpress.XtraBars.Ribbon.RibbonPageCategory
    Friend WithEvents RibbonPageGroup9 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents btnRouteToAttach As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnMail As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents colJobno As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents repStockCode As DevExpress.XtraEditors.Repository.RepositoryItemComboBox
    Friend WithEvents btnAdmin As DevExpress.XtraBars.BarSubItem
    Friend WithEvents btnNewUser As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents RibbonPageGroup2 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents GridColumn1 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn2 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colApproved2 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents lblApp1 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents lblDecline As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents Samantha As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents lblCancelled As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents colStatusName As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colOrderStatus As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents repOrderStatus As DevExpress.XtraEditors.Repository.RepositoryItemComboBox
    Friend WithEvents colReceivedDate As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents colExpected As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents BarStaticItem14 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents BarStaticItem15 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents BarStaticItem16 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents BarStaticItem17 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents BarStaticItem18 As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents RibbonPageGroup6 As DevExpress.XtraBars.Ribbon.RibbonPageGroup
    Friend WithEvents GridColumn3 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn5 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn6 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents GridColumn7 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents btnPrintJob As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents repStockType As DevExpress.XtraEditors.Repository.RepositoryItemComboBox
    Friend WithEvents btnShowAll As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnClearFilter As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnArchive As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents btnViewArchive As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents GridColumn4 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents btnAttachPO As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents XtraOpenFileDialog1 As DevExpress.XtraEditors.XtraOpenFileDialog
    Friend WithEvents lblPOCreated As DevExpress.XtraBars.BarStaticItem
    Friend WithEvents GridColumn8 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents imgViewPDF As DevExpress.XtraEditors.Repository.RepositoryItemImageEdit
    Friend WithEvents btnViewPO As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents GridColumn9 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents btnViewQuote As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents btnPOCreate As DevExpress.XtraBars.BarButtonItem
    Friend WithEvents colLinkBuyer As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents repBuyerLink As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
    Friend WithEvents GridColumn11 As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents repBuyerView As DevExpress.XtraEditors.Repository.RepositoryItemButtonEdit
End Class

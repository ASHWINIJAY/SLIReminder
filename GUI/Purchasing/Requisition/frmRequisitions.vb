Imports AppUtility.UI
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors
Imports DevExpress.XtraBars

Imports DevExpress.XtraEditors.Controls

Imports DevExpress.XtraGrid.Columns
Imports System.ComponentModel
Imports DevExpress.XtraEditors.Repository

Imports DevExpress.Data
Imports DevExpress.XtraBars.Docking2010
Imports DevExpress.XtraReports.UI
Imports DevExpress.XtraPrinting
Imports System.IO
Imports System.Configuration
Imports System.Data.Odbc
Imports System.Data.DataSetExtensions
Imports System.Net.Mail
Imports System.Net
Imports System.Reflection
Imports System.Text

Public Class frmRequisitions

    'Dim st As New Text.StringBuilder
    'Private _fromView As RequisitionFormViewType
    'Private _rowColor As Boolean
    'Private _reqList As New List(Of ReqDetail)
    'Private _selectedStatus As ReqDetailStatus
    'Private _validationErrorMessages As Text.StringBuilder
    'Private _SysproTaxCodes As List(Of AdmTax)
    'Private _buyers As List(Of InvBuyer)
    'Private _service As Insimbi.Requisitions.Maintain
    'Private _reqFilter As String = "Non"
    'Private _selectedLine As ReqDetail
    'Private _CurrencyInfo As List(Of TblCurrency)
    'Private regKey As String = "DevExpress\XtraGrid\Layouts\GvReqdetailLayout"
    'Private rptStatus As Boolean
    'Private Mailrouteuser As String
    'Private mselectedrows As New List(Of ReqDetail)
    Private Property _reqDetails As List(Of ReqDetail)
    Public Sub New()
        InitializeComponent()

        ''Load grid layout as per previous session
        'GridControl2.MainView.RestoreLayoutFromRegistry(regKey)
        '_service = New BLL.Requisitions.Maintain(_username, _AppDb)

    End Sub

    Private Function ValidatePoItems() As Boolean
        Dim flag As Boolean = False
        'end all editing on grid and post changes to data source objects
        Me.gvReqDetail.PostEditor()

        'validate required fields have been captured
        'If _service.ValidatePoItems(_reqList.Where(Function(c) CType(c.POSelect, Boolean) = True And c.PlasmaPOSelectUser = _username).ToList) Then
        '    flag = True
        'Else
        '    Notification.ErrorMsg("Please ensure that a PO has been created for this line as well as values for line no and unit price")
        'End If
        Return flag
    End Function

    '#Region "Form view"
    Private Sub InitialiseFormView()
        '_fromView = RequisitionFormViewType.Requisitions
        'Me.beViewType.EditValue = _fromView

        'Dim rep = TryCast(repReqStatus, RepositoryItemRadioGroup)
        'Select Case _username
        '    Case "KYLIET"
        '        'RoutedToMe
        '        beReqStatus.EditValue = repReqStatus.Items(2).Value
        '        _reqFilter = repReqStatus.Items(2).Value.ToString
        '    Case "DONOVAN"
        '        'ToAuthorise
        '        beReqStatus.EditValue = repReqStatus.Items(4).Value
        '        _reqFilter = repReqStatus.Items(4).Value.ToString
        'End Select

        'If rep IsNot Nothing Then
        '    If Not String.IsNullOrWhiteSpace(_reqFilter) Then
        '        FilterGrid()
        '        gvReqDetail.RefreshData()
        '    End If
        'End If

    End Sub

    Private Sub frmRequisitions_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        InitialiseFormView()
        initOrderUomCombo()
        initStockTypeCombo()
        initOrderOrderStatusCombo()
        If _department <> "Originator" Then
            btnRequestMaterial.Visibility = BarItemVisibility.Never
            btnCancelRequisition.Visibility = BarItemVisibility.Never
        End If
        If _department = "Originator" Then
            btnDecline.Visibility = BarItemVisibility.Never
        End If
        If _department = "Admin" Then
            btnRequestMaterial.Visibility = BarItemVisibility.Always
            btnCancelRequisition.Visibility = BarItemVisibility.Always
            btnArchive.Visibility = BarItemVisibility.Always
        End If
        If _username.ToUpper() = "SAMANTHA" Then
            btnArchive.Visibility = BarItemVisibility.Always
        End If
        If _department = "Approvar1" Or _department = "Approvar2" Or _department = "Admin" Then

            btnApprove.Visibility = BarItemVisibility.Always
        End If
        If _department = "Approvar1" Then
            btnApprove.Caption = "Approve1"
        End If
        If _department = "Approvar2" Then
            btnApprove.Caption = "Approve2"
        End If
        'colLinkBuyer.Visible = False


        '_selectedStatus = ReqDetailStatus.Open
        FillData()
        '_fromView = RequisitionFormViewType.Requisitions
        'txtSysproComp.Caption = $"Syspro Company {_SysproCompany}"
        GroupAndSortGridview(ReqDetailStatus.Open)
        'gvReqDetail.ExpandAllGroups()
        'rptStatus = False
    End Sub

    Private Sub btnCreatePO_ItemClick(sender As Object, e As ItemClickEventArgs)

    End Sub

    Private Sub btnRequestMaterial_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnRequestMaterial.ItemClick
        Using f As New frmRequest()
            f.ShowDialog()
            FillData()
        End Using
        ' FillRequisitions(_selectedStatus)
    End Sub
    Private Sub FilterData(status As Integer)
        AppUtility.UI.Notification.ShowWaitForm(Me)
        Dim d As New PSLIDAL.Update
        _reqDetails = d.FillReqDetail().Where(Function(c) c.ReqnStatus = status And c.Archive Is Nothing).OrderByDescending(Function(c) c.CreationDateTime).ToList()

        _reqList = _reqDetails
        bsReqDetail.DataSource = _reqDetails
        gvReqDetail.ExpandAllGroups()
        AppUtility.UI.Notification.CloseWaitForm()
    End Sub
    Private Sub ShowAllData()
        AppUtility.UI.Notification.ShowWaitForm(Me)
        Dim d As New PSLIDAL.Update
        _reqDetails = d.FillReqDetail().Where(Function(c) c.Archive Is Nothing).OrderByDescending(Function(c) c.CreationDateTime).ToList()

        _reqList = _reqDetails
        bsReqDetail.DataSource = _reqDetails
        gvReqDetail.ExpandAllGroups()
        AppUtility.UI.Notification.CloseWaitForm()
    End Sub
    Private Sub ShowArchiveData()
        AppUtility.UI.Notification.ShowWaitForm(Me)
        Dim d As New PSLIDAL.Update
        _reqDetails = d.FillReqDetail().Where(Function(c) c.Archive IsNot Nothing And c.Archive = True).OrderByDescending(Function(c) c.CreationDateTime).ToList()

        _reqList = _reqDetails
        bsReqDetail.DataSource = _reqDetails
        gvReqDetail.ExpandAllGroups()
        AppUtility.UI.Notification.CloseWaitForm()
    End Sub
    Dim dt1 = New DataTable
    Private Sub FillData()
        'Try
        'Dim Str As String = ConfigurationManager.ConnectionStrings("psqlCon1").ConnectionString
        'Dim Str As String = "Driver={Pervasive ODBC Engine Interface}; ServerName=localhost;DBQ=CODEXREQ;"
        '    Dim ds As New DataSet
        '    Dim con As New OdbcConnection(Str)


        'Dim myAccessCommand As New OdbcCommand("select m.JobNo,Routed,d.Supplier,Type,Description,OrderUOM,Qty,UnitPrice,TotalPrice,d.ReqnReason,Approved,ApprovedBy,Decline,ApprovedDate,RouteTo,d.ReqnStatus,Notes,purchaseOrder,PurchaseOrderLine,d.LastUpdateDateTime,SupplierName,StockCode,d.Requisition,Line,d.Originator from ReqDetail as d inner join ReqMaster as m on m.Requisition=d.Requisition", con)
        'Dim myDataAdapter As New OdbcDataAdapter(myAccessCommand)

        '    con.Open()

        '    myDataAdapter.Fill(ds, "ReqDetail")
        '    myDataAdapter.Fill(ds)
        '    dt1 = ds.Tables(0)
        ''        _reqDetails = ds.Tables(0).AsEnumerable().[Select](Function(m) New ReqDetail() With {
        ''    .Requisition = m.Field(Of Int64)("Requisition"),
        ''    .JobNo = m.Field(Of Int64?)("JobNo"),
        ''    .Line = m.Field(Of Integer)("Line"),
        ''    .Originator = m.Field(Of String)("Originator"),
        ''    .Supplier = m.Field(Of String)("Supplier"),
        ''    .SupplierName = m.Field(Of String)("SupplierName"),
        ''    .Type = m.Field(Of String)("Type"),
        ''    .Description = m.Field(Of String)("Description"),
        ''    .StockCode = m.Field(Of String)("StockCode"),
        ''    .OrderUom = m.Field(Of String)("OrderUom"),
        ''    .Qty = m.Field(Of Decimal?)("Qty"),
        ''    .UnitPrice = m.Field(Of Decimal?)("UnitPrice"),
        ''    .TotalPrice = m.Field(Of Decimal?)("TotalPrice"),
        ''    .DueDate = m.Field(Of Date?)("LastUpdateDateTime"),
        ''    .ReqnReason = m.Field(Of String)("ReqnReason"),
        ''    .PurchaseOrder = m.Field(Of String)("PurchaseOrder"),
        ''    .PurchaseOrderLine = m.Field(Of Integer?)("PurchaseOrderLine"),
        ''    .Notes = m.Field(Of String)("Notes"),
        ''    .ReqnStatus = m.Field(Of Integer?)("ReqnStatus"),
        ''    .Routed1 = m.Field(Of Boolean?)("Routed"),
        ''    .Approved1 = m.Field(Of Boolean?)("Approved"),
        ''    .Decline1 = m.Field(Of Boolean?)("Decline")
        ''}).ToList()
        Dim d As New PSLIDAL.Update
        If _department.ToLower() = "buyer" Then
            _reqDetails = d.FillReqDetail().Where(Function(c) c.Holder = _username And c.ReqnStatus <> ReqDetailStatus.PurchaseOrderCreated And c.Archive Is Nothing).OrderByDescending(Function(c) c.CreationDateTime).ToList()

        Else
            _reqDetails = d.FillReqDetail().Where(Function(c) c.Holder = _username And c.Archive Is Nothing).OrderByDescending(Function(c) c.CreationDateTime).ToList()

        End If

        'Dim desc = _reqDetails.Where(Function(x) x.SearchType = Foo OrElse x.SearchType = Bar).OrderByDescending(Function(i) i.ItemDisplay).ThenByDescending(Function(i) i.CategoryDisplay)

        _reqList = _reqDetails
        bsReqDetail.DataSource = _reqDetails
        gvReqDetail.ExpandAllGroups()
        ' con.Close()

        'Catch ex As Exception
        ' Console.WriteLine(ex.ToString())

        'End Try
    End Sub
    '    Private Sub FillData()
    '        FillSysproTaxCodes()
    '        FillCurrencyIno()
    '        FillRequisitions(_selectedStatus)
    '        InitCostingMethod()
    '        initBuyersCombo()
    '        initOrderUomCombo()
    '        GroupAndSortGridview(_selectedStatus)
    '        GridView1.OptionsView.ShowGroupPanel = False
    '        gvReqDetail.ExpandAllGroups()
    '    End Sub

    '    Private Sub FillCurrencyIno()
    '        Dim bll As New BLL_Syspro(_SysproCompany, _AppDb)
    '        _CurrencyInfo = bll.FillCurrencyInfo
    '    End Sub

    '    Private Function IdentifyColumnIndex(ByVal columnName As String, ByVal gv As GridView) As Integer
    '        Dim index As Integer = -1
    '        For i As Integer = gv.Columns.Count - 1 To 0 Step -1
    '            If gv.Columns(i).FieldName = columnName Then
    '                index = gv.Columns(i).AbsoluteIndex
    '                Exit For
    '            End If
    '        Next
    '        Return index
    '    End Function

    '    Private Sub repGroupBy_SelectedIndexChanged(sender As Object, e As System.EventArgs) Handles repGroupBy.SelectedIndexChanged
    '        Dim rep As RadioGroup = TryCast(sender, RadioGroup)
    '        If rep IsNot Nothing Then
    '            Dim groupType As String = CType(rep.EditValue, String)
    '            With Me.gvReqDetail
    '                .BeginSort()
    '                Dim columnIndex As Integer = -1
    '                Select Case UCase(groupType)
    '                    Case "REQN"
    '                        columnIndex = IdentifyColumnIndex("Requisition", Me.gvReqDetail)
    '                        .Columns(columnIndex).GroupIndex = .SortInfo.GroupCount
    '                        .Columns("Requisition").Visible = True
    '                    Case "MATERIAL"
    '                        columnIndex = IdentifyColumnIndex("Requisition", Me.gvReqDetail)
    '                        .Columns(columnIndex).GroupIndex = -1
    '                        .Columns(columnIndex).VisibleIndex = columnIndex
    '                    Case "NONE"
    '                        .ClearGrouping()
    '                End Select
    '                .EndSort()
    '            End With
    '        End If
    '    End Sub

    '    Private Sub repViewType_EditValueChanged(sender As Object, e As System.EventArgs) Handles repViewType.EditValueChanged
    '        Dim rep As RadioGroup = TryCast(sender, RadioGroup)
    '        If rep IsNot Nothing Then
    '            _fromView = rep.EditValue
    '            Select Case _fromView
    '                Case RequisitionFormViewType.Requisitions
    '                    _selectedStatus = ReqDetailStatus.Open
    '                    FillRequisitions(ReqDetailStatus.Open)
    '                    Me.colNotes.Visible = True
    '                    Me.colPurchaseOrderLine.Visible = False
    '                    Me.colLineDiscPercent.Visible = True
    '                    btnEditReqLLine.Enabled = True
    '                    btnLineAdd.Enabled = True
    '                    'gvReqDetail.SortInfo.ClearAndAddRange({New GridColumnSortInfo(colRequisition, ColumnSortOrder.Descending)})
    '                    GroupAndSortGridview(_selectedStatus)
    '                    gvReqDetail.ExpandAllGroups()
    '                Case RequisitionFormViewType.PurchaseOrders
    '                    'Only to be seen by KYLIE / Solution - BUYER and ADMIN group
    '                    _selectedStatus = ReqDetailStatus.Confirmed
    '                    _reqList.Clear()
    '                    Select Case _reqUser.ReqUserGroup
    '                        Case "ADMIN", "BUYER"
    '                            FillRequisitions(ReqDetailStatus.Confirmed)
    '                    End Select
    '                    Me.colNotes.Visible = True
    '                    Me.colPurchaseOrderLine.Visible = False
    '                    Me.colLineDiscPercent.Visible = True
    '                    btnEditReqLLine.Enabled = False
    '                    'gvReqDetail.SortInfo.ClearAndAddRange({New GridColumnSortInfo(colPurchaseOrder, ColumnSortOrder.Descending)})
    '                    GroupAndSortGridview(_selectedStatus)
    '                    gvReqDetail.ExpandAllGroups()
    '                Case RequisitionFormViewType.CompleteOrders
    '                    'Only to be seen by the Buyer / ADMIN
    '                    _selectedStatus = ReqDetailStatus.Complete
    '                    _reqList.Clear()
    '                    Select Case _reqUser.ReqUserGroup
    '                        Case "ADMIN", "BUYER"
    '                            FillRequisitions(ReqDetailStatus.Complete)
    '                    End Select
    '                    'gvReqDetail.SortInfo.ClearAndAddRange({New GridColumnSortInfo(colPurchaseOrder, ColumnSortOrder.Descending)})
    '                    GroupAndSortGridview(_selectedStatus)
    '                    gvReqDetail.ExpandAllGroups()
    '            End Select
    '        End If
    '    End Sub

    '    Private Sub repReqStatus_SelectedIndexChanged(sender As Object, e As EventArgs) Handles repReqStatus.SelectedIndexChanged
    '        Dim rep As RadioGroup = TryCast(sender, RadioGroup)
    '        _reqFilter = "Non"
    '        If rep IsNot Nothing Then
    '            _reqFilter = CType(rep.EditValue, String)
    '            FilterGrid()
    '            gvReqDetail.RefreshData()
    '        End If
    '    End Sub

    '    Private Sub gvReqDetail_CellValueChanged(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs) Handles gvReqDetail.CellValueChanged
    '        'gvReqDetail.PostEditor()
    '        Dim saveRequired As Boolean = False
    '        Dim newValue As String = CType(e.Value, String)
    '        Dim currency As String = CType(gvReqDetail.GetRowCellValue(e.RowHandle, colCurrency), String)
    '        Dim row = _reqList(gvReqDetail.GetDataSourceRowIndex(gvReqDetail.FocusedRowHandle))

    '        Select Case e.Column.Name
    '            Case colUnitPrice.Name
    '                Dim newUnitPrice = CDec(newValue)
    '                Dim qty As Decimal = CDec(gvReqDetail.GetRowCellValue(e.RowHandle, colQty))
    '                Dim discPercent As Decimal = CDec(gvReqDetail.GetRowCellValue(e.RowHandle, colLineDiscPercent))
    '                newUnitPrice = newUnitPrice - (discPercent / 100 * newUnitPrice)
    '                Me.gvReqDetail.SetRowCellValue(e.RowHandle, colTotalPrice, newUnitPrice * qty)
    '                gvReqDetail.SetRowCellValue(e.RowHandle, colLocalValue, GetLocalValue((newUnitPrice * qty), currency))
    '                Me.bsReqDetail.EndEdit()
    '                saveRequired = True
    '            Case colLineDiscPercent.Name
    '                Dim newDisc As Decimal = CDec(newValue)
    '                Dim qty As Decimal = CDec(gvReqDetail.GetRowCellValue(e.RowHandle, colQty))
    '                Dim uPrice As Decimal = CDec(gvReqDetail.GetRowCellValue(e.RowHandle, colUnitPrice))
    '                uPrice = CDec(uPrice - (CDec(newValue) / 100 * uPrice))
    '                Me.gvReqDetail.SetRowCellValue(e.RowHandle, colTotalPrice, uPrice * qty)
    '                gvReqDetail.SetRowCellValue(e.RowHandle, colLocalValue, GetLocalValue((uPrice * qty), currency))
    '                Me.bsReqDetail.EndEdit()
    '                saveRequired = True
    '            Case colQty.Name
    '                Dim newQty As Decimal = CDec(newValue)
    '                Dim uPrice As Decimal = CDec(gvReqDetail.GetRowCellValue(e.RowHandle, colUnitPrice))
    '                Dim discPercent As Decimal = CDec(gvReqDetail.GetRowCellValue(e.RowHandle, colLineDiscPercent))
    '                uPrice = uPrice - (discPercent / 100 * uPrice)
    '                Me.gvReqDetail.SetRowCellValue(e.RowHandle, colTotalPrice, uPrice * newQty)
    '                gvReqDetail.SetRowCellValue(e.RowHandle, colLocalValue, GetLocalValue((uPrice * newQty), currency))
    '                Me.bsReqDetail.EndEdit()
    '                saveRequired = True
    '            Case colReqnReason.Name
    '                bsReqDetail.EndEdit()
    '                saveRequired = True
    '            Case colTaxCode.Name
    '                saveRequired = True
    '                Dim foundRate = _SysproTaxCodes.Where(Function(c) Trim(c.TaxCode) = Trim(row.TaxCode)).FirstOrDefault
    '                If foundRate IsNot Nothing Then
    '                    If Not String.IsNullOrWhiteSpace(foundRate.TaxCode) Then
    '                        row.Taxable = True
    '                    Else
    '                        row.Taxable = False
    '                    End If
    '                End If
    '            Case colSupplierName.Name
    '                bsReqDetail.EndEdit()
    '                saveRequired = True
    '            Case colSupplier.Name
    '                Dim b As New BLL_Syspro(_SysproCompany, _AppDb)
    '                If Not String.IsNullOrWhiteSpace(row.Supplier) Then
    '                    Dim found = b.FillSupplier(row.Supplier)
    '                    If found IsNot Nothing Then
    '                        UpdateSupplier(found, row.Requisition)
    '                        bsReqDetail.EndEdit()
    '                    Else
    '                        UpdateSupplier(Nothing, row.Requisition)
    '                        bsReqDetail.EndEdit()
    '                    End If
    '                End If
    '        End Select
    '        If saveRequired Then
    '            SaveItem(row)
    '        End If
    '    End Sub

    '    Private Sub UpdateSupplier(suppInfo As ApSupplier, reqNumber As Integer)

    '        'get the req line items
    '        Dim foundDetails = _reqList.Where(Function(c) c.Requisition = reqNumber).ToList
    '        If foundDetails IsNot Nothing Then
    '            For Each item In foundDetails
    '                If suppInfo IsNot Nothing Then
    '                    item.Supplier = suppInfo.Supplier
    '                    item.SupplierName = suppInfo.SupplierName
    '                    item.Currency = Trim(suppInfo.Currency)
    '                    item.LocalValue = GetLocalValue(CDec(item.TotalPrice), item.Currency)
    '                    If Trim(suppInfo.Currency) <> "R" Then
    '                        'If currency is R then tax code is B Zero Rated
    '                        item.TaxCode = "B"
    '                        item.Taxable = False
    '                    Else
    '                        'If Trim(suppInfo.Taxable) = "Y" Then
    '                        '    item.Taxable = True
    '                        'End If
    '                        VerifyItemTaxStatus(item)
    '                    End If
    '                    If item.Supplier = "CAS001" Then
    '                        colSupplierName.OptionsColumn.ReadOnly = False
    '                        repSupplierName.ReadOnly = False
    '                    Else
    '                        colSupplierName.OptionsColumn.ReadOnly = True
    '                        repSupplierName.ReadOnly = True
    '                    End If
    '                    SaveItem(item)
    '                Else
    '                    'Supplier was not found. Clear all supplier info
    '                    item.Supplier = ""
    '                    item.SupplierName = ""
    '                End If
    '            Next
    '        End If
    '    End Sub

    '    Private Sub gvReqDetail_RowClick(sender As Object, e As RowClickEventArgs) Handles gvReqDetail.RowClick
    '        'Dim rh = gvReqDetail.FocusedRowHandle
    '        Dim rh = gvReqDetail.GetFocusedDataSourceRowIndex
    '        If rh > -1 Then
    '            Dim row = _reqList(rh)
    '            If row IsNot Nothing Then
    '                OptimiseGridBasedOnRouteStatus(row)
    '                If row.Type = "NON-STOCK" Then
    '                    repBtnWarehouse.ReadOnly = True
    '                Else
    '                    repBtnWarehouse.ReadOnly = False
    '                End If
    '            End If
    '        End If
    '    End Sub

    '    Private Sub btnExpand_ItemClick(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnExpand.ItemClick
    '        Me.gvReqDetail.ExpandAllGroups()
    '    End Sub

    '    Private Sub btnCollapse_ItemClick(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnCollapse.ItemClick
    '        Me.gvReqDetail.CollapseAllGroups()
    '    End Sub

    '    Private Sub repProductClass_ButtonClick(sender As Object, e As Controls.ButtonPressedEventArgs) Handles repProductClass.ButtonClick
    '        If Me.gvReqDetail.FocusedRowHandle > -1 Then
    '            Dim type As String = CType(Me.gvReqDetail.GetFocusedRowCellValue(colType), String)

    '            Using f As New frmSysproProductClasses
    '                f.ShowDialog()
    '                If f.SelectedProductClass IsNot Nothing Then
    '                    Me.gvReqDetail.BeginDataUpdate()
    '                    Me.gvReqDetail.SetFocusedRowCellValue(colSysproProductClass, f.SelectedProductClass.ProductClass)
    '                    Me.gvReqDetail.EndDataUpdate()
    '                    Dim row = _reqList(gvReqDetail.GetDataSourceRowIndex(gvReqDetail.FocusedRowHandle))
    '                    SaveItem(row)
    '                End If
    '            End Using
    '        End If
    '    End Sub

    '#End Region

    '#Region "DATA LOADING"
    '    'Private Sub FillRequisitionUser()
    '    '    Dim bll As New BLL.Requisitions.Query
    '    '    _reqUser = bll.FillReqUser(_username)
    '    'End Sub

    ' Private Sub FillRequisitions(status As ReqDetailStatus)

    'If _reqUser IsNot Nothing Then
    '    Select Case _selectedStatus
    '        Case ReqDetailStatus.Complete
    '            _reqList = _service.FillRequisitionsByStatus(status)
    '        Case ReqDetailStatus.Confirmed
    '            _reqList = _service.FillRequisitionsByStatus(status)
    '        Case Else
    '            Select Case _reqUser.ReqUserGroup
    '                Case "ADMIN", "BUYER"
    '                    _reqList = _service.FillRequisitionsByStatus(status)
    '                Case "USER"
    '                    _reqList = _service.FillRequisitionsByStatus(status)
    '                    _reqList = _reqList.Where(Function(c) c.Originator = _username).ToList
    '            End Select
    '    End Select
    'Else
    '    Notification.WarningMsg("Could Not identify the requisition user.")
    'End If
    'bsReqDetail.DataSource = _reqList
    'gvReqDetail.ExpandAllGroups()

    ' End Sub

    '    Private Sub FilterGrid()
    '        'gvReqDetail.ClearColumnsFilter()
    '        'Select Case _reqFilter.ToUpper
    '        '    Case "CREATED"
    '        '        gvReqDetail.Columns("Authorised").FilterInfo = New ColumnFilterInfo($"[Routed] = {False} And [Approved] = {False} And [Authorised] = {False} And [Decline] = {False}")
    '        '    Case "TOME"
    '        '        gvReqDetail.Columns("RouteTo").FilterInfo = New ColumnFilterInfo($"[RouteTo] = '{_username}' And [Decline] <> {True}")
    '        '    Case "BYME"
    '        '        gvReqDetail.Columns("Originator").FilterInfo = New ColumnFilterInfo($"[Originator] = '{_username}'")
    '        '    Case "AUTHORISED"
    '        '        gvReqDetail.Columns("Authorised").FilterInfo = New ColumnFilterInfo($"[Authorised] = {True}")
    '        '    Case "TOAUTHORISE"
    '        '        gvReqDetail.Columns("Authorised").FilterInfo = New ColumnFilterInfo($"[Authorised] = {False} And [Approved] = {True}")
    '        '    Case "DECLINED"
    '        '        gvReqDetail.Columns("Decline").FilterInfo = New ColumnFilterInfo($"[Decline] = {True}")
    '        '    Case "CREATEPO"
    '        '        gvReqDetail.Columns("Authorised").FilterInfo = New ColumnFilterInfo($"[Authorised] = {True}")
    '        '    Case "APPROVED"
    '        '        gvReqDetail.Columns("Approved").FilterInfo = New ColumnFilterInfo($"[Approved] = {True} And [Authorised] = {False}")
    '        '    Case "NON"
    '        '        gvReqDetail.ClearColumnsFilter()
    '        'End Select
    '    End Sub

    '    Private Sub FillSysproTaxCodes()
    '        Dim bll As New BLL_Syspro(_SysproCompany, _AppDb)
    '        _SysproTaxCodes = bll.FillSysproTaxCodes
    '        'bsTaxCodes.DataSource = _SysproTaxCodes
    '        repTaxCodeLkp.DataSource = _SysproTaxCodes
    '        repTaxCodeLkp.ValueMember = "TaxCode"
    '        repTaxCodeLkp.DisplayMember = "TaxCode"
    '        repTaxCodeLkp.NullText = ""
    '        repTaxCodeLkp.Columns.Add(New LookUpColumnInfo("TaxCode"))
    '        repTaxCodeLkp.Columns.Add(New LookUpColumnInfo("Description"))
    '        repTaxCodeLkp.Columns.Add(New LookUpColumnInfo("CurTaxRate", "Current Rate"))
    '        repTaxCodeLkp.Columns.Add(New LookUpColumnInfo("TaxBasis", "Basis"))
    '        repTaxCodeLkp.Columns.Add(New LookUpColumnInfo("TaxPriceCode", "Price Code"))
    '        repTaxCodeLkp.Columns.Add(New LookUpColumnInfo("PrvTaxRate", "Previous Rate"))
    '        repTaxCodeLkp.BestFitMode = BestFitMode.BestFitResizePopup
    '    End Sub

    '    Private Sub InitCostingMethod()
    '        repCostingMethod.Items.Clear()
    '        repCostingMethod.Items.Add(CostingMethod.Manual.ToString)
    '        repCostingMethod.Items.Add(CostingMethod.CurrentCost.ToString)
    '        repCostingMethod.Items.Add(CostingMethod.LastCost.ToString)
    '        repCostingMethod.Items.Add(CostingMethod.ListPrice.ToString)
    '        repCostingMethod.Items.Add(CostingMethod.LastPricePaid.ToString)
    '        repCostingMethod.Items.Add(CostingMethod.SupplierPrice.ToString)
    '        repCostingMethod.Items.Add(CostingMethod.ForeignPrice.ToString)
    '    End Sub

    '    Private Sub initBuyersCombo()
    '        Dim b As New BLL_Syspro(_SysproCompany, _AppDb)
    '        _buyers = b.FillInvBuyer()
    '        repLkpBuyers.DataSource = _buyers
    '        repLkpBuyers.ValueMember = "Buyer"
    '        repLkpBuyers.DisplayMember = "Buyer"
    '        repLkpBuyers.NullText = ""
    '        repLkpBuyers.Columns.Add(New LookUpColumnInfo("Buyer"))
    '        repLkpBuyers.Columns.Add(New LookUpColumnInfo("Name"))
    '        repLkpBuyers.BestFitMode = BestFitMode.BestFitResizePopup
    '    End Sub

    Private Sub initOrderUomCombo()
        repOrderUom.Items.Clear()
        repOrderUom.Items.Add("EA")
        repOrderUom.Items.Add("KG")
        repOrderUom.Items.Add("LT")
        repOrderUom.Items.Add("M")
    End Sub
    Private Sub initStockTypeCombo()
        repStockType.Items.Clear()
        repStockType.Items.Add("STOCKED")
        repStockType.Items.Add("NON-STOCK")

    End Sub
    Private Sub initOrderOrderStatusCombo()
        repOrderStatus.Items.Clear()
        repOrderStatus.Items.Add("Ordered")
        repOrderStatus.Items.Add("Expected Delivery Date")
        repOrderStatus.Items.Add("Date Received")
        repOrderStatus.Items.Add("Delayed")
        repOrderStatus.Items.Add("Received")
    End Sub

    '#End Region

    '#Region "New requests for requisition"
    '    Private Sub btnRequestMaterial_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnRequestMaterial.ItemClick
    '        Using f As New frmRequest()
    '            f.ShowDialog()
    '        End Using
    '        FillRequisitions(_selectedStatus)
    '    End Sub

    '#End Region
    Private _reqList As New List(Of ReqDetail)
    Private Function GetSelectedRequisitionItems() As List(Of ReqDetail)
        Dim selectedRows As New List(Of ReqDetail)
        'get all selected items from the items grid
        Dim selectedRowHandles = gvReqDetail.GetSelectedRows
        Dim x = selectedRowHandles.FirstOrDefault.ToString

        If selectedRowHandles.Count > 0 Then
            'get the data items for the selected rows
            selectedRows = (From rh In selectedRowHandles Where rh > -1 Select _reqList(gvReqDetail.GetDataSourceRowIndex(rh))).ToList()
            If selectedRows.Count > 0 Then
                Return selectedRows
            Else
                Notification.ErrorMsg("Cannot identify the selected data objects")
            End If
        Else
            If _selectedLine IsNot Nothing Then
                Return _reqList.Where(Function(c) c.Requisition = _selectedLine.Requisition).ToList
            Else
                Notification.ErrorMsg("No items have been selected for processing.")
            End If
        End If
        Return Nothing
    End Function

    '#Region "Button clicks"

    '    Private Sub btnRefresh_ItemClick(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnRefresh.ItemClick
    '        If _selectedStatus = 0 Then _selectedStatus = ReqDetailStatus.Open
    '        FillData()
    '    End Sub

    '    Private Sub btnSave_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnSave.ItemClick
    '        'post any open editors
    '        Me.gvReqDetail.PostEditor()
    '        Dim foundRows = GetSelectedRequisitionItems()
    '        Dim savecount As Integer = 0
    '        'commit any changes to database
    '        If foundRows IsNot Nothing Then
    '            If foundRows.Count > 0 Then
    '                For Each r In foundRows
    '                    If _service.Update(r) Then
    '                        savecount += 1
    '                    End If
    '                Next
    '                If savecount > 0 Then
    '                    If savecount = foundRows.Count Then
    '                        Notification.InformationMsg("Save successful")
    '                    Else
    '                        Notification.WarningMsg("Not all items were successfully saved.")
    '                    End If
    '                Else
    '                    Notification.ErrorMsg("Save unsuccessful")
    '                End If
    '            Else
    '                MsgBox("Please select requisition line/s to save, try again")
    '            End If
    '        End If
    '    End Sub

    '    Private Function ValidateReqItemsBeforeSysroPost(objList As List(Of ReqDetail)) As Boolean
    '        'assume that all items are not currently on a purchase order 
    '        Dim canProceed As Boolean = True
    '        'check if any items have a purchase order number entered
    '        If objList.Any(Function(c) c.PurchaseOrder Is Nothing Or c.PurchaseOrder = "") Then
    '            canProceed = True
    '        Else
    '            canProceed = False
    '            MsgBox("Please ensure the selected requisition line does Not have an existing Purchase Order")
    '        End If
    '        'check that all items have a product class specified
    '        If objList.Any(Function(c) c.SysproProductClass Is Nothing And c.Type <> "MATERIAL") Then
    '            canProceed = False
    '            MsgBox("Please ensure you have selected a Syspro Product Class for the requisition, Try again")
    '        End If
    '        'If objList.Any(Function(c) c.UnitPrice Is Nothing) Then
    '        '    canProceed = False
    '        '    MsgBox("Please ensure you have entered the Unit Price for items selected.", vbExclamation)
    '        'End If
    '        'If objList.Any(Function(c) c.Qty Is Nothing) Then
    '        '    canProceed = False
    '        '    MsgBox("Please ensure you have entered the Quantities for All items selected.", vbExclamation)
    '        'End If
    '        If objList.Any(Function(c) c.Supplier Is Nothing Or c.Supplier = "") Then
    '            canProceed = False
    '            MsgBox("Please ensure that the Supplier has been selected for each line.", vbExclamation)
    '        End If
    '        Return canProceed
    '    End Function

    '    Private Sub btnCreatePO_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnCreatePO.ItemClick
    '        'end all editing and post data to objects
    '        Me.gvReqDetail.PostEditor()
    '        'Me.gvReqDetail.MoveFirst()
    '        Me.bsReqDetail.EndEdit()
    '        'get the requisition lines that the current user has selected
    '        Dim foundRows = GetSelectedRequisitionDetails() ' GetSelectedRequisitionItems()
    '        If foundRows IsNot Nothing Then
    '            If foundRows.Count > 0 Then
    '                'confirm that all items are not on a purchase order currently
    '                If Not ValidateReqItemsBeforeSysroPost(foundRows) Then Return
    '                'get the supplier information
    '                Dim suppInfo As New PoSupplierSelection

    '                Dim grouped = foundRows.GroupBy(Function(c) New With {Key c.Supplier})
    '                For Each group In grouped
    '                    Dim details = foundRows.Where(Function(c) c.Supplier = group(0).Supplier).ToList
    '                    If details.Count > 0 Then
    '                        'POST to SYSPRO 
    '                        Dim bll As New BLL.PurchaseOrder.CreatePO(details, New PoSupplierSelection _
    '                                                                  With {.Supplier = details(0).Supplier,
    '                                                                  .Name = details(0).SupplierName}, _SysproCompany, _AppDb)
    '                        AppUtility.UI.Notification.ShowWaitForm(WaitForm1, "Creating PO")

    '                        Dim b As New BLL_Syspro(_SysproCompany, _AppDb)
    '                        Dim sup = b.FillSupplier(foundRows.FirstOrDefault.Supplier)

    '                        If bll.Process Then
    '                            ''show the purchase order document
    '                            Notification.CloseWaitForm()
    '                            Notification.InformationMsg($"Purchase order {bll.PoNumber} created.")
    '                            gvReqDetail.ApplyFindFilter("")
    '                            gvReqDetail.ExpandAllGroups()
    '                            'After Post Actions
    '                            Dim r As New rptPurchaseOrder(bll.PoNumber)

    '                            Dim reportpath As String = ExportToPdf(r, bll.PoNumber)
    '                            Dim file1 As New System.IO.FileInfo(reportpath)

    '                            'Compose Mail 
    '                            Dim f As New frmMailCompose(bll.PoNumber, CreateEmailMessage(bll.PoNumber), "Purchase Order ", file1, sup)
    '                            f.ShowDialog()

    '                        Else
    '                            Notification.CloseWaitForm()
    '                            Notification.WarningMsg($"Transaction failed.{Environment.NewLine}{bll.TrnMessage}")
    '                        End If
    '                    End If
    '                Next
    '                FillRequisitions(ReqDetailStatus.Open)
    '            Else
    '                Notification.WarningMsg("No requisition has been selected for the this transaction.")
    '            End If
    '        End If
    '    End Sub

    '    Private Sub BarButtonItem1_ItemClick(sender As Object, e As ItemClickEventArgs) Handles BarButtonItem1.ItemClick
    '        If ValidateAdminUser() Then
    '            'After Post Actions
    '            Dim po = InputBox("Enter Purchase Order Number", "Test Mail Send")
    '            If Not String.IsNullOrWhiteSpace(po) Then
    '                Dim r As New rptPurchaseOrder(po)
    '                Dim reportpath As String = ExportToPdf(r, po)
    '                Dim file1 As New System.IO.FileInfo(reportpath)

    '                'Compose Mail 
    '                Dim f As New frmMailCompose(po, CreateEmailMessage(po), "Purchase Order ", file1)
    '                f.ShowDialog()
    '            End If
    '        Else
    '            Notification.WarningMsg("Access Denied.")
    '        End If
    '    End Sub

    '    Private Function CreateEmailMessage(po As String) As String
    '        Return $"Good Day,{Environment.NewLine}{Environment.NewLine}Please find attached a copy of our purchase order number {po} for your attention." &
    '            $"{Environment.NewLine}{Environment.NewLine}Regards,"
    '    End Function

    '    Private Function ExportToPdf(report As XtraReport, poNumber As String) As String
    '        'request user to select path to save to
    '        Dim reportPath As String = $"{poNumber}.pdf"
    '        If reportPath IsNot Nothing Then
    '            '' Get its PDF export options.
    '            'SetReportPdfOptions(report, poNumber)
    '            ' Export the report to PDF.

    '            report.ExportToPdf(reportPath)
    '        End If
    '        Return reportPath
    '    End Function

    '    Private Sub SetReportPdfOptions(rpt As XtraReport, poNumb As String)
    '        Dim pdfOptions As PdfExportOptions = rpt.ExportOptions.Pdf
    '        ' Set PDF-specific export options.
    '        pdfOptions.Compressed = True
    '        pdfOptions.ImageQuality = PdfJpegImageQuality.Medium
    '        pdfOptions.NeverEmbeddedFonts = "Tahoma;Courier New"
    '        pdfOptions.DocumentOptions.Application = "INSIMBI PURCHASING"
    '        pdfOptions.DocumentOptions.Author = "Insimbi"
    '        pdfOptions.DocumentOptions.Subject = "PURCHASE ORDER"
    '        pdfOptions.DocumentOptions.Title = $"Purchase Order {poNumb}"

    '    End Sub

    '    Private Sub btnConfirmPO_ItemClick_1(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnConfirmPO.ItemClick
    '        Me.bsReqDetail.EndEdit()
    '        'Me.gvReqDetail.PostEditor        
    '        'If ValidatePoItems() Then
    '        'Me.gvReqDetail.MoveFirst()
    '        'Dim foundRows = GetSelectedRequisitionItems()

    '        'Dim selectedReqs = GetSelectedReqNumbers(foundRows)
    '        'If selectedReqs IsNot Nothing Then
    '        '    For Each reqNumber In selectedReqs
    '        'get the req line items
    '        Dim foundDetails = GetSelectedRequisitionDetails() '_reqList.Where(Function(c) c.Requisition = reqNumber).ToList
    '        If foundDetails IsNot Nothing Then
    '            Dim bll As New BLL.Requisitions.ConfirmPO(foundDetails, _username, _AppDb)
    '            If bll.ConfirmPurchaseOrder() Then
    '                Notification.InformationMsg("Transaction successful")
    '                FillRequisitions(_selectedStatus)
    '                gvReqDetail.ClearColumnsFilter()
    '            Else
    '                Notification.ErrorMsg("There was an error confirming the selected purchase order")
    '            End If
    '            bll = Nothing
    '        Else
    '            MessageBox.Show("Please ensure that you have selected items to confirm the PO.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1)
    '        End If
    '        '    Next
    '        'End If
    '    End Sub

    '    Private Sub btnMaintain_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnMaintain.ItemClick
    '        Me.gvReqDetail.PostEditor()
    '        Me.gvReqDetail.MoveFirst()
    '        Me.bsReqDetail.EndEdit()
    '        Dim foundRows = GetSelectedRequisitionItems()
    '        If foundRows.Count > 0 Then
    '            Dim bll As New BLL.PurchaseOrder.PurchaseOrderMaitain(foundRows, _SysproCompany, _AppDb)
    '            If bll.Process Then
    '                Notification.InformationMsg("Success")
    '            Else
    '                Notification.ErrorMsg("Fail")
    '            End If
    '        Else
    '            MsgBox("No Line was selected for maintaining. Please make sure you select a line by clicking on " &
    '                "the first column checkbox for the line you need to maintain", MsgBoxStyle.Exclamation, "Maintain PO")
    '        End If

    '    End Sub

    '    Private Sub btnPrintRequisition_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnPrintRequisition.ItemClick
    '        'Dim ponum As String = InputBox("Please enter the purchase order number")
    '        'UIHelper.Documentation.ShowPurchaseOrder(ponum)
    '        rptStatus = True
    '        Dim selectedrows = GetSelectedRequisitionDetails() 'GetSelectedRequisitionItems()
    '        '#Region "this region added by satya for report issue fix"
    '        '        If selectedrows IsNot Nothing Then
    '        '            Dim po = selectedrows.FirstOrDefault.PurchaseOrder
    '        '            If Not String.IsNullOrWhiteSpace(po) Then
    '        '                Dim temp As New rptPurchaseOrder(po, rptStatus)
    '        '            Else
    '        '                Notification.WarningMsg("Could not identify a Purchase order number for this requisition.")
    '        '            End If
    '        '        End If
    '        '#End Region
    '        Dim selectedReqs = GetSelectedReqNumbers(selectedrows)
    '        Dim filePath As String
    '        If selectedrows IsNot Nothing Then
    '            For Each reqNumber In selectedReqs
    '                'get the req line items
    '                Dim foundDetails = _reqList.Where(Function(c) c.Requisition = reqNumber And c.ReqnStatus = ReqDetailStatus.Open).ToList
    '                If foundDetails IsNot Nothing Then
    '                    Dim rpt As New rptRequisition(selectedrows)
    '                    'filePath = $"{"C:\Requisition"}\Req_{reqNumber}_{Date.Now.ToString("yyyyMMdd")}_{Date.Now.ToString("hhmmss")}.PDF"

    '                    'rpt.ExportToPdf(filePath)
    '                End If
    '                Using d As New DALRepository(_username, _AppDb)
    '                    Dim Req As New ReqLinkPath
    '                    Req.FilePath = ""
    '                    Req.ReqNo = reqNumber
    '                    Req.UpdatedDate = Date.Now
    '                    d.Add(Req)
    '                    d.SaveChanges()
    '                End Using
    '            Next
    '        End If
    '        rptStatus = False
    '    End Sub

    '    Private Sub btnCancelRequisition_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnCancelRequisition.ItemClick
    '        Me.gvReqDetail.PostEditor()
    '        'Me.gvReqDetail.MoveFirst()
    '        Me.bsReqDetail.EndEdit()
    '        Dim canProceed As Boolean = False
    '        Dim foundRows = GetSelectedRequisitionDetails() ' GetSelectedRequisitionItems()

    '        If foundRows IsNot Nothing Then
    '            If foundRows.Count > 0 Then
    '                For Each op In foundRows
    '                    If Not ValidateUserAuthority(op) Then
    '                        Notification.WarningMsg("Please check you have selected only requisitions created by you")
    '                        Exit Sub
    '                    Else
    '                        canProceed = True
    '                    End If
    '                Next

    '                If canProceed = True Then
    '                    If Notification.ConfirmMsg($"Are you sure you want to Cancel Requisition {foundRows.FirstOrDefault.Requisition}?") Then
    '                        For Each l In foundRows
    '                            If l.ReqnStatus = ReqDetailStatus.Open And String.IsNullOrWhiteSpace(l.PurchaseOrder) Then
    '                                l.ReqnStatus = ReqDetailStatus.Cancelled '27
    '                                _service.Update(foundRows)

    '                                'MsgBox("The selected requisition has been cancelled successfully.")
    '                                ShowAlertNotify("The selected requisition has been cancelled successfully.", "Cancel Requisition", True)
    '                            Else
    '                                ShowAlertNotify($"The selected requisition line  {l.Requisition} {l.Line} is of the incorrect status," &
    '                                            "please confirm that an order has not been generated", "Cancel Line", False)
    '                            End If
    '                        Next
    '                        FillRequisitions(ReqDetailStatus.Open)
    '                    End If
    '                Else
    '                    Exit Sub
    '                End If
    '            Else
    '                Notification.WarningMsg("No requistion has been selected")
    '            End If
    '        End If

    '    End Sub

    Private Sub btnRouteTo_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnRouteTo.ItemClick
        Dim selectedRows As New List(Of ReqDetail)
        'get all selected items from the items grid
        Dim selectedRowHandles = gvReqDetail.GetSelectedRows
        Dim seletedrows = GetSelectedRequisitionItems()
        Dim routeToUser As User = Nothing
        Dim success As Boolean
        Dim routetousr As String
        success = False
        If seletedrows IsNot Nothing Then

            If ValidateForRouting(seletedrows) Then
                If _validationWarnMessages.ToString.Length > 0 Then
                    If Notification.ConfirmMsg(_validationWarnMessages.ToString & " Are you sure you want to continue?") = False Then
                        Return
                    End If
                End If
                Dim f As New frmRouteToUser(seletedrows(0).ReqnStatus)
                f.ShowDialog()
                If (f.SelectedReqUser Is Nothing) Then
                    Return
                End If
                routeToUser = f.SelectedReqUser
                WaitForm1.Show()
                If Notification.ConfirmMsg("Are you sure to route the selected requisition?") Then
                    Notification.ShowWaitForm(Me, "Please wait..")
                    Dim webGuid = Guid.NewGuid
                    For i = 0 To seletedrows.Count - 1
                        Dim temp As New ReqDetail
                        temp = seletedrows(i)
                        temp.Routed = True
                        Using d As New PSLIDAL.Update

                            If routeToUser IsNot Nothing Then
                                If temp.ReqnStatus = ReqDetailStatus.Open Then
                                    temp.Buyer = routeToUser.Username
                                    temp.Holder = routeToUser.Username
                                    temp.ReqnStatus = ReqDetailStatus.OnBuyer
                                    temp.ReqnStatusDesc = "Routed"
                                ElseIf temp.ReqnStatus = ReqDetailStatus.OnBuyer Then
                                    temp.Holder = routeToUser.Username
                                    temp.ReqnStatus = ReqDetailStatus.Approver
                                    temp.WebLink = webGuid.ToString()
                                    temp.LinkValid = True
                                    temp.ReqnStatusDesc = "Approval 1"
                                ElseIf temp.ReqnStatus = ReqDetailStatus.Approver And temp.Holder <> "SAMANTHA" And temp.Approved = True Then
                                    temp.Holder = routeToUser.Username
                                    temp.ReqnStatus = ReqDetailStatus.SAMANTHA
                                    temp.ReqnStatusDesc = "Samantha"
                                    temp.WebLink = webGuid.ToString()
                                    temp.LinkValid = True
                                ElseIf _username = "SAMANTHA" And temp.Holder = "SAMANTHA" And temp.Approved = True Then
                                    temp.Holder = routeToUser.Username
                                    temp.ReqnStatus = ReqDetailStatus.Approver2
                                    temp.WebLink = webGuid.ToString()
                                    temp.LinkValid = True
                                    temp.ReqnStatusDesc = "Final Approval"
                                ElseIf temp.ReqnStatus = ReqDetailStatus.Complete And temp.Approved2 = True Then
                                    temp.Holder = routeToUser.Username
                                    temp.ReqnStatus = ReqDetailStatus.Closed
                                    temp.ReqnStatusDesc = "Closed"
                                End If

                                'Route to selected user 
                                d.Update(temp)
                                d.SaveChanges()


                            End If

                        End Using


                        'End If

                    Next

                    If routeToUser IsNot Nothing Then
                        Dim content = ""
                        If seletedrows(0).WebLink IsNot Nothing Then
                            content = "<p><a href='http://41.87.206.94/SLIWeb/approve.aspx?id=" & seletedrows(0).WebLink & "'> <i style='color:red'><u>Click here</u></i> </a> to approve/decline</p>"

                            ' content = "<p><a href='http://smart-pastel:30443/approve.aspx?id=" & seletedrows(0).WebLink & "'> <i style='color:red'><u>Click here</u></i> </a> to approve/decline</p>"
                        End If
                        'content = ""
                        sendmail(routeToUser.Email, _username, routeToUser.FirstName, seletedrows, content)
                        routetousr = routeToUser.ToString
                    End If
                    routeToUser = Nothing
                    success = True
                    btnApprove.Enabled = True
                    Notification.InformationMsg("Routed Successfully")
                    gvReqDetail.RefreshData()
                    ' FillData()
                End If
                WaitForm1.Close()

            Else
                Notification.WarningMsg(_validationErrorMessages.ToString)
            End If

        End If
    End Sub

    '    Private Sub btnApprove_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnApprove.ItemClick
    '        'Dim seletedrows = GetSelectedRequisitionDetails() ' GetSelectedRequisitionItems()
    '        'Approve multilple reqs at once
    '        Dim seletedrows = GetSelectedRequisitionItems()
    '        mselectedrows = seletedrows
    '        If seletedrows IsNot Nothing Then
    '            Dim b As New BLL.Requisitions.Approve(seletedrows, _username, _reqUser, _AppDb, _Office365User, _Office365Pwd)
    '            Notification.ShowWaitForm(WaitForm1, "Requisiton Approval")
    '            If b.Process Then
    '                Notification.InformationMsg("Approve Successful")
    '                'FillRequisitions(_selectedStatus)
    '            Else
    '                If b.OverLimit Then
    '                    If Notification.ConfirmMsg($"{b.TrnMessage}.{Environment.NewLine} Do you want to continue anyway?") Then
    '                        If b.Process(True) Then
    '                            Notification.InformationMsg("Approve Successful")
    '                            FillRequisitions(_selectedStatus)
    '                        Else
    '                            Notification.WarningMsg($"Approval Failed.{Environment.NewLine}{b.TrnMessage}")
    '                        End If
    '                    End If
    '                Else
    '                    Notification.WarningMsg($"Approval Failed.{Environment.NewLine}{b.TrnMessage}")
    '                End If

    '            End If
    '            Notification.CloseWaitForm()

    '        End If
    '    End Sub

    '    Private Sub btnAuthorise_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnAuthorise.ItemClick
    '        Dim seletedrows = GetSelectedRequisitionItems()
    '        If seletedrows IsNot Nothing Then
    '            Dim b As New BLL.Requisitions.Authorise(seletedrows, _reqUser, _AppDb, _Office365User, _Office365Pwd)
    '            If b.Process Then
    '                Notification.InformationMsg("Authorise Successful" & Environment.NewLine & b.MailSendMesaage)
    '                FillRequisitions(_selectedStatus)
    '            Else
    '                Notification.WarningMsg($"Authorise Failed.{Environment.NewLine}{b.TrnMessage}")
    '            End If
    '        End If
    '    End Sub
    Private _validationErrorMessages As Text.StringBuilder
    Private _validationWarnMessages As Text.StringBuilder
    Private Sub sendCancelmail(tomail As String, fromUser As String, toUser As String, selList As List(Of ReqDetail), content As String, action As String)
        Dim xlsxExportFile = ""
        Try

            Notification.ShowWaitForm(Me, "Sending Mail")
            Dim seletedrows = GetSelectedRequisitionItems()
            Dim path1 = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location)

            If seletedrows IsNot Nothing Then

                Dim rpt = New rptRequisition(seletedrows, False)
                rpt.CreateDocument()
                Dim xlsxExportOptions = New PdfExportOptions()

                xlsxExportFile = path1 + "\" + "Job  " & selList(0).JobNo & " Requisition  " & selList(0).Requisition & ".pdf"



                rpt.ExportToPdf(xlsxExportFile, xlsxExportOptions)

            End If
            Notification.ShowWaitForm(Me, "Sending Mail")
            Dim message As New MailMessage()
            Dim smtp As New SmtpClient()

            message.From = New MailAddress("scanner@sligroup.co.za")
            message.To.Add(New MailAddress(tomail))
            'message.To.Add(New MailAddress("greg@codex-it.co.za"))
            'message.To.Add(New MailAddress("accounts@aussietraveller.com.au"))
            'message.CC.Add(New MailAddress("gordon.curley@aussietraveller.com.au"))
            'message.CC.Add(New MailAddress("Sue.Oughton@aussietraveller.com.au"))
            message.Subject = "Job  " & selList(0).JobNo & " Requisition  " & selList(0).Requisition & " has been " + action
            Dim body = "<b>Hello! " & toUser & " </b>, <br> <br>"
            If content.Length > 1 Then
                body += content

            End If
            body += "<br/>"
            body += "<br/>"
            body += "The below requistion is " + action + " <br/>"

            If action = "Declined" Then
                body += "<br/>"
                body += selList(0).DeclineReason
                body += "<br/>"
            End If
            body += "<br/>"
            body += "<table style='width:300px;align:center;color:#038a64;border: 1px solid black;border-collapse: collapse;'><th style='border: 1px solid black;border-collapse: collapse;'>Job No</th><th style='border: 1px solid black;border-collapse: collapse;'>Req No</th><th style='border: 1px solid black;border-collapse: collapse;'>Reqn Line</th>"
            For i = 0 To selList.Count - 1

                body += "<tr style='border: 1px solid black;border-collapse: collapse;'><td style='border: 1px solid black;border-collapse: collapse;'>" & selList(i).JobNo & "</td><td style='border: 1px solid black;border-collapse: collapse;'>" & selList(i).Requisition & "</td><td style='border: 1px solid black;border-collapse: collapse;'>" & selList(i).Line & "</td></tr>"
                If selList(i).QuoteDocument IsNot Nothing Then
                    Dim memoryStream = New MemoryStream(selList(i).QuoteDocument)
                    Dim fileName As String = "OriginatorQuote_Req#" & selList(i).Requisition & "_Line#" & selList(i).Line & ".pdf"
                    Dim attach1 = New Attachment(memoryStream, fileName)
                    message.Attachments.Add(attach1)
                End If

                If selList(i).BuyerDocument IsNot Nothing Then
                    Dim memoryStream = New MemoryStream(selList(i).BuyerDocument)
                    Dim fileName As String = "BuyersQuote_Req#" & selList(i).Requisition & "_Line#" & selList(i).Line & ".pdf"
                    Dim attach1 = New Attachment(memoryStream, fileName)
                    message.Attachments.Add(attach1)



                End If

            Next
            body += "</table> <br/>"

            body += "<br><br><b> Thanks & Regards,</b> <br>SLI Team."
            message.Body = body
            message.IsBodyHtml = True
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 Or SecurityProtocolType.Tls12 Or SecurityProtocolType.Tls11 Or SecurityProtocolType.Tls
            Dim attach = New Attachment(xlsxExportFile)
            message.Attachments.Add(attach)

            smtp.Port = 587
            smtp.Host = "smtp.office365.com"
            smtp.EnableSsl = True
            smtp.UseDefaultCredentials = False
            smtp.Credentials = New NetworkCredential("scanner@sligroup.co.za", "Sm@rtS3c9r1ty")
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network

            smtp.Send(message)
            attach.Dispose()
            AppUtility.UI.Notification.CloseWaitForm()
        Catch ex As Exception
            Notification.CloseWaitForm()
            Notification.ErrorMsg(ex.Message)
        Finally
            If (File.Exists(xlsxExportFile)) Then
                File.Delete(xlsxExportFile)
            End If
            Notification.CloseWaitForm()
        End Try
    End Sub

    Private Sub sendmail(tomail As String, fromUser As String, toUser As String, selList As List(Of ReqDetail), content As String)
        Dim xlsxExportFile = ""
        Try

            Notification.ShowWaitForm(Me, "Sending Mail")
            Dim seletedrows = GetSelectedRequisitionItems()
            Dim path1 = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location)

            If seletedrows IsNot Nothing Then

                Dim rpt = New rptRequisition(seletedrows, False)
                rpt.CreateDocument()
                Dim xlsxExportOptions = New PdfExportOptions()

                xlsxExportFile = path1 + "\" + "Job  " & selList(0).JobNo & " Requisition  " & selList(0).Requisition & ".pdf"



                rpt.ExportToPdf(xlsxExportFile, xlsxExportOptions)

            End If
            Notification.ShowWaitForm(Me, "Sending Mail")
            Dim message As New MailMessage()
            Dim smtp As New SmtpClient()

            message.From = New MailAddress("scanner@sligroup.co.za")
            message.To.Add(New MailAddress(tomail))
            'message.To.Add(New MailAddress("greg@codex-it.co.za"))
            'message.To.Add(New MailAddress("accounts@aussietraveller.com.au"))
            'message.CC.Add(New MailAddress("gordon.curley@aussietraveller.com.au"))
            'message.CC.Add(New MailAddress("Sue.Oughton@aussietraveller.com.au"))
            message.Subject = "Job  " & selList(0).JobNo & " Requisition  " & selList(0).Requisition & " has been routed To you"
            Dim body = "<b>Hello! " & toUser & " </b>, <br> <br>"
            If content.Length > 1 Then
                body += content

            End If
            body += "<br/>"
            body += "<br/>"
            body += "The below requistion Is routed To you.Please login To the application And action this <br/>"


            body += "<br/>"
            body += "<table style='width:300px;align:center;color:#038a64;border: 1px solid black;border-collapse: collapse;'><th style='border: 1px solid black;border-collapse: collapse;'>Job No</th><th style='border: 1px solid black;border-collapse: collapse;'>Req No</th><th style='border: 1px solid black;border-collapse: collapse;'>Reqn Line</th>"
            For i = 0 To selList.Count - 1

                body += "<tr style='border: 1px solid black;border-collapse: collapse;'><td style='border: 1px solid black;border-collapse: collapse;'>" & selList(i).JobNo & "</td><td style='border: 1px solid black;border-collapse: collapse;'>" & selList(i).Requisition & "</td><td style='border: 1px solid black;border-collapse: collapse;'>" & selList(i).Line & "</td></tr>"
                If selList(i).QuoteDocument IsNot Nothing Then
                    Dim memoryStream = New MemoryStream(selList(i).QuoteDocument)
                    Dim fileName As String = "OriginatorQuote_Req#" & selList(i).Requisition & "_Line#" & selList(i).Line & ".pdf"
                    Dim attach1 = New Attachment(memoryStream, fileName)
                    message.Attachments.Add(attach1)



                End If
                If selList(i).BuyerDocument IsNot Nothing Then
                    Dim memoryStream = New MemoryStream(selList(i).BuyerDocument)
                    Dim fileName As String = "BuyersQuote_Req#" & selList(i).Requisition & "_Line#" & selList(i).Line & ".pdf"
                    Dim attach1 = New Attachment(memoryStream, fileName)
                    message.Attachments.Add(attach1)



                End If
                If selList(i).PoDocument IsNot Nothing Then
                    Dim memoryStream = New MemoryStream(selList(i).PoDocument)
                    Dim fileName As String = "PO_Req#" & selList(i).Requisition & "_Line#" & selList(i).Line & ".pdf"
                    Dim attach1 = New Attachment(memoryStream, fileName)
                    message.Attachments.Add(attach1)



                End If


            Next
            body += "</table> <br/>"

            body += "<br><br><b> Thanks & Regards,</b> <br>SLI Team."
            message.Body = body
            message.IsBodyHtml = True
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 Or SecurityProtocolType.Tls12 Or SecurityProtocolType.Tls11 Or SecurityProtocolType.Tls
            Dim attach = New Attachment(xlsxExportFile)
            message.Attachments.Add(attach)

            smtp.Port = 587
            smtp.Host = "smtp.office365.com"
            smtp.EnableSsl = True
            smtp.UseDefaultCredentials = False
            smtp.Credentials = New NetworkCredential("scanner@sligroup.co.za", "Sm@rtS3c9r1ty")
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network

            smtp.Send(message)
            attach.Dispose()
            AppUtility.UI.Notification.CloseWaitForm()
        Catch ex As Exception
            Notification.CloseWaitForm()
            Notification.ErrorMsg(ex.Message)
        Finally
            If (File.Exists(xlsxExportFile)) Then
                File.Delete(xlsxExportFile)
            End If
            Notification.CloseWaitForm()
        End Try
    End Sub
    Private Function ValidateForRouting(details As List(Of ReqDetail)) As Boolean
        _validationErrorMessages = New Text.StringBuilder
        _validationWarnMessages = New Text.StringBuilder
        Dim errosfound As Boolean
        If _department = "Admin" Then
            If ValidateForPrint(details) Then


                For Each item In details
                    If item.ReqnStatus = ReqDetailStatus.Approver Then



                        If item.Approved = False Then
                            _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line}  cannot be routed.Please approve and route the requisition")
                            errosfound = True
                        End If
                    End If
                    If item.ReqnStatus = ReqDetailStatus.OnBuyer Then
                        If item.UnitPrice = 0 Then
                            _validationWarnMessages.AppendLine($"Unit Price is Empty on the Requisition {item.Requisition} Line {item.Line}.")

                        End If
                        If String.IsNullOrWhiteSpace(item.Supplier) Then
                            _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line} Supplier cannot be empty")
                            errosfound = True
                        End If
                    End If
                Next
                If errosfound Then Return False
                Return True
            Else
                _validationErrorMessages.AppendLine($"Validation failed")
                Return False
            End If

        End If

        For Each item In details
            If item.ReqnStatus = ReqDetailStatus.Closed Then


                _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line} is already closed,  cannot be routed.")
                errosfound = True
            End If
            If Not item.Qty > 0 Then
                _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line} Qty must be greater than 0")
                errosfound = True
            End If
            If _department = "Buyer" Then
                If String.IsNullOrWhiteSpace(item.Supplier) Then
                    _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line} Supplier cannot be empty")
                    errosfound = True
                End If
            End If
            If _department = "Originator" Then
                If item.ReqnStatus <> ReqDetailStatus.Open Then


                    _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line}  cannot be routed.")
                    errosfound = True
                End If
            End If
            If _department = "Buyer" Then
                If _username = "SAMANTHA" Then
                Else
                    If item.ReqnStatus <> ReqDetailStatus.OnBuyer Then


                        _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line}  cannot be routed.")
                        errosfound = True
                    End If
                    If item.ReqnStatus = ReqDetailStatus.OnBuyer Then
                        If item.UnitPrice = 0 Then
                            _validationWarnMessages.AppendLine($"Unit Price is Empty on the Requisition {item.Requisition} Line {item.Line}.")

                        End If
                    End If
                End If

            End If
            If _department = "Approvar1" Then
                If item.ReqnStatus <> ReqDetailStatus.Approver Then


                    _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line}  cannot be routed.")
                    errosfound = True
                Else
                    If item.Approved = False Then
                        _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line}  cannot be routed.Please approve and route the requisition")
                        errosfound = True
                    End If
                End If
            End If
            If _username = "SAMANTHA" Then
                If item.ReqnStatus = ReqDetailStatus.SAMANTHA Or item.ReqnStatus = ReqDetailStatus.OnBuyer Then
                Else

                    _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line}  cannot be routed.")
                    errosfound = True

                End If
            End If
            If _department = "Approvar2" Then
                If item.ReqnStatus <> ReqDetailStatus.Complete Then


                    _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line}  cannot be routed.")
                    errosfound = True
                End If
            End If

        Next
        If errosfound Then Return False
        Return True
    End Function
    Private Function ValidateForArchive(details As List(Of ReqDetail)) As Boolean
        _validationErrorMessages = New Text.StringBuilder
        Dim errosfound As Boolean
        For Each item In details

            If item.ReqnStatus = ReqDetailStatus.Complete Or item.ReqnStatus = ReqDetailStatus.Cancelled Or item.ReqnStatus = ReqDetailStatus.Closed Or item.ReqnStatus = ReqDetailStatus.PurchaseOrderCreated Or item.ReqnStatus = ReqDetailStatus.Declined Then

            Else

                _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line}   is still active you should not archive it. Please cancel or decline it then Archive it.")
                errosfound = True
            End If

        Next
        If errosfound Then Return False
        Return True
    End Function
    Private Function ValidateForPOCreate(details As List(Of ReqDetail)) As Boolean
        _validationErrorMessages = New Text.StringBuilder
        Dim errosfound As Boolean
        If _department = "Buyer" Or _department = "Admin" Or _username.ToUpper = "SAMANTHA" Then
        Else

            _validationErrorMessages.AppendLine($"You don't have authentication to do.")
            errosfound = True
            Return False
        End If
        For Each item In details
            If item.PurchaseOrder Is Nothing Then
                _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line}   enter purchase order number.")
                errosfound = True
            End If
            If item.ReqnStatus = ReqDetailStatus.Closed Then

            Else

                _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line}   is still active you should not mark as PO Created it. Please complete it.")
                errosfound = True
            End If

        Next
        If errosfound Then Return False
        Return True
    End Function
    Private Function ValidateForCancel(details As List(Of ReqDetail)) As Boolean
        _validationErrorMessages = New Text.StringBuilder
        Dim errosfound As Boolean
        For Each item In details
            If _department = "Originator" Or _department = "Admin" Then

                'If item.ReqnStatus <> ReqDetailStatus.Open Then


                '    _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line}  its already routed.You cannot cancel this requisition.")
                '    errosfound = True
                'End If
                'If item.Approved = True Or item.Approved2 = True Then
                '    _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line}  its already approved.You cannot cancel this requisition.")
                '    errosfound = True
                'End If
                If item.ReqnStatus = ReqDetailStatus.Complete Then


                    _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line}  its already complete.You cannot cancel this requisition.")
                    errosfound = True
                End If
            Else
                _validationErrorMessages.AppendLine($"You don't have autorize to cancel the requisition.")
                errosfound = True

            End If


        Next
        If errosfound Then Return False
        Return True
    End Function
    Private Function ValidateForPrint(details As List(Of ReqDetail)) As Boolean
        _validationErrorMessages = New Text.StringBuilder
        Dim errosfound As Boolean
        Dim req = 0
        For Each item In details
            If req <> 0 Then
                If req <> item.Requisition Then
                    _validationErrorMessages.AppendLine($"Cannot select multiple requisition.Please Select same requistion")
                    errosfound = True
                End If
            End If
            req = item.Requisition


        Next
        If errosfound Then
            AppUtility.UI.Notification.ErrorMsg(_validationErrorMessages.ToString)
            Return False
        End If
        Return True
    End Function
    Private Function ValidateForJobPrint(details As List(Of ReqDetail)) As Boolean
        _validationErrorMessages = New Text.StringBuilder
        Dim errosfound As Boolean
        Dim req = "0"
        For Each item In details
            If req <> "0" Then
                If req <> item.JobNo Then
                    _validationErrorMessages.AppendLine($"Cannot Select Multiple Job.Please Select SingleJob")
                    errosfound = True
                End If
            End If
            req = item.JobNo


        Next
        If errosfound Then
            AppUtility.UI.Notification.ErrorMsg(_validationErrorMessages.ToString)
            Return False
        End If
        Return True
    End Function

    Private Function ValidateForApprove(details As List(Of ReqDetail)) As Boolean
        _validationErrorMessages = New Text.StringBuilder
        Dim errosfound As Boolean
        For Each item In details
            If _department = "Admin" Then
                If item.ReqnStatus = ReqDetailStatus.Approver Or item.ReqnStatus = ReqDetailStatus.Approver2 Then

                Else

                    _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line}  cannot be approved.")
                    errosfound = True
                End If
            End If
            If _department = "Approvar1" Then
                If item.ReqnStatus <> ReqDetailStatus.Approver Then


                    _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line}  cannot be approved.")
                    errosfound = True
                End If
            End If
            If _department = "Approvar2" Then
                If item.ReqnStatus <> ReqDetailStatus.Approver2 Then


                    _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line}  cannot be approved.")
                    errosfound = True
                End If
            End If

        Next
        If errosfound Then Return False
        Return True
    End Function
    Private Function ValidateForDecline(details As List(Of ReqDetail)) As Boolean
        _validationErrorMessages = New Text.StringBuilder
        Dim errosfound As Boolean
        For Each item In details

            If _department = "Approvar1" Then
                If item.ReqnStatus <> ReqDetailStatus.Approver Then


                    _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line}  cannot be declined.")
                    errosfound = True
                End If
            End If
            If _department = "Approvar2" Then
                If item.ReqnStatus <> ReqDetailStatus.Approver2 Then


                    _validationErrorMessages.AppendLine($"Requisition {item.Requisition} Line {item.Line}  cannot be declined.")
                    errosfound = True
                End If
            End If


        Next
        If errosfound Then Return False
        Return True
    End Function

    Private Sub repSupplier_Click(sender As Object, e As EventArgs) Handles repSupplier.Click
        ' Dim selectedRowHandles = gvReqDetail.GetSelectedRows
        'Dim rh = gvReqDetail.FocusedRowHandle
        ' Dim reqnStatus As Integer = CType(Me.gvReqDetail.GetFocusedRowCellValue(colReqnStatus), Integer)
        Dim rh = gvReqDetail.GetFocusedDataSourceRowIndex
        Dim row = _reqDetails(rh)
        Dim reqnStatus As Integer = row.ReqnStatus
        If _department = "Admin" Or _username.ToUpper() = "SAMANTHA" Then


        ElseIf _department <> "Buyer" Then
            Return
        End If


        'Dim rh = gvReqDetail.GetFocusedDataSourceRowIndex
        Using f As New BrowseSupplier()
            f.ShowDialog()
            If f._selectedCode IsNot Nothing Then
                ' Dim row = _reqDetails(rh)
                'GridView1.BeginDataUpdate()
                row.Supplier = f._selectedCode.SupplCode
                row.SupplierName = f._selectedCode.SupplDesc
                'Me.gvReqDetail.SetRowCellValue(rh, colSupplier, row.Supplier)
                'Me.gvReqDetail.SetRowCellValue(rh, colSupplierName, row.SupplierName)
                ''GridView1.EndDataUpdate()
                'Dim Str As String = "Driver={Pervasive ODBC Engine Interface}; ServerName=localhost;DBQ=CODEXREQ;"
                'Dim con As New OdbcConnection(Str)
                'Dim insStr As String = "Update ReqDetail set Supplier = '" & row.Supplier & "',SupplierName = '" & row.SupplierName & "' where Requisition=" & row.Requisition & " and Line=" & row.Line
                'insStr = insStr.Replace("/", "-")
                'Dim myAccessCommand As New OdbcCommand(insStr, con)
                'Dim myDataAdapter As New OdbcDataAdapter(myAccessCommand)
                'con.Open()
                'myAccessCommand.ExecuteNonQuery()
                'con.Close()
                Dim d As New PSLIDAL.Update
                d.Update(row)
                d.SaveChanges()
                gvReqDetail.RefreshData()
            End If
        End Using
        ' FillData()
        'dt1.Rows(rh)(0) = 77
        'gvReqDetail.PostEditor()
        ' gvReqDetail.RefreshData()
    End Sub
    '        'Dim seletedrows = GetSelectedRequisitionItems()
    '        Dim selectedRows As New List(Of ReqDetail)
    '        'get all selected items from the items grid
    '        Dim selectedRowHandles = gvReqDetail.GetSelectedRows
    '        If selectedRowHandles.Count > 0 Then
    '            'get the data items for the selected rows
    '            selectedRows = (From rh In selectedRowHandles Select _reqList(gvReqDetail.GetDataSourceRowIndex(rh))).ToList()
    '        End If

    '        If selectedRows.Count = 0 Then
    '            If Me.gvReqDetail.FocusedRowHandle > -1 Then
    '                Dim selected = _reqList(gvReqDetail.GetDataSourceRowIndex(gvReqDetail.FocusedRowHandle))
    '                If selected IsNot Nothing Then
    '                    selectedRows.Add(selected)
    '                End If
    '            End If
    '        End If

    '        If selectedRows IsNot Nothing Then
    '            If selectedRows.Count > 0 Then
    '                Using f As New frmBrowseSupplier(True)
    '                    If f.ShowDialog() = DialogResult.OK Then
    '                        Dim suppInfo As New PoSupplierSelection
    '                        suppInfo = f.SelectedSupplier
    '                        If suppInfo IsNot Nothing Then
    '                            gvReqDetail.BeginDataUpdate()
    '                            Dim selectedReqs = GetSelectedReqNumbers(selectedRows)
    '                            If selectedReqs IsNot Nothing Then
    '                                For Each reqNumber In selectedReqs
    '                                    'get the req line items
    '                                    Dim foundDetails = _reqList.Where(Function(c) c.Requisition = reqNumber).ToList
    '                                    If foundDetails IsNot Nothing Then
    '                                        For Each item In foundDetails
    '                                            item.Supplier = suppInfo.Supplier
    '                                            item.SupplierName = suppInfo.Name
    '                                            item.Currency = Trim(suppInfo.Currency)
    '                                            item.LocalValue = GetLocalValue(CDec(item.TotalPrice), item.Currency)
    '                                            If Trim(suppInfo.Currency) <> "R" Then
    '                                                'If currency is R then tax code is B Zero Rated
    '                                                item.TaxCode = "B"
    '                                                item.Taxable = False
    '                                            Else
    '                                                'If Trim(suppInfo.Taxable) = "Y" Then
    '                                                '    item.Taxable = True
    '                                                'End If
    '                                                VerifyItemTaxStatus(item)
    '                                            End If
    '                                            If item.Supplier = "CAS001" Then
    '                                                colSupplierName.OptionsColumn.ReadOnly = False
    '                                                repSupplierName.ReadOnly = False
    '                                            Else
    '                                                colSupplierName.OptionsColumn.ReadOnly = True
    '                                                repSupplierName.ReadOnly = True
    '                                            End If
    '                                            SaveItem(item)
    '                                        Next
    '                                    End If
    '                                Next
    '                            End If
    '                            gvReqDetail.EndDataUpdate()
    '                        End If
    '                    End If
    '                End Using
    '            End If
    '        End If

    '    End Sub

    '    Private Function GetSelectedReqNumbers(details As List(Of ReqDetail)) As List(Of Integer)
    '        Dim found As New List(Of Integer)
    '        Dim group = From a In details.GroupBy(Function(g) New With {Key g.Requisition})

    '        For Each item In group

    '            Dim row = details.Where(Function(c) c.Requisition = item.Key.Requisition).FirstOrDefault
    '            If row IsNot Nothing Then
    '                found.Add(row.Requisition)
    '            End If
    '        Next
    '        Return found
    '    End Function

    '    Private Sub VerifyItemTaxStatus(ByRef item As ReqDetail)
    '        Dim itemtaxCode = item.TaxCode
    '        If _SysproTaxCodes IsNot Nothing Then
    '            Dim foundTaxCode = _SysproTaxCodes.Where(Function(c) Trim(c.TaxCode) = Trim(itemtaxCode)).FirstOrDefault
    '            If foundTaxCode IsNot Nothing Then
    '                If foundTaxCode.CurTaxRate > 0 Then
    '                    item.Taxable = True
    '                Else
    '                    item.Taxable = False
    '                End If
    '            Else
    '                item.Taxable = False
    '            End If
    '        End If
    '    End Sub

    '    Private Sub btnExport_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnExport.ItemClick
    '        AppUtility.DevEx.GridUtility.ExportToXLSX(gvReqDetail, "REQUISITION_DETAIL")
    '    End Sub

    '    Private Sub btnPrintPO_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnPrintPO.ItemClick
    '        Dim selectedrows = GetSelectedRequisitionItems()
    '        If selectedrows IsNot Nothing Then
    '            Dim po = selectedrows.FirstOrDefault.PurchaseOrder
    '            If Not String.IsNullOrWhiteSpace(po) Then
    '                Dim rpt As New rptPurchaseOrder(po)
    '            Else
    '                Notification.WarningMsg("Could not identify a Purchase order number for this requisition.")
    '            End If
    '        End If
    '    End Sub

    '    Private Sub repTaxCodeLkp_EditValueChanged(sender As Object, e As EventArgs) Handles repTaxCodeLkp.EditValueChanged
    '        If gvReqDetail.PostEditor Then
    '            gvReqDetail.UpdateCurrentRow()
    '            'SaveFocusedItem()
    '            Dim row = _reqList(gvReqDetail.GetDataSourceRowIndex(gvReqDetail.FocusedRowHandle))
    '            VerifyItemTaxStatus(row)
    '            SaveItem(row)
    '        End If

    '    End Sub

    '    Private Sub btnDecline_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnDecline.ItemClick
    '        Dim seletedrows = GetSelectedRequisitionDetails() '  GetSelectedRequisitionItems()
    '        If seletedrows IsNot Nothing Then
    '            'Get Decline Reason
    '            Dim reason As String = ""
    '            Using f As New frmNotes("", "DECLINE REASON")
    '                f.ShowDialog()
    '                If Not String.IsNullOrWhiteSpace(f.Note) Then
    '                    reason = $"REQUISITION DECLINED REASON:{Environment.NewLine}{f.Note}"
    '                End If
    '            End Using

    '            If Not String.IsNullOrWhiteSpace(reason) Then
    '                Dim selectedReqs = GetSelectedReqNumbers(seletedrows)
    '                If selectedReqs IsNot Nothing Then
    '                    For Each reqNumber In selectedReqs
    '                        'get the req line items
    '                        Dim foundDetails = _reqList.Where(Function(c) c.Requisition = reqNumber).ToList
    '                        If foundDetails IsNot Nothing Then
    '                            Dim b As New BLL.Requisitions.Decline(foundDetails, _username, _reqUser, reason, _AppDb, _Office365User, _Office365Pwd)
    '                            If b.Process Then
    '                                Notification.InformationMsg("Decline Successful")
    '                                FillRequisitions(_selectedStatus)
    '                            Else
    '                                Notification.WarningMsg($"Decline Failed.{Environment.NewLine}{b.TrnMessage}")
    '                            End If
    '                        End If
    '                    Next
    '                End If
    '            End If
    '        End If
    '    End Sub

    '    Private Sub repCostingMethod_EditValueChanged(sender As Object, e As EventArgs) Handles repCostingMethod.EditValueChanged
    '        If gvReqDetail.PostEditor Then
    '            gvReqDetail.UpdateCurrentRow()
    '            Dim costMethod As String = DirectCast(gvReqDetail.GetFocusedRowCellValue(colCostingMethod), String)
    '            Dim rh = gvReqDetail.FocusedRowHandle
    '            If rh > -1 Then
    '                Dim row = _reqList(gvReqDetail.GetDataSourceRowIndex(rh))
    '                Dim qty As Decimal = CDec(gvReqDetail.GetRowCellValue(rh, colQty))
    '                Dim discPercent As Decimal = CDec(gvReqDetail.GetRowCellValue(rh, colLineDiscPercent))
    '                If (row.CurrentCost = 0) And (row.LastPrice = 0) Then
    '                    'Query db for for costing data
    '                    GetCostingData(row)
    '                End If
    '                Select Case costMethod
    '                    Case CostingMethod.ListPrice.ToString
    '                        'Recalculate total based on the list price
    '                        row.UnitPrice = row.ListPrice
    '                        Dim newUnitPrice = row.UnitPrice - (discPercent / 100 * row.UnitPrice)
    '                        Me.gvReqDetail.SetRowCellValue(rh, colTotalPrice, newUnitPrice * qty)
    '                    Case CostingMethod.CurrentCost.ToString
    '                        'Recalculate total based on the list price
    '                        row.UnitPrice = row.CurrentCost
    '                        Dim newUnitPrice = row.UnitPrice - (discPercent / 100 * row.UnitPrice)
    '                        Me.gvReqDetail.SetRowCellValue(rh, colTotalPrice, newUnitPrice * qty)
    '                    Case CostingMethod.LastCost.ToString, CostingMethod.LastPricePaid.ToString
    '                        row.UnitPrice = row.LastPrice
    '                        'Recalculate total based on the list price
    '                        row.UnitPrice = row.LastPrice
    '                        Dim newUnitPrice = row.UnitPrice - (discPercent / 100 * row.UnitPrice)
    '                        Me.gvReqDetail.SetRowCellValue(rh, colTotalPrice, newUnitPrice * qty)
    '                    Case CostingMethod.Manual.ToString
    '                        row.UnitPrice = 0
    '                        Dim newUnitPrice = row.UnitPrice - (discPercent / 100 * row.UnitPrice)
    '                        Me.gvReqDetail.SetRowCellValue(rh, colTotalPrice, newUnitPrice * qty)
    '                End Select
    '                Me.bsReqDetail.EndEdit()
    '                SaveItem(row)
    '            End If
    '        End If
    '    End Sub

    '    Private Sub GetCostingData(ByRef row As ReqDetail)
    '        If Not String.IsNullOrWhiteSpace(row.Warehouse) And Not String.IsNullOrWhiteSpace(row.StockCode) Then
    '            Dim b As New BLL_Syspro(_SysproCompany, _AppDb)
    '            Dim invDTO As SysproInvMasterDTO
    '            Dim found = b.FillInvPrices(row.StockCode, row.ListPriceCode)
    '            invDTO = b.FillInvMasterByScodeAndWarehouseDTO(row.StockCode, row.Warehouse)
    '            If invDTO IsNot Nothing Then
    '                row.LastPrice = invDTO.LastCostEntered
    '                row.CurrentCost = invDTO.CurrentCost
    '            End If
    '            If found IsNot Nothing Then
    '                row.ListPrice = found.SellingPrice
    '            End If
    '        End If
    '    End Sub

    '    Private Sub repBtnWarehouse_ButtonClick(sender As Object, e As ButtonPressedEventArgs) Handles repBtnWarehouse.ButtonClick
    '        Dim scode = CType(gvReqDetail.GetFocusedRowCellValue(colStockCode), String)
    '        Dim lineType = CType(gvReqDetail.GetFocusedRowCellValue(colType), String)
    '        ' If Not String.IsNullOrWhiteSpace(scode) Then
    '        If lineType = "STOCKED" Then
    '            Using f As New frmBrowseWarehouse()
    '                f.ShowDialog()
    '                If f.SelectedWarehouse IsNot Nothing Then
    '                    If gvReqDetail.FocusedRowHandle > -1 Then
    '                        Dim row = _reqList(gvReqDetail.GetDataSourceRowIndex(gvReqDetail.FocusedRowHandle))
    '                        If row IsNot Nothing Then
    '                            gvReqDetail.BeginDataUpdate()
    '                            row.Warehouse = f.SelectedWarehouse.Warehouse
    '                            gvReqDetail.EndDataUpdate()
    '                            'Commit line to db
    '                            SaveItem(row)
    '                        End If
    '                    End If
    '                End If
    '            End Using
    '        End If
    '        ' End If
    '    End Sub

    '    Private Sub repLkpBuyers_EditValueChanged(sender As Object, e As EventArgs) Handles repLkpBuyers.EditValueChanged
    '        If gvReqDetail.PostEditor Then
    '            gvReqDetail.UpdateCurrentRow()
    '            Dim row = _reqList(gvReqDetail.GetDataSourceRowIndex(gvReqDetail.FocusedRowHandle))
    '            SaveItem(row)
    '        End If
    '    End Sub

    '    Private Function SaveItem(item As ReqDetail) As Boolean
    '        If _service.Update(item) Then
    '            Return True
    '        End If
    '        Return False
    '    End Function

    Private Function SaveFocusedItem() As Boolean
        'gvReqDetail.EndDataUpdate()
        Dim rh As Integer = gvReqDetail.FocusedRowHandle
        'If rh > -1 Then
        '    Dim row = _reqList(gvReqDetail.GetDataSourceRowIndex(rh))
        '    If row IsNot Nothing Then
        '        If _service.Update(row) Then
        '            Return True
        '        End If
        '    End If
        'End If
        'Return False
    End Function

    Private Sub repOrderUom_EditValueChanged(sender As Object, e As EventArgs) Handles repOrderUom.EditValueChanged

        If gvReqDetail.PostEditor Then
            gvReqDetail.UpdateCurrentRow()
            Dim rh = gvReqDetail.GetFocusedDataSourceRowIndex
            Dim rep As ComboBoxEdit = TryCast(sender, ComboBoxEdit)
            Dim row = _reqDetails(rh)
            row.OrderUom = rep.EditValue
            Me.gvReqDetail.SetRowCellValue(rh, colOrderUom, rep.EditValue)
            Dim d As New PSLIDAL.Update
            d.Update(row)
            d.SaveChanges()
            gvReqDetail.PostEditor()
            gvReqDetail.RefreshData()
        End If
    End Sub

    '    Private Sub btnOnHold_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnOnHold.ItemClick
    '        Dim foundRows = GetSelectedRequisitionItems()
    '        If foundRows IsNot Nothing Then
    '            Dim bll As New BLL.Requisitions.ReqActions(foundRows)
    '            If bll.PutOnHold Then
    '                Notification.InformationMsg("Items selected have been put on hold.")
    '            Else
    '                Notification.WarningMsg(bll.TrnMessage)
    '            End If
    '        End If
    '    End Sub

    '    Private Sub btnOffHold_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnOffHold.ItemClick
    '        Dim foundRows = GetSelectedRequisitionItems()
    '        If foundRows IsNot Nothing Then
    '            Dim bll As New BLL.Requisitions.ReqActions(foundRows)
    '            If bll.TakeOffHold Then
    '                Notification.InformationMsg("Items have been taken off hold.")
    '            Else
    '                Notification.WarningMsg(bll.TrnMessage)
    '            End If
    '        End If
    '    End Sub

    '    Private Sub btnEditReqLLine_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnEditReqLLine.ItemClick
    '        Dim foundrows = GetSelectedRequisitionItems()
    '        If foundrows IsNot Nothing Then
    '            If foundrows.Count > 0 Then
    '                'Check if Req number is the same for all records
    '                If ValidateReqNumberInList(foundrows) Then
    '                    Dim f As New frmRequest(foundrows)
    '                    f.ShowDialog()
    '                    FillRequisitions(_selectedStatus)
    '                Else
    '                    Notification.WarningMsg("Only items with the same REQ number can be edited.")
    '                End If
    '            End If
    '        End If
    '    End Sub

    '    Private Function ValidateReqNumberInList(rows As List(Of ReqDetail)) As Boolean
    '        Dim row = rows(0)
    '        Dim foundrows As New List(Of ReqDetail)
    '        If row IsNot Nothing Then
    '            foundrows = rows.Where(Function(c) c.Requisition <> row.Requisition).ToList
    '        End If
    '        Return foundrows.Count = 0
    '    End Function

    '    'Private Sub ReqDetailBindingSource_CurrentChanged(sender As Object, e As EventArgs) Handles ReqDetailBindingSource.CurrentChanged
    '    '    Dim row = DirectCast(ReqDetailBindingSource.Current, ReqDetail)
    '    '    If row IsNot Nothing Then
    '    '        If row.ReqnStatus = 
    '    '    End If
    '    'End Sub

    '#End Region

    '    Private Sub OptimiseGridBasedOnRouteStatus(row As ReqDetail)
    '        btnApprove.Enabled = True
    '        gvReqDetail.OptionsBehavior.ReadOnly = False
    '        gvReqDetail.OptionsBehavior.ReadOnly = False
    '        If row.Authorised Then
    '            'btnApprove.Enabled = False
    '            gvReqDetail.OptionsBehavior.ReadOnly = True
    '        ElseIf row.Approved Then
    '            gvReqDetail.OptionsBehavior.ReadOnly = False
    '        ElseIf row.Routed Then
    '            gvReqDetail.OptionsBehavior.ReadOnly = False
    '        End If
    '    End Sub
    Private _selectedLine As ReqDetail
    Private Sub bsReqDetail_CurrentChanged(sender As Object, e As EventArgs) Handles bsReqDetail.CurrentChanged
        _selectedLine = DirectCast(bsReqDetail.Current, ReqDetail)
        If _selectedLine IsNot Nothing Then
            If _selectedLine.Type = "NON-STOCK" Then
                colStockCode.OptionsColumn.ReadOnly = True
                colDescription.OptionsColumn.ReadOnly = False
            Else
                colDescription.OptionsColumn.ReadOnly = True
                colStockCode.OptionsColumn.ReadOnly = False
            End If
            colType.OptionsColumn.ReadOnly = True
            If _department = "Admin" Or _username.ToUpper() = "SAMANTHA" Then
                repSupplier.ReadOnly = False
                repStockCode.ReadOnly = False
                colPurchaseOrder.OptionsColumn.ReadOnly = False
                colPurchaseOrderLine.OptionsColumn.ReadOnly = False
                colSupplier.OptionsColumn.ReadOnly = False
                colJob.OptionsColumn.ReadOnly = False
                colSupplierName.OptionsColumn.ReadOnly = False
                colQty.OptionsColumn.ReadOnly = False
                colUnitPrice.OptionsColumn.ReadOnly = False
                colOrderUom.OptionsColumn.ReadOnly = False
                colReqnDate.OptionsColumn.ReadOnly = False
                colStock.OptionsColumn.ReadOnly = False
                colStockCode.OptionsColumn.ReadOnly = False
                colType.OptionsColumn.ReadOnly = False
                Return
            End If
            If _department = "Buyer" Then
                colPurchaseOrder.OptionsColumn.ReadOnly = False
                colPurchaseOrderLine.OptionsColumn.ReadOnly = False

            ElseIf _department <> "Buyer" Or _selectedLine.ReqnStatus <> ReqDetailStatus.OnBuyer Then
                colSupplier.OptionsColumn.ReadOnly = True
                colJob.OptionsColumn.ReadOnly = True
                colPurchaseOrder.OptionsColumn.ReadOnly = True
                colPurchaseOrderLine.OptionsColumn.ReadOnly = True
                colSupplierName.OptionsColumn.ReadOnly = True
                colQty.OptionsColumn.ReadOnly = True
                colUnitPrice.OptionsColumn.ReadOnly = True
                colOrderUom.OptionsColumn.ReadOnly = True
                colReqnDate.OptionsColumn.ReadOnly = True
                colStock.OptionsColumn.ReadOnly = True
                colStockCode.OptionsColumn.ReadOnly = True
                colDescription.OptionsColumn.ReadOnly = True
                repSupplier.ReadOnly = True
                repStockCode.ReadOnly = True
            Else
                colPurchaseOrder.OptionsColumn.ReadOnly = True
                colPurchaseOrderLine.OptionsColumn.ReadOnly = True
                repSupplier.ReadOnly = False
                repStockCode.ReadOnly = False
                colSupplier.OptionsColumn.ReadOnly = False
                colJob.OptionsColumn.ReadOnly = False
                colSupplierName.OptionsColumn.ReadOnly = False
                colQty.OptionsColumn.ReadOnly = False
                colUnitPrice.OptionsColumn.ReadOnly = False
                colOrderUom.OptionsColumn.ReadOnly = False
                colReqnDate.OptionsColumn.ReadOnly = False
                colStock.OptionsColumn.ReadOnly = False
                colStockCode.OptionsColumn.ReadOnly = False
                colDescription.OptionsColumn.ReadOnly = False
            End If
            If _department = "Buyer" Or _department = "Admin" Then
                colReceivedDate.OptionsColumn.ReadOnly = False
                colExpectedDelivery.OptionsColumn.ReadOnly = False
                repOrderStatus.ReadOnly = False
            Else
                colReceivedDate.OptionsColumn.ReadOnly = True
                colExpectedDelivery.OptionsColumn.ReadOnly = True
                repOrderStatus.ReadOnly = True
            End If
        End If
    End Sub

    '    Private Sub btnUpdateAcctCodes_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnUpdateAcctCodes.ItemClick
    '        Dim pass = InputBox("Please enter Password", "Update AcctCode", "")
    '        If pass = "P@$$5" Then
    '            Dim bll As New BLL_Syspro(_SysproCompany, _AppDb)
    '            Notification.ShowWaitForm(WaitForm1, "Processing Acct codes")
    '            If bll.ProcessGlCodes2() Then
    '                Notification.CloseWaitForm()
    '                Notification.InformationMsg(bll.TrnMessage)
    '            Else
    '                Notification.CloseWaitForm()
    '                Notification.WarningMsg("No records updated.")
    '            End If
    '        Else
    '            Notification.WarningMsg("Access Denied.")
    '        End If
    '    End Sub

    '    Private Function ValidateAdminUser() As Boolean
    '        Dim pass = InputBox("Please enter Password", "Validate Admin User", "")
    '        If pass = "P@$$5" Then
    '            Return True
    '        Else
    '            Return False
    '        End If
    '    End Function

    '    Private Sub repBtnLinkFiles_ButtonClick(sender As Object, e As ButtonPressedEventArgs) Handles repBtnLinkFiles.ButtonClick
    '        Using f As New OpenFileDialog
    '            f.Multiselect = True
    '            If f.ShowDialog = DialogResult.OK Then
    '                Dim paths = f.FileNames()
    '                If paths IsNot Nothing Then
    '                    'clear saved paths
    '                    _selectedLine.LinkFiles = Nothing
    '                    If _selectedLine IsNot Nothing Then
    '                        For i = 0 To paths.Length - 1
    '                            If String.IsNullOrWhiteSpace(_selectedLine.LinkFiles) Then
    '                                _selectedLine.LinkFiles = paths(i)
    '                            Else
    '                                _selectedLine.LinkFiles = $"{_selectedLine.LinkFiles};{paths(i)}"
    '                            End If
    '                        Next
    '                    End If
    '                End If
    '            End If
    '        End Using
    '    End Sub

    '    Private Function GetLocalValue(val As Decimal, supplierCurrency As String) As Decimal
    '        If Trim(supplierCurrency) <> "R" Then
    '            If _CurrencyInfo IsNot Nothing Then
    '                Dim found = _CurrencyInfo.Where(Function(c) Trim(c.Currency) = Trim(supplierCurrency)).FirstOrDefault
    '                If found IsNot Nothing Then
    '                    Select Case found.BuyMulDiv
    '                        Case "M"
    '                            Return val * found.BuyExchangeRate
    '                    End Select
    '                End If
    '            End If
    '        End If
    '        Return 0
    '    End Function

    '    Private Sub btnDeleteLine_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnDeleteLine.ItemClick
    '        Me.bsReqDetail.EndEdit()
    '        Dim canProceed As Boolean = False
    '        Dim foundRows = GetSelectedRequisitionItems()
    '        If foundRows IsNot Nothing Then
    '            If foundRows.Count > 0 Then
    '                Notification.ShowWaitForm(WaitForm1, "Deleting selected lines")
    '                For Each op In foundRows
    '                    If Not ValidateUserAuthority(op) Then
    '                        MsgBox("Please check you have selected only requisitions created by you")
    '                        Exit Sub
    '                    Else
    '                        canProceed = True
    '                    End If
    '                Next

    '                For Each l In foundRows
    '                    If canProceed = True Then
    '                        If l.ReqnStatus = ReqDetailStatus.Open And String.IsNullOrWhiteSpace(l.PurchaseOrder) Then
    '                            l.ReqnStatus = ReqDetailStatus.Cancelled '27
    '                            _service.Update(foundRows)

    '                            'MsgBox("The selected requisition has been cancelled successfully.")
    '                            ShowAlertNotify($"The selected requisition {l.Requisition} {l.Line} line has been deleted successfully.", "Delete Line", True)
    '                        Else
    '                            ShowAlertNotify($"The selected requisition line  {l.Requisition} {l.Line} is of the incorrect status," &
    '                                            "please confirm that an order has not been generated", "Delete Line", False)
    '                        End If
    '                    Else
    '                        Exit Sub
    '                    End If
    '                    FillRequisitions(ReqDetailStatus.Open)
    '                Next
    '                Notification.CloseWaitForm()
    '            Else
    '                MsgBox("Please check that at leat only one requisition lIne has been selected.")
    '            End If
    '        End If

    '    End Sub

    '    Private Sub frmRequisitions_Closing(sender As Object, e As CancelEventArgs) Handles MyBase.Closing
    '        gvReqDetail.ClearColumnsFilter()
    '        gvReqDetail.FindFilterText = ""
    '        GridControl2.MainView.SaveLayoutToRegistry(regKey)
    '    End Sub

    '    Private Sub btnResetGridLayout_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnResetGridLayout.ItemClick
    '        GridControl2.ForceInitialize()
    '        ' Restore the previously saved layout  
    '        'write aml format to temp drive and load it - could notfigure a way to load directly

    '        GridControl2.MainView.RestoreLayoutFromXml(Entity.Helper.CreateFileToTemp(My.Resources.RequisitionGridLayoutReset, "RequisitionGridLayoutReset.xml"))
    '        GroupAndSortGridview(_selectedStatus)
    '        'GridControl2.MainView.RestoreLayoutFromXml("C:\Temp\RequisitionGridLayoutReset.xml")
    '        'GridControl2.MainView.RestoreLayoutFromXml(My.Resources.RequisitionGridLayoutReset)
    '    End Sub

    '    Private Sub ShowAlertNotify(msg As String, caption As String, success As Boolean)
    '        Dim img As Image
    '        If success Then
    '            img = My.Resources.flag_green
    '        Else
    '            img = My.Resources.flag_red
    '        End If

    '        AlertControl1.Show(Me, New Alerter.AlertInfo(caption, msg, Nothing, img))
    '    End Sub

    Private Sub GroupAndSortGridview(reqStatus As ReqDetailStatus)
        Select Case reqStatus
            Case ReqDetailStatus.Open

                gvReqDetail.OptionsView.ShowGroupedColumns = False
                colJobno.GroupIndex = 0
            Case ReqDetailStatus.Confirmed, ReqDetailStatus.Complete
                gvReqDetail.SortInfo.ClearAndAddRange({New GridColumnSortInfo(colPurchaseOrder, ColumnSortOrder.Descending),
                New GridColumnSortInfo(colPurchaseOrderLine, ColumnSortOrder.Ascending)})
                'gvReqDetail.OptionsView.ShowGroupedColumns = False
                colPurchaseOrder.GroupIndex = 0
        End Select
        gvReqDetail.ExpandAllGroups()
    End Sub

    Private Sub GridControl2_Click(sender As Object, e As EventArgs) Handles GridControl2.Click

    End Sub

    Private Sub btnApprove_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnApprove.ItemClick
        Dim selectedRows As New List(Of ReqDetail)
        'get all selected items from the items grid
        Dim selectedRowHandles = gvReqDetail.GetSelectedRows
        Dim seletedrows = GetSelectedRequisitionItems()
        Dim routeToUser As User = Nothing
        Dim success As Boolean
        Dim routetousr As String
        success = False
        If seletedrows IsNot Nothing Then
            '  If Not seletedrows.Any(Function(c) c.Approved2 IsNot Nothing) Then
            If ValidateForApprove(seletedrows) Then


                If Notification.ConfirmMsg("Are you sure to approve the selected requisitions?") Then


                    For i = 0 To seletedrows.Count - 1
                        Dim temp As New ReqDetail
                        temp = seletedrows(i)
                        Using d As New PSLIDAL.Update
                            If temp.ReqnStatus = ReqDetailStatus.Approver2 Then
                                temp.Approved2 = True
                                temp.Approved2By = _username
                                temp.Approved2DateTime = DateTime.Now
                                temp.ReqnStatus = ReqDetailStatus.Complete
                                temp.ReqnStatusDesc = "Approved"
                                'If routeToUser IsNot Nothing Then
                            ElseIf temp.ReqnStatus = ReqDetailStatus.Approver Then
                                temp.Approved = True
                                temp.ApprovedBy = _username
                                temp.ApprovedDate = DateTime.Now

                                temp.ReqnStatusDesc = "Approval 1"
                            End If

                            'Route to selected user 
                            d.Update(temp)
                            d.SaveChanges()


                            ' End If

                        End Using


                        'End If

                    Next

                    success = True
                    btnApprove.Enabled = False
                    Notification.InformationMsg("Approved Successfully")
                    'FillData()
                End If
                WaitForm1.Close()

            Else
                Notification.WarningMsg(_validationErrorMessages.ToString)
            End If
            ' End If
        End If
    End Sub

    Private Sub btnRefresh_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnRefresh.ItemClick
        FillData()
    End Sub

    Private Sub gvReqDetail_CellValueChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs) Handles gvReqDetail.CellValueChanged
        If gvReqDetail.FocusedRowHandle < 0 Then
            Return
        End If
        Dim saveRequired As Boolean = False
        Dim newValue As String = CType(e.Value, String)
        Dim currency As String = CType(gvReqDetail.GetRowCellValue(e.RowHandle, colCurrency), String)
        Dim row = _reqDetails(gvReqDetail.GetDataSourceRowIndex(gvReqDetail.FocusedRowHandle))
        Dim colName As String = ""
        Dim Value As String = ""
        Dim isString As Boolean = True
        Dim isModified As Boolean = False
        Select Case e.Column.Name
            Case colUnitPrice.Name
                Dim newUnitPrice = CDec(newValue)
                Dim qty As Decimal = CDec(gvReqDetail.GetRowCellValue(e.RowHandle, colQty))
                Dim discPercent As Decimal = CDec(gvReqDetail.GetRowCellValue(e.RowHandle, colLineDiscPercent))
                newUnitPrice = newUnitPrice - (discPercent / 100 * newUnitPrice)
                Me.gvReqDetail.SetRowCellValue(e.RowHandle, colTotalPrice, newUnitPrice * qty)
                Dim totPrice = newUnitPrice * qty
                ' gvReqDetail.SetRowCellValue(e.RowHandle, colLocalValue, GetLocalValue((newUnitPrice * qty), currency))
                Me.bsReqDetail.EndEdit()
                isModified = True
                colName = "UnitPrice=" & newValue.Replace(",", ".") & ",TotalPrice=" & totPrice.ToString().Replace(",", ".")
                saveRequired = True
            Case colQty.Name
                Dim newQty = CDec(newValue)
                Dim unitPrice As Decimal = CDec(gvReqDetail.GetRowCellValue(e.RowHandle, colUnitPrice))
                Dim discPercent As Decimal = CDec(gvReqDetail.GetRowCellValue(e.RowHandle, colLineDiscPercent))
                unitPrice = unitPrice - (discPercent / 100 * unitPrice)
                Me.gvReqDetail.SetRowCellValue(e.RowHandle, colTotalPrice, unitPrice * newQty)
                ' gvReqDetail.SetRowCellValue(e.RowHandle, colLocalValue, GetLocalValue((newUnitPrice * qty), currency))
                Me.bsReqDetail.EndEdit()
                isModified = True
                Dim totPrice = unitPrice * newQty
                colName = "Qty=" & newValue.Replace(",", ".") & ",UnitPrice=" & unitPrice.ToString().Replace(",", ".") & ",TotalPrice=" & totPrice.ToString().Replace(",", ".")
                saveRequired = True
            Case colExpected.Name

                row.ExpectedDeliveryDate = e.Value
                Me.bsReqDetail.EndEdit()
                isModified = True
                saveRequired = True
            Case colReceivedDate.Name
                row.ReceivedDate = e.Value
                ' Me.gvReqDetail.SetRowCellValue(e.RowHandle, colReceivedDate, CDate(e.Value))
                ' gvReqDetail.SetRowCellValue(e.RowHandle, colLocalValue, GetLocalValue((newUnitPrice * qty), currency))
                Me.bsReqDetail.EndEdit()
                isModified = True
                saveRequired = True
            Case colReqnDate.Name
                row.ReqnDate = e.Value
                ' Me.gvReqDetail.SetRowCellValue(e.RowHandle, colReceivedDate, CDate(e.Value))
                ' gvReqDetail.SetRowCellValue(e.RowHandle, colLocalValue, GetLocalValue((newUnitPrice * qty), currency))
                Me.bsReqDetail.EndEdit()
                isModified = True
                saveRequired = True

            Case colPurchaseOrder.Name
                isModified = True
                'row.ReqnStatus = ReqDetailStatus.PurchaseOrderCreated
                'row.ReqnStatusDesc = "PurchaseOrder Created"
                colName = "PurchaseOrder='" & newValue & "'"
            Case colPurchaseOrderLine.Name
                isModified = True
                colName = "PurchaseOrderLine=" & newValue
            Case colNotes.Name
                isModified = True
                colName = "Notes='" & newValue & "'"
            Case colReqnReason.Name
                isModified = True
                colName = "ReqnReason='" & newValue & "'"
            Case colType.Name
                If gvReqDetail.GetRowCellValue(e.RowHandle, colReqnStatus) = ReqDetailStatus.Declined Then
                    Return
                End If
                isModified = True
                Dim unitPrice = (gvReqDetail.GetRowCellValue(e.RowHandle, colType))
                If unitPrice = "NON-STOCK" Then
                    Me.gvReqDetail.SetRowCellValue(e.RowHandle, colStockCode, "NON-STOCK")
                Else
                    Me.gvReqDetail.SetRowCellValue(e.RowHandle, colStockCode, "")
                End If
                Me.gvReqDetail.SetRowCellValue(e.RowHandle, colDescription, "")
                row.StockCode = (gvReqDetail.GetRowCellValue(e.RowHandle, colStockCode))
                row.Description = (gvReqDetail.GetRowCellValue(e.RowHandle, colDescription))
                row.Type = (gvReqDetail.GetRowCellValue(e.RowHandle, colType))
            Case colDescription.Name
                If gvReqDetail.GetRowCellValue(e.RowHandle, colReqnStatus) = ReqDetailStatus.Declined Then
                    Return
                End If
                isModified = True
                Dim unitPrice = (gvReqDetail.GetRowCellValue(e.RowHandle, colType))
                If unitPrice = "NON-STOCK" Then
                    row.Description = (gvReqDetail.GetRowCellValue(e.RowHandle, colDescription))
                End If
        End Select
        If isModified Then
            Dim d As New PSLIDAL.Update
            d.Update(row)
            d.SaveChanges()

        End If

    End Sub

    Private Sub repStockCode_Click(sender As Object, e As EventArgs) Handles repStockCode.Click
        Dim lineType As String = CType(Me.gvReqDetail.GetFocusedRowCellValue(colType), String)
        Dim reqnStatus As Integer = CType(Me.gvReqDetail.GetFocusedRowCellValue(colReqnStatus), Integer)
        If _department = "Admin" Or _username.ToUpper() = "SAMANTHA" Then


        ElseIf _department <> "Buyer" Or reqnStatus <> ReqDetailStatus.OnBuyer Then
            Return
        End If

        If lineType = "STOCKED" Then
            Using f As New frmBrowseStockCode("")
                f.ShowDialog()
                If f.SelectedCode IsNot Nothing Then
                    Dim rh = gvReqDetail.GetFocusedDataSourceRowIndex
                    Dim row = _reqDetails(rh)
                    'GridView1.BeginDataUpdate()
                    row.StockCode = f.SelectedCode.ItemCode
                    row.Description = f.SelectedCode.Description
                    '' row.OrderUom = f.SelectedCode.UnitSize
                    ''GridView1.EndDataUpdate()

                    ''Me.gvReqDetail.SetRowCellValue(rh, colOrderUom, row.OrderUom)
                    'Dim Str As String = "Driver={Pervasive ODBC Engine Interface}; ServerName=localhost;DBQ=CODEXREQ;"
                    'Dim con As New OdbcConnection(Str)
                    'Dim insStr As String = "Update ReqDetail set StockCode = '" & row.StockCode & "',Description = '" & row.Description & "' where Requisition=" & row.Requisition & " and Line=" & row.Line
                    'insStr = insStr.Replace("/", "-")
                    'Dim myAccessCommand As New OdbcCommand(insStr, con)
                    'Dim myDataAdapter As New OdbcDataAdapter(myAccessCommand)
                    'con.Open()
                    'myAccessCommand.ExecuteNonQuery()
                    'con.Close()
                    Dim d As New PSLIDAL.Update
                    d.Update(row)
                    d.SaveChanges()
                End If
            End Using
            gvReqDetail.RefreshData()
        End If

    End Sub

    '    Private Function ValidateUserAuthority(op As ReqDetail) As Boolean
    '        Dim canProceed As Boolean = False
    '        If _username <> "ADMIN" Then
    '            If op.Originator = _username _
    '                             Or (_username = "KYLIET") _
    '                             Or (_username = "DONAVAN") Then
    '                canProceed = True
    '            End If
    '        Else
    '            canProceed = True
    '        End If
    '        Return canProceed
    '    End Function

    Private Sub gvReqDetail_RowCellStyle(sender As Object, e As RowCellStyleEventArgs) Handles gvReqDetail.RowCellStyle
        Dim view As GridView = DirectCast(sender, GridView)

        If Not gvReqDetail.IsValidRowHandle(e.RowHandle) Then
            Return
        End If

        If e.RowHandle < 0 Then
            Return
            '    Console.WriteLine("porsitive thinking")
        End If
        'Complete = Blue
        'New = Red

        Dim approved As Boolean = view.GetRowCellValue(e.RowHandle, colApproved) 'Green

        Dim Routed As Boolean = view.GetRowCellValue(e.RowHandle, colRouted) 'Yellow
        Dim reqstatus = view.GetRowCellValue(e.RowHandle, colReqnStatus)
        Dim orderStatus = view.GetRowCellValue(e.RowHandle, colOrderStatus)

        If reqstatus = ReqDetailStatus.Complete Then
            'Complete
            e.Appearance.BackColor = Color.LightBlue
            'view.SetRowCellValue(e.RowHandle, colStatusName, "Approved")
        ElseIf reqstatus = ReqDetailStatus.Closed Then
            'Complete
            e.Appearance.BackColor = Color.LightBlue
            ' view.SetRowCellValue(e.RowHandle, colStatusName, "Closed")
        ElseIf reqstatus = ReqDetailStatus.Cancelled Then
            'Complete
            e.Appearance.BackColor = Color.Gray
            'view.SetRowCellValue(e.RowHandle, colStatusName, "Canceled")
        ElseIf reqstatus = ReqDetailStatus.OnBuyer Then
            e.Appearance.BackColor = Color.Orange
            ' view.SetRowCellValue(e.RowHandle, colStatusName, "Routed")
        ElseIf reqstatus = ReqDetailStatus.Approver2 Then
            'view.SetRowCellValue(e.RowHandle, colStatusName, "Final Approval")
            e.Appearance.BackColor = Color.LightGreen
        ElseIf reqstatus = ReqDetailStatus.Declined Then
            ' view.SetRowCellValue(e.RowHandle, colStatusName, "Declined")
            e.Appearance.BackColor = Color.Red
        ElseIf reqstatus = ReqDetailStatus.Open Then
            ' view.SetRowCellValue(e.RowHandle, colStatusName, "Created")
            e.Appearance.BackColor = Color.Yellow
        ElseIf reqstatus = ReqDetailStatus.Approver Then
            'Complete
            'view.SetRowCellValue(e.RowHandle, colStatusName, "Approval 1")
            e.Appearance.BackColor = Color.Purple
             e.Appearance.ForeColor = Color.White
        ElseIf reqstatus = ReqDetailStatus.SAMANTHA Then
            'Complete
            e.Appearance.BackColor = Color.Pink
            e.Appearance.ForeColor = Color.White
        ElseIf reqstatus = ReqDetailStatus.PurchaseOrderCreated Then
            'Complete
            e.Appearance.BackColor = Color.RosyBrown
            e.Appearance.ForeColor = Color.White
            'view.SetRowCellValue(e.RowHandle, colStatusName, "Samantha")
        Else
            e.Appearance.BackColor = DefaultBackColor
        End If

        If orderStatus = "Ordered" Then

            e.Appearance.ForeColor = Color.Black

        ElseIf orderStatus = "Expected Delivery Date" Then
            e.Appearance.ForeColor = Color.White
        ElseIf orderStatus = "Date Received" Then
            e.Appearance.ForeColor = Color.Teal
        ElseIf orderStatus = "Delayed" Then
            e.Appearance.ForeColor = Color.Tomato
        ElseIf orderStatus = "Received" Then
            e.Appearance.ForeColor = Color.LightGoldenrodYellow
        Else

            ' e.Appearance.ForeColor = Color.Black
        End If
        If e.Column.FieldName = "PoDocument" Then
            e.Appearance.ForeColor = Color.Green
        End If

    End Sub

    Private Sub btnNewUser_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnNewUser.ItemClick
        Using f As New frmUsersNew()
            f.ShowDialog()

        End Using
    End Sub

    '    Private Sub btnEditRequisition_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnEditRequisition.ItemClick
    '        If _selectedLine IsNot Nothing Then
    '            Dim details = _reqList.Where(Function(c) c.Requisition = _selectedLine.Requisition).ToList


    '            If details.Count > 0 Then
    '                Using f As New frmRequest(details)
    '                    f.ShowDialog()
    '                    FillRequisitions(_selectedStatus)
    '                    gvReqDetail.ExpandAllGroups()
    '                End Using
    '            End If
    '        End If
    '    End Sub

    Private Function GetSelectedRequisitionDetails() As List(Of ReqDetail)
        If _selectedLine IsNot Nothing Then
            Return _reqList.Where(Function(c) c.Requisition = _selectedLine.Requisition).ToList
        End If
        Return Nothing
    End Function

    Private Sub btnDecline_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnDecline.ItemClick
        Dim selectedRows As New List(Of ReqDetail)
        'get all selected items from the items grid
        Dim selectedRowHandles = gvReqDetail.GetSelectedRows
        Dim seletedrows = GetSelectedRequisitionItems()
        Dim routeToUser As User = Nothing
        Dim success As Boolean
        Dim routetousr As String
        success = False
        If seletedrows IsNot Nothing Then
            'If Not seletedrows.Any(Function(c) c.Approved2 IsNot Nothing) Then
            If ValidateForDecline(seletedrows) Then

                WaitForm1.Show()
                If Notification.ConfirmMsg("Are you sure to decline the selected requisitions?") Then

                    Dim reason As String = ""
                    Using f As New frmNotes("", "DECLINE REASON")
                        f.ShowDialog()
                        If Not String.IsNullOrWhiteSpace(f.Note) Then
                            reason = $"REQUISITION DECLINED REASON:{Environment.NewLine}{f.Note}"
                        End If
                    End Using
                    For i = 0 To seletedrows.Count - 1
                        Dim temp As New ReqDetail
                        temp = seletedrows(i)
                        Using d As New PSLIDAL.Update


                            temp.Decline = True
                            temp.DeclineBy = _username
                            temp.DeclineTime = DateTime.Now
                            temp.ReqnStatus = ReqDetailStatus.Declined
                            success = True
                            temp.ReqnStatusDesc = "Declined"
                            temp.DeclineReason = reason
                            'Route to selected user 
                            d.Update(temp)
                            d.SaveChanges()


                            ' End If

                        End Using


                        'End If

                    Next
                    If success Then
                        Notification.InformationMsg("Declined Successfully")
                        Dim user = GetOriginator(seletedrows(0))
                        If user IsNot Nothing Then
                            sendCancelmail(user.Email, _username, user.FirstName, seletedrows, "", "Declined")
                        End If
                    End If


                    ' FillData()
                End If
                WaitForm1.Close()

            Else
                Notification.WarningMsg(_validationErrorMessages.ToString)
            End If
            ' End If
        End If
    End Sub

    Private Sub btnCancelRequisition_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnCancelRequisition.ItemClick
        Dim selectedRows As New List(Of ReqDetail)
        'get all selected items from the items grid
        Dim selectedRowHandles = gvReqDetail.GetSelectedRows
        Dim seletedrows = GetSelectedRequisitionItems()
        Dim routeToUser As User = Nothing
        Dim success As Boolean
        Dim routetousr As String
        success = False
        If seletedrows IsNot Nothing Then
            ' If Not seletedrows.Any(Function(c) c.Approved2 IsNot Nothing) Then
            If ValidateForCancel(seletedrows) Then

                WaitForm1.Show()
                If Notification.ConfirmMsg("Are you sure to cancel the selected requisitions?") Then


                    For i = 0 To seletedrows.Count - 1
                        Dim temp As New ReqDetail
                        temp = seletedrows(i)
                        Using d As New PSLIDAL.Update

                            temp.Canceled = True
                            temp.CanceledBy = _username
                            temp.CanceledDateTime = DateTime.Now
                            temp.ReqnStatus = ReqDetailStatus.Cancelled
                            temp.ReqnStatusDesc = "Cancelled"
                            'Route to selected user 
                            d.Update(temp)
                            d.SaveChanges()


                            ' End If

                        End Using


                        'End If

                    Next

                    success = True
                    Notification.InformationMsg("Cancelled Successfully")
                    Dim user = GetOriginator(seletedrows(0))
                    If user IsNot Nothing Then
                        sendCancelmail(user.Email, _username, user.FirstName, seletedrows, "", "Cancelled")
                    End If

                    'FillData()
                End If
                WaitForm1.Close()

            Else
                Notification.WarningMsg(_validationErrorMessages.ToString)
            End If
            ' End If
        End If
    End Sub
    Private Function GetOriginator(selList As ReqDetail) As User
        Dim b As New PSLIDAL.Update
        Dim originator = From user In b.FillUsers
                         Join req In b.FillReqDetail On user.Username Equals req.Originator
                         Where req.Requisition = selList.Requisition And req.Line = selList.Line
                         Select user
        Return originator.ToList().FirstOrDefault()
    End Function
    Private Sub btnPrintRequisition_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnPrintRequisition.ItemClick
        Dim selectedRows As New List(Of ReqDetail)
        'get all selected items from the items grid
        Dim selectedRowHandles = gvReqDetail.GetSelectedRows
        Dim seletedrows = GetSelectedRequisitionItems()
        If seletedrows IsNot Nothing Then
            If ValidateForPrint(seletedrows) Then
                Dim rpt As New rptRequisition(seletedrows, True)
            Else
                Notification.WarningMsg(_validationErrorMessages.ToString)
                ' rpt.ShowPreviewDialog
            End If
        End If
    End Sub

    Private Sub btnExport_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnExport.ItemClick

    End Sub

    Private Sub btnResetGridLayout_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnResetGridLayout.ItemClick

    End Sub

    Private Sub gvReqDetail_SelectionChanged(sender As Object, e As SelectionChangedEventArgs) Handles gvReqDetail.SelectionChanged
        Dim selectedRows As Integer() = gvReqDetail.GetSelectedRows()
        Dim prevStatus = 0
        For Each gridRowHandle As Integer In selectedRows

            Dim reqnStatus = gvReqDetail.GetRowCellValue(gridRowHandle, colReqnStatus)

            If _department = "Originator" Then
                If reqnStatus <> ReqDetailStatus.Open Then
                    gvReqDetail.UnselectRow(gridRowHandle)
                    gvReqDetail.RefreshRow(gridRowHandle)
                End If
            End If
            'If _department = "Buyer" Or _department = "Admin" Then
            '    If reqnStatus = ReqDetailStatus.OnBuyer Or reqnStatus = ReqDetailStatus.Closed Then
            '    Else

            '        gvReqDetail.UnselectRow(gridRowHandle)
            '        gvReqDetail.RefreshRow(gridRowHandle)
            '    End If
            'End If
            'If _department = "Approvar1" Or _department = "Admin" Then
            '    If reqnStatus <> ReqDetailStatus.Approver Or reqnStatus <> ReqDetailStatus.Approver2 Then
            '        gvReqDetail.UnselectRow(gridRowHandle)
            '        gvReqDetail.RefreshRow(gridRowHandle)
            '    End If
            'End If
            'If _department = "Approvar2" Or _department = "Admin" Then
            '    If reqnStatus <> ReqDetailStatus.Approver2 Then
            '        gvReqDetail.UnselectRow(gridRowHandle)
            '        gvReqDetail.RefreshRow(gridRowHandle)
            '    End If
            'End If

        Next
    End Sub

    Private Sub gvReqDetail_RowLoaded(sender As Object, e As DevExpress.XtraGrid.Views.Base.RowEventArgs) Handles gvReqDetail.RowLoaded

    End Sub

    Private Sub repOrderStatus_EditValueChanged(sender As Object, e As EventArgs) Handles repOrderStatus.EditValueChanged
        If gvReqDetail.PostEditor Then
            '  gvReqDetail.UpdateCurrentRow()
            'Dim rh = gvReqDetail.FocusedRowHandle
            Dim rep As ComboBoxEdit = TryCast(sender, ComboBoxEdit)
            Dim rh = gvReqDetail.GetFocusedDataSourceRowIndex
            Dim row = _reqDetails(rh)
            row.ReqnOverallStatus = rep.EditValue
            'Me.gvReqDetail.SetRowCellValue(rh, colOrderStatus, rep.EditValue)
            Dim d As New PSLIDAL.Update
            d.Update(row)
            d.SaveChanges()
            gvReqDetail.RefreshData()
        End If
    End Sub

    Private Sub btnPrintJob_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnPrintJob.ItemClick
        Dim selectedRows As New List(Of ReqDetail)
        'get all selected items from the items grid
        Dim selectedRowHandles = gvReqDetail.GetSelectedRows
        Dim seletedrows = GetSelectedRequisitionItems()
        If seletedrows IsNot Nothing Then
            If ValidateForJobPrint(seletedrows) Then
                Dim rpt As New rptMultipleRequisition(seletedrows, True)
            Else
                ' Notification.WarningMsg(_validationErrorMessages.ToString)
                ' rpt.ShowPreviewDialog
            End If
        End If
    End Sub

    Private Sub BarStaticItem9_ItemClick(sender As Object, e As ItemClickEventArgs) Handles BarStaticItem9.ItemClick
        FilterData(ReqDetailStatus.Open)
    End Sub

    Private Sub Samantha_ItemClick(sender As Object, e As ItemClickEventArgs) Handles Samantha.ItemClick
        FilterData(ReqDetailStatus.SAMANTHA)
    End Sub

    Private Sub lblDecline_ItemClick(sender As Object, e As ItemClickEventArgs) Handles lblDecline.ItemClick
        FilterData(ReqDetailStatus.Declined)
    End Sub

    Private Sub lblRouted_ItemClick(sender As Object, e As ItemClickEventArgs) Handles lblRouted.ItemClick
        FilterData(ReqDetailStatus.OnBuyer)
    End Sub

    Private Sub lblFinalApp_ItemClick(sender As Object, e As ItemClickEventArgs) Handles lblFinalApp.ItemClick
        FilterData(ReqDetailStatus.Approver2)
    End Sub

    Private Sub lblCancelled_ItemClick(sender As Object, e As ItemClickEventArgs) Handles lblCancelled.ItemClick
        FilterData(ReqDetailStatus.Cancelled)
    End Sub

    Private Sub lblApp1_ItemClick(sender As Object, e As ItemClickEventArgs) Handles lblApp1.ItemClick
        FilterData(ReqDetailStatus.Approver)
    End Sub

    Private Sub lblApproved_ItemClick(sender As Object, e As ItemClickEventArgs) Handles lblApproved.ItemClick
        FilterData(ReqDetailStatus.Closed)
    End Sub

    Private Sub btnShowAll_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnShowAll.ItemClick
        ShowAllData()
    End Sub

    Private Sub btnClearFilter_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnClearFilter.ItemClick
        FillData()
    End Sub

    Private Sub btnArchive_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnArchive.ItemClick
        Dim selectedRows As New List(Of ReqDetail)
        'get all selected items from the items grid
        Dim selectedRowHandles = gvReqDetail.GetSelectedRows
        Dim seletedrows = GetSelectedRequisitionItems()
        Dim routeToUser As User = Nothing
        Dim success As Boolean
        Dim routetousr As String
        success = False
        If seletedrows IsNot Nothing Then
            ' If Not seletedrows.Any(Function(c) c.Approved2 IsNot Nothing) Then
            If ValidateForArchive(seletedrows) Then

                WaitForm1.Show()
                If Notification.ConfirmMsg("Are you sure to archive the selected requisitions?") Then


                    For i = 0 To seletedrows.Count - 1
                        Dim temp As New ReqDetail
                        temp = seletedrows(i)
                        Using d As New PSLIDAL.Update

                            temp.Archive = True
                            temp.ArchivedBy = _username
                            temp.ArchivedTime = DateTime.Now
                            d.Update(temp)
                            d.SaveChanges()


                            ' End If

                        End Using


                        'End If

                    Next

                    success = True
                    Notification.InformationMsg("Archived Successfully")


                    FillData()
                End If
                WaitForm1.Close()

            Else
                Notification.WarningMsg(_validationErrorMessages.ToString)
            End If
            ' End If
        End If
    End Sub

    Private Sub btnViewArchive_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnViewArchive.ItemClick
        ShowArchiveData()
    End Sub

    Private Sub btnAttachPO_ButtonClick(sender As Object, e As ButtonPressedEventArgs)

    End Sub
    Private Shared Function ConvertFileToByteArray(filePath As String) As Byte()
        Return File.ReadAllBytes(filePath)
    End Function

    Private Sub btnAttachPO_Click(sender As Object, e As EventArgs) Handles btnAttachPO.Click
        attachPO()
    End Sub

    Private Sub lblPOCreated_ItemClick(sender As Object, e As ItemClickEventArgs) Handles lblPOCreated.ItemClick
        FilterData(ReqDetailStatus.PurchaseOrderCreated)
    End Sub

    Private Sub btnViewPO_KeyPress(sender As Object, e As KeyPressEventArgs) Handles btnViewPO.KeyPress
        'AppUtility.UI.Notification.ErrorMsg("Please enter purchase order number")
    End Sub

    Private Sub btnViewPO_Enter(sender As Object, e As EventArgs) Handles btnViewPO.Enter
        viewPO()
    End Sub

    Private Sub btnViewPO_Click(sender As Object, e As EventArgs) Handles btnViewPO.Click
        viewPO()
    End Sub
    Private Sub viewQuote()
        Dim rh = gvReqDetail.GetFocusedDataSourceRowIndex
        Dim row = _reqDetails(rh)
        If row.QuoteDocument IsNot Nothing Then


            'Dim tempFilePath As String = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() & ".pdf")
            'File.WriteAllBytes(tempFilePath, row.PoDocument)
            Using f As New frmViewDocument(row.QuoteDocument)
                f.ShowDialog()
            End Using
            'Process.Start(tempFilePath)
        Else
            MessageBox.Show("File not found in database.")
        End If
    End Sub
    Private Sub viewBuyerQuote()
        Dim rh = gvReqDetail.GetFocusedDataSourceRowIndex
        Dim row = _reqDetails(rh)
        If row.BuyerDocument IsNot Nothing Then


            'Dim tempFilePath As String = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() & ".pdf")
            'File.WriteAllBytes(tempFilePath, row.PoDocument)
            Using f As New frmViewDocument(row.BuyerDocument)
                f.ShowDialog()
            End Using
            'Process.Start(tempFilePath)
        Else
            MessageBox.Show("File not found in database.")
        End If
    End Sub
    Private Sub viewPO()
        Dim rh = gvReqDetail.GetFocusedDataSourceRowIndex
        Dim row = _reqDetails(rh)
        If row.PoDocument IsNot Nothing Then


            'Dim tempFilePath As String = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString() & ".pdf")
            'File.WriteAllBytes(tempFilePath, row.PoDocument)
            Using f As New frmViewDocument(row.PoDocument)
                f.ShowDialog()
            End Using
            'Process.Start(tempFilePath)
        Else
            MessageBox.Show("File not found in database.")
        End If
    End Sub
    Private Sub attachPO()
        Dim rh = gvReqDetail.GetFocusedDataSourceRowIndex
        Dim row = _reqDetails(rh)
        If row.PurchaseOrder Is Nothing Then
            AppUtility.UI.Notification.ErrorMsg("Please enter purchase order number")
            Return
        End If
        XtraOpenFileDialog1.Filter = "PDF files (*.pdf)|*.pdf|All files (*.*)|*.*"
        If XtraOpenFileDialog1.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
            Dim File = XtraOpenFileDialog1.FileName
            Dim fileBytes As Byte() = ConvertFileToByteArray(File)
            Dim attachementString = Encoding.UTF8.GetString(fileBytes)
            row.PoDocument = fileBytes
            row.POLinkedBy = _username
            row.POLinkedDate = DateTime.Now
            'GridView1.BeginDataUpdate()
            ' row.PoDocument = fileBytes
            Dim d As New PSLIDAL.Update
            d.Update(row)
            d.SaveChanges()
            AppUtility.UI.Notification.InformationMsg("Attached Successfully")
        End If
    End Sub
    Private Sub attachBuyerQuote()
        If _department = "Buyer" Or _department = "Admin" Then
        Else
            AppUtility.UI.Notification.ErrorMsg("You don't have rights to access")
            Return
        End If
        Dim rh = gvReqDetail.GetFocusedDataSourceRowIndex
        Dim row = _reqDetails(rh)

        XtraOpenFileDialog1.Filter = "PDF files (*.pdf)|*.pdf|All files (*.*)|*.*"
        If XtraOpenFileDialog1.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
            Dim File = XtraOpenFileDialog1.FileName
            Dim fileBytes As Byte() = ConvertFileToByteArray(File)
            Dim attachementString = Encoding.UTF8.GetString(fileBytes)
            row.BuyerDocument = fileBytes
            row.BuyerDocLinkedBy = _username
            'row.POLinkedDate = DateTime.Now
            'GridView1.BeginDataUpdate()
            ' row.PoDocument = fileBytes
            Dim d As New PSLIDAL.Update
            d.Update(row)
            d.SaveChanges()
            AppUtility.UI.Notification.InformationMsg("Quote Linked Successfully")
        End If
    End Sub

    Private Sub btnAttachPO_Enter(sender As Object, e As EventArgs) Handles btnAttachPO.Enter
        attachPO()
    End Sub

    Private Sub btnViewQuote_Enter(sender As Object, e As EventArgs) Handles btnViewQuote.Enter
        viewQuote()
    End Sub

    Private Sub btnViewQuote_Click(sender As Object, e As EventArgs) Handles btnViewQuote.Click
        viewQuote()
    End Sub

    Private Sub btnPOCreate_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnPOCreate.ItemClick
        Dim selectedRows As New List(Of ReqDetail)
        'get all selected items from the items grid
        Dim selectedRowHandles = gvReqDetail.GetSelectedRows
        Dim seletedrows = GetSelectedRequisitionItems()
        Dim routeToUser As User = Nothing
        Dim success As Boolean
        Dim routetousr As String
        success = False
        If seletedrows IsNot Nothing Then
            ' If Not seletedrows.Any(Function(c) c.Approved2 IsNot Nothing) Then
            If ValidateForPOCreate(seletedrows) Then

                WaitForm1.Show()
                If Notification.ConfirmMsg("Are you sure to mark the selected requisitions to PO Created?") Then


                    For i = 0 To seletedrows.Count - 1
                        Dim temp As New ReqDetail
                        temp = seletedrows(i)
                        Using d As New PSLIDAL.Update


                            temp.ReqnStatus = ReqDetailStatus.PurchaseOrderCreated
                            temp.ReqnStatusDesc = "PurchaseOrder Created"
                            'Route to selected user 
                            d.Update(temp)
                            d.SaveChanges()


                            ' End If

                        End Using


                        'End If

                    Next

                    success = True
                    Notification.InformationMsg("PO Created Successfully")
                    'Dim user = GetOriginator(seletedrows(0))
                    'If user IsNot Nothing Then
                    '    sendCancelmail(user.Email, _username, user.FirstName, seletedrows, "", "PO Created")
                    'End If
                    'Dim user = GetOriginator(seletedrows(0))
                    'If user IsNot Nothing Then
                    '    sendCancelmail(user.Email, _username, user.FirstName, seletedrows, "", "Cancelled")
                    'End If

                    'FillData()
                End If
                WaitForm1.Close()

            Else
                Notification.WarningMsg(_validationErrorMessages.ToString)
            End If
            ' End If
        End If
    End Sub

    Private Sub repBuyerLink_Click(sender As Object, e As EventArgs) Handles repBuyerLink.Click
        attachBuyerQuote()
    End Sub

    Private Sub repBuyerLink_Enter(sender As Object, e As EventArgs) Handles repBuyerLink.Enter
        attachBuyerQuote()
    End Sub

    Private Sub repBuyerView_Click(sender As Object, e As EventArgs) Handles repBuyerView.Click
        viewBuyerQuote()
    End Sub

    Private Sub repBuyerView_Enter(sender As Object, e As EventArgs) Handles repBuyerView.Enter
        viewBuyerQuote()
    End Sub

    Private Sub gvReqDetail_CustomDrawCell(sender As Object, e As DevExpress.XtraGrid.Views.Base.RowCellCustomDrawEventArgs) Handles gvReqDetail.CustomDrawCell
        If e.RowHandle < 0 Then
            Return
            '    Console.WriteLine("porsitive thinking")
        End If

        If e.Column.FieldName = "BuyerDocument" Or e.Column.FieldName = "QuoteDocument" Or e.Column.FieldName = "PoDocument" Then
            If e.CellValue Is Nothing Then
                e.Graphics.FillRectangle(New SolidBrush(Color.LightGray), e.Bounds)

                ' Draw the button text (Edit) with desired color
                e.Appearance.ForeColor = Color.White

            Else
                e.Graphics.FillRectangle(New SolidBrush(Color.LightGray), e.Bounds)

                ' Draw the button text (Edit) with desired color
                ' e.Appearance.ForeColor = Color.White
                Dim editIcon As Image = My.Resources.Ok
                ' e.Appearance.DrawString(e.Cache, "...", e.Bounds)
                ' Calculate the position to draw the image centered within the cell
                Dim iconX As Integer = e.Bounds.X + (e.Bounds.Width - editIcon.Width) \ 2
                Dim iconY As Integer = e.Bounds.Y + (e.Bounds.Height - editIcon.Height) \ 2

                ' Draw the image within the cell
                e.Graphics.DrawImage(editIcon, New Rectangle(iconX, iconY, editIcon.Width, editIcon.Height))

            End If
            ' Draw the button background

            'e.Appearance.DrawString(e.Cache, "Edit", e.Bounds)

            ' Prevent the default drawing
            e.Handled = True
        End If

    End Sub

    Private Sub repBuyerView_CustomDrawButton(sender As Object, e As CustomDrawButtonEventArgs) Handles repBuyerView.CustomDrawButton

    End Sub
    '    Private Sub GroupControl1_CustomButtonClick(sender As Object, e As BaseButtonEventArgs) Handles GroupControl1.CustomButtonClick
    '        Select Case e.Button.Properties.Tag
    '            Case 0
    '                gvReqDetail.CollapseAllGroups()
    '            Case 1
    '                gvReqDetail.ExpandAllGroups()
    '        End Select
    '    End Sub

    '    Private Sub ReNumberReqLines(reqNumber As Integer)
    '        Dim details = _reqList.Where(Function(c) c.Requisition = reqNumber And c.ReqnStatus <> ReqDetailStatus.Cancelled).ToList
    '        If details IsNot Nothing Then
    '            details = details.OrderByDescending(Function(c) c.Line).ToList
    '            Dim i As Integer = 1
    '            For Each item In details
    '                item.Line = i
    '                i += 1
    '            Next
    '            _service.Update(details)
    '        End If
    '    End Sub

    '    Private Sub btnRouteToAttach_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnRouteToAttach.ItemClick
    '        Using f As New frmMailing()
    '            f.ShowDialog()
    '            _rowColor = f._status
    '        End Using
    '        If _rowColor = True Then

    '            Dim seletedrows = GetSelectedRequisitionDetails() 'GetSelectedRequisitionItems()
    '            Dim routeToUser As Entity.ReqUserDTO = Nothing

    '            If seletedrows IsNot Nothing Then
    '                'If Not seletedrows.Any(Function(c) CType(c.Approved, Boolean) = True) Then
    '                If ValidateForRouting(seletedrows) Then
    '                    For Each item In seletedrows
    '                        Dim temp As New ReqDetail
    '                        temp = item
    '                        temp.Routed = True
    '                        Using d As New DALRepository(_username, _AppDb)
    '                            d.Update(temp)
    '                            d.SaveChanges()
    '                        End Using
    '                    Next
    '#Region "old"
    '                    'If _reqUser IsNot Nothing Then
    '                    '    'Req must auto - route to Kylie
    '                    '    '
    '                    '    If _reqUser.ReqUserGroup = "USER" Then
    '                    '        Dim bll As New BLL.Requisitions.Query(_AppDb)
    '                    '        routeToUser = bll.FillReqUserDTO("KYLIET")
    '                    '    Else
    '                    '        'Dim f As New frmRouteToUser
    '                    '        'f.ShowDialog()
    '                    '        'routeToUser = f.SelectedReqUser
    '                    '    End If

    '                    'End If
    '                    'If routeToUser IsNot Nothing Then
    '                    '    If Notification.ConfirmMsg($"You are about to route the selected requisition to {routeToUser.Username}{Environment.NewLine}" &
    '                    '                        $"Do you want to continue?") Then
    '                    '        'Route to selected user 
    '                    '        Dim b As New BLL.Requisitions.RouteRequisition(seletedrows, routeToUser, _username, _AppDb, _Office365User, _Office365Pwd)
    '                    '        Notification.ShowWaitForm(WaitForm1, $"Routing requisition to {routeToUser.Username}")
    '                    '        If b.Process Then
    '                    '            Notification.InformationMsg($"Requisition Routed to User {routeToUser.Username}.")
    '                    '            'FillRequisitions(_selectedStatus)
    '                    '            'Check if mail was sent succeessfully
    '                    '            If Not b.MailSendStatus Then
    '                    '                Dim img As Image = My.Resources.flag_red
    '                    '                AlertControl1.Show(Me, New Alerter.AlertInfo("Mail Send Failed", b.MailSendMesaage, Nothing, img))
    '                    '            End If
    '                    '        Else
    '                    '            Notification.WarningMsg($"Failed to route requisition. {Environment.NewLine }{b.TrnMessage}")
    '                    '        End If
    '                    '        Notification.CloseWaitForm()
    '                    '    Else
    '                    '        Notification.WarningMsg("Operation cancelled by user.")
    '                    '    End If
    '                    'End If
    '#End Region

    '                Else
    '                    Notification.WarningMsg(_validationErrorMessages.ToString)
    '                End If
    '                FillData()
    '            End If
    '        End If
    '    End Sub

    '    Private Sub btnCreatePOAttach_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnCreatePOAttach.ItemClick
    '        'end all editing and post data to objects
    '        Using f As New frmMailing()
    '            f.ShowDialog()
    '        End Using
    '        Me.gvReqDetail.PostEditor()
    '        'Me.gvReqDetail.MoveFirst()
    '        Me.bsReqDetail.EndEdit()
    '        'get the requisition lines that the current user has selected
    '        Dim foundRows = GetSelectedRequisitionDetails() ' GetSelectedRequisitionItems()
    '        If foundRows IsNot Nothing Then
    '            If foundRows.Count > 0 Then
    '                'confirm that all items are not on a purchase order currently
    '                If Not ValidateReqItemsBeforeSysroPost(foundRows) Then Return
    '                'get the supplier information
    '                Dim suppInfo As New PoSupplierSelection

    '                Dim grouped = foundRows.GroupBy(Function(c) New With {Key c.Supplier})
    '                For Each group In grouped
    '                    Dim details = foundRows.Where(Function(c) c.Supplier = group(0).Supplier).ToList
    '                    If details.Count > 0 Then
    '                        'POST to SYSPRO 
    '                        Dim bll As New BLL.PurchaseOrder.CreatePO(details, New PoSupplierSelection _
    '                                                                  With {.Supplier = details(0).Supplier,
    '                                                                  .Name = details(0).SupplierName}, _SysproCompany, _AppDb)
    '                        AppUtility.UI.Notification.ShowWaitForm(WaitForm1, "Creating PO")

    '                        Dim b As New BLL_Syspro(_SysproCompany, _AppDb)
    '                        Dim sup = b.FillSupplier(foundRows.FirstOrDefault.Supplier)

    '                        If bll.Process Then
    '                            ''show the purchase order document
    '                            Notification.CloseWaitForm()
    '                            Notification.InformationMsg($"Purchase order {bll.PoNumber} created.")
    '                            gvReqDetail.ApplyFindFilter("")
    '                            gvReqDetail.ExpandAllGroups()
    '                            'After Post Actions
    '                            Dim r As New rptPurchaseOrder(bll.PoNumber)

    '                            Dim reportpath As String = ExportToPdf(r, bll.PoNumber)
    '                            Dim file1 As New System.IO.FileInfo(reportpath)

    '                            ''Compose Mail 
    '                            'Dim f As New frmMailCompose(bll.PoNumber, CreateEmailMessage(bll.PoNumber), "Purchase Order ", file1, sup)
    '                            'f.ShowDialog()
    '                            Using f As New frmMailing()
    '                                f.ShowDialog()
    '                            End Using
    '                        Else
    '                            Notification.CloseWaitForm()
    '                            Notification.WarningMsg($"Transaction failed.{Environment.NewLine}{bll.TrnMessage}")
    '                        End If
    '                    End If
    '                Next
    '                FillRequisitions(ReqDetailStatus.Open)
    '            Else
    '                Notification.WarningMsg("No requisition has been selected for the this transaction.")
    '            End If
    '        End If
    '    End Sub

    '    Private Sub btnLinkRequisition_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnLinkRequisition.ItemClick

    '        Using f As New frmReqManager()
    '            f.ShowDialog()
    '        End Using
    '    End Sub
    '    Public Function LinkDrawingFile(ByVal selectedPart As ReqDetail, ByVal filePath As String) As Boolean
    '        If Not File.Exists(filePath) Then
    '            MessageBox.Show("The specified file does not exist")
    '            Return False
    '        End If
    '        Dim Data As New List(Of ReqLinkPath)
    '        Using d As New DALRepository(_username, _AppDb)
    '            Data = d.GetReqFolders.Where(Function(c) c.ReqNo = selectedPart.Requisition.ToString).ToList
    '        End Using
    '        If Data.Count = 0 Then
    '            MessageBox.Show("The Requisition folder has not been defined as yet")
    '            Return False
    '        End If
    '        For Each item In Data
    '            If Not Directory.Exists(item.FilePath) Then
    '                MessageBox.Show("Cannot connect to the Requisition folder")
    '                Return False
    '            End If
    '            Dim destinationFolder = $"{item.FilePath}\Links"
    '            Dim destination = $"{destinationFolder}\{Path.GetFileName(filePath)}"
    '            If Not Directory.Exists(destinationFolder) Then Directory.CreateDirectory(destinationFolder)
    '            File.Move(filePath, destination)
    '            'update part  file path
    '            item.FilePath = destination
    '            item.UpdatedDate = Date.Now
    '            Using d As New DALRepository(_username, _AppDb)
    '                d.Update(item)
    '                If Not d.SaveChanges Then
    '                    MessageBox.Show($"Error linking the Requisition file to the selected item: {d.TrnMessage}")
    '                End If
    '            End Using
    '        Next
    '        Return True
    '    End Function

    '    Private Sub BarButtonItem2_ItemClick(sender As Object, e As ItemClickEventArgs)

    '    End Sub

    '    Private Sub btnMail_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnMail.ItemClick
    '        Dim b As New BLL.Requisitions.Approve(mselectedrows, _username, _reqUser, _AppDb, _Office365User, _Office365Pwd)
    '        Notification.ShowWaitForm(WaitForm1, "Mail sending for Requisiton Approval")
    '        b.mail()
    '        Notification.CloseWaitForm()
    '    End Sub
End Class
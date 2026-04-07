Imports DevExpress.XtraReports.UI
Imports System.Drawing.Printing
Imports Insimbi.Entity.Dbo
Imports Insimbi.Entity.AppConst
Imports Insimbi.Entity.DTO
Imports Insimbi.Entity
Imports AppUtility.UI.Notification
Public Class rptRequisition
    Private _reqDetails As List(Of ReqDetail)

    'Private _supplier As ApSupplier
    'Private _taxTable As List(Of AdmTax)
    Public Sub New(details As List(Of ReqDetail), show As Boolean)
        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        _reqDetails = details
        ShowWaitForm(WaitForm1)
        ConvertDetailsToDTO(details)
        ShowRequisition(show)
        CloseWaitForm()
    End Sub



    Private Function ConvertDetailsToDTO(details As List(Of ReqDetail)) As Boolean
        '_reqDetails = New List(Of RequisitionDocDTO)
        'For Each item In details
        '    'Dim r = New RequisitionDocDTO With {.Buyer = item.Buyer, .Currency = item.Currency, .Description = item.Description, .DueDate = item.DueDate, .Line = item.Line, .LineDiscPercent = item.LineDiscPercent,
        '    '    .LineDiscPercentDisplay = item.LineDiscPercent.ToString("## ##0.000"), .LineDiscValue = item.LineDiscValue, .LineDiscValueDisplay = item.LineDiscValue.ToString("## ##0.000"), .LocalValueDisplay = item.LocalValue.ToString("## ##0.000"),
        '    '    .Notes = item.Notes, .OrderUom = item.OrderUom, .Originator = item.Originator, .PurchaseOrder = item.PurchaseOrder, .Qty = item.Qty, .QtyDisplay = item.Qty.ToString("## ##0.000"), .ReqnDate = item.ReqnDate,
        '    '    .Requisition = item.Requisition, .StockCode = item.StockCode, .Supplier = item.Supplier, .SupplierName = item.SupplierName, .TotalPrice = item.TotalPrice, .TotalPriceDisplay = item.TotalPrice.ToString("## ##0.000"),
        '    '    .Type = item.Type, .UnitPrice = item.UnitPrice, .UnitPriceDisplay = item.UnitPrice.ToString("## ##0.000"), .Warehouse = item.Warehouse, .TaxCode = item.TaxCode, .ApprovedBy = item.ApprovedBy}
        '    '_reqDetails.Add(r)
        '    Dim r = New RequisitionDocDTO With {.Buyer = item.Buyer, .Currency = item.Currency, .Description = item.Description, .DueDate = item.DueDate, .Line = item.Line, .LineDiscPercent = item.LineDiscPercent,
        '      .LineDiscPercentDisplay = item.LineDiscPercent.ToString(), .LineDiscValue = item.LineDiscValue.ToString, .LineDiscValueDisplay = item.LineDiscValue.ToString, .LocalValueDisplay = item.LocalValue.ToString(),
        '      .Notes = item.Notes, .OrderUom = item.OrderUom, .Originator = item.Originator, .PurchaseOrder = item.PurchaseOrder, .Qty = item.Qty, .QtyDisplay = item.Qty.ToString(), .ReqnDate = item.ReqnDate,
        '      .Requisition = item.Requisition, .StockCode = item.StockCode, .Supplier = item.Supplier, .SupplierName = item.SupplierName, .TotalPrice = item.TotalPrice, .TotalPriceDisplay = item.TotalPrice.ToString(),
        '      .Type = item.Type, .UnitPrice = item.UnitPrice, .UnitPriceDisplay = item.UnitPrice.ToString(), .Warehouse = item.Warehouse, .TaxCode = item.TaxCode, .ApprovedBy = item.ApprovedBy}
        '    _reqDetails.Add(r)
        'Next
        Return True
    End Function

    Private Sub ShowRequisition(show As Boolean)
        'If _reqDetails.Count > 0 Then
        '    If GenerateReqNotesLines() Then
        '        FillSupplier()
        '        If ProcessValues() Then
        '            If ProcessLabels() Then
        Me.RequestParameters = False
        ObjectDataSource1.DataSource = _reqDetails
        Me.DataSource = ObjectDataSource1.DataSource
        Dim totPrice = 0
        For Each item In _reqDetails
            totPrice += item.TotalPrice
        Next
        lblTotPrice.Text = totPrice
        If _reqDetails.Count > 0 Then
            If _reqDetails(0).ReqnStatus = ReqDetailStatus.Cancelled Then
                Me.Watermark.Text = "Cancelled"
            End If
            If _reqDetails(0).ReqnStatus = ReqDetailStatus.Declined Then
                Me.Watermark.Text = "Declined"
            End If
        End If
        Dim pt As New ReportPrintTool(CType(Report, DevExpress.XtraReports.IReport))
        pt.AutoShowParametersPanel = False
        If show Then
            Me.CreateDocument()

            pt.ShowPreviewDialog()
        End If



        '            End If
        '        End If
        '    End If
        'End If
    End Sub

    Private Function ProcessValues() As Boolean
        'Sum total value for each item on purchase order
        '        Dim OrderTotalPrice As Decimal = 0
        '        Dim vat As Decimal = 0
        '        For i = 0 To _reqDetails.Count - 1
        '            If _reqDetails(i).TotalPrice Is Nothing Then GoTo loopendline
        '            Dim LineTotal As Decimal
        '            Dim Discount As Decimal
        '            Dim TotalExcl As Decimal
        '            LineTotal = _reqDetails(i).TotalPrice
        '            Discount = _reqDetails(i).LineDiscValue

        '            If Discount > 0 Then
        '                TotalExcl = LineTotal - (LineTotal * (Discount / 100))
        '            ElseIf Discount <= 0 Then
        '                TotalExcl = LineTotal
        '            End If
        '            OrderTotalPrice += TotalExcl
        'loopendline:
        '        Next

        Dim currency As String = "R"

        'If _supplier IsNot Nothing Then
        '    currency = Trim(_supplier.Currency)
        'End If

        'cellCurrency.Text = currency
        ''Check if item is taxable or non-taxable
        'Dim TotalIncl As Decimal = OrderTotalPrice
        'Dim vatValue As Decimal = 0
        ''Handle tax
        'Dim taxable As Boolean = False
        ''Dim l = _reqDetails.FirstOrDefault
        ''Dim foundRate = _taxTable.Where(Function(c) Trim(c.TaxCode) = Trim(l.TaxCode)).FirstOrDefault
        ''If foundRate IsNot Nothing Then
        ''    If Not String.IsNullOrWhiteSpace(foundRate.TaxCode) Then
        ''        vat = foundRate.CurTaxRate
        ''        vatValue = TotalIncl * vat / 100
        ''    End If
        ''End If

        'If currency = "R" Then
        '    'Check the tax code of a default line
        '    Me.Parameters("paramVAT").Value = OrderTotalPrice * vat / 100
        '    TotalIncl = TotalIncl + vatValue
        'Else
        '    Me.Parameters("paramVAT").Value = 0
        'End If

        'Me.Parameters("paramTotalIncl").Value = TotalIncl
        Return True

    End Function

    Private Function GenerateReqNotesLines() As Boolean
        'Dim notes As New List(Of RequisitionDocDTO)
        'For Each item In _reqDetails
        '    If Not String.IsNullOrWhiteSpace(item.Notes) Then
        '        Dim noteline As New RequisitionDocDTO With {.Line = item.Line, .Description = item.Notes}
        '        notes.Add(noteline)
        '    End If
        'Next
        'If notes.Count > 0 Then
        '    _reqDetails.AddRange(notes)
        'End If
        '_reqDetails = _reqDetails.OrderBy(Function(c) c.Line).ToList
        Return True
    End Function

    Private Function ProcessLabels() As Boolean
        'Me.Parameters("paramReqNum").Value = _reqDetails.FirstOrDefault.Requisition
        'cellApprovedBy.Text = _reqDetails.FirstOrDefault.ApprovedBy
        'cellOriginator.Text = _reqDetails.FirstOrDefault.Originator
        'cellVendor.Text = $"Vendor: {_reqDetails.FirstOrDefault.SupplierName}"
        'lblPreparedBy.Text = _reqDetails.FirstOrDefault.Originator

        'Dim dDate As Date
        'dDate = CType(_reqDetails.FirstOrDefault.ReqnDate, Date)
        'cellDate.Text = dDate.ToShortDateString

        'If (_reqDetails.FirstOrDefault.DueDate) IsNot Nothing Then
        '    dDate = CType(_reqDetails.FirstOrDefault.DueDate, Date)
        '    cellDueDate.Text = dDate.ToShortDateString
        'End If
        Return True
    End Function

    Private Sub rptPurchaseOrder_BeforePrint(sender As Object, e As PrintEventArgs) Handles Me.BeforePrint
        'If _reqDetails IsNot Nothing Then
        '    ' lblPreparedBy.Text = _reqDetails.FirstOrDefault.Originator
        'End If
    End Sub

    Private Sub FillSupplier()
        'Dim found = _reqDetails.FirstOrDefault
        'If found IsNot Nothing Then
        '    If Not String.IsNullOrWhiteSpace(found.Supplier) Then
        '        Dim b As New BLL.Bll_Query(_SysproCompany, _AppDb)
        '        _supplier = b.FillSupplierBySupplier(found.Supplier)
        '    End If
        'End If

        FillTaxTable()

    End Sub

    Private Sub FillTaxTable()
        'Dim b As New BLL.BLL_Syspro(_SysproCompany, _AppDb)
        '_taxTable = b.FillSysproTaxCodes
    End Sub

End Class
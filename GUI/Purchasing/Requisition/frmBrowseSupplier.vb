
Imports AppUtility.UI.Notification



Imports DevExpress.XtraGrid.Views.Base

Public Class frmBrowseSupplier

    'Private _selectedSupplier As New PoSupplierSelection
    'Private _requisition As Boolean
    'Private _supplierList As List(Of ApSupplier)

    'Public ReadOnly Property SelectedSupplier As PoSupplierSelection
    '    Get
    '        Return _selectedSupplier
    '    End Get
    'End Property
    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        Me.AcceptButton = btnProcess
        Me.CancelButton = btnCancel
    End Sub
    Public Sub New(Req As Boolean)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        '_requisition = Req
    End Sub

    Private Sub frmBrowseSupplier_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    'Private Sub FillVendors()
    '    Dim b As New BLL_Syspro(_SysproCompany, _AppDb)
    '    _supplierList = b.FillApSuppliers
    '    BindingSource1.DataSource = _supplierList
    '    GridView1.RefreshData()
    'End Sub

    'Private Sub frmCreatePO_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
    '    FillVendors()
    '    If _requisition Then
    '        GroupControl3.Visible = False
    '        Me.Text = "Select Requisition Supplier"
    '        btnProcess.Text = "Select"
    '        repTaxable.Visible = False
    '    End If
    'End Sub

    'Private Sub GridView1_FocusedRowChanged(ByVal sender As Object, ByVal e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles GridView1.FocusedRowChanged
    '    Try
    '        If e.FocusedRowHandle > -1 Then
    '            _selectedSupplier.Supplier = CType(GridView1.GetRowCellValue(e.FocusedRowHandle, rowCode), String)
    '            _selectedSupplier.Name = CType(GridView1.GetRowCellValue(e.FocusedRowHandle, rowName), String)
    '            _selectedSupplier.OnHold = CType(GridView1.GetRowCellValue(e.FocusedRowHandle, rowOnHold), String)
    '            _selectedSupplier.Currency = CType(GridView1.GetRowCellValue(e.FocusedRowHandle, colCurrency), String)
    '            Me.lblSupplier.Text = _selectedSupplier.Supplier & " - " & _selectedSupplier.Name

    '            If _selectedSupplier.Supplier.StartsWith("CAS001") Then
    '                'CASH SUPPLIER THEREFOR CAN EDIT SUPPLIER NAME
    '                GridView1.OptionsBehavior.Editable = True
    '                GridView1.OptionsBehavior.ReadOnly = False
    '                rowName.OptionsColumn.ReadOnly = False
    '                rowName.OptionsColumn.AllowEdit = True
    '                rowCode.OptionsColumn.ReadOnly = True
    '                rowOnHold.OptionsColumn.ReadOnly = True
    '            Else
    '                GridView1.OptionsBehavior.Editable = False
    '                GridView1.OptionsBehavior.ReadOnly = True
    '            End If
    '        End If
    '    Catch ex As Exception
    '        MsgBox(ex.Message, MsgBoxStyle.Critical, "FocusedRowChanged Error")
    '    End Try
    'End Sub

    'Private Sub btnProcess_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnProcess.Click
    '    If _selectedSupplier.OnHold = "Y" Then
    '        WarningMsg("The supplier selected is on hold.")
    '        Return
    '    End If
    '    If _selectedSupplier.Supplier Is Nothing And _selectedSupplier.Name Is Nothing Then
    '        WarningMsg("Please select a supplier before continuing.")
    '        Return
    '    End If
    '    If Not String.IsNullOrWhiteSpace(MemoEdit1.Text) Then _selectedSupplier.PoNotes = Me.MemoEdit1.Text
    '    If repTaxable.Checked = True Then _selectedSupplier.NonTaxable = True

    '    Me.DialogResult = DialogResult.OK
    '    Me.Close()
    'End Sub

    'Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
    '    Me.DialogResult = DialogResult.Cancel
    '    Me.Close()
    'End Sub

    'Private Sub GridView1_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles GridView1.CellValueChanged
    '    Select Case e.Column.FieldName
    '        Case "SupplierName"
    '            Dim rh = GridView1.FocusedRowHandle
    '            Dim row = _supplierList(GridView1.GetDataSourceRowIndex(rh))
    '            row.SupplierName = GridView1.GetFocusedRowCellValue(rowName).ToString
    '            _selectedSupplier.Name = GridView1.GetFocusedRowCellValue(rowName).ToString
    '            If GridView1.PostEditor Then
    '                GridView1.UpdateCurrentRow()
    '            End If
    '            BindingSource1.EndEdit()
    '    End Select
    'End Sub
End Class
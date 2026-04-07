Imports Insimbi.Entity.DTO
Imports Insimbi.BLL
Imports AppUtility.UI.Notification
Imports DevExpress.XtraEditors
Imports DevExpress.XtraGrid.Views.Grid
Imports System.ComponentModel
Imports Insimbi.Entity.Dbo
Imports DevExpress.XtraBars
Imports SLI.DTO

Public Class frmBrowseCompany
    'Private _Customer As ArCustomer
    Private _selected As InventoryDTO
    Private _foundCompany As List(Of InventoryDTO)
    Private _selectedCompany As InventoryDTO
    Private _stockcode As String

    Public ReadOnly Property SelectedCompany As InventoryDTO
        Get
            Return _selectedCompany
        End Get
    End Property

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        Me.AcceptButton = btnAcceptHidden
    End Sub
    Private Sub frmBrowseCompany_Load(sender As Object, e As EventArgs) Handles Me.Load
        Me.AcceptButton = btnAcceptHidden
        FillData()
        Me.ControlBox = False
    End Sub

    Private Sub FillData()
        Dim found As List(Of InventoryDTO)

        If Not String.IsNullOrWhiteSpace(_stockcode) Then
            'found = b.FillInvWhDTOByStockCode(_stockcode)
        Else
            ' found = b.FillInvCompanyDTO
        End If

        BindingSource1.DataSource = _foundCompany
        gvStockCode.RefreshData()

    End Sub



    Private Sub BindingSource1_CurrentChanged(sender As Object, e As EventArgs) Handles BindingSource1.CurrentChanged
        _selectedCompany = DirectCast(BindingSource1.Current, InventoryDTO)
    End Sub

    Private Sub btnSelect_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnSelect.ItemClick
        AcceptSelection()
    End Sub

    Private Sub AcceptSelection()
        If _selectedCompany IsNot Nothing Then
            Close()
        Else
            WarningMsg("You have not selected a Company.", "Select Company")
        End If
    End Sub
#Region "Handle RowHeader Double Click"

    Private editor As BaseEdit

    Private Sub gvStockCode_DoubleClick(sender As Object, e As EventArgs) Handles gvStockCode.DoubleClick
        If _selectedCompany IsNot Nothing Then
            Close()
        End If
    End Sub

    Private Sub btnCancel_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnCancel.ItemClick
        _selectedCompany = Nothing
        Me.Close()
    End Sub

    Private Sub btnAcceptHidden_Click(sender As Object, e As EventArgs) Handles btnAcceptHidden.Click
        AcceptSelection()
    End Sub

#End Region


End Class
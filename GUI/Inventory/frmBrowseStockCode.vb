Imports Insimbi.Entity.Dbo
Imports Insimbi.BLL
Imports AppUtility.UI.Notification
Imports DevExpress.XtraEditors
Imports DevExpress.XtraBars
Imports Insimbi.Entity.DTO
Imports Insimbi.Entity
Imports SLI.DTO
Imports System.Configuration
Imports System.Data.Odbc

Public Class frmBrowseStockCode

    Public _selectedCode As Inventory
    Private _foundCodes As List(Of Inventory)
    Private _company As String
    Public Sub New(Optional company As String = Nothing)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        _company = company
        Me.AcceptButton = btnAcceptHidden
    End Sub
    Public ReadOnly Property SelectedCode As Inventory
        Get
            Return _selectedCode
        End Get
    End Property

    Private Sub frmBrowseStockCode_Load(sender As Object, e As EventArgs) Handles Me.Load
        If _department = "Admin" Or _username.ToLower() = "samantha" Then
            BarButtonItem1.Visibility = BarItemVisibility.Always
        End If
        FillData()
        Me.ControlBox = False
    End Sub

    Private Sub FillData()
        ShowWaitForm(WaitForm1, "Retreiving details")
        Dim d As New PSLIDAL.Update
        BindingSource1.DataSource = d.FillInventory()
        'Try
        '    'Dim Str As String = ConfigurationManager.ConnectionStrings("psqlCon").ConnectionString
        '    'Dim Str As String = "Driver={Pervasive ODBC Engine Interface}; ServerName=localhost;DBQ=V182023SLI; "
        '    Dim Str As String = "Driver={Pervasive ODBC Engine Interface}; ServerName=localhost;DBQ=PASTELSLI2023;"
        '    Dim ds As New DataSet
        '    Dim con As New OdbcConnection(Str)


        '    Dim myAccessCommand As New OdbcCommand("Select * from  Inventory", con)
        '    Dim myDataAdapter As New OdbcDataAdapter(myAccessCommand)

        '    con.Open()

        '    myDataAdapter.Fill(ds, "Inventory")
        '    con.Close()
        '    _foundCodes = New List(Of InventoryDTO)
        '    For Each row In ds.Tables(0).Rows
        '        Dim rw As New InventoryDTO
        '        rw.ItemCode = row(1).ToString()
        '        rw.Description = row(2).ToString()
        '        _foundCodes.Add(rw)
        '    Next
        '    BindingSource1.DataSource = _foundCodes
        'Catch ex As Exception
        '    Console.WriteLine(ex.ToString())

        'End Try

        gvStockCode.RefreshData()
        CloseWaitForm()
    End Sub


    Private Sub BindingSource1_CurrentChanged(sender As Object, e As EventArgs) Handles BindingSource1.CurrentChanged

        _selectedCode = DirectCast(BindingSource1.Current, Inventory)

    End Sub

    Private Sub btnSelect_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnSelect.ItemClick
        _selectedCode = DirectCast(BindingSource1.Current, Inventory)
        If _selectedCode IsNot Nothing Then
            If _selectedCode.Blocked = 1 Then
                AppUtility.UI.Notification.ErrorMsg(" This StockCode is on hold and cannot be selected")
                _selectedCode = Nothing
                Return

            End If

        End If
        Me.Close()
    End Sub


#Region "Handle RowHeader Double Click"

    Private editor As BaseEdit


    Private Sub btnCancel_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnCancel.ItemClick
        _selectedCode = Nothing
        Me.Close()
    End Sub

    Private Sub BarButtonItem1_ItemClick(sender As Object, e As ItemClickEventArgs) Handles BarButtonItem1.ItemClick

        ShowWaitForm(WaitForm1, "Sync latest data...")
        ' Process.Start("C:\DEVELOPMENT\SLITrigger\SLIWinApp\SLIWinApp\bin\x86\SLITrigger\SLITrigger.exe")
        Process.Start("C:\\CodexApps\SLIDataSync\SLITrigger.exe")
        Threading.Thread.Sleep(3000)
        CloseWaitForm()
        FillData()
    End Sub

    Private Sub BarButtonItem2_ItemClick(sender As Object, e As ItemClickEventArgs) Handles BarButtonItem2.ItemClick
        FillData()
    End Sub

#End Region


End Class
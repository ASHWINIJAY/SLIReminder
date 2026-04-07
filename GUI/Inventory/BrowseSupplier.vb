Imports AppUtility.UI.Notification
Imports DevExpress.XtraEditors
Imports DevExpress.XtraBars
Imports Insimbi.Entity.DTO
Imports Insimbi.Entity
Imports SLI.DTO
Imports System.Configuration
Imports System.Data.Odbc
Public Class BrowseSupplier
    Public _selectedCode As SupplierMaster
    Private _foundCodes As List(Of SupplierMaster)
    Private Sub BrowseSupplier_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        If _department = "Admin" Or _username.ToLower() = "samantha" Then
            BarButtonItem3.Visibility = BarItemVisibility.Always
        End If
        FillData()
    End Sub
    Private Sub FillData()
        ShowWaitForm(WaitForm1, "Fetching details")
        Try
            ''Dim Str As String = ConfigurationManager.ConnectionStrings("psqlCon").ConnectionString
            ''Dim Str As String = "Driver={Pervasive ODBC Engine Interface}; ServerName=localhost;DBQ=V182023SLI; "
            'Dim Str As String = "Driver={Pervasive ODBC Engine Interface}; ServerName=localhost;DBQ=PASTELSLI2023;"
            'Dim ds As New DataSet
            'Dim con As New OdbcConnection(Str)


            'Dim myAccessCommand As New OdbcCommand("Select * from  SupplierMaster", con)
            'Dim myDataAdapter As New OdbcDataAdapter(myAccessCommand)

            'con.Open()

            'myDataAdapter.Fill(ds, "Inventory")
            'con.Close()
            '_foundCodes = New List(Of SupplierDTO)
            'For Each row In ds.Tables(0).Rows
            '    Dim rw As New SupplierDTO
            '    rw.Code = row(1).ToString()
            '    rw.Name = row(2).ToString()
            '    _foundCodes.Add(rw)
            'Next
            Dim d As New PSLIDAL.Update
            SupplierDTOBindingSource.DataSource = d.FillSupplier
        Catch ex As Exception
            Console.WriteLine(ex.ToString())

        End Try

        GridView1.RefreshData()
        CloseWaitForm()
    End Sub

    Private Sub BarButtonItem1_ItemClick(sender As Object, e As ItemClickEventArgs) Handles BarButtonItem1.ItemClick
        _selectedCode = DirectCast(SupplierDTOBindingSource.Current, SupplierMaster)
        If _selectedCode IsNot Nothing Then
            If _selectedCode.Blocked = 1 Then
                AppUtility.UI.Notification.ErrorMsg(" This Supplier is on hold and cannot be selected")
                _selectedCode = Nothing
                Return

            End If

        End If
        Me.Close()
    End Sub

    Private Sub BarButtonItem2_ItemClick(sender As Object, e As ItemClickEventArgs) Handles BarButtonItem2.ItemClick
        _selectedCode = Nothing
        Me.Close()
    End Sub

    Private Sub BarButtonItem3_ItemClick(sender As Object, e As ItemClickEventArgs) Handles BarButtonItem3.ItemClick
        ShowWaitForm(WaitForm1, "Sync latest data...")
        ' Process.Start("C:\DEVELOPMENT\SLITrigger\SLIWinApp\SLIWinApp\bin\x86\Debug\SLITrigger.exe")
        Process.Start("C:\\CodexApps\SLIDataSync\SLITrigger.exe")
        Threading.Thread.Sleep(3000)
        CloseWaitForm()
        FillData()
    End Sub

    Private Sub BarButtonItem4_ItemClick(sender As Object, e As ItemClickEventArgs) Handles BarButtonItem4.ItemClick
        FillData()
    End Sub
End Class
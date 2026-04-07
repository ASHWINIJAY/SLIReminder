Imports AppUtility.UI.Notification
Public Class frmBrowseJob
    Public _selectedCode As ReqMaster
    Private Sub frmBrowseJob_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        FillReqmaster()
    End Sub
    Public ReadOnly Property SelectedCode As ReqMaster
        Get
            Return _selectedCode
        End Get
    End Property
    Private Sub FillReqmaster()
        ShowWaitForm(Me, "Retreiving details")
        Dim d As New PSLIDAL.Update
        Dim query = (From r In d.FillJob() Order By r.JobNo Select r.JobNo).Distinct().ToList()
        Dim listJob = New List(Of ReqMaster)
        For Each item In query
            Dim job = New ReqMaster
            job.JobNo = item
            listJob.Add(job)

        Next
        ReqMasterBindingSource.DataSource = listJob
        CloseWaitForm()
    End Sub
    Private Sub ReqMasterBindingSource_CurrentChanged(sender As Object, e As EventArgs) Handles ReqMasterBindingSource.CurrentChanged
        _selectedCode = DirectCast(ReqMasterBindingSource.Current, ReqMaster)
    End Sub

    Private Sub btnSelect_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnSelect.ItemClick
        Me.Close()
    End Sub

    Private Sub btnClose_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnClose.ItemClick
        _selectedCode = Nothing
        Me.Close()

    End Sub
End Class
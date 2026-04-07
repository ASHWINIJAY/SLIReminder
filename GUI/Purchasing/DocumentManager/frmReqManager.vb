Imports System.Configuration
Imports System.IO

Imports AppUtility.UI.Notification
Imports DevExpress.XtraBars
Imports DevExpress.XtraBars.Docking
Imports DevExpress.XtraEditors
Imports DevExpress.XtraPrinting.Native

Imports Insimbi.DAL.DAL

Public Class frmReqManager

    'Private _Requisitions As List(Of ReqMaster)
    'Private _selectedRequisition As ReqMaster
    'Private _scanFiles As List(Of FileInfoExt)
    'Private _selectedFile As FileInfoExt
    'Private _scansFolderPath As String
    'Private _formMode As ReqFormMode
    'Private _startDate As DateTime
    'Private _endDate As DateTime
    'Private _pageloading As Boolean

    Public Sub New()
        ' This call is required by the designer.
        InitializeComponent()
        ' Add any initialization after the InitializeComponent() call.
        '  _formMode = ReqFormMode.LinkDocs
    End Sub

    'Private Sub FillRequisitions()
    '    If Not _pageloading Then Return
    '    Dim b As New ReqDoc
    '    Dim d As New DALDOC
    '    Try
    '        _Requisitions = b.FillPodMasters(_formMode)
    '        If (radCurrent.Checked) Then
    '            _Requisitions = b.FillPodMastersFilter("Current Month")
    '        ElseIf (radAll.Checked) Then
    '            _Requisitions = b.FillPodMastersFilter("All")
    '        ElseIf (radDate.Checked) Then
    '            _Requisitions = b.FillPodMastersDateFilter(_startDate, _endDate).OrderByDescending(Function(c) c.Requisition)

    '        ElseIf (chkSalesOrder.Checked) Then
    '            If (SalesOrder = "") Then
    '                _Requisitions = New List(Of ReqMaster)
    '            Else


    '                _Requisitions = d.FillPodMastersSalesOrder(SalesOrder)
    '            End If
    '        End If

    '        For Each Reqdet In _Requisitions
    '            Dim det = d.FillPODDetail(Reqdet.Requisition).ToList
    '            If det.Count > 0 Then
    '                Reqdet.SupplierName = det(0).SupplierName
    '                Reqdet.Description = det(0).Description
    '                _Requisitions.Append(Reqdet)
    '            End If
    '        Next
    '        ReqMasterBindingSource.DataSource = _Requisitions.OrderByDescending(Function(c) c.Requisition)
    '        If (_Requisitions.Count > 0) Then
    '            '

    '            gvPodMasters.BestFitColumns()

    '        End If

    '    Catch ex As Exception
    '        MsgBox("Error loading current Requisitions" & Environment.NewLine & ex.Message)
    '    Finally
    '        AppUtility.UI.Notification.CloseWaitForm()
    '    End Try
    'End Sub


    'Private Sub FillData()
    '    If Not _pageloading Then Return
    '    AppUtility.UI.Notification.ShowWaitForm(Me, "Loading POD records...")
    '    Try

    '        CheckForNewRequisitions()
    '        FillRequisitions()
    '    Catch ex As Exception

    '    Finally
    '        AppUtility.UI.Notification.CloseWaitForm()
    '    End Try
    'End Sub

    'Private Sub CheckForNewRequisitions()
    '    'Dim b As New BLL.PodMasters
    '    'Try
    '    '    b.UpdateRequisitionsFromSyspro()
    '    'Catch ex As Exception
    '    '    MsgBox("Error checking for new Requisitions" & Environment.NewLine & ex.Message)
    '    'End Try
    'End Sub
    'Private Sub CheckForNewRequisitionsAll()
    '    'Dim b As New BLL.PodMasters
    '    'Try
    '    '    b.UpdateRequisitionsForAll()
    '    'Catch ex As Exception
    '    '    MsgBox("Error checking for new Requisitions" & Environment.NewLine & ex.Message)
    '    'End Try
    'End Sub

    'Private Sub FillFolderDocuments()
    '    _scansFolderPath = GetScansFolderPath()
    '    ReloadFolderDocuments()
    'End Sub

    'Private Sub ReloadFolderDocuments()
    '    Try
    '        _scanFiles = New List(Of FileInfoExt)
    '        If _scansFolderPath IsNot Nothing Then
    '            Dim splitstr = _scansFolderPath.Split("\")
    '            _scansFolderPath = ""
    '            For i = 0 To splitstr.Length - 2
    '                If Not _scansFolderPath = "" Then
    '                    _scansFolderPath = _scansFolderPath + "\" + splitstr(i)
    '                Else
    '                    _scansFolderPath = splitstr(i)
    '                End If
    '            Next

    '        End If
    '        If _scansFolderPath = "" Then Return
    '        Dim files = IO.Directory.GetFiles(_scansFolderPath, "*.pdf")
    '        If files.Count > 0 Then
    '            For Each f In files
    '                _scanFiles.Add(New FileInfoExt(New FileInfo(f)))
    '            Next
    '        End If
    '        FileInfoExtBindingSource.DataSource = _scanFiles
    '        gvFiles.BestFitColumns()
    '        _scansFolderPath = ""
    '    Catch

    '    End Try
    'End Sub

    Private Function GetScansFolderPath() As String
        Dim folderPath As String = Nothing
        Using fbd As New FolderBrowserDialog
            fbd.Description = "Select folder with scanned PDF files"
            fbd.ShowNewFolderButton = True
            fbd.RootFolder = Environment.SpecialFolder.Desktop
            If fbd.ShowDialog Then
                If fbd.SelectedPath IsNot Nothing Then
                    folderPath = fbd.SelectedPath
                End If
            End If
        End Using
        If Trim(folderPath) = "" Then
            folderPath = Nothing
        End If
        Return folderPath
    End Function
    Private Function GetFolderPath() As String
        Dim folderPath As String = Nothing
        Using fbd As New OpenFileDialog
            ' fbd.Description = "Select folder with scanned PDF files"
            ' fbd.ShowNewFolderButton = False

            Dim startPath = ConfigurationManager.AppSettings("filepath")
            fbd.InitialDirectory = startPath
            fbd.Filter = "PDF Files|*.pdf"
            If fbd.ShowDialog Then
                If fbd.FileName IsNot Nothing Then
                    folderPath = fbd.FileName
                End If
            End If
        End Using
        If Trim(folderPath) = "" Then
            folderPath = Nothing
        End If
        Return folderPath
    End Function
    Private Function GetScansFolderPathNew() As String
        Dim folderPath As String = Nothing

        folderPath = ConfigurationManager.AppSettings("filepath")

        If Trim(folderPath) = "" Then
            folderPath = Nothing
        End If
        Return folderPath
    End Function

    'Private Sub repFormMode_EditValueChanged(sender As Object, e As EventArgs) Handles repFormMode.EditValueChanged
    '    If Not _pageloading Then Return
    '    Dim rep As RadioGroup = DirectCast(sender, RadioGroup)
    '    _formMode = rep.EditValue
    '    Select Case _formMode
    '        Case ReqFormMode.View
    '            btnRefresh.Caption = "Refresh Requisition's"
    '            rpgDocumentLinks.Visible = False
    '            dpScanFolderFiles.Visibility = DockVisibility.Hidden
    '            btnExcelExport.Visibility = DockVisibility.Hidden
    '        Case ReqFormMode.LinkDocs
    '            btnRefresh.Caption = "Refresh Requisitions"
    '            rpgDocumentLinks.Visible = True
    '            dpScanFolderFiles.Visibility = DockVisibility.Visible
    '            btnExcelExport.Visibility = DockVisibility.Visible
    '    End Select
    '    FillData()
    'End Sub

    'Private Sub btnRefresh_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnRefresh.ItemClick
    '    If Not _pageloading Then Return
    '    FillData()
    'End Sub
    'Dim allLoad = 0
    'Private Sub frmReqManager_Load(sender As Object, e As EventArgs) Handles MyBase.Load
    '    _pageloading = True
    '    _startDate = Date.Now
    '    _endDate = Date.Now
    '    beStartDate.EditValue = _startDate
    '    beEndDate.EditValue = _endDate
    '    FillData()

    'End Sub

    'Private Sub btnOpenFolder_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnOpenFolder.ItemClick
    '    If Not _pageloading Then Return
    '    FillFolderDocuments()
    'End Sub

    'Private Sub btnLinkDocument_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnLinkDocument.ItemClick
    '    If Not _pageloading Then Return
    '    If _selectedFile IsNot Nothing Then
    '        If _selectedRequisition IsNot Nothing Then
    '            Dim msg As New System.Text.StringBuilder
    '            With msg
    '                .AppendLine("Are you sure you wish to link the following:")
    '                .AppendLine()
    '                .AppendLine("Requisition: " & _selectedRequisition.Requisition)
    '                .Append("File:  " & _selectedFile.Name)
    '            End With
    '            If ConfirmMsg(msg.ToString) Then
    '                Dim b As New ReqDoc
    '                If b.LinkDocument(_selectedRequisition, _selectedFile, _username) Then
    '                    InformationMsg("The selected file and Requisition have been successfully linked")
    '                    fileMove(_selectedFile.FilePath, _selectedFile.Name)
    '                Else
    '                    ErrorMsg("There was an error processing the file link")
    '                End If
    '                FillData()
    '                ReloadFolderDocuments()
    '            End If
    '        Else
    '            WarningMsg("Please select an Requisition from the Requisition list before trying to link")
    '        End If
    '    Else
    '        WarningMsg("Please select a file from the file list before trying to link")
    '    End If
    'End Sub
    Private Sub fileMove(srcfilepath As String, filename As String)
        Dim desfilepath = "\\192.168.10.2\OneDrive - Frankwen Forge (Pty) Ltd\REQ_Quotes"
        'Dim desfilepath = "C:\OneDrive - Frankwen Forge (Pty) Ltd\REQ_Quotes\"
        File.Copy(srcfilepath, desfilepath + filename)
    End Sub
    Private Sub fileReMove(srcfilepath As String, filename As String)
        Dim desfilepath = "\\192.168.10.2\OneDrive - Frankwen Forge (Pty) Ltd\REQ_Quotes"
        'Dim desfilepath = "C:\OneDrive - Frankwen Forge (Pty) Ltd\REQ_Quotes\"
        File.Delete(desfilepath + filename)
    End Sub

    Private Sub ShowPdf(filePath As String)
        PdfViewer1.CloseDocument()
        If IO.File.Exists(filePath) Then
            'PdfViewer1.LoadDocument(filePath)
            Using stream As New FileStream(filePath, FileMode.Open)
                PdfViewer1.DetachStreamAfterLoadComplete = True
                PdfViewer1.LoadDocument(stream)
            End Using
        Else
            ' ErrorMsg("The file does not exist in the specified location")
        End If
    End Sub

    'Private Sub ReqMasterBindingSource_CurrentChanged(sender As Object, e As EventArgs) Handles ReqMasterBindingSource.CurrentChanged
    '    If Not _pageloading Then Return
    '    _selectedRequisition = Nothing
    '    If ReqMasterBindingSource.Current IsNot Nothing Then
    '        _selectedRequisition = DirectCast(ReqMasterBindingSource.Current, ReqMaster)
    '        Select Case _formMode
    '            Case ReqFormMode.View
    '                ShowPdf(_selectedRequisition.FolderPath)
    '            Case ReqFormMode.LinkDocs
    '        End Select
    '    End If
    'End Sub

    'Private Sub FileInfoExtBindingSource_CurrentChanged(sender As Object, e As EventArgs) Handles FileInfoExtBindingSource.CurrentChanged
    '    If Not _pageloading Then Return
    '    _selectedFile = Nothing
    '    If FileInfoExtBindingSource.Current IsNot Nothing Then
    '        _selectedFile = DirectCast(FileInfoExtBindingSource.Current, FileInfoExt)
    '        ShowPdf(_selectedFile.FilePath)
    '    End If
    'End Sub

    'Private Sub btnPrintPod_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnPrintPod.ItemClick
    '    If _selectedRequisition IsNot Nothing Then
    '        If IO.File.Exists(_selectedRequisition.FolderPath) Then
    '            AppUtility.Print.PrintPDF(_selectedRequisition.FolderPath)
    '        End If
    '    End If
    'End Sub

    Private Sub btnEmailPod_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnEmailPod.ItemClick


        'If _selectedRequisition Is Nothing Then
        '    WarningMsg("There is no POD record selected.  Please try again.")
        '    Return
        'End If

        ''todo allow user to select from customer contact list
        'Dim contacts As New List(Of CustomerEmailAddr)



        'Dim b As New BLL.EmailDocuments
        'b.EmailPDF(_selectedRequisition.FilePath, contacts, _selectedRequisition.Requisition)




    End Sub

    Private Sub btnExcelExport_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnExcelExport.ItemClick
        If ConfirmMsg("Are you sure you wish to export the POD grid to Excel?") Then
            AppUtility.DevEx.GridUtility.ExportToXLSX(gvPodMasters, "Outstanding_PODs")
        End If
    End Sub

    Private Sub PodMasterGridControl_Click(sender As Object, e As EventArgs) Handles PodMasterGridControl.Click

    End Sub

    Private Sub beFormMode_ItemClick(sender As Object, e As ItemClickEventArgs) Handles beFormMode.ItemClick

    End Sub

    Private Sub BarButtonItem1_ItemClick(sender As Object, e As ItemClickEventArgs) Handles BarButtonItem1.ItemClick
        Dim strpath = GetFolderPath()

        If (strpath IsNot Nothing) Then
            ShowPdf(strpath)
        End If
    End Sub

    Private Sub radCurrent_CheckedChanged(sender As Object, e As ItemClickEventArgs) Handles radCurrent.CheckedChanged
        'txtRequisition.Visibility = BarItemVisibility.Never
        beEndDate.Visibility = BarItemVisibility.Never
        beStartDate.Visibility = BarItemVisibility.Never
        txtSalesOrder.Visibility = BarItemVisibility.Never
        ' FillRequisitions()

    End Sub

    'Private Sub radAll_CheckedChanged(sender As Object, e As ItemClickEventArgs) Handles radAll.CheckedChanged
    '    AppUtility.UI.Notification.ShowWaitForm(Me, "Records Loading..")
    '    txtSalesOrder.Visibility = BarItemVisibility.Never
    '    'txtRequisition.Visibility = BarItemVisibility.Never
    '    beEndDate.Visibility = BarItemVisibility.Never
    '    beStartDate.Visibility = BarItemVisibility.Never
    '    If (allLoad = 0) Then


    '        CheckForNewRequisitionsAll()
    '        allLoad = 1
    '    End If
    '    AppUtility.UI.Notification.CloseWaitForm()
    '    FillRequisitions()
    'End Sub

    'Private Sub radDate_CheckedChanged(sender As Object, e As ItemClickEventArgs) Handles radDate.CheckedChanged
    '    If Not _pageloading Then Return
    '    AppUtility.UI.Notification.ShowWaitForm(Me, "Records Loading..")
    '    txtSalesOrder.Visibility = BarItemVisibility.Never
    '    'txtRequisition.Visibility = BarItemVisibility.Never
    '    beEndDate.Visibility = BarItemVisibility.Always
    '    beStartDate.Visibility = BarItemVisibility.Always
    '    If (allLoad = 0) Then


    '        CheckForNewRequisitionsAll()
    '        allLoad = 1
    '    End If
    '    AppUtility.UI.Notification.CloseWaitForm()
    '    FillRequisitions()
    'End Sub

    Private Sub beStartDate_EditValueChanged(sender As Object, e As EventArgs) Handles beStartDate.EditValueChanged

    End Sub

    Private Sub beEndDate_EditValueChanged(sender As Object, e As EventArgs) Handles beEndDate.EditValueChanged

    End Sub

    'Private Sub repEndDate1_EditValueChanged(sender As Object, e As EventArgs) Handles repEndDate1.EditValueChanged
    '    If Not _pageloading Then Return
    '    Dim rep = DirectCast(sender, DateEdit)
    '    _endDate = CDate(rep.EditValue)
    '    FillRequisitions()
    'End Sub

    'Private Sub repStartDate1_EditValueChanged(sender As Object, e As EventArgs) Handles repStartDate1.EditValueChanged
    '    If Not _pageloading Then Return
    '    Dim rep = DirectCast(sender, DateEdit)
    '    _startDate = CDate(rep.EditValue)
    '    FillRequisitions()
    'End Sub
    Dim RequisitionNo As String = ""
    Dim SalesOrder As String = ""
    'Private Sub txtRequisitionSrch_EditValueChanged(sender As Object, e As EventArgs) Handles txtRequisitionSrch.EditValueChanged
    '    Dim rep = DirectCast(sender, TextEdit)
    '    RequisitionNo = rep.EditValue
    '    FillRequisitions()
    'End Sub

    'Private Sub radRequisition_CheckedChanged(sender As Object, e As ItemClickEventArgs) Handles radRequisition.CheckedChanged
    '    AppUtility.UI.Notification.ShowWaitForm(Me, "Records Loading..")
    '    txtSalesOrder.Visibility = BarItemVisibility.Never
    '    txtRequisition.Visibility = BarItemVisibility.Always
    '    beEndDate.Visibility = BarItemVisibility.Never
    '    beStartDate.Visibility = BarItemVisibility.Never

    '    If (allLoad = 0) Then


    '        CheckForNewRequisitionsAll()
    '        allLoad = 1
    '    End If
    '    AppUtility.UI.Notification.CloseWaitForm()
    '    FillRequisitions()
    'End Sub

    'Private Sub chkSalesOrder_CheckedChanged(sender As Object, e As ItemClickEventArgs) Handles chkSalesOrder.CheckedChanged
    '    If Not _pageloading Then Return
    '    AppUtility.UI.Notification.ShowWaitForm(Me, "Records Loading..")
    '    txtSalesOrder.Visibility = BarItemVisibility.Always
    '    'txtRequisition.Visibility = BarItemVisibility.Never
    '    beEndDate.Visibility = BarItemVisibility.Never
    '    beStartDate.Visibility = BarItemVisibility.Never

    '    If (allLoad = 0) Then


    '        CheckForNewRequisitionsAll()
    '        allLoad = 1
    '    End If
    '    AppUtility.UI.Notification.CloseWaitForm()
    '    FillRequisitions()
    'End Sub

    'Private Sub txtSalesOrder_EditValueChanged(sender As Object, e As EventArgs)

    'End Sub

    'Private Sub repSalesorder_EditValueChanged(sender As Object, e As EventArgs) Handles repSalesorder.EditValueChanged
    '    If Not _pageloading Then Return
    '    Dim rep = DirectCast(sender, TextEdit)
    '    SalesOrder = rep.EditValue
    '    FillRequisitions()
    'End Sub

    'Private Sub BarButtonItem4_ItemClick(sender As Object, e As ItemClickEventArgs) Handles BarButtonItem4.ItemClick
    '    'Dim b As New frmPodSalesOrder()
    '    'b.ShowDialog()
    'End Sub

    'Private Sub gvPodMasters_FocusedRowChanged(sender As Object, e As DevExpress.XtraGrid.Views.Base.FocusedRowChangedEventArgs) Handles gvPodMasters.FocusedRowChanged
    '    If Not _pageloading Then Return
    '    _selectedRequisition = Nothing
    '    _scanFiles = New List(Of FileInfoExt)
    '    If ReqMasterBindingSource.Current IsNot Nothing Then
    '        _selectedRequisition = DirectCast(ReqMasterBindingSource.Current, ReqMaster)

    '        Select Case _formMode
    '            Case ReqFormMode.View
    '                ShowPdf(_selectedRequisition.FolderPath)
    '            Case ReqFormMode.LinkDocs
    '                ShowPdf(_selectedRequisition.FolderPath)
    '        End Select
    '        _scansFolderPath = _selectedRequisition.FolderPath
    '        ReloadFolderDocuments()
    '    End If

    'End Sub

    'Private Sub btnUnlinkDocs_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnUnlinkDocs.ItemClick
    '    If Not _pageloading Then Return
    '    If _selectedFile IsNot Nothing Then
    '        If _selectedRequisition IsNot Nothing Then
    '            Dim msg As New System.Text.StringBuilder
    '            With msg
    '                .AppendLine("Are you sure you wish to Un-link the following:")
    '                .AppendLine()
    '                .AppendLine("Requisition: " & _selectedRequisition.Requisition)
    '                .Append("File:  " & _selectedFile.Name)
    '            End With
    '            If ConfirmMsg(msg.ToString) Then
    '                Dim b As New ReqDoc
    '                If b.LinkDocument(_selectedRequisition, _selectedFile, _username) Then
    '                    InformationMsg("The selected file and Requisition have been successfully Un-linked")
    '                    fileMove(_selectedFile.FilePath, _selectedFile.Name)
    '                Else
    '                    ErrorMsg("There was an error processing the file Un-link")
    '                End If
    '                FillData()
    '                ReloadFolderDocuments()
    '            End If
    '        Else
    '            WarningMsg("Please select an Requisition from the Requisition list before trying to Un-link")
    '        End If
    '    Else
    '        WarningMsg("Please select a file from the file list before trying to Un-link")
    '    End If
    'End Sub
End Class
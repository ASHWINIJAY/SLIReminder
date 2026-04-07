
Imports DevExpress.XtraBars.Docking2010.Views
Imports DevExpress.XtraBars.Helpers
Imports DevExpress.XtraBars.Ribbon
Imports DevExpress.XtraSplashScreen
Imports AppUtility.UI.Notification
Imports DevExpress.XtraBars


Public Class frmHome
    Dim fn As String
#Region "INITIALIZATIONS"
    Private Sub InitializeForm()
        InitSkins()
        InitStatusBarInfo()
        InitRibbonMergeStyle()
    End Sub
    Private Sub InitSkins()
        SkinHelper.InitSkinGallery(SkinRibbonGalleryBarItem1, True)
    End Sub
    Private Sub InitStatusBarInfo()
        lblUsername.Caption = "Logged in as " & _username & " on " & Date.Now.ToString("yyyy/MM/dd")
        lblDepartment.Caption = "Role - " & _department
        Try
            lblVersion.Caption = "SLI - V" & My.Application.Deployment.CurrentVersion.ToString
        Catch inv As System.Deployment.Application.InvalidDeploymentException
            lblVersion.Caption = "SLI - V" & My.Application.Info.Version.ToString
        End Try
    End Sub
    Private Sub InitRibbonMergeStyle()
        RibbonControl.Minimized = False
        RibbonControl.MdiMergeStyle = RibbonMdiMergeStyle.Always
    End Sub
#End Region

#Region "DOCUMENTS (FORMS)"
    Private documentsCore As IDictionary(Of Object, BaseDocument) = New Dictionary(Of Object, BaseDocument)()
    Public ReadOnly Property Documents() As IDictionary(Of Object, BaseDocument)
        Get
            Return documentsCore
        End Get
    End Property
    Private Sub TabbedView1_DocumentActivated(ByVal sender As Object, ByVal e As DevExpress.XtraBars.Docking2010.Views.DocumentEventArgs) Handles TabbedView1.DocumentActivated
        BeginInvoke(New MethodInvoker(AddressOf SetPage))
    End Sub
    Private Sub SetPage()
        If Ribbon.MergedPages.Count > 0 Then
            Ribbon.SelectedPage = Ribbon.MergedPages(0)
        End If
    End Sub
    Private Sub ShowDocument(frm As Form, Optional ByVal showWaitForm As Boolean = True)
        If showWaitForm Then
            SplashScreenManager.ShowForm(Me, GetType(WaitForm1), True, True, False)
        End If
        Try
            Dim document As BaseDocument = Nothing
            Dim found As Boolean = False
            For Each shownDoc In TabbedView1.Documents
                If shownDoc.Caption = UCase(frm.Text) Then
                    found = True
                    TabbedView1.Controller.Activate(shownDoc)
                    Exit For
                End If
            Next
            If Not found Then
                If (Not Documents.TryGetValue(frm, document)) Then
                    frm.MdiParent = Me
                    frm.Show()
                    If TabbedView1.Documents.TryGetValue(frm, document) Then
                        document.Caption = UCase(frm.Text)
                    End If
                End If
            End If
        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "ShowForm")
        End Try
        If showWaitForm Then
            SplashScreenManager.CloseForm(False)
        End If
    End Sub
    Private Sub CloseDocument(caption As String)
        Dim removed As Boolean = False
        For Each shownDoc In TabbedView1.Documents
            If shownDoc.Caption = UCase(caption) Then
                removed = TabbedView1.Controller.RemoveDocument(CType(shownDoc, BaseDocument))
                Exit For
            End If
        Next
    End Sub
#End Region

    Private Sub btnExitApplication_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnExitApplication.ItemClick
        If ConfirmMsg("Are you sure you wish to exit?") Then Application.Exit()
    End Sub

    Private Sub btnUpdateApplication_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnUpdateApplication.ItemClick

    End Sub

    Private Sub SetPermissions()
        'btnEstimations.Visibility = BarItemVisibility.Never
        'btnEstimationsNew.Visibility = BarItemVisibility.Never
        'btnCustomers.Visibility = BarItemVisibility.Never
        'btnInventoryOnHand.Visibility = BarItemVisibility.Never
        'bsiProduction.Visibility = BarItemVisibility.Never
        'bsiReports.Visibility = BarItemVisibility.Never
        'bsiSetups.Visibility = BarItemVisibility.Never
        'bsiAdmin.Visibility = BarItemVisibility.Never
        'bsiProcurement.Visibility = BarItemVisibility.Never

        'Only Requisition and Report should show in Req App
        'Select Case _department
        '    Case Departments.Admin
        '        btnEstimations.Visibility = BarItemVisibility.Always
        '        btnEstimationsNew.Visibility = BarItemVisibility.Always
        '        btnCustomers.Visibility = BarItemVisibility.Always
        '        btnInventoryOnHand.Visibility = BarItemVisibility.Always
        '        bsiProduction.Visibility = BarItemVisibility.Always
        '        bsiReports.Visibility = BarItemVisibility.Always
        '        bsiSetups.Visibility = BarItemVisibility.Always
        '        bsiAdmin.Visibility = BarItemVisibility.Always
        '    Case Departments.SalesAdmin
        '        btnEstimations.Visibility = BarItemVisibility.Always
        '        btnEstimationsNew.Visibility = BarItemVisibility.Always
        '        btnCustomers.Visibility = BarItemVisibility.Always
        '        btnInventoryOnHand.Visibility = BarItemVisibility.Always
        '        bsiReports.Visibility = BarItemVisibility.Always
        '        bsiSetups.Visibility = BarItemVisibility.Always
        '    Case Departments.Sales
        '        btnEstimations.Visibility = BarItemVisibility.Always
        '        btnEstimationsNew.Visibility = BarItemVisibility.Always
        '        btnCustomers.Visibility = BarItemVisibility.Always
        '        btnInventoryOnHand.Visibility = BarItemVisibility.Always
        '        bsiReports.Visibility = BarItemVisibility.Always
        'End Select

        SetRequisitionPermissions()
    End Sub

    Private Sub SetRequisitionPermissions()
        'Dim bll As New BLL.Requisitions.Query(_AppDb)
        '_reqUser = bll.FillReqUser(_username)
        'If _reqUser IsNot Nothing Then
        '    bsiProcurement.Visibility = BarItemVisibility.Always
        '    bsiReports.Visibility = BarItemVisibility.Always
        'End If
    End Sub

    'Private Sub ShowEstimationList()
    '    Dim f As New frmEstimationList
    '    AddHandler f.evtShowEstimation, AddressOf ShowEstimation
    '    AddHandler f.evtCreateEstimation, AddressOf CreateEstimation
    '    ShowDocument(f)
    'End Sub
    'Private Sub ShowEstimationNewList()
    '    Dim f As New frmEstimationListNew
    '    fn = "New"
    '    AddHandler f.evtShowEstimation, AddressOf ShowEstimation
    '    AddHandler f.evtCreateEstimation, AddressOf CreateEstimation
    '    ShowDocument(f)
    'End Sub
    Private Sub ShowRequisition()
        ShowDocument(New frmRequisitions)
    End Sub
    'Private Sub ShowEstimation(estimationID As Integer, customerName As String)
    '    ShowDocument(New frmEstimation(estimationID, customerName))
    'End Sub
    'Private Sub CreateEstimation(customerID As Integer, contactID As Integer?, addressID As Integer?)
    '    ShowDocument(New frmEstimation(customerID, contactID, addressID))
    'End Sub
    'Private Sub ShowCustomerList()
    '    Dim f As New frmCustomerList(FormType.Manager)
    '    AddHandler f.evtShowCustomer, AddressOf ShowCustomer
    '    ShowDocument(f)
    'End Sub
    'Private Sub ShowCustomer(customerID As Integer)
    '    ShowDocument(New frmCustomer(customerID))
    'End Sub

    Private Sub ShowFirstForm()
        ShowRequisition()
        'Select Case _department
        '    Case Departments.Admin
        '        ShowRequisition()
        '    Case Departments.Sales, Departments.SalesAdmin
        '        ShowEstimationNewList()
        '    Case Departments.Conversion
        '        ShowProduction(Processes.Conversion)
        '    Case Departments.Cutting
        '        ShowProduction(Processes.Cutting)
        '    Case Departments.Drilling
        '        ShowProduction(Processes.Drilling)
        '    Case Departments.FinalMachine
        '        ShowProduction(Processes.FinalMachine)
        '    Case Departments.Forging
        '        ShowProduction(Processes.Forging)
        '    Case Departments.HeatTreatment
        '        ShowProduction(Processes.HeatTreatment)
        '    Case Departments.PreMachine
        '        ShowProduction(Processes.PreMachine)
        '    Case Departments.Purchasing
        '        ShowRequisition()
        'End Select
    End Sub

    Private Sub frmHome_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        InitializeForm()
        Me.WindowState = WindowState.Maximized
        If _department = "Admin" Then
            bsiAdmin.Visibility = BarItemVisibility.Always
        End If
        'SetPermissions()
        'ShowFirstForm()
        'btnEstimations.Visibility = BarItemVisibility.Never

    End Sub

    Private Sub btnUserList_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnUserList.ItemClick
        Select Case _department
            Case "Admin"
                ShowDocument(New frmUsers)
            Case Else
                AccessDeniedMsg()
        End Select
    End Sub

    'Private Sub btnEstimations_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnEstimations.ItemClick
    '    'Select Case _department
    '    '    Case Departments.Admin, Departments.Sales, Departments.SalesAdmin
    '    ShowEstimationList()
    '    '    Case Else
    '    '        AccessDeniedMsg()
    '    'End Select
    'End Sub

    'Private Sub btnCustomers_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnCustomers.ItemClick
    '    'Select Case _department
    '    '    Case Departments.Admin, Departments.Sales, Departments.SalesAdmin
    '    ShowCustomerList()
    '    '    Case Else
    '    '        AccessDeniedMsg()
    '    'End Select
    'End Sub

    'Private Sub btnEstimateApprovalSetup_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnEstimateApprovalSetup.ItemClick
    '    Using f As New frmEstimationApprovalSetups
    '        f.ShowDialog()
    '    End Using
    'End Sub

    'Private Sub btnEstimationFactors_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnEstimationFactors.ItemClick
    '    Using f As New frmEstimationFactors
    '        f.ShowDialog()
    '    End Using
    'End Sub

    'Private Sub btnFlanges_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnFlanges.ItemClick
    '    ShowDocument(New frmFlanges)
    'End Sub

    Private Sub btnInventoryOnHand_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnInventoryOnHand.ItemClick
        'ShowDocument(New frmInventoryOnHand)
    End Sub

    'Private Sub btnProcessesOperations_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnProcessesOperations.ItemClick
    '    ShowDocument(New frmProcessesOperations)
    'End Sub

    'Private Sub ShowProduction(process As Processes)
    '    'ShowDocument(New frmProductionProcess(process))
    'End Sub

    'Private Sub BtnProductionCutting_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnProductionCutting.ItemClick
    '    ShowProduction(Processes.Cutting)
    'End Sub

    'Private Sub BtnProductionConversion_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnProductionConversion.ItemClick
    '    ShowProduction(Processes.Conversion)
    'End Sub

    'Private Sub BtnProductionForging_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnProductionForging.ItemClick
    '    ShowProduction(Processes.Forging)
    'End Sub

    'Private Sub BtnProductionHeatTreatment_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnProductionHeatTreatment.ItemClick
    '    ShowProduction(Processes.HeatTreatment)
    'End Sub

    'Private Sub BtnProductionPreMachine_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnProductionPreMachine.ItemClick
    '    ShowProduction(Processes.PreMachine)
    'End Sub

    'Private Sub BtnProductionFinalMachine_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnProductionFinalMachine.ItemClick
    '    ShowProduction(Processes.FinalMachine)
    'End Sub

    'Private Sub BtnProductionDrilling_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnProductionDrilling.ItemClick
    '    ShowProduction(Processes.Drilling)
    'End Sub

    'Private Sub BtnProductionPreUltrasonic_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnProductionPreUltrasonic.ItemClick
    '    ShowProduction(Processes.QC_PreUltrasonic)
    'End Sub

    'Private Sub BtnProductionFinalUltrasonic_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnProductionFinalUltrasonic.ItemClick
    '    ShowProduction(Processes.QC_FinalUltrasonic)
    'End Sub

    'Private Sub BtnProductionTensile_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnProductionTensile.ItemClick
    '    ShowProduction(Processes.QC_Tensile)
    'End Sub

    'Private Sub BtnProductionCharpy_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnProductionCharpy.ItemClick
    '    ShowProduction(Processes.QC_Charpy)
    'End Sub

    'Private Sub BtnProductionTestingOther_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnProductionTestingOther.ItemClick
    '    ShowProduction(Processes.QC_TestingOther)
    'End Sub

    'Private Sub BtnProductionDyePenMpi_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnProductionDyePenMpi.ItemClick
    '    ShowProduction(Processes.QC_DyePenMPI)
    'End Sub

    'Private Sub btnTransportRates_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnTransportRates.ItemClick
    '    Select Case _department
    '        Case Departments.Admin
    '            ShowDocument(New frmTransportRates)
    '        Case Else
    '            AccessDeniedMsg()
    '    End Select
    'End Sub

    'Private Sub btnEstimationApprovals_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnEstimationApprovals.ItemClick
    '    Select Case _department
    '        Case Departments.Admin
    '            ShowDocument(New frmEstimationApprovals)
    '        Case Else
    '            AccessDeniedMsg()
    '    End Select
    'End Sub

    Private Sub btnJobTracking_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnJobTracking.ItemClick
        ' Select Case _department
        '   Case Departments.Admin
        'TODO show Job Tracking interface
        'Case Else
        '        AccessDeniedMsg()
        'End Select
    End Sub

    'Private Sub BtnAllowancesRings_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnAllowancesRings.ItemClick
    '    Select Case _department
    '        Case Departments.Admin
    '            ShowDocument(New frmAllowancesRings)
    '        Case Else
    '            AccessDeniedMsg()
    '    End Select
    'End Sub

    'Private Sub BtnJobPostingReport_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnJobPostingReport.ItemClick
    '    Select Case _department
    '        Case Departments.Admin, Departments.Finance
    '            ShowDocument(New frmProductionPostingReport)
    '        Case Else
    '            AccessDeniedMsg()
    '    End Select
    'End Sub

    'Private Sub btnNavPostTrnLogs_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnNavPostTrnLogs.ItemClick
    '    Select Case _department
    '        Case Departments.Admin, Departments.Finance
    '            ShowDocument(New frmNavPostTrnLogs)
    '        Case Else
    '            AccessDeniedMsg()
    '    End Select
    'End Sub

    'Private Sub BtnNavItemCreation_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnNavItemCreation.ItemClick
    '    Select Case _department
    '        Case Departments.Admin
    '            ShowDocument(New frmItemCreation)
    '        Case Else
    '            AccessDeniedMsg()
    '    End Select
    'End Sub

    'Private Sub BtnNavOrderCreation_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnNavOrderCreation.ItemClick
    '    Select Case _department
    '        Case Departments.Admin
    '            ShowDocument(New frmOrderCreation)
    '        Case Else
    '            AccessDeniedMsg()
    '    End Select
    'End Sub

    'Private Sub BtnNavProductionAdjustment_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnNavProductionAdjustment.ItemClick
    '    Select Case _department
    '        Case Departments.Admin
    '            ShowDocument(New frmProductionAdjustment)
    '        Case Else
    '            AccessDeniedMsg()
    '    End Select
    'End Sub

    Private Sub BtnPrintNCRTemplate_ItemClick(sender As Object, e As ItemClickEventArgs)
        ShowDocument(New frmPdfViewer)
    End Sub

    'Private Sub BtnChangeLogs_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnChangeLogs.ItemClick
    '    Select Case _department
    '        Case Departments.Admin
    '            ShowDocument(New frmChangeLogs)
    '        Case Else
    '            AccessDeniedMsg()
    '    End Select
    'End Sub

    'Private Sub btnEstimationsNew_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnEstimationsNew.ItemClick
    '    ShowEstimationNewList()
    'End Sub

    'Private Sub BarButtonItem1_ItemClick(sender As Object, e As ItemClickEventArgs) Handles frmOverview.ItemClick
    '    Dim f As New frmOverview()
    '    With f
    '        'AddHandler .evtShowSearch, AddressOf ShowSearch
    '        'AddHandler .evtShowQuote, AddressOf ShowQuote
    '        'AddHandler .evtShowJobStatus, AddressOf ShowJobStatus
    '        ''AddHandler .evtUpdateLastRefreshTime, AddressOf UpdateFormLastRefreshTime
    '    End With
    '    ShowDocument(f)
    'End Sub


    'Private Sub BtnSalesDashboard_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnSalesDashboard.ItemClick
    '    Select Case _department
    '        Case Departments.Admin, Departments.Sales, Departments.SalesAdmin
    '            ShowDocument(New frmSalesDashboard)
    '        Case Else
    '            AccessDeniedMsg()
    '    End Select
    'End Sub

    'Private Sub btnWIPValueReport_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnWIPValueReport.ItemClick
    '    Select Case _department
    '        Case Departments.Admin, Departments.Sales, Departments.SalesAdmin
    '            ShowDocument(New WIPValueReportNew)

    '        Case Else
    '            AccessDeniedMsg()
    '    End Select
    'End Sub

    'Private Sub BarButtonItem1_ItemClick_1(sender As Object, e As ItemClickEventArgs) Handles BarButtonItem1.ItemClick
    '    Select Case _department
    '        Case Departments.Admin, Departments.Sales, Departments.SalesAdmin
    '            ShowDocument(New BOMCostReport)

    '        Case Else
    '            AccessDeniedMsg()
    '    End Select
    'End Sub

    Private Sub btnProdcutionContractReview_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnProdcutionContractReview.ItemClick
        ' ShowProduction(Processes.Other_ContractReview)
    End Sub

    'Private Sub BarButtonItem2_ItemClick(sender As Object, e As ItemClickEventArgs) Handles BarButtonItem2.ItemClick
    '    Dim f As New frmOverviewNew()
    '    With f
    '        'AddHandler .evtShowSearch, AddressOf ShowSearch
    '        'AddHandler .evtShowQuote, AddressOf ShowQuote
    '        'AddHandler .evtShowJobStatus, AddressOf ShowJobStatus
    '        ''AddHandler .evtUpdateLastRefreshTime, AddressOf UpdateFormLastRefreshTime
    '    End With
    '    ShowDocument(f)
    'End Sub

    Private Sub BarButtonItem3_ItemClick(sender As Object, e As ItemClickEventArgs) Handles BarButtonItem3.ItemClick
        'this button for jobreciept
        'ShowProduction(Processes.JobReceipt)
    End Sub

    Private Sub BarButtonItem4_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnRequisition.ItemClick
        ShowDocument(New frmRequisitions)
    End Sub

    Private Sub btnSupplierReconReport_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnSupplierReconReport.ItemClick
        ' ShowDocument(New frmSupplierRecon)
    End Sub

    Private Sub btnStockReorder_ItemClick(sender As Object, e As ItemClickEventArgs)
        '  ShowDocument(New frmStockReorderReport)
    End Sub

    Private Sub btnDebtorsAgeing_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnDebtorsAgeing.ItemClick
        '  ShowDocument(New frmDebtorsControl)
    End Sub

    Private Sub btnInvMovements_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnInvMovements.ItemClick
        '  ShowDocument(New frmInventoryMovements)
    End Sub

    Private Sub btnPoReceipts_ItemClick(sender As Object, e As ItemClickEventArgs)
        ' ShowDocument(New FrmPoReceipts)
    End Sub

    Private Sub BarButtonItem5_ItemClick(sender As Object, e As ItemClickEventArgs) Handles BarButtonItem5.ItemClick
        Select Case _department
            Case "Admin"
                Using f As New frmUsersNew()
                    f.ShowDialog()

                End Using
            Case Else
                AccessDeniedMsg()
        End Select

    End Sub
End Class

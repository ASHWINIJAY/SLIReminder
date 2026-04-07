Imports DevExpress.XtraEditors



Public Class UI

    'Public Shared Function GetProcessName(obj As Processes) As String
    '    Select Case obj
    '        Case Processes.FinalMachine
    '            Return "FINAL MACHINE"
    '        Case Processes.HeatTreatment
    '            Return "HEAT TREATMENT"
    '        Case Processes.PreMachine
    '            Return "PRE MACHINE"
    '        Case Processes.QC_Charpy
    '            Return "(QC) CHARPY"
    '        Case Processes.QC_DyePenMPI
    '            Return "(QC) DYE PEN / MPI"
    '        Case Processes.QC_FinalUltrasonic
    '            Return "(QC) FINAL ULTRASONIC"
    '        Case Processes.QC_PreUltrasonic
    '            Return "(QC) PRE ULTRASONIC"
    '        Case Processes.QC_Tensile
    '            Return "(QC) TENSILE"
    '        Case Processes.QC_TestingOther
    '            Return "(QC) TESTING OTHER"
    '        Case Processes.Conversion
    '        Case Processes.Cutting
    '        Case Processes.Drilling
    '        Case Processes.Forging
    '        Case Processes.IndirectCharge
    '        Case Processes.MoNiSurcharge
    '        Case Processes.OtherSurcharge
    '        Case Processes.Packaging
    '        Case Processes.Other
    '        Case Processes.QC
    '        Case Processes.Transport
    '    End Select
    '    Return UCase([Enum].GetName(GetType(Processes), obj))
    'End Function

    Public Shared Sub InitProcessesRep(rep As ImageComboBoxEdit)
        rep.Properties.Items.Clear()
        'Dim items = System.Enum.GetValues(GetType(Processes))
        'For Each item In items
        '    rep.Properties.Items.Add(New Controls.ImageComboBoxItem(Entity.Helper.GetProcessName(CType(item, Processes)), item))
        'Next
    End Sub

    Public Shared Sub ShowPDF(viewer As DevExpress.XtraPdfViewer.PdfViewer, filepath As String)
        viewer.CloseDocument()
        If String.IsNullOrWhiteSpace(filepath) OrElse
            Not IO.File.Exists(filepath) Then Return
        'viewer.NavigationPaneVisibility = DevExpress.XtraPdfViewer.PdfNavigationPaneVisibility.Hidden
        viewer.ZoomMode = DevExpress.XtraPdfViewer.PdfZoomMode.FitToVisible
        viewer.LoadDocument(filepath)
    End Sub

    Public Shared Sub InitUomComboBox(cmb As ComboBoxEdit)
        cmb.Properties.Items.Clear()
        cmb.Properties.Items.Add("Each")
        cmb.Properties.Items.Add("Fixed")
        cmb.Properties.Items.Add("Hour")
        cmb.Properties.Items.Add("KG")
        cmb.Properties.Items.Add("KM")
    End Sub

End Class

Imports System.IO

Public Class frmPdfViewer

    Public Sub New()
        InitializeComponent()
        Me.Text = "NCR DOCUMENT TEMPLATE"
    End Sub

    Private Sub ShowNcrTemplate()
        Dim bytes As Byte() = My.Resources.FWF_NCR_doc2019
        Dim stream As New MemoryStream(My.Resources.FWF_NCR_doc2019)
        PdfViewer1.LoadDocument(stream)
    End Sub

    Private Sub FrmPdfViewer_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ShowNcrTemplate()
    End Sub

End Class
Imports System.IO

Public Class frmViewDocument
    Private poDocument As Byte()

    Public Sub New(poDocument() As Byte)
        InitializeComponent()
        Me.poDocument = poDocument
    End Sub

    Private Sub frmViewDocument_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim stream As New MemoryStream(Me.poDocument)

        PdfViewer1.LoadDocument(stream)
    End Sub
End Class
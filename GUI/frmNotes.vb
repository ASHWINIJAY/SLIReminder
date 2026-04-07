Imports AppUtility.UI.Notification
Public Class frmNotes
    Public ReadOnly Property Note As String
        Get
            Return _Note
        End Get
    End Property

    Private _Note As String
    Private _CurrentNote As String

    Public Sub New(Optional ByVal currentNote As String = Nothing, Optional frmTitle As String = "ADD NOTE")
        InitializeComponent()
        _CurrentNote = currentNote
        If Not String.IsNullOrWhiteSpace(_CurrentNote) Then memNote.Text = _CurrentNote
        Me.Text = frmTitle
    End Sub

    Private Sub FrmNotes_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        KeyPreview = True
        memNote.Focus()
    End Sub

    Private Sub btnAccept_Click(sender As Object, e As EventArgs) Handles btnAccept.Click
        _Note = Trim(UCase(memNote.Text))
        Me.Close()
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        _Note = _CurrentNote
        'If Not ConfirmMsg("Are you sure you wish to cancel this operation?") Then Return
        Me.Close()
    End Sub


    Private Sub frmNotes_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown
        If e.Control And e.KeyCode = Keys.S Then
            'Accept
            _Note = Trim(UCase(memNote.Text))
            Me.Close()
        ElseIf (e.Control And e.KeyCode = Keys.L) Or (e.KeyCode = Keys.Escape) Then
            'cancel
            _Note = _CurrentNote
            'If Not ConfirmMsg("Are you sure you wish to cancel this operation?") Then Return
            Me.Close()
        End If
    End Sub
End Class
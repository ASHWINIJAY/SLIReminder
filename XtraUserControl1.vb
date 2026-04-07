Public Class ucNotes

    Public ReadOnly Property Notes As String
        Get
            Return _Note
        End Get
    End Property

    Private _Note As String
    Private Sub btnAccept_Click(sender As Object, e As EventArgs) Handles btnAccept.Click

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        _Note = Nothing

    End Sub
End Class

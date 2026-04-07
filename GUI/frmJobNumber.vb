Public Class frmJobNumber
    Public _Job As String
    Private Sub frmJobNumber_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub SimpleButton1_Click(sender As Object, e As EventArgs) Handles SimpleButton1.Click
        If TextEdit1.EditValue = "" Or TextEdit1.EditValue Is Nothing Then
            AppUtility.UI.Notification.ErrorMsg("Enter Job Number")
            Return
        Else

            Dim d As New PSLIDAL.Update
            Dim query = d.FillJob().Where(Function(c) c.JobNo.ToLower() = TextEdit1.EditValue.ToLower()).ToList
            If query.Count > 0 Then
                If AppUtility.UI.Notification.ConfirmMsg("You are about to create lines for an existing Job # " & query(0).JobNo & ", Do you want to continue?") Then
                    TextEdit1.EditValue = query(0).JobNo
                Else
                    TextEdit1.EditValue = ""
                        Return
                    End If
                End If




        End If
        _Job = TextEdit1.EditValue
        Me.Close()
    End Sub
    Dim selectJob = False
    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        Using f As New frmBrowseJob()
            f.ShowDialog()
            If f.SelectedCode IsNot Nothing Then
                TextEdit1.EditValue = f.SelectedCode.JobNo
                _Job = TextEdit1.EditValue
                selectJob = True
            Else
                TextEdit1.EditValue = ""
            End If
        End Using
    End Sub

    Private Sub TextEdit1_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TextEdit1.KeyPress
        selectJob = False
    End Sub
End Class
Imports AppUtility.UI.Notification
Public Class frmLogin
    Public Sub New()
        InitializeComponent()
    End Sub
    Private Sub btnLogin_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles btnLogin.Click
        'If txtUserName.Text = "Admin" Then
        '    _department = "Admin"
        '    _username = txtUserName.Text
        '    DialogResult = DialogResult.OK
        '    Return
        'End If
        Dim d As New PSLIDAL.Update
        Dim user = d.FillUsers.Where(Function(c) c.Username = UCase(txtUserName.Text)).FirstOrDefault()
        If (user Is Nothing) Then
            ErrorMsg("User doesnot exists")
        Else
            If user.Password = txtPassword.Text Then
                _department = user.Roles
                _username = txtUserName.Text.ToUpper()
                If user.Active = "N" Then
                    ErrorMsg("User is Inactive,Please contact administrator.")
                Else
                    DialogResult = DialogResult.OK


                    Return
                End If

            Else
                ErrorMsg("Wrong Password")
            End If
        End If
        '_username = UCase(txtUserName.Text)
        'Dim b As New BLL.Users(_username, AppDb.T)
        'Dim result = b.Login(_username, txtPassword.Text)
        'If result IsNot Nothing Then
        '    _department = result.Item1
        '    _appFolderEstimation = result.Item2
        '    _Office365User = result.Item3
        '    _Office365Pwd = result.Item4

        'Else
        '    ErrorMsg("Login failed!")
        '    txtPassword.Text = ""
        '    txtPassword.Focus()
        'End If
    End Sub
    Private Sub frmLogin_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        txtUserName.Focus()
    End Sub
End Class
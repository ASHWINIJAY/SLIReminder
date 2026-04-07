Imports AppUtility.UI.Notification




Public Class frmUsers

    'Private _service As BLL.Users
    'Private _formType As FormType
    'Private _department As String
    Public ReadOnly Property SelectedUser As User
        Get
            If UserBindingSource.Current Is Nothing Then Return Nothing
            Return DirectCast(UserBindingSource.Current, User)
        End Get
    End Property

    Public Sub New()
        InitializeComponent()
        '_formType = FormType.Manager
        '_department = Nothing
        rpgSelect.Visible = False
        rpgSelectedUser.Visible = False
    End Sub

    Public Sub New(department As String)
        InitializeComponent()
        '_formType = FormType.Selection
        '_department = department
        rpgTools.Visible = False
        'colPicture.Visible = False

    End Sub


    Private Sub FillAllUsers()
        Dim d As New PSLIDAL.Update
        UserBindingSource.DataSource = d.FillUsers()
        GridView1.BestFitColumns()
    End Sub

    Private Sub frmUsers_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        '_service = New BLL.Users(_username, _AppDb)
        FillAllUsers()
    End Sub

    Private Sub btnRefresh_ItemClick(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnRefresh.ItemClick
        FillAllUsers()
    End Sub

    Private Sub btnAddNew_ItemClick(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnAddNew.ItemClick
        Using f As New frmUsersNew()
            f.ShowDialog()
            FillAllUsers()
        End Using
    End Sub

    Private Sub btnEditUser_ItemClick(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnEditUser.ItemClick
        If SelectedUser Is Nothing Then Return
        Using f As New frmUsersNew(SelectedUser, frmUsersNew.FormType.EditUser)
            f.ShowDialog()
        End Using
        FillAllUsers()
    End Sub

    Private Sub btnResetPassword_ItemClick(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnResetPassword.ItemClick
        'If SelectedUser Is Nothing Then Return
        'Using f As New frmUsersNew(SelectedUser, frmUsersNew.FormType.ChangePassword)
        '    f.ShowDialog()
        'End Using
        'FillAllUsers()
    End Sub

    Private Sub btnActivate_ItemClick(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnActivate.ItemClick
        'If SelectedUser Is Nothing Then Return
        'Dim msg As New System.Text.StringBuilder
        'With msg
        '    .Append("Are you sure you wish to " & IIf(SelectedUser.Active = "Y", "deactivate", "activate").ToString & " this user?" & vbCrLf & vbCrLf)
        '    .Append("User:" & vbTab & SelectedUser.Username & vbCrLf)
        '    .Append("Active:" & vbTab & SelectedUser.Active)
        'End With
        'If Not ConfirmMsg(msg.ToString) Then Return
        'If _service.ActivateUser(SelectedUser, CBool(IIf(SelectedUser.Status.Value = 0, False, True))) Then
        '    InformationMsg("User account successfully updated.")
        '    FillAllUsers()
        'Else
        '    ErrorMsg("Error processing this activate/deactivate.")
        'End If
    End Sub

    Private Sub btnSelect_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnSelect.ItemClick
        If UserBindingSource.Current Is Nothing Then Return
        Me.Close()
    End Sub

    Private Sub btnCancel_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnCancel.ItemClick
        If Not ConfirmMsg("Are you sure you wish to cancel this operation?") Then Return
        UserBindingSource.DataSource = New List(Of User)
        Me.Close()
    End Sub

    Private Sub UserBindingSource_CurrentChanged(sender As Object, e As EventArgs) Handles UserBindingSource.CurrentChanged
        If SelectedUser Is Nothing Then Return
        lblUserName.Caption = SelectedUser.Username
        lblFirstName.Caption = SelectedUser.FirstName
        lblLastName.Caption = SelectedUser.Lastname
    End Sub

    Private Sub BtnExcelExport_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnExcelExport.ItemClick
        AppUtility.DevEx.GridUtility.ExportToXLSX(GridView1, "USERS_LIST")
    End Sub

    Private Sub btnDeleteUser_ItemClick(sender As Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnDeleteUser.ItemClick

        If SelectedUser Is Nothing Then Return
        If AppUtility.UI.Notification.ConfirmMsg("Are you sure to delete this user") Then
            Dim d As New PSLIDAL.Update
            Dim user = d.FillReqDetail.Where(Function(c) c.Holder = SelectedUser.Username).ToList()
            If user.Count > 0 Then
                InformationMsg("Cannot Delete this User as There Are/Have Been Jobs/Reqs against this User . Please change users status to Inactive")
            Else
                d.DeleteUsers(SelectedUser)
                If d.SaveChanges Then
                    InformationMsg("User Deleted Successfully")
                    FillAllUsers()
                End If
            End If

        End If

    End Sub
End Class
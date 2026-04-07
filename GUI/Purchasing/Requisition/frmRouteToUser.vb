Imports DevExpress.XtraBars


Imports AppUtility.UI.Notification

Public Class frmRouteToUser
    Private _selecteduser As User
    Private _users As List(Of User)

    Public ReadOnly Property SelectedReqUser As User
        Get
            Return _selecteduser
        End Get
    End Property

    Private Sub frmRouteToUser_Load(sender As Object, e As EventArgs) Handles Me.Load
        FillData()
        InitGrid()
    End Sub
    Private _roles As String
    Private _roles1 As String
    Public Sub New(Optional roles As String = Nothing)

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        _roles1 = roles
    End Sub

    Private Sub InitGrid()
        GridView1.OptionsBehavior.ReadOnly = True
        GridView1.OptionsBehavior.Editable = True
        GridView1.OptionsView.ShowAutoFilterRow = True
        GridView1.OptionsView.ColumnAutoWidth = True

    End Sub

    Private Sub FillData()
        If _roles1 = ReqDetailStatus.SAMANTHA Then
            _roles = "Approvar2"
        Else
            If _department = "Originator" Then
                _roles = "Buyer"
            ElseIf _department = "Buyer" Then
                _roles = "Approvar1"
            ElseIf _department = "Approvar1" Then
                _roles = "SAMANTHA"
            ElseIf _username = "SAMANTHA" Then
                _roles = "Approvar2"
            ElseIf _department = "Approvar2" Then
                _roles = "Buyer"
            ElseIf _department = "Admin" Then
                If _roles1 = ReqDetailStatus.Open Then
                    _roles = "Buyer"
                End If
                If _roles1 = ReqDetailStatus.OnBuyer Then
                    _roles = "Approvar1"
                End If
                If _roles1 = ReqDetailStatus.Approver Then
                    _roles = "SAMANTHA"
                End If
                If _roles1 = ReqDetailStatus.SAMANTHA Then
                    _roles = "Approvar2"
                End If
                If _roles1 = ReqDetailStatus.Complete Then
                    _roles = "Buyer"
                End If
            End If
        End If
        Dim b As New PSLIDAL.Update
        If _roles = "SAMANTHA" Then
            _users = b.FillUsers.Where(Function(c) c.Username = _roles).ToList()
        Else
            _users = b.FillUsers.Where(Function(c) c.Roles = _roles).ToList()
        End If

        BindingSource1.DataSource = _users
        GridView1.RefreshData()
    End Sub

    Private Sub BindingSource1_CurrentChanged(sender As Object, e As EventArgs) Handles BindingSource1.CurrentChanged
        _selecteduser = DirectCast(BindingSource1.Current, User)
    End Sub

    Private Sub btnSelect_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnSelect.ItemClick
        If _selecteduser IsNot Nothing Then
            If _selecteduser.Active = "N" Then
                ErrorMsg("User is Inactive, Please select other user.")
                Return
            End If
            Close()
        Else
            WarningMsg("No user has been selected. Please select user before accepting.")
        End If
    End Sub

    Private Sub btnCancel_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnCancel.ItemClick
        _selecteduser = Nothing
        Close()
    End Sub

End Class
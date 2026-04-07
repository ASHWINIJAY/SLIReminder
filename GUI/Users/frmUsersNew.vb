Imports AppUtility.UI.Notification
Imports Insimbi.Entity.Dbo
Imports Insimbi.Entity.Constants
Imports System.Data.Odbc

Public Class frmUsersNew

    Public Enum FormType
        NewUser
        EditUser
        ChangePassword
    End Enum

    Private _users As New List(Of User)
    Private _newUser As User
    Private _userStore As New User
    Private _formType As FormType
    Private Function validateUser()
        If UserNameTextEdit.EditValue = "" Then
            ErrorMsg("Please Enter username")
            Return False

        End If
        If DepartmentTextEdit.EditValue = Nothing Then
            ErrorMsg("Please select roles")
            Return False

        End If
        'If StatusImageComboBoxEdit.EditValue = Nothing Then
        '    ErrorMsg("Please select status")
        '    Return False

        'End If
        If FirstNameTextEdit.EditValue = "" Then
            ErrorMsg("Please Enter Firstname")
            Return False

        End If
        If LastNameTextEdit.EditValue = "" Then
            ErrorMsg("Please Enter lastname")
            Return False

        End If
        If EmailTextEdit.EditValue = "" Then
            ErrorMsg("Please Enter Email")
            Return False

        End If
        'If MobileNoTextEdit.EditValue = "" Then
        '    ErrorMsg("Please Enter Mobile Number")
        '    Return False

        'End If
        If PasswordTextEdit.EditValue = "" Then
            ErrorMsg("Please Enter Password")
            Return False

        End If
        If PasswordConfirmTextEdit.EditValue = "" Then
            ErrorMsg("Please Enter Confirm Password")
            Return False

        End If
        If PasswordTextEdit.EditValue <> PasswordConfirmTextEdit.EditValue Then
            ErrorMsg("Password and Confirm password should be match")
            Return False

        End If
        If (FormType.EditUser <> _formType) Then
            Dim d As New PSLIDAL.Update
            Dim user = d.FillUsers.Where(Function(c) c.Username = UserNameTextEdit.EditValue)
            If (user Is Nothing) Then
                ErrorMsg("UserName Already Exists")
                Return False
            End If
        End If

        Return True
    End Function
    ' Private _service As BLL.Users

    'Public Sub New(ByVal users As List(Of User))
    '    InitializeComponent()
    '    _formType = FormType.NewUser
    '    _users = users
    '    _newUser = New User
    'End Sub
    Public Sub New()
        _formType = FormType.NewUser
        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.

    End Sub
    Public Sub New(ByVal userToEdit As User, formType As FormType)
        InitializeComponent()
        _formType = formType
        _newUser = userToEdit
        InitialiseOriginalUser(userToEdit)
    End Sub

    Private Sub InitialiseOriginalUser(userToEdit As User)

        DepartmentTextEdit.EditValue = userToEdit.Roles
        EmailTextEdit.EditValue = userToEdit.Email
        FirstNameTextEdit.EditValue = userToEdit.FirstName
        MobileNoTextEdit.EditValue = userToEdit.Mobile
        PasswordTextEdit.EditValue = userToEdit.Password
        PasswordConfirmTextEdit.EditValue = userToEdit.Password

        LastNameTextEdit.EditValue = userToEdit.Lastname
        UserNameTextEdit.EditValue = userToEdit.Username
        If userToEdit.Active = "Y" Then
            StatusImageComboBoxEdit.EditValue = 1
        Else
            StatusImageComboBoxEdit.EditValue = 0
        End If
    End Sub
    Private Sub InitialiseFormTypeView()
        'Me.StatusImageComboBoxEdit.Properties.ReadOnly = True
        Select Case _formType
            Case FormType.NewUser

            Case FormType.EditUser
                Me.Text = "EDIT USER"
                Me.UserNameTextEdit.Properties.ReadOnly = True
            Case FormType.ChangePassword
                Me.Text = "CHANGE USER PASSWORD"
                Me.UserNameTextEdit.Properties.ReadOnly = True
                Me.FirstNameTextEdit.Properties.ReadOnly = True
                Me.LastNameTextEdit.Properties.ReadOnly = True
                Me.EmailTextEdit.Properties.ReadOnly = True
                Me.MobileNoTextEdit.Properties.ReadOnly = True
        End Select
    End Sub

    Private Sub AddNewUser()
        Try

            Dim objUser = New User
            objUser.FirstName = FirstNameTextEdit.EditValue
            objUser.Lastname = LastNameTextEdit.EditValue
            objUser.Username = UserNameTextEdit.EditValue
            objUser.Password = PasswordTextEdit.EditValue
            objUser.Email = EmailTextEdit.EditValue
            objUser.Roles = DepartmentTextEdit.EditValue
            objUser.Mobile = MobileNoTextEdit.EditValue
            'Dim Str As String = "Driver={Pervasive ODBC Engine Interface}; ServerName=localhost;DBQ=CODEXREQ;"
            'Dim con As New OdbcConnection(Str)
            Dim Status = "Y"
            If StatusImageComboBoxEdit.EditValue = 0 Then
                Status = "N"
            End If
            objUser.Active = Status
            'Dim insStr As String = "Insert into Users (Username,Password,FirstName,Lastname,Email,Roles,Mobile,Active)Values('" + UserNameTextEdit.EditValue + "', '" + PasswordTextEdit.EditValue + "','" + FirstNameTextEdit.EditValue + "', '" + LastNameTextEdit.EditValue + "', '" & EmailTextEdit.EditValue & "', '" & DepartmentTextEdit.EditValue & "','" + MobileNoTextEdit.EditValue + "','" + Status + "') "
            'LogWritter.LogWrite(insStr)
            'Dim myAccessCommand As New OdbcCommand(insStr, con)
            'Dim myDataAdapter As New OdbcDataAdapter(myAccessCommand)

            'con.Open()
            'myAccessCommand.ExecuteNonQuery()
            '' LogWritter.LogWrite("Reached Line Number 207")
            'con.Close()
            Dim d As New PSLIDAL.Update
            d.Update(objUser)
            If d.SaveChanges Then
                InformationMsg("Saved Successfully")
            End If

            'If PictureEdit1.Image IsNot Nothing Then
            '    _newUser.Picture = ImageToByteArray(PictureEdit1.Image)
            'End If
            'If Not _service.AddNewUser(_newUser) Then
            '    ErrorMsg(_service.TrnMessage)
            '    Return
            'End If
            Me.Close()
        Catch ex As Exception

            InformationMsg("Data Not Saved")

        End Try
    End Sub

    Private Sub EditUser()
        'Me.Validate()
        'Me.UserBindingSource.EndEdit()
        'Dim edited As Boolean = False
        'Select Case _formType
        '    Case FormType.EditUser
        '        'update picture 
        '        If PictureEdit1.Image IsNot Nothing Then
        '            _newUser.Picture = ImageToByteArray(PictureEdit1.Image)
        '        End If
        '        edited = _service.Update(_newUser)
        '    Case FormType.ChangePassword
        '        edited = _service.ChangePassword(_newUser)
        'End Select
        'If edited Then
        '    InformationMsg("User update successfully")
        '    Me.Close()
        'Else
        '    ErrorMsg(_service.TrnMessage)
        'End If
    End Sub

    Private Sub btnSave_ItemClick(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnSave.ItemClick
        If validateUser() Then
            Select Case _formType
                Case FormType.NewUser
                    AddNewUser()
                Case FormType.EditUser, FormType.ChangePassword
                    AddNewUser()
            End Select
        End If


    End Sub

    Private Sub btnCancel_ItemClick(sender As System.Object, e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnCancel.ItemClick
        If MessageBox.Show("Are you sure to close this function?", "Confirm Close", MessageBoxButtons.YesNo, MessageBoxIcon.Question) Then
            Me.Close()
        End If
    End Sub

    Private Function ImageToByteArray(imageIn As Image) As Byte()
        If imageIn.Height > 300 Or imageIn.Width > 300 Then
            imageIn = AppUtility.ImageUtility.ResizeImage(imageIn, New Size(300, 300))
        End If
        Return AppUtility.ImageUtility.ImageToByteArray(imageIn)
    End Function

    Private Sub PictureEdit1_ParseEditValue(sender As Object, e As DevExpress.XtraEditors.Controls.ConvertEditValueEventArgs)
        If e.Value Is GetType(Bitmap) Then
            e.Value = ImageToByteArray(CType(e.Value, Image))
            e.Handled = True
        End If
    End Sub
    Public Sub BindRoles()

    End Sub
    Private Sub frmUsersNew_Load(sender As Object, e As EventArgs) Handles Me.Load
        InitialiseFormTypeView()
        With DepartmentTextEdit.Properties.Items
            .Clear()
            .Add("Admin")
            .Add("Buyer")
            .Add("Originator")
            .Add("Approvar1")
            .Add("Approvar2")
            '.Add(Departments.Admin)
            '.Add(Departments.Conversion)
            '.Add(Departments.Cutting)
            '.Add(Departments.Drilling)
            '.Add(Departments.FinalMachine)
            '.Add(Departments.Finance)
            '.Add(Departments.Forging)
            '.Add(Departments.HeatTreatment)
            '.Add(Departments.PreMachine)
            '.Add(Departments.QC)
            '.Add(Departments.Sales)
            '.Add(Departments.SalesAdmin)
        End With
        '  UserBindingSource.DataSource = _newUser
        '_service = New BLL.Users(_username, _AppDb)
    End Sub

End Class
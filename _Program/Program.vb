Imports System.IO
Imports ExcelDataReader


Friend Class Program
    <STAThread()>
    Public Shared Sub Main(Optional ByVal args As String() = Nothing)

        'Dim b As New BLL.Navision.WebService(Entity.Navision.TransactionType.CustomerQuery, "ADMIN")
        'b.TestNewNavisionViews()
        'Dim f As New frmWebBrowser
        'f.ShowDialog()
        Dim ci As System.Globalization.CultureInfo = New System.Globalization.CultureInfo("en-US")
        System.Threading.Thread.CurrentThread.CurrentCulture = ci
        'If Test() Then
        DevExpress.UserSkins.BonusSkins.Register()
        DevExpress.Skins.SkinManager.EnableFormSkins()

        detectScreenResolution()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)
        'If Not ProcessLogin() Then Return


        RunMainApplication()
        'End If
    End Sub


    Private Shared Function ProcessLogin() As Boolean

        Using f As New frmLogin
            Return (f.ShowDialog() = DialogResult.OK)
        End Using
    End Function
    Private Shared Sub RunMainApplication()
        Application.Run(New frmRemainder)
    End Sub
    Private Shared Sub detectScreenResolution()
        Dim WA = My.Computer.Screen.WorkingArea
        Dim BNDS = My.Computer.Screen.Bounds
        Dim Cinfo = My.Computer.Info

    End Sub

    Private Shared Function Test() As Boolean
        'Dim bll As New BLL.Mail()
        'bll.OpenEmail()
        ' Dim f As New frmMailCompose("", $"The email and attachments are read as requested.{Environment.NewLine}Regards", "")
        ' f.ShowDialog()

        Return False
    End Function
End Class

Imports AppUtility.UI.Notification
Imports DevExpress.XtraEditors




Imports System.Threading
Imports unirest_net.http
Imports System.Web.UI

Public Class frmWebBrowser
    Private _office365user As String
    Private _office365password As String

    Public Sub New()
        InitializeComponent()
        _office365user = "insimbi@frankwenforge.co.za"
        _office365password = "Lifeisgood@25"

    End Sub

    Private Sub WebBrowser1_DocumentCompleted(sender As Object, e As WebBrowserDocumentCompletedEventArgs) Handles WebBrowser1.DocumentCompleted

    End Sub

    Private Sub WebBrowserForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        WebBrowser1.Navigate("https://login.microsoftonline.com/")
        txtusername.Text = _office365user
        txtpassword.Text = _office365password

    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        LoginUni()
    End Sub

    Protected Sub LoginUni()
        Dim result As Boolean = False
        Dim response As HttpResponse(Of String) = Unirest.[get]("https://outlook.office365.com/api/v1.0/me/").basicAuth(_office365user, _office365password).asJson(Of String)()
        If response.Code = 200 Then result = True

        'If result Then
        '    ScriptManager.RegisterClientScriptBlock(Me, Me.[GetType](), "alertMessage", "alert('User validated successfully')", True)
        'Else
        '    ScriptManager.RegisterClientScriptBlock(Me, Me.[GetType](), "alertMessage", "alert('Email/Password is wrong')", True)
        'End If
    End Sub

    Private Sub RunBrowser()
        Dim url As String = "https://outlook.office.com/mail/deeplink/compose"
        Process.Start(url)
    End Sub

    Private Sub Login()
        If Not String.IsNullOrWhiteSpace(_office365user) Then
            If WebBrowser1.Document.Title.Contains("Office") Then
                GoTo line1
            End If
            Dim elecoll As HtmlElementCollection = WebBrowser1.Document.GetElementsByTagName("input")
            For Each element As HtmlElement In elecoll
                If element.Name = "loginfmt" Then
                    element.InvokeMember("click")
                    element.InnerText = _office365user
                    Thread.Sleep(1500)
                End If
                If element.GetAttribute("type").Equals("submit") And element.GetAttribute("value").Equals("Next") Then
                    element.Focus()
                    element.InvokeMember("click")
                    'SendKeys.Send("{ENTER}")
                    Application.DoEvents()
                    Thread.Sleep(1000)
                    Application.DoEvents()
                    Thread.Sleep(2000)
                    Application.DoEvents()
                    Thread.Sleep(1000)
                    Exit For
                End If
            Next
            Application.DoEvents()
            Thread.Sleep(1000)
            Application.DoEvents()
            Thread.Sleep(1000)
            Dim elecoll2 As HtmlElementCollection = WebBrowser1.Document.GetElementsByTagName("input")
            For Each element1 As HtmlElement In elecoll2
                If element1.GetAttribute("type").Equals("password") Then
                    element1.Focus()
                    element1.InnerText = ""
                    element1.InnerText = _office365password
                    Thread.Sleep(1500)
                End If
                If element1.GetAttribute("type").Contains("submit") Then
                    element1.Focus()
                    element1.InvokeMember("click")
                    element1.InvokeMember("click")
                    ' SendKeys.Send("{ENTER}")
                    Application.DoEvents()
                    Thread.Sleep(1500)

                    Exit For
                End If
            Next
            Dim pop1 As HtmlElementCollection = WebBrowser1.Document.GetElementsByTagName("div")
            For Each pop1ele As HtmlElement In pop1
                If pop1ele.InnerText IsNot Nothing Then
                    If pop1ele.InnerText.Contains("Stay signed in?") Then
                        Dim inputyes As HtmlElementCollection = WebBrowser1.Document.GetElementsByTagName("input")
                        For Each inputele As HtmlElement In inputyes
                            If inputele.GetAttribute("value").Equals("No") Then
                                inputele.InvokeMember("Click")
                                inputele.InvokeMember("Click")
                                Application.DoEvents()
                                Application.DoEvents()
                                GoTo line1
                            End If
                        Next
                    End If
                End If
            Next

line1:
            Application.DoEvents()
            Thread.Sleep(2000)
            If WebBrowser1.Document.Title.Contains("Office") Then
                Dim uploadbtn As HtmlElementCollection = WebBrowser1.Document.GetElementsByTagName("button")
                For Each btn As HtmlElement In uploadbtn
                    If btn.Id = "upload-button" And btn.GetAttribute("title").Equals("Upload and open…") Then
                        btn.InvokeMember("Click")
                        Application.DoEvents()
                        Thread.Sleep(1000)
                        Exit For
                    End If
                Next
            Else
                GoTo line1
                Thread.Sleep(1500)
            End If
        End If
    End Sub
End Class
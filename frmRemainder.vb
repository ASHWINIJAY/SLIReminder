Imports System.IO
Imports System.Net
Imports System.Net.Mail
Imports System.Reflection
'Imports AppUtility.UI
Imports DevExpress.XtraPrinting

Public Class frmRemainder
    Private Sub frmRemainder_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim d As New PSLIDAL.Update
        Dim _reqRemainder = d.FillReminder().Distinct()
        Dim _reqDetail = d.FillReqDetail().ToList()
        For Each item In _reqRemainder
            Dim reqList = _reqDetail.Where(Function(c) c.WebLink = item.WebLink).ToList()

            If reqList IsNot Nothing And reqList.Count > 0 Then
                If reqList.Any(Function(c) c.ReqnStatus = 30 And c.Approved = False And c.Archive Is Nothing) Then 'Not Appoved1
                    Dim reqItem = reqList.Where(Function(c) c.ReqnStatus = 30 And c.Approved = False And c.Archive Is Nothing).ToList
                    Dim Subject = "REMINDER  Job  " & reqItem(0).JobNo & " Requisition  " & reqItem(0).Requisition & " Requires Further Action"
                    Dim content = ""
                    content = "<p><a href='http://SMART-PAS01:81/approve.aspx?id=" & reqItem(0).WebLink & "'> <i style='color:red'><u>Click here</u></i> </a> to approve/decline</p>"
                    System.Threading.Thread.Sleep(3000)
                    sendmail(item.Email, Subject, item.FirstName, reqItem, content, 0)
                End If
                If reqList.Any(Function(c) c.ReqnStatus = 30 And c.Approved = True And c.Archive Is Nothing) Then 'Not Routed to Samantha
                    Dim reqItem = reqList.Where(Function(c) c.ReqnStatus = 30 And c.Approved = True And c.Archive Is Nothing).ToList

                    Dim Subject = "REMINDER  Job  " & reqItem(0).JobNo & " Requisition  " & reqItem(0).Requisition & " Requires Further Action"
                    Dim content = "<p><a href='http://SMART-PAS01:81/approve.aspx?id=" & reqItem(0).WebLink & "'> <i style='color:red'><u>Click here</u></i> </a> to route</p>"
                    System.Threading.Thread.Sleep(3000)
                    sendmail(item.Email, Subject, item.FirstName, reqItem, content, 1)
                End If

                If reqList.Any(Function(c) c.ReqnStatus = 31 And c.Approved2 Is Nothing And c.Archive Is Nothing) Then 'Not Appoved1
                    Dim reqItem = reqList.Where(Function(c) c.ReqnStatus = 31 And c.Approved2 Is Nothing And c.Archive Is Nothing).ToList
                    Dim Subject = "REMINDER  Job  " & reqItem(0).JobNo & " Requisition  " & reqItem(0).Requisition & " Requires Further Action"

                    Dim content = "<p><a href='http://SMART-PAS01:81/approve.aspx?id=" & reqItem(0).WebLink & "'> <i style='color:red'><u>Click here</u></i> </a> to approve/decline</p>"
                    System.Threading.Thread.Sleep(3000)
                    sendmail(item.Email, Subject, item.FirstName, reqItem, content, 0)
                End If
                If reqList.Any(Function(c) c.ReqnStatus = 25 And c.Approved2 IsNot Nothing And c.Approved2 = True And c.Archive Is Nothing) Then 'Not Routed to Samantha
                    Dim reqItem = reqList.Where(Function(c) c.ReqnStatus = 25 And c.Approved2 IsNot Nothing And c.Approved2 = True And c.Archive Is Nothing).ToList
                    Dim Subject = "REMINDER  Job  " & reqItem(0).JobNo & " Requisition  " & reqItem(0).Requisition & " Requires Further Action"

                    Dim content = "<p><a href='http://SMART-PAS01:81/approve.aspx?id=" & reqItem(0).WebLink & "'> <i style='color:red'><u>Click here</u></i> </a> to route</p>"
                    System.Threading.Thread.Sleep(3000)
                    sendmail(item.Email, Subject, item.FirstName, reqItem, content, 1)
                End If
                'Dim content = "<p><a href='http://41.87.206.94/SLIWeb/approve.aspx?id=" & reqList(0).WebLink & "'> <i style='color:red'><u>Click here</u></i> </a> to approve/decline</p>"

            End If




        Next

        Me.Close()
    End Sub
    Private Sub sendmail(tomail As String, subject As String, toUser As String, selList As List(Of ReqDetail), content As String, routed As Int16)
        Dim xlsxExportFile = ""
        Try

            ' Notification.ShowWaitForm(Me, "Sending Mail")
            '  tomail = "aswini@codex-it.co.za"
            Dim path1 = Path.GetDirectoryName(Assembly.GetEntryAssembly().Location)

            If selList IsNot Nothing Then

                Dim rpt = New rptRequisition(selList, False)
                rpt.CreateDocument()
                Dim xlsxExportOptions = New PdfExportOptions()

                xlsxExportFile = path1 + "\" + "Job  " & selList(0).JobNo & " Requisition  " & selList(0).Requisition & ".pdf"



                rpt.ExportToPdf(xlsxExportFile, xlsxExportOptions)


            End If

            ' Notification.ShowWaitForm(Me, "Sending Mail")
            Dim message As New MailMessage()
            Dim smtp As New SmtpClient()

            message.From = New MailAddress("scanner@sligroup.co.za")
            message.To.Add(New MailAddress(tomail))
            'message.To.Add(New MailAddress("greg@codex-it.co.za"))
            'message.To.Add(New MailAddress("accounts@aussietraveller.com.au"))
            'message.CC.Add(New MailAddress("gordon.curley@aussietraveller.com.au"))
            'message.CC.Add(New MailAddress("Sue.Oughton@aussietraveller.com.au"))
            message.Subject = subject
            Dim body = "<b>Hello! " & toUser & " </b>, <br/> <br/>"
            body += "Below action is required by you. <br/>"


            body += "<br/>"
            If content.Length > 1 Then
                body += content

            End If
            body += "<br/>"
            body += "<br/>"

            Dim ApprovedStatus = "No"
            Dim RoutedStatus = "No"
            If routed = 1 Then
                ApprovedStatus = "Yes"
            End If
            body += "<table style='width:300px;align:center;color:#038a64;border: 1px solid black;border-collapse: collapse;'><th style='border: 1px solid black;border-collapse: collapse;'>Job No</th><th style='border: 1px solid black;border-collapse: collapse;'>Req No</th><th style='border: 1px solid black;border-collapse: collapse;'>Reqn Line</th><th style='border: 1px solid black;border-collapse: collapse;'>Approved</th><th style='border: 1px solid black;border-collapse: collapse;'>Routed</th>"
            For i = 0 To selList.Count - 1

                body += "<tr style='border: 1px solid black;border-collapse: collapse;'><td style='border: 1px solid black;border-collapse: collapse;'>" & selList(i).JobNo & "</td><td style='border: 1px solid black;border-collapse: collapse;'>" & selList(i).Requisition & "</td><td style='border: 1px solid black;border-collapse: collapse;'>" & selList(i).Line & "</td><td style='border: 1px solid black;border-collapse: collapse;'>" & ApprovedStatus & "</td><td style='border: 1px solid black;border-collapse: collapse;'>" & RoutedStatus & "</td></tr>"
                If selList(i).QuoteDocument IsNot Nothing Then
                    Dim memoryStream = New MemoryStream(selList(i).QuoteDocument)
                    Dim fileName As String = "OriginatorQuote_Req#" & selList(i).Requisition & "_Line#" & selList(i).Line & ".pdf"
                    Dim attach1 = New Attachment(memoryStream, fileName)
                    message.Attachments.Add(attach1)



                End If
                If selList(i).BuyerDocument IsNot Nothing Then
                    Dim memoryStream = New MemoryStream(selList(i).BuyerDocument)
                    Dim fileName As String = "BuyersQuote_Req#" & selList(i).Requisition & "_Line#" & selList(i).Line & ".pdf"
                    Dim attach1 = New Attachment(memoryStream, fileName)
                    message.Attachments.Add(attach1)



                End If
                If selList(i).PoDocument IsNot Nothing Then
                    Dim memoryStream = New MemoryStream(selList(i).PoDocument)
                    Dim fileName As String = "PO_Req#" & selList(i).Requisition & "_Line#" & selList(i).Line & ".pdf"
                    Dim attach1 = New Attachment(memoryStream, fileName)
                    message.Attachments.Add(attach1)



                End If


            Next
            body += "</table> <br/>"

            body += "<br><br><b> Thanks & Regards,</b> <br>SLI Team."
            message.Body = body
            message.IsBodyHtml = True
            ServicePointManager.SecurityProtocol = SecurityProtocolType.Ssl3 Or SecurityProtocolType.Tls12 Or SecurityProtocolType.Tls11 Or SecurityProtocolType.Tls
            Dim attach = New Attachment(xlsxExportFile)
            message.Attachments.Add(attach)

            smtp.Port = 587
            smtp.Host = "smtp.office365.com"
            smtp.EnableSsl = True
            smtp.UseDefaultCredentials = False
            smtp.Credentials = New NetworkCredential("scanner@sligroup.co.za", "Sm@rtS3c9r1ty")
            smtp.DeliveryMethod = SmtpDeliveryMethod.Network

            smtp.Send(message)
            attach.Dispose()
            AppUtility.UI.Notification.CloseWaitForm()
        Catch ex As Exception
            'Notification.CloseWaitForm()
            'Notification.ErrorMsg(ex.Message)
        Finally
            If (File.Exists(xlsxExportFile)) Then
                File.Delete(xlsxExportFile)
            End If
            ' Notification.CloseWaitForm()
        End Try
    End Sub

End Class
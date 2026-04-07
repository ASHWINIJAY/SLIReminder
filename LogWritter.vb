Imports System.IO
Imports System.Reflection

Module LogWritter
    Private m_exePath As String = String.Empty

    Sub LogWrite(ByVal logMessage As String)
        m_exePath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)
        If Not File.Exists(m_exePath & "\" & "log.txt") Then File.Create(m_exePath & "\" & "log.txt")

        Try

            Using w As StreamWriter = File.AppendText(m_exePath & "\" & "log.txt")
                AppendLog(logMessage, w)
            End Using

        Catch ex As Exception
            Console.WriteLine(ex.Message)
        End Try
    End Sub

    Private Sub AppendLog(ByVal logMessage As String, ByVal txtWriter As TextWriter)
        Try
            txtWriter.Write(vbCrLf & "Log Entry : ")
            txtWriter.WriteLine("{0} {1}", DateTime.Now.ToLongTimeString(), DateTime.Now.ToLongDateString())
            txtWriter.WriteLine("{0}", logMessage)
            txtWriter.WriteLine("-------------------------------")
        Catch ex As Exception
        End Try
    End Sub

End Module

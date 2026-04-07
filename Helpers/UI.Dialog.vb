Imports DevExpress.XtraEditors


Partial Public Class UI
    Public Class Dialog

        Public Shared Function GetNoteString(note As String) As String
            ' Return $"{Trim(UCase(note))}{Environment.NewLine}BY {_username} ON {Date.Now}"
        End Function

        Public Shared Function GetFile(Optional ByVal initialDirectory As String = Nothing) As String
            Using ofd As New OpenFileDialog
                ofd.Multiselect = False
                If Not String.IsNullOrWhiteSpace(initialDirectory) Then ofd.InitialDirectory = initialDirectory
                If ofd.ShowDialog <> DialogResult.OK Then Return Nothing
                Return ofd.FileName
            End Using
        End Function


        'Public Shared Function GetFiles(initialDirectory As String, filetype As FileExtentionType,
        '                                Optional ByVal filenametouse As String = Nothing) As List(Of String)
        '    Dim filepaths As New List(Of String)
        '    Using ofd As New OpenFileDialog
        '        ofd.Multiselect = True
        '        If initialDirectory IsNot Nothing Then
        '            ofd.InitialDirectory = initialDirectory
        '        End If
        '        Dim filter As String = GetFilterByFileExtentionType(filetype)
        '        If filter IsNot Nothing Then
        '            ofd.Filter = filter
        '        End If
        '        If filenametoUSE [InsimbiSyspro]sNot Nothing Then
        '            ofd.FileName = filenametouse
        '        End If
        '        If ofd.ShowDialog = DialogResult.OK Then
        '            filepaths = ofd.FileNames.ToList
        '        End If
        '    End Using
        '    Select Case filetype
        '        Case FileExtentionType.DRAWING, FileExtentionType.PDF
        '            For Each filepath In filepaths
        '                filepath = UCase(filepath)
        '                filepath = filepath.Replace("'", "`")
        '            Next
        '    End Select
        '    Return filepaths
        'End Function
        'Public Shared Function GetFileLocation(initialDirectory As String, filetype As FileExtentionType,
        '                                        Optional ByVal filenametouse As String = Nothing) As String
        '    Dim filepath As String = Nothing
        '    Using ofd As New OpenFileDialog
        '        ofd.Filter = GetFilterByFileExtentionType(filetype)
        '        If initialDirectory IsNot Nothing Then ofd.InitialDirectory = initialDirectory
        '        If filenametoUSE [InsimbiSyspro]sNot Nothing Then ofd.FileName = filenametouse
        '        If ofd.ShowDialog = DialogResult.OK Then filepath = ofd.FileName
        '    End Using
        '    Select Case filetype
        '        Case FileExtentionType.DRAWING, FileExtentionType.PDF
        '            filepath = UCase(filepath)
        '            filepath = filepath.Replace("'", "`")
        '    End Select
        '    Return filepath
        'End Function
        'Private Shared Function GetFilterByFileExtentionType(extType As FileExtentionType) As String
        '    Dim filter As String = Nothing
        '    Select Case extType
        '        Case FileExtentionType.EXCEL
        '            filter = "Excel Files|*.xls;*.xlsx|" &
        '                     "All files (*.*)|*.*"
        '        Case FileExtentionType.MCL
        '            filter = "MCL files (*.mcl)|*.mcl|*.cmcl|" &
        '                     "All files (*.*)|*.*"
        '        Case FileExtentionType.PDF
        '            filter = "PDF Files (*.pdf)|*.pdf|" &
        '                     "All files (*.*)|*.*"
        '        Case FileExtentionType.DRAWING
        '            filter = "Drawing Exchange File (*.dxf)|*.dxf|" &
        '                     "Geometry Files (*.geo)|*.geo|" &
        '                     "All files (*.*)|*.*"
        '        Case FileExtentionType.DXF
        '            filter = "Drawing Exchange File (*.dxf)|*.dxf|" &
        '                     "All files (*.*)|*.*"
        '        Case FileExtentionType.GEO
        '            filter = "Geometry Files (*.geo)|*.geo|" &
        '                     "All files (*.*)|*.*"
        '        Case Else
        '            filter = "All files (*.*)|*.*"
        '    End Select
        '    Return filter
        'End Function


        Public Shared Function GetInputInteger(prompt As String,
                                               Optional ByVal title As String = "Input",
                                               Optional ByVal defaultValue As Integer? = Nothing) As Integer?
getInput:
            Dim val As String
            If defaultValue Is Nothing Then
                val = GetInputString(prompt, title)
            Else
                val = GetInputString(prompt, title, defaultValue.Value.ToString)
            End If
            If val Is Nothing Then Return Nothing
            Dim i As Integer
            If Not Integer.TryParse(val, i) Then
                AppUtility.UI.Notification.WarningMsg("The value entered is not a valid integer number.  Please try again")
                GoTo getInput
            End If
            Return i
        End Function

        Public Shared Function GetInputDecimal(prompt As String,
                                               Optional ByVal title As String = "Input") As Decimal?
getInput:
            Dim val = GetInputString(prompt, title)
            If val Is Nothing Then Return Nothing
            Dim i As Decimal
            If Not Decimal.TryParse(val, i) Then
                AppUtility.UI.Notification.WarningMsg("The value entered is not a valid decimal number.  Please try again")
                GoTo getInput
            End If
            Return i
        End Function

        Public Shared Function GetInputString(prompt As String,
                                              Optional ByVal title As String = "Input",
                                              Optional ByVal defaultValue As String = " ") As String
getInput:
            Dim input = XtraInputBox.Show(prompt, title, " ")
            Select Case input
                Case ""
                    'user cancelled 
                    Return Nothing
                Case Else
                    If String.IsNullOrWhiteSpace(input) Then
                        AppUtility.UI.Notification.WarningMsg("The value entered cannot be blank.  Please try again.")
                        GoTo getInput
                    End If
                    Return Trim(input)
            End Select
        End Function

        Public Shared Function GetInputNote() As String
            Dim note As String = Nothing
            Using f As New frmNotes
                f.ShowDialog()
                note = f.Note
            End Using
            Return note
        End Function

        'Public Shared Function GetInventoryItem(materialType As String) As Product
        '    If String.IsNullOrWhiteSpace(materialType) Then
        '        AppUtility.UI.Notification.ErrorMsg("Please select a material type for the part before attempting to link Raw Material")
        '        Return Nothing
        '    End If
        '    Dim product As Product
        '    Using d As New frmInventoryOnHand(materialType)
        '        d.ShowDialog()
        '        product = d.SelectedProduct
        '    End Using
        '    Return product
        'End Function

    End Class
End Class
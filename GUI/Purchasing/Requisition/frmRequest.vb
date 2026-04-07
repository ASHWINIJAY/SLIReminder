Imports AppUtility.UI
Imports DevExpress.XtraGrid.Views.Grid
Imports DevExpress.XtraEditors
Imports DevExpress.XtraEditors.Controls
Imports DevExpress.XtraGrid.Views.Base
Imports DevExpress.XtraBars
Imports DevExpress.Utils
Imports DevExpress.XtraEditors.ViewInfo
Imports DevExpress.Utils.Drawing
Imports System.Configuration
Imports System.Data.Odbc
Imports SLI.DTO
Imports System.Reflection
Imports System.Globalization
Imports System.IO

Public Class frmRequest
    ' Private _service As BLL.Requisitions.Maintain
    '  Private _requestType As RequestType
    Private _requisition As Integer = -1
    Private _reqDate As String
    Private _accType As String
    Private _note As String
    Private _LineType As String
    Private _errMsg As String
    Private _requisitionMaster As ReqMaster
    Private Property _reqDetails As List(Of ReqDetail)
    Private _RETURNREQ As Integer = -1
    Private _formType As FormType
    Private _editRequisition As Boolean
    Private TrnMessage As String
    ' Private _Departments As List(Of AdmDepartment)
    Private _supplierCode As String
    Private _suppliername As String
    ' Private _UserWarehouseAccess As AdmInvWarehouseAccess
    Private _selectedReqline As ReqDetail

    Public Enum FormType
        Requisition
        Requirement
    End Enum

    Private _reqNumberCreated As Integer = -1
    Public ReadOnly Property reqNumber As Integer
        Get
            Return _reqNumberCreated
        End Get
    End Property

    Public Sub New()

        ' This call is required by the designer.
        InitializeComponent()


    End Sub

    Public Sub New(items As List(Of ReqDetail))

        ' This call is required by the designer.
        InitializeComponent()

        ' Add any initialization after the InitializeComponent() call.
        _reqDetails = items
        _editRequisition = True

    End Sub

    Private Sub InitialiseGrid()
        'Me.colLine.VisibleIndex = 0
        'Me.colType.VisibleIndex = 1

        colStockCode.Visible = True

        Me.colGrade.Visible = False
        Me.colGauge.Visible = False
        Me.colFinish.Visible = False
        Me.colLength.Visible = False
        Me.colWidth.Visible = False
        Me.colDescription.Visible = True
        'Me.colDescription.VisibleIndex = 2
        'Me.colQty.VisibleIndex = 3
        'Me.colDepartment.VisibleIndex = 4
        'Me.colReqnReason.VisibleIndex = 5
        'Me.colNotes.VisibleIndex = 6
        'Me.colSysproProductClass.VisibleIndex = 7
        'Me.colSysproLedgerCode.VisibleIndex = 8
        'Me.colServicesOnly.Visible = False
        'Me.AcceptButton = DirectCast(btnSaveExit, IButtonControl)

    End Sub

    Private Sub InitOrderUomCombo()
        repOrderUom.Items.Clear()
        repOrderUom.Items.Add("EA")
        repOrderUom.Items.Add("KG")
        repOrderUom.Items.Add("LT")
        repOrderUom.Items.Add("M")
    End Sub

    Private Sub InitCostMethod()
        repCostMethod.Items.Clear()
        'repCostMethod.Items.Add(CostingMethod.Manual.ToString)
        'repCostMethod.Items.Add(CostingMethod.CurrentCost.ToString)
        'repCostMethod.Items.Add(CostingMethod.LastCost.ToString)
        'repCostMethod.Items.Add(CostingMethod.ListPrice.ToString)
        'repCostMethod.Items.Add(CostingMethod.LastPricePaid.ToString)
        'repCostMethod.Items.Add(CostingMethod.SupplierPrice.ToString)
        'repCostMethod.Items.Add(CostingMethod.ForeignPrice.ToString)
    End Sub

    'Private Sub InitDepartments()
    '    Dim b As New Bll_Query(_SysproCompany, _AppDb)
    '    _Departments = b.FillDepartments()

    '    repDepartmentLkp.DataSource = _Departments
    '    repDepartmentLkp.ValueMember = "DepartmentShortName"
    '    repDepartmentLkp.DisplayMember = "DepartmentShortName"
    '    repDepartmentLkp.NullText = ""
    '    repDepartmentLkp.Columns.Add(New LookUpColumnInfo("DepartmentShortName"))
    '    repDepartmentLkp.Columns.Add(New LookUpColumnInfo("DepartmentName"))
    '    repDepartmentLkp.SearchMode = SearchMode.AutoComplete
    '    repDepartmentLkp.BestFitMode = BestFitMode.BestFitResizePopup
    'End Sub

    Private Sub InitAccountTypes()
        repAccountType.Items.Add("ASSET")
        repAccountType.Items.Add("EXPENSE")
        repAccountType.Items.Add("LIABILITY")
    End Sub

    'Private Sub FillWarehouseAccess()
    '    Dim b As New Bll_Query(_SysproCompany, _AppDb)
    '    _UserWarehouseAccess = b.FillWarehouseAccess(_username)
    'End Sub

    '#Region "SUB ROUTINES AND FUNCTIONS"

    Private Sub ShowLabel(ByVal requisition As String, ByVal reqDate As String, ByVal userName As String, ByVal jobNo As String)
        Me.lblRequisition.Caption = requisition
        Me.lblReqDate.Caption = reqDate
        Me.lblUsername.Caption = userName
        lblJob.Caption = jobNo
    End Sub

    '    Private Sub FillDepartments()
    '        repDepartment.Items.Clear()
    '        Dim b As New Bll_Query(_SysproCompany, _AppDb)
    '        Dim found = b.FillDepartments()
    '        For Each dep In found
    '            repDepartment.Items.Add(dep.DepartmentName)
    '        Next
    '    End Sub

    Private Function CreateRequisitionMaster() As Boolean
        _requisitionMaster = New ReqMaster
        With _requisitionMaster
            .Originator = _username
            .ReqnRaisedDate = Date.Now.Date
            .ReqnStatus = 20
        End With
        If MasUpdate(_requisitionMaster) Then
            If AppUtility.UI.Notification.ConfirmMsg("Do you want to enter Job Number?") Then
                Using f As New frmJobNumber
                    f.ShowDialog()
                    _requisitionMaster.JobNo = f._Job
                    lblJob.Caption = f._Job
                End Using
            End If
            Return True
        Else
            _requisitionMaster = Nothing
            Return False
        End If
    End Function
    Public Function ConvertToDataTable(Of T)(ByVal list As IList(Of T)) As DataTable
        Dim table As New DataTable()
        Dim fields() As FieldInfo = GetType(T).GetFields()
        For Each field As FieldInfo In fields
            table.Columns.Add(field.Name, field.FieldType)
        Next
        For Each item As T In list
            Dim row As DataRow = table.NewRow()
            For Each field As FieldInfo In fields
                row(field.Name) = field.GetValue(item)
            Next
            table.Rows.Add(row)
        Next
        Return table
    End Function
    Public Function SaveMaster()
        Dim d As New PSLIDAL.Update

        Dim ReqMas = d.FillReqmaster().LastOrDefault()
        If ReqMas IsNot Nothing Then
            _requisitionMaster.Requisition = ReqMas.Requisition + 1

        End If

        d.Update(_requisitionMaster)
        Return d.SaveChanges

        'Dim Str As String = "Driver={Pervasive ODBC Engine Interface}; ServerName=localhost;DBQ=CODEXREQ;"
        'Dim con As New OdbcConnection(Str)
        'Dim insStr As String = "Insert into ReqMaster (Requisition,JobNo,Originator,ReqnRaisedDate,ReqnStatus,ReqnValue,Supplier,ReqnReadyDate,Note,CreationDateTime,CreationUser,LastUpdateUser,LastUpdateDateTime,FolderPath)  Values('" + _requisitionMaster.Requisition.ToString() + "', '" + _requisitionMaster.JobNo.ToString() + "','" + _requisitionMaster.Originator + "', '" + _requisitionMaster.ReqnRaisedDate.ToString("yyyy-MM-dd") + "', " & _requisitionMaster.ReqnStatus & ", " & _requisitionMaster.ReqnValue & ",'" + _requisitionMaster.Supplier + "','" + _requisitionMaster.ReqnReadyDate.ToString("yyyy-MM-dd") + "','" + _requisitionMaster.Note + "','" + _requisitionMaster.CreationDateTime.ToString("yyyy-MM-dd") + "','" + _requisitionMaster.CreationUser + "','" + _requisitionMaster.LastUpdateUser + "','" + _requisitionMaster.LastUpdateDateTime.ToString("yyyy-MM-dd") + "','" + _requisitionMaster.FolderPath + "') "
        'LogWritter.LogWrite(insStr)
        'Dim myAccessCommand As New OdbcCommand(insStr, con)
        'Dim myDataAdapter As New OdbcDataAdapter(myAccessCommand)

        'con.Open()
        'myAccessCommand.ExecuteNonQuery()
        '' LogWritter.LogWrite("Reached Line Number 207")
        'con.Close()

    End Function
    Public Function MasUpdate(_reqMaster As ReqMaster)

        'Try
        ' LogWritter.LogWrite("Reached Line Number 184")
        'Dim Str As String = ConfigurationManager.ConnectionStrings("psqlCon").ConnectionString

        If (_reqMaster.Requisition = 0) Then
            Dim d As New PSLIDAL.Update

            Dim ReqMas = d.FillReqmaster().LastOrDefault()
            If ReqMas IsNot Nothing Then
                _reqMaster.Requisition = ReqMas.Requisition + 1
            Else
                _reqMaster.Requisition = _reqMaster.Requisition + 1
            End If
            _requisitionMaster = _reqMaster


        Else


            'Dim con As New OdbcConnection(Str)
            'Dim upStr As String = "Update  ReqMaster set ReqnValue='" + _reqMaster.ReqnValue + "',Supplier='" + _reqMaster.Supplier + "',Note='" + _reqMaster.Note + "',LastUpdateUser='" + _reqMaster.LastUpdateUser + "',LastUpdateDateTime='" + _reqMaster.LastUpdateDateTime.ToString("yyyy-MM-dd") + "',FolderPath='" + _reqMaster.FolderPath + "' where Requisition='" + _reqMaster.Requisition + "' and JobNo='" + _reqMaster.JobNo + "' "
            'LogWritter.LogWrite(upStr)
            'Dim myAccessCommand As New OdbcCommand(upStr, con)
            'Dim myDataAdapter As New OdbcDataAdapter(myAccessCommand)

            'con.Open()
            'myAccessCommand.ExecuteNonQuery()
            'con.Close()
        End If

        Return True

        'Catch ex As Exception
        '    Console.WriteLine(ex.ToString())
        '    Return False
        'End Try
    End Function
    Public Function DetUpdate(obj As List(Of ReqDetail), reqMaster As ReqMaster)

        Dim d As New PSLIDAL.Update
        d.Update(obj, reqMaster)
        Return d.SaveChanges
        'Try
        'For Each item In obj
        '        Dim format As String = "yyyy/MM/dd"
        '        Dim mydate As String = DateTime.Now.ToString("yyyy/MM/dd")
        '    item.TotalPrice = item.UnitPrice * item.Qty
        '    'If item.DueDate = Nothing Then
        '    '    item.DueDate = item.Timestamp
        '    'End If
        '    'Dim mydate1 = item.DueDate.ToString.Split(" ")(0).Split("/")



        '    'Dim t As DateTime = DateTime.ParseExact(mydate.Split("/"c)(0).PadLeft(2, "0"c) & "/" & mydate.Split("/"c)(1).PadLeft(2, "0"c) & "/" & mydate.Split("/"c)(2), format, CultureInfo.InvariantCulture)

        '    Dim duedate1 = ""
        '    'Dim concatenatedDate As DateTime = DateTime.ParseExact(item.ReqnDate, format, c)
        '    ' Dim Str As String = ConfigurationManager.ConnectionStrings("psqlCon").ConnectionString
        '    Dim Str As String = "Driver={Pervasive ODBC Engine Interface}; ServerName=localhost;DBQ=CODEXREQ;"
        '        Dim con As New OdbcConnection(Str)
        '    Dim insStr As String = "Insert into ReqDetail (Requisition,Line,Originator,Supplier,SupplierName,Type,Description,StockCode,OrderUom,Qty,UnitPrice,TotalPrice,Approved,ApprovedBy,RouteTo,Buyer,ReqnStatus,Notes,ReqnDate,CreationDateTime,CreationUser,LastUpdateUser,LastUpdateDateTime,Authorised,AuthorisedBy,Routed,Decline,DeclineBy,Company,LinkFiles,Taxable,ReqnReason) Values(" & item.Requisition & "," & item.Line & ",'" & item.Originator & "', '" & item.Supplier & "', '" & item.SupplierName & "', '" & item.Type & "','" & item.Description & "','" & item.StockCode & "','" & item.OrderUom & "'," & item.Qty & "," & item.UnitPrice & "," & item.TotalPrice & "," & item.Approved & ",'" & item.ApprovedBy & "','" & item.RouteTo & "' ,'" & item.Buyer & "',24,'" & item.Notes & "','" & mydate & "','" & mydate & "','" & item.CreationUser & "','" & item.LastUpdateUser & "','" & duedate1 & "'," & item.Authorised & ",'" & item.AuthorisedBy & "' ," & item.Routed & "," & item.Decline & ",'" & item.DeclineBy & "','" & item.Company & "','" & item.LinkFiles & "'," & item.Taxable & ",'" & item.ReqnReason & "') "
        '    'Dim insStr As String = "Insert into ReqDetail (Requisition,Line,Originator,Supplier,SupplierName,Type,Description,StockCode,OrderUom,Qty) Values('" + Convert.ToDouble(item.Requisition.ToString()) + "' , '" + item.Line + "','" + item.Originator + "', '" + item.Supplier + "', '" + item.SupplierName + "', '" + item.Type + "','" + item.Description + "','" + item.StockCode + "','" + item.OrderUom + "','" + item.Qty + "')"
        '    insStr = insStr.Replace("/", "-")
        '        Dim myAccessCommand As New OdbcCommand(insStr, con)
        '        Dim myDataAdapter As New OdbcDataAdapter(myAccessCommand)
        '        con.Open()
        '        myAccessCommand.ExecuteNonQuery()
        '        con.Close()
        '    Next
        Return True
        'Catch ex As Exception
        '    Console.WriteLine(ex.ToString())
        '    Return False
        'End Try
    End Function
    Public Function FillReqdetail(_req As Integer)
        Try
            ' Dim Str As String = ConfigurationManager.ConnectionStrings("psqlCon1").ConnectionString
            Dim Str As String = "Driver={Pervasive ODBC Engine Interface}; ServerName=localhost;DBQ=CODEXREQ;"
            Dim ds As New DataSet
            Dim con As New OdbcConnection(Str)


            Dim myAccessCommand As New OdbcCommand("Select * from  ReqDetail", con)
            Dim myDataAdapter As New OdbcDataAdapter(myAccessCommand)

            con.Open()

            myDataAdapter.Fill(ds, "ReqDetail")
            con.Close()
            Return ds.Tables(0)
        Catch ex As Exception
            Console.WriteLine(ex.ToString())
            Return Nothing
        End Try
    End Function
    Public Function CheckDuplicate(_req As Integer)
        Try
            ' Dim Str As String = ConfigurationManager.ConnectionStrings("psqlCon1").ConnectionString
            Dim Str As String = "Driver={Pervasive ODBC Engine Interface}; ServerName=localhost;DBQ=CODEXREQ;"
            Dim ds As New DataSet
            Dim con As New OdbcConnection(Str)


            Dim myAccessCommand As New OdbcCommand("Select * from  ReqDetail where Requisition=" & _req, con)
            Dim myDataAdapter As New OdbcDataAdapter(myAccessCommand)

            con.Open()

            myDataAdapter.Fill(ds, "ReqDetail")
            If ds.Tables(0).Rows.Count > 0 Then
                AppUtility.UI.Notification.ErrorMsg("Requisition Number already exisits")
                Return True
                'myAccessCommand = New OdbcCommand("delete from  ReqDetail where Requisition=" & reqNumber, con)
                'myAccessCommand.ExecuteNonQuery()
                'myAccessCommand = New OdbcCommand("delete from  ReqMaster where Requisition=" & reqNumber, con)
                'myAccessCommand.ExecuteNonQuery()
            End If
            con.Close()
            Return False

        Catch ex As Exception
            Console.WriteLine(ex.ToString())
            Return Nothing
        End Try
    End Function
    Public Function FillReqMaster()
        Dim d As New PSLIDAL.Update
        Return d.FillReqmaster().LastOrDefault()
        ' Try
        'Dim Str As String = ConfigurationManager.ConnectionStrings("psqlCon1").ConnectionString
        'Dim Str As String = "Driver={Pervasive ODBC Engine Interface}; ServerName=localhost;DBQ=CODEXREQ;"
        'Dim ds As New DataSet
        'Dim con As New OdbcConnection(Str)


        'Dim myAccessCommand As New OdbcCommand("Select * from  ReqMaster order by Requisition desc", con)
        'Dim myDataAdapter As New OdbcDataAdapter(myAccessCommand)

        'con.Open()

        'myDataAdapter.Fill(ds, "ReqMaster")
        'con.Close()
        'Return ds.Tables(0)
        'Catch ex As Exception
        '    Console.WriteLine(ex.ToString())
        '    Return Nothing
        'End Try
    End Function
    Private Sub CreateNewRequest()
        ' Try
        _reqDetails = New List(Of ReqDetail)
        _reqDate = CType(Date.Now, Date)
        'create ReqMaster data object
        If CreateRequisitionMaster() Then
            'confirm that the requisition has been created
            If _requisitionMaster.Requisition > -1 Then
                'record the new req number 
                _requisition = _requisitionMaster.Requisition
                'if this requisition was created from the requirements form then store the requisition number for return    
                If _formType = FormType.Requirement Then _RETURNREQ = _requisitionMaster.Requisition
                'fill the requisition details 
                'Dim details = FillReqdetail(_requisition)
                'If details IsNot Nothing Then
                ShowLabel(_requisition.ToString, _reqDate, _username, _requisitionMaster.JobNo)
                Me.repGauge.Items.Clear()
                Me.repFinish.Items.Clear()
                ' Else
                'MessageBox.Show("There was a problem creating a this requisition.  Please Try again.", "Req Error",
                '                                   MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1)
                ''DeleteRequisition(_requisition)
                'Me.Close()
                ' End If
            Else
                'requisition not created
                ShowLabel("", "", "", "")
                MessageBox.Show("There was a problem creating a New requisition.  Please Try again.", "Req Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1)
                Me.Close()
            End If
        End If
        'Catch ex As Exception
        '    MsgBox(ex.Message, MsgBoxStyle.Critical, "Add New Request")
        'End Try
    End Sub

    '    Private Function CreateMaterialRequirementRequisitionNote(reqNo As Integer, soItems As List(Of ReqSalesOrderItem)) As String
    '        Dim note As New System.Text.StringBuilder
    '        note.AppendLine($"Req # : {reqNo}")
    '        note.Append("SO # : ")
    '        For Each s In soItems
    '            note.Append(s.SalesOrder)
    '        Next
    '        Return note.ToString
    '    End Function

    Private Function AddNewRequisitionDetailRow(ByVal type As String) As Boolean
        Try
            'identify next line number
            Dim lineNo As Integer = 1
            If _reqDetails IsNot Nothing Then
                If _reqDetails.Count > 0 Then
                    Dim maxLinenUmber = _reqDetails.Max(Function(c) c.Line)
                    lineNo = maxLinenUmber + 1
                End If
            End If

            Dim r = New ReqDetail()
            r.Line = lineNo
            r.Originator = _username
            r.Requisition = _requisition
            r.JobNo = _requisitionMaster.JobNo
            r.ReqnStatus = ReqDetailStatus.Open
            r.ReqnStatusDesc = "Created"
            r.Holder = _username
            r.ReqnDate = DateTime.Now
            If _editRequisition Then
                'Add supplier info if avaialable
                r.Supplier = _supplierCode
                r.SupplierName = _suppliername
            End If
            _reqDetails.Add(r)
            bsReqDetail.DataSource = _reqDetails
            GridView1.RefreshData()
            Return True

        Catch ex As Exception
            MsgBox(ex.Message, MsgBoxStyle.Critical, "AddNewRequisitionDetailRow")
            Return False
        End Try
    End Function

    Private Function SaveRequisition() As Boolean
        'GridView1.PostEditor()
        'GridView1.EndDataUpdate()
        'Me.bsReqDetail.EndEdit()
        If Not _editRequisition Then
            If _requisitionMaster IsNot Nothing Then
                If Not ValidateRequisition() Then
                    Dim details As List(Of ReqDetail) = DirectCast(bsReqDetail.DataSource, List(Of ReqDetail))
                    'If Not CheckDuplicate(details.FirstOrDefault().Requisition) Then
                    If SaveMaster() Then

                        If DetUpdate(details, _requisitionMaster) Then
                            AppUtility.UI.Notification.InformationMsg("Saved Successfully")
                            Return True
                        Else Return False
                        End If
                        ' MessageBox.Show("Saved Successfully")
                    End If
                    ' End If
                    _editRequisition = True
                Else
                    MessageBox.Show(_errMsg)
                End If
            End If
        Else
            If Not ValidateRequisition() Then
                Dim details As List(Of ReqDetail) = DirectCast(bsReqDetail.DataSource, List(Of ReqDetail))
                If DetUpdate(details, _requisitionMaster) Then
                    Return True
                End If
            Else
                MessageBox.Show(_errMsg)
            End If
        End If
        Return False
    End Function

    Private Function ValidateRequisition() As Boolean
        Dim errorsfound As Boolean
        For Each item In _reqDetails
            If String.IsNullOrWhiteSpace(item.StockCode) Then
                _errMsg = $"Stock code cannot be empty for {item.Type} item"
                errorsfound = True
            ElseIf String.IsNullOrWhiteSpace(item.OrderUom) Then
                _errMsg = $"Order Uom cannot be empty for {item.Type} item"
                errorsfound = True
            ElseIf item.Qty Is Nothing Then
                _errMsg = $"Quantity  cannot be empty for {item.Type} item"
                errorsfound = True
            ElseIf item.Qty = 0 Then
                _errMsg = $"Quantity  cannot be zero for {item.Type} item"
                errorsfound = True
                'ElseIf item.UnitPrice = 0 Then
                '    _errMsg = $"UnitPrice  cannot be zero for {item.Type} item"
                '    errorsfound = True

            ElseIf item.UnitPrice Is Nothing Then
                _errMsg = $"UnitPrice  cannot be empty for {item.Type} item"
                errorsfound = True
            ElseIf item.DueDate Is Nothing Then
                _errMsg = $"Duedate  cannot be empty for {item.Type} item"
                errorsfound = True

            Else

            End If
        Next
        Return errorsfound
    End Function

    '#End Region

    '#Region "BUTTON CLICKS"

    '    Private Sub btnAddLine_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnAddLine.ItemClick
    '        AddNew()
    '    End Sub

    Private Sub AddNew()
        If _reqDetails Is Nothing Then
            CreateNewRequest()
        End If
        Dim canAdd As Boolean = False
        If _requisition > -1 Then
            canAdd = True
        Else
            If MessageBox.Show("Do you wish to start a new requisition?", "New",
                               MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) _
                           = DialogResult.Yes Then
                CreateNewRequest()
                canAdd = True
            End If
        End If
        If Not canAdd Then Return

        AddNewRequisitionDetailRow("supply")
    End Sub


    Private Sub btnSave_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnSave.ItemClick
        If SaveRequisition() Then
        Else

        End If
    End Sub

    Private Sub btnNewRequest_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs)
        _reqDetails = New List(Of ReqDetail)
        LogWritter.LogWrite("Reached Line Number 476")
        CreateNewRequest()
    End Sub

    Private Sub btnConfirm_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnSaveExit.ItemClick
        SaveAndExit()
    End Sub

    Private Sub SaveAndExit()
        If Not _editRequisition Then
            If _requisitionMaster IsNot Nothing Then
                If Not ValidateRequisition() Then
                    _requisitionMaster.ReqnStatus = 21
                    If SaveRequisition() Then
                        _reqNumberCreated = _requisitionMaster.Requisition
                        Me.Close()
                    Else
                        Notification.ErrorMsg("There was an error saving this requisition")
                    End If
                Else
                    Notification.WarningMsg("Please check all data entered.", "Validation Warning")
                End If
            End If
        Else
            If _reqDetails.Count > 0 Then
                If Not ValidateRequisition() Then
                    If SaveRequisition() Then
                        Me.Close()
                    Else
                        Notification.ErrorMsg("There was an error saving this requisition")
                    End If
                Else
                    Notification.WarningMsg("Please check all data entered.", "Validation Warning")
                End If
            Else
                Me.Close()
            End If
        End If
    End Sub

    '    Private Sub btnDeleteLine_ItemClick(ByVal sender As System.Object, ByVal e As DevExpress.XtraBars.ItemClickEventArgs) Handles btnDeleteLine.ItemClick
    '        If Me.bsReqDetail.Current IsNot Nothing Then
    '            If MessageBox.Show("Are you sure?", "Delete Item", MessageBoxButtons.YesNo,
    '                               MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) _
    '                           = DialogResult.Yes Then
    '                'If _editRequisition Then 'this commented bysatya
    '                'Editing requisition
    '                If _selectedReqline IsNot Nothing Then
    '                    Dim item = _reqDetails.Where(Function(c) c.Requisition = _selectedReqline.Requisition And c.Line = _selectedReqline.Line).FirstOrDefault
    '                    If item IsNot Nothing Then
    '                        'Delete from db 
    '                        Dim bll As New BLL.Requisitions.Query(_AppDb)
    '                        If bll.DeleteRequisitionItem(item) Then
    '                            'Remove item from List
    '                            '_reqDetails.Remove(item)
    '                            bsReqDetail.RemoveCurrent()
    '                            bsReqDetail.EndEdit()
    '                        End If

    '                        '  End If
    '                    Else
    '                        'New req build
    '                        Me.bsReqDetail.RemoveCurrent()
    '                        Me.bsReqDetail.EndEdit()
    '                        'clRequest.ReorderLineNumbers(Me.bsReqDetail)
    '                    End If
    '                End If
    '            End If
    '        End If
    '        GridView1.RefreshData()
    '    End Sub

    '#End Region

    Private Sub frmRequest_Load(sender As Object, e As EventArgs) Handles Me.Load
        ShowLabel("", "", "", "")
        KeyPreview = True
        InitialiseGrid()
        InitOrderUomCombo()
        InitAccountTypes()
        GridView1.OptionsBehavior.EditorShowMode = EditorShowMode.MouseUp
        GridView1.OptionsView.RowAutoHeight = True

        If _editRequisition Then btnDeleteLine.Visibility = BarItemVisibility.Never
        If _editRequisition Then btnAddLine.Visibility = BarItemVisibility.Never
        If _reqDetails IsNot Nothing Then
            If _reqDetails.Count > 0 Then
                _editRequisition = True
                bsReqDetail.DataSource = _reqDetails
                Dim row = _reqDetails.FirstOrDefault
                _supplierCode = row.Supplier
                _suppliername = row.SupplierName
                _requisition = _reqDetails.FirstOrDefault.Requisition
                ShowLabel(row.Requisition.ToString, row.ReqnDate.ToString, _username, _requisitionMaster.JobNo)
            End If
        End If
    End Sub

    Private Sub btnAddLine_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnAddLine.ItemClick
        AddNew()
    End Sub

    Private Sub btnCancel_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnCancel.ItemClick
        If (AppUtility.UI.Notification.ConfirmMsg("Are you sure you want to close this requisition?")) Then
            Me.Close()
        End If

    End Sub




    'Private Sub repSysproGlCode_ButtonClick(sender As Object, e As ButtonPressedEventArgs) Handles repSysproGlCode.ButtonClick
    '    If Me.GridView1.FocusedRowHandle > -1 Then
    '        Dim rh = GridView1.FocusedRowHandle

    '        Dim type As String = CType(Me.GridView1.GetFocusedRowCellValue(colType), String)
    '        If type = "NON-STOCK" Then
    '            If _accType Is Nothing Then
    '                _accType = CType(GridView1.GetFocusedRowCellValue(colAccountType), String)
    '                Select Case _accType
    '                    Case "ASSET"
    '                        _accType = "A"
    '                    Case "EXPENSE"
    '                        _accType = "E"
    '                End Select
    '            End If

    '            If _accType IsNot Nothing Then
    '                'Dim sysprocomp As String = txtCompany.EditValue.ToString
    '                Using f As New frmSysproGlCodes(_SysproCompany.ToString, _accType)
    '                    f.ShowDialog()
    '                    If f.SelectedGlCode IsNot Nothing Then
    '                        Dim row = _reqDetails(GridView1.GetDataSourceRowIndex(rh))
    '                        row.SysproLedgerCode = f.SelectedGlCode.GlCode
    '                        Me.GridView1.BeginDataUpdate()
    '                        Me.GridView1.SetFocusedRowCellValue(colSysproGlCode, f.SelectedGlCode.GlCode)
    '                        Me.GridView1.EndDataUpdate()
    '                    End If
    '                End Using
    '            Else
    '                Notification.WarningMsg("Account type needs to be selected first")
    '            End If
    '        Else
    '            'colSysproGlCode.OptionsColumn.ReadOnly = True
    '        End If

    '    End If
    'End Sub

    'Private Sub repSysproProductClass_ButtonClick(sender As Object, e As ButtonPressedEventArgs) Handles repSysproProductClass.ButtonClick
    '    If Me.GridView1.FocusedRowHandle > -1 Then
    '        Dim rh = GridView1.FocusedRowHandle
    '        Dim linetype As String = CType(Me.GridView1.GetFocusedRowCellValue(colType), String)
    '        If linetype = "NON-STOCK" Then
    '            'Using f As New frmSysproProductClasses
    '            '    f.ShowDialog()
    '            '    If f.SelectedProductClass IsNot Nothing Then
    '            '        Dim row = _reqDetails(GridView1.GetDataSourceRowIndex(rh))

    '            '        Me.GridView1.BeginDataUpdate()
    '            '        row.SysproProductClass = f.SelectedProductClass.ProductClass
    '            '        Me.GridView1.SetFocusedRowCellValue(colSysproProductClass, f.SelectedProductClass.ProductClass)
    '            '        Me.GridView1.EndDataUpdate()
    '            '    End If
    '            'End Using
    '        Else
    '            Dim row = _reqDetails(GridView1.GetDataSourceRowIndex(rh))
    '            'GridView1.BeginDataUpdate()
    '            row.SysproProductClass = row.SysproProductClass
    '            'GridView1.EndDataUpdate()
    '        End If
    '    End If
    'End Sub

    'Private Sub repAccountType_SelectedValueChanged(sender As Object, e As EventArgs) Handles repAccountType.SelectedValueChanged
    '    Dim lineType As String = CType(Me.GridView1.GetFocusedRowCellValue(colType), String)
    '    Dim rh = GridView1.FocusedRowHandle
    '    If lineType = "NON-STOCK" Then
    '        Dim rep As ComboBoxEdit = DirectCast(sender, ComboBoxEdit)
    '        _accType = rep.EditValue.ToString
    '        If _accType IsNot Nothing Then
    '            Dim row = _reqDetails(GridView1.GetDataSourceRowIndex(rh))
    '            'Me.GridView1.BeginDataUpdate()
    '            row.PartDescription = _accType
    '            If _accType = "ASSET" Then
    '                row.SysproLedgerCode = "1591"
    '            Else
    '                row.SysproLedgerCode = Nothing
    '            End If
    '            Me.GridView1.SetFocusedRowCellValue(colAccountType, _accType)
    '            SetAccountTypeValue(_accType)
    '        End If
    '    End If
    'End Sub

    'Private Function GetSelectedRequisitionItems() As List(Of ReqDetail)
    '    Dim selectedRows As New List(Of ReqDetail)
    '    'get all selected items from the items grid
    '    Dim selectedRowHandles = GridView1.GetSelectedRows
    '    If selectedRowHandles.Count > 0 Then
    '        'get the data items for the selected rows
    '        selectedRows = (From rh In selectedRowHandles Select _reqDetails(GridView1.GetDataSourceRowIndex(rh))).ToList()
    '        If selectedRows.Count = 0 Then
    '            ' Notification.ErrorMsg("Cannot identify the selected data objects")
    '        End If
    '    Else
    '        ' Notification.ErrorMsg("No items have been selected")
    '    End If
    '    Return selectedRows
    'End Function

    Private Sub GridView1_CellValueChanged(sender As Object, e As CellValueChangedEventArgs) Handles GridView1.CellValueChanged
        Dim val = e.Value
        'GridView1.BeginDataUpdate()
        Dim rh = GridView1.FocusedRowHandle
        Dim ri = GridView1.GetDataSourceRowIndex(rh)
        Dim row = _reqDetails(ri)
        Select Case e.Column.Name
            Case colType.Name '"colType"
                Select Case val.ToString
                    Case "STOCKED"
                        OptimiseGridForStocked()
                        ' row.Company = ""
                        row.StockCode = ""
                        GridView1.SetFocusedRowCellValue(colAccountType, "")
                        GridView1.SetFocusedRowCellValue(colStockCode, "")
                    Case "NON-STOCK"
                        OptimiseGridForNonStock()
                        'disable Description until stock code entered 
                        GridView1.SetFocusedRowCellValue(colStockCode, "NON STOCK")
                        If row IsNot Nothing Then
                            'row.Company = "**"
                            row.StockCode = "NON STOCK"
                        End If
                End Select
        End Select
    End Sub

    'Private Sub btnCancel_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnCancel.ItemClick
    '    _reqNumberCreated = -1
    '    Close()
    'End Sub

    Private Sub repStockCode_ButtonClick(sender As Object, e As ButtonPressedEventArgs) Handles repStockCode.ButtonClick
        Dim lineType As String = CType(Me.GridView1.GetFocusedRowCellValue(colType), String)
        If lineType = "STOCKED" Then
            'Show Stock codes seletct
            Dim company As String = GridView1.GetFocusedRowCellValue(colCompany).ToString
            Using f As New frmBrowseStockCode(company)
                f.ShowDialog()
                If f.SelectedCode IsNot Nothing Then
                    Dim rh = GridView1.FocusedRowHandle
                    Dim row = _reqDetails(rh)
                    'GridView1.BeginDataUpdate()
                    row.StockCode = f.SelectedCode.ItemCode
                    row.Description = f.SelectedCode.Description
                    ' row.OrderUom = f.SelectedCode.UnitSize
                    'GridView1.EndDataUpdate()
                    Me.GridView1.SetRowCellValue(rh, colStockCode, row.StockCode)
                    Me.GridView1.SetRowCellValue(rh, colDescription, row.Description)
                End If
            End Using
        End If
    End Sub

    'Private Function ValidateWarehouseAccess(wh As String) As Boolean
    '    Dim b As New Bll_Query(_SysproCompany, _AppDb)
    '    If b.ValidateUserWarehouseAccess(_username, wh) Then
    '        Return True
    '    End If
    '    TrnMessage = b.TrnMessage
    '    Return False
    'End Function

    Private Sub OptimiseGridForStocked()
        colDescription.OptionsColumn.ReadOnly = True
        colAccountType.OptionsColumn.ReadOnly = True
        colStockCode.Visible = True
    End Sub

    Private Sub OptimiseGridForNonStock()
        colDescription.OptionsColumn.ReadOnly = False
        colAccountType.OptionsColumn.ReadOnly = False
        colStockCode.Visible = False
    End Sub

    Private Sub repStockCode_EditValueChanged(sender As Object, e As EventArgs) Handles repStockCode.EditValueChanged
        Dim rep = CType(sender, DevExpress.XtraEditors.ButtonEdit)
        Dim lineType As String = CType(Me.GridView1.GetFocusedRowCellValue(colType), String)
        If lineType = "STOCKED" Then
            Dim rh = GridView1.FocusedRowHandle
            Dim row = _reqDetails(rh)
            Dim scode As String
            scode = rep.EditValue.ToString
            Dim wh = row.Company
            Dim found = FillInvMasterByStockCodeDTO(scode)
            If found IsNot Nothing Then
                UpdateCurrentRowData(row, found)
            Else
                row = _reqDetails(rh)
                ClearCurrentRowData(row)
            End If
        Else lineType = "NON-STOCK"
            colDescription.OptionsColumn.ReadOnly = False
        End If
    End Sub
    Public Function FillInvMasterByStockCodeDTO(stockcode As String)
        Try
            Dim Str As String = ConfigurationManager.ConnectionStrings("psqlCon").ConnectionString

            Dim ds As New DataSet
            Dim con As New OdbcConnection(Str)


            Dim myAccessCommand As New OdbcCommand("SELECT * FROM Inventory where ItemCode='" + stockcode + "' ", con)
            Dim myDataAdapter As New OdbcDataAdapter(myAccessCommand)

            con.Open()

            myDataAdapter.Fill(ds, "Inventory")
            myDataAdapter.Fill(ds)
            Return ds.Tables(0)
            con.Close()

        Catch ex As Exception
            Console.WriteLine(ex.ToString())

        End Try
    End Function
    Private Sub ClearCurrentRowData(ByRef row As ReqDetail)
        row.Description = ""

        row.OrderUom = ""
        row.UnitPrice = 0
    End Sub

    Private Sub UpdateCurrentRowData(ByRef row As ReqDetail, found As InventoryDTO)
        row.StockCode = found.ItemCode
        row.Description = found.Description
        row.OrderUom = found.UnitSize
    End Sub

    Private Sub repOrderUom_EditValueChanged(sender As Object, e As EventArgs) Handles repOrderUom.EditValueChanged
        If GridView1.PostEditor Then
            GridView1.UpdateCurrentRow()
        End If
    End Sub

    Private Sub repCompany_ButtonClick(sender As Object, e As ButtonPressedEventArgs) Handles repCompany.ButtonClick
        'Dim scode = CType(GridView1.GetFocusedRowCellValue(colStockCode), String)
        'Dim lineType = CType(GridView1.GetFocusedRowCellValue(colType), String)
        'If lineType = "STOCKED" Then

        '    If GridView1.FocusedRowHandle > -1 Then
        '        Dim row = _reqDetails(GridView1.GetDataSourceRowIndex(GridView1.FocusedRowHandle))
        '        If row IsNot Nothing Then
        '            GridView1.BeginDataUpdate()

        '            row.StockCode = f.SelectedCompany.ItemCode
        '            row.Description = f.SelectedCompany.Description

        '            GridView1.PostEditor()
        '        End If
        '    End If

        'End If
    End Sub

    'Private Sub ClearDataRelatedToWarehouse(ByRef row As ReqDetail)
    '    row.StockCode = ""
    '    row.Description = ""
    '    row.SysproProductClass = ""
    '    row.ListPrice = 0
    '    row.ListPriceCode = ""
    '    row.OrderUom = ""
    '    row.Warehouse = ""
    '    row.CurrentCost = 0
    '    row.UnitPrice = 0
    '    row.LastPrice = 0
    '    row.CostingMethod = ""
    'End Sub

    'Private Sub repCostMethod_EditValueChanged(sender As Object, e As EventArgs) Handles repCostMethod.EditValueChanged
    '    If GridView1.PostEditor Then
    '        GridView1.UpdateCurrentRow()
    '        Dim costMethod As String = DirectCast(GridView1.GetFocusedRowCellValue(colCostingMethod), String)
    '        Dim rh = GridView1.FocusedRowHandle
    '        If rh > -1 Then
    '            Dim row = _reqDetails(GridView1.GetDataSourceRowIndex(rh))
    '            Dim qty As Decimal = CDec(GridView1.GetRowCellValue(rh, colQty))
    '            Select Case costMethod
    '                Case CostingMethod.ListPrice.ToString
    '                    'Recalculate total based on the list price
    '                    row.UnitPrice = row.ListPrice
    '                Case CostingMethod.CurrentCost.ToString
    '                    'Recalculate total based on the list price
    '                    row.UnitPrice = row.CurrentCost
    '                Case CostingMethod.LastCost.ToString, CostingMethod.LastPricePaid.ToString
    '                    row.UnitPrice = row.LastPrice
    '                    'Recalculate total based on the list price
    '                    row.UnitPrice = row.LastPrice
    '                Case CostingMethod.Manual.ToString
    '                    row.UnitPrice = 0
    '            End Select
    '            Me.bsReqDetail.EndEdit()
    '        End If
    '    End If
    'End Sub

    'Private Sub btnSaveAndExitHidden_Click(sender As Object, e As EventArgs) Handles btnSaveAndExitHidden.Click
    '    'Button under grid
    '    SaveAndExit()
    'End Sub

    Private Sub repCompany_EditValueChanged(sender As Object, e As EventArgs) Handles repCompany.EditValueChanged
        Dim rep = CType(sender, DevExpress.XtraEditors.ButtonEdit)
        Dim lineType As String = CType(Me.GridView1.GetFocusedRowCellValue(colType), String)
        If lineType = "STOCKED" Then
            Dim rh = GridView1.FocusedRowHandle
            Dim row = _reqDetails(rh)
            Dim wh As String
            wh = rep.EditValue.ToString
            'row.Company = wh
        End If
    End Sub


    Private selectionStart As Integer

    Private Sub Form1_TextChanged(ByVal sender As Object, ByVal e As EventArgs)
        Dim memo = CType(sender, MemoEdit)

        If (memo.CalcAutoHeight() > memo.Height) Then
            selectionStart = memo.SelectionStart
            GridView1.PostEditor()
            GridView1.ShowEditor()
        End If
    End Sub

    Private Sub GridView1_RowCellClick(sender As Object, e As RowCellClickEventArgs) Handles GridView1.RowCellClick
        Dim view As GridView = DirectCast(sender, GridView)
        If e.Column.FieldName = "Notes" Then
            Dim currentNotes As String = view.GetRowCellValue(e.RowHandle, colNotes)
            Using f As New frmNotes(currentNotes)
                If f.ShowDialog() Then
                    view.SetRowCellValue(e.RowHandle, colNotes, f.Note)
                End If
            End Using
        ElseIf e.Column.FieldName = "ReqnReason" Then
            Dim currentNotes As String = view.GetRowCellValue(e.RowHandle, colReqnReason)
            Using f As New frmNotes(currentNotes)
                If f.ShowDialog() Then
                    view.SetRowCellValue(e.RowHandle, colReqnReason, f.Note)
                End If
            End Using
        End If
        e.Handled = True
    End Sub

    Private Sub frmRequest_KeyDown(sender As Object, e As KeyEventArgs) Handles Me.KeyDown

        If e.Alt And e.KeyCode = Keys.F8 Then
            'get selected row if non stock and create a duplicate line
            Dim lineType As String = CType(Me.GridView1.GetFocusedRowCellValue(colType), String)
            'If lineType = "NON-STOCK" Then
            Dim rh = GridView1.FocusedRowHandle
            Dim row = _reqDetails(rh)

            'identify next line number
            Dim lineNo As Integer = 1
            If Me.GridView1.RowCount > 0 Then
                lineNo = Me.GridView1.RowCount + 1
            End If

            'Clone line
            Dim r = AppUtility.ObjectCopier.Clone(row)
            r.Line = lineNo
            _reqDetails.Add(r)
            bsReqDetail.DataSource = _reqDetails
            GridView1.RefreshData()
            'End If
        ElseIf e.KeyCode = Keys.F8 Then
            'Copy row cell value for focused column
            Dim lineType As String = CType(Me.GridView1.GetFocusedRowCellValue(colType), String)
            'If lineType = "NON-STOCK" Or lineType = Nothing Then
            Dim currentHandle = GridView1.FocusedRowHandle
            If currentHandle > 0 Then
                Dim copyHandle = currentHandle - 1
                Dim topRow = GridView1.GetRow(copyHandle)
                If topRow IsNot Nothing Then
                    'get focused column
                    Dim colName = GridView1.FocusedColumn
                    Dim copyValue = GridView1.GetRowCellValue(copyHandle, colName)
                    'Assign value to focused cell
                    GridView1.SetFocusedRowCellValue(colName, copyValue)
                End If
            End If
            'End If
        ElseIf e.Control And e.KeyCode = Keys.I Then
            'Dim view As GridView = DirectCast(sender, GridView)
            Dim rh = GridView1.FocusedRowHandle
            If GridView1.FocusedColumn Is colNotes Then
                Dim currentNotes As String = GridView1.GetRowCellValue(rh, colNotes)
                Using f As New frmNotes(currentNotes)
                    If f.ShowDialog() Then
                        GridView1.SetRowCellValue(rh, colNotes, f.Note)
                    End If
                End Using
            ElseIf GridView1.FocusedColumn Is colReqnReason Then
                Dim currentNotes As String = GridView1.GetRowCellValue(rh, colReqnReason)
                Using f As New frmNotes(currentNotes)
                    If f.ShowDialog() Then
                        GridView1.SetRowCellValue(rh, colReqnReason, f.Note)
                    End If
                End Using
            End If
        ElseIf e.Alt And e.KeyCode = Keys.X Then
            SaveAndExit()
        ElseIf e.Alt And e.KeyCode = Keys.S Then
            SaveRequisition()
        ElseIf e.KeyCode = Keys.Escape Then
            Close()
        ElseIf e.Control And e.KeyCode = Keys.N Then
            AddNew()
        End If
    End Sub

    Private Sub btnDeleteLine_ItemClick(sender As Object, e As ItemClickEventArgs) Handles btnDeleteLine.ItemClick
        If Me.bsReqDetail.Current IsNot Nothing Then
            If MessageBox.Show("Are you sure?", "Delete Item", MessageBoxButtons.YesNo,
                               MessageBoxIcon.Question, MessageBoxDefaultButton.Button1) _
                           = DialogResult.Yes Then
                'If _editRequisition Then 'this commented bysatya
                'Editing requisition
                If _selectedReqline IsNot Nothing Then


                    Dim item = _reqDetails.Where(Function(c) c.Requisition = _selectedReqline.Requisition And c.Line = _selectedReqline.Line).FirstOrDefault
                    If item IsNot Nothing Then
                        'Delete from db 
                        'Dim bll As New BLL.Requisitions.Query(_AppDb)
                        'If bll.DeleteRequisitionItem(item) Then
                        'Remove item from List
                        '_reqDetails.Remove(item)
                    Else

                        bsReqDetail.RemoveCurrent()
                        bsReqDetail.EndEdit()
                        'End If

                    End If
                    'Else
                    'New req build
                    Me.bsReqDetail.RemoveCurrent()
                    Me.bsReqDetail.EndEdit()
                    'clRequest.ReorderLineNumbers(Me.bsReqDetail)
                    'End If
                End If
            End If
        End If
        GridView1.RefreshData()
    End Sub

    'Private Sub repText_EditValueChanged(sender As Object, e As EventArgs) Handles repText.EditValueChanged
    '    Dim rep = CType(sender, DevExpress.XtraEditors.TextEdit)
    '    'GridView1.SetFocusedRowCellValue(colDepartment, "")
    '    'GridView1.BeginDataUpdate()
    '    Dim typed = rep.EditValue.ToString
    '    Dim rh = GridView1.FocusedRowHandle
    '    Dim row = _reqDetails(rh)
    '    row.Department = ""
    '    Dim found = _Departments.Where(Function(c) Trim(c.DepartmentShortName).ToUpper = typed.ToUpper).FirstOrDefault
    '    If found IsNot Nothing Then
    '        GridView1.SetFocusedRowCellValue(colDepartment, found.DepartmentName)
    '        row.Department = found.DepartmentName

    '    End If
    '    'GridView1.EndDataUpdate()
    'End Sub

    'Private Sub SetAccountTypeValue(acc As String)
    '    _accType = Nothing
    '    If acc IsNot Nothing Then
    '        Select Case acc
    '            Case "ASSET"
    '                _accType = "A"
    '            Case "EXPENSE"
    '                _accType = "E"
    '            Case "LIABILITY"
    '                _accType = "L"
    '            Case Else
    '                _accType = Nothing
    '        End Select
    '    End If
    'End Sub

    'Private Sub PopulateShortcutsList()
    '    lstShortcuts.Items.Clear()
    '    lstShortcuts.Items.Add($"{Keys.Alt} + {Keys.F8} - Copy selcted row to new line")
    '    lstShortcuts.Items.Add("")
    '    lstShortcuts.Items.Add($"{Keys.F8} - Copy contents of cell above")
    '    lstShortcuts.Items.Add("")
    '    lstShortcuts.Items.Add($"{Keys.Control} + {Keys.I} - Insert Notes or ReqReson")
    '    lstShortcuts.Items.Add("")
    '    lstShortcuts.Items.Add($"{Keys.Control} + {Keys.N} - Add new line")
    '    lstShortcuts.Items.Add("")
    '    lstShortcuts.Items.Add($"{Keys.Alt} + {Keys.X} - Save and Exit")
    '    lstShortcuts.Items.Add("")
    '    lstShortcuts.Items.Add($"{Keys.Alt} + {Keys.S} - Save")
    'End Sub

    Private Sub bsReqDetail_CurrentItemChanged(sender As Object, e As EventArgs) Handles bsReqDetail.CurrentItemChanged
        _selectedReqline = Nothing
        If bsReqDetail.Current IsNot Nothing Then
            _selectedReqline = DirectCast(bsReqDetail.Current, ReqDetail)
        End If
    End Sub

    Private Sub btnAttach_Click(sender As Object, e As EventArgs) Handles btnAttach.Click
        SaveAttach()
    End Sub

    Private Sub btnAttach_Enter(sender As Object, e As EventArgs) Handles btnAttach.Enter
        SaveAttach()
    End Sub
    Private Sub SaveAttach()
        Dim rh = GridView1.FocusedRowHandle
        Dim row = _reqDetails(rh)
        XtraOpenFileDialog1.Filter = "PDF files (*.pdf)|*.pdf|All files (*.*)|*.*"
        If XtraOpenFileDialog1.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
            Dim File = XtraOpenFileDialog1.FileName
            Dim fileBytes As Byte() = ConvertFileToByteArray(File)
            row.QuoteDocument = fileBytes
            ' Dim attachementString = Encoding.UTF8.GetString(fileBytes)
            'row. = fileBytes
            Notification.InformationMsg("Attachment added successfully")

        End If
    End Sub
    Private Shared Function ConvertFileToByteArray(filePath As String) As Byte()
        Return File.ReadAllBytes(filePath)
    End Function
    'Private Sub repQty_EditValueChanged(sender As Object, e As EventArgs) Handles repQty.EditValueChanged

    'End Sub

    'Private Sub repUnitPrice_EditValueChanged(sender As Object, e As EventArgs) Handles repUnitPrice.EditValueChanged

    'End Sub
End Class
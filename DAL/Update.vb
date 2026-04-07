Imports System.Data.Entity
Imports System.Data.Entity.Validation
Imports Insimbi.DAL.Contexts
Imports Insimbi.Entity
Imports Insimbi.Entity.Dbo
Namespace PSLIDAL


    Public Class Update
        Implements IDisposable

        Private _db As PSLIEntities
        Private _recordCount As Integer

        Public Sub New()
            'Dim con As String = $"Insimbi{appComp}DbContext"
            _db = New PSLIEntities()
            _recordCount = 0
        End Sub

        Public Function SaveChanges() As Boolean
            Dim updateCount As Integer
            Try
                updateCount = _db.SaveChanges

            Catch evex As DbEntityValidationException
                MsgBox("DB Commit Error: " & evex.Message)
                Return False
            Catch ex As Exception
                MsgBox("DB Commit Error: " & ex.Message)
                Return False
            End Try
            Return updateCount > 0
            'TODO  must confirm that the record count = update count
        End Function

        Private Sub SetObjectModified(Of T)(obj As T)
            _db.Entry(obj).State = EntityState.Modified
            _recordCount += 1
        End Sub

        Private Sub SetObjectAdded(Of T As Class)(newItem As T)
            _db.[Set](Of T)().Add(newItem)
            _recordCount += 1
        End Sub

        Private Sub SetObjectDeleted(Of T)(obj As T)
            _db.Entry(obj).State = EntityState.Deleted
            _recordCount += 1
        End Sub

        Public Sub Update(obj As List(Of ReqDetail), reqMaster As ReqMaster)
            For Each item In obj
                item.TotalPrice = item.UnitPrice * item.Qty
                item.Requisition = reqMaster.Requisition
                Update(item)
            Next
        End Sub

        Public Sub Update(obj As ReqDetail)
            If _db.ReqDetails.Any(Function(c) c.Requisition = obj.Requisition And c.Line = obj.Line) Then
                SetObjectModified(obj)
            Else
                SetObjectAdded(obj)
            End If
        End Sub
        Public Sub Update(obj As User)
            If _db.Users.Any(Function(c) c.Username = obj.Username) Then
                SetObjectModified(obj)
            Else
                SetObjectAdded(obj)
            End If
        End Sub

        Public Sub Update(obj As ReqMaster)
            If _db.ReqMasters.Any(Function(c) c.Requisition = obj.Requisition) Then
                SetObjectModified(obj)
            Else
                SetObjectAdded(obj)
            End If
        End Sub

        'Public Sub Update(obj As List(Of ReqRouting))
        '    For Each item In obj
        '        Update(item)
        '    Next
        'End Sub

        'Public Sub Update(obj As List(Of ReqRoutedToUser))
        '    For Each item In obj
        '        Update(item)
        '    Next
        'End Sub

        'Public Sub Update(obj As ReqRouting)
        '    If _db.ReqRoutings.Any(Function(s) s.Requisition = obj.Requisition _
        '                               And s.RequisitionLine = obj.RequisitionLine _
        '                               And s.Route = obj.Route) Then
        '        SetObjectModified(obj)
        '    Else
        '        SetObjectAdded(obj)
        '    End If
        'End Sub

        'Public Sub Update(obj As ReqRoutedToUser)
        '    If _db.ReqRoutedToUsers.Any(Function(c) c.UserCode = obj.UserCode _
        '                                    And c.Status = obj.Status And
        '                                    c.Requisition = obj.Requisition And
        '                                    c.RequisitionLine = obj.RequisitionLine) Then
        '        SetObjectModified(obj)
        '    Else
        '        SetObjectAdded(obj)
        '    End If
        'End Sub

        'Public Sub Update(obj As ProductReOrderHistory)
        '    If _db.ProductReOrderHistories.Any(Function(c) c.ID = obj.ID) Then SetObjectModified(obj) Else SetObjectAdded(obj)
        'End Sub

        'Public Sub Delete(obj As ProductReOrderHistory)
        '    If _db.ProductReOrderHistories.Any(Function(c) c.ID = obj.ID) Then SetObjectDeleted(obj)
        'End Sub

        'Public Sub Update(obj As ProductReOrderLevel)
        '    If _db.ProductReOrderLevels.Any(Function(c) c.AdmBranchID = obj.AdmBranchID And c.Warehouse = obj.Warehouse And c.StockCode = obj.StockCode) Then SetObjectModified(obj) Else SetObjectAdded(obj)
        'End Sub

        'Public Sub Delete(obj As ProductReOrderLevel)
        '    If _db.ProductReOrderLevels.Any(Function(c) c.AdmBranchID = obj.AdmBranchID And c.Warehouse = obj.Warehouse And c.StockCode = obj.StockCode) Then SetObjectDeleted(obj)
        'End Sub

        'Public Sub Update(obj As List(Of DebtorsPaySchedule))
        '    For Each item In obj
        '        Update(item)
        '    Next
        'End Sub

        'Public Sub Update(obj As DebtorsPaySchedule)
        '    If _db.DebtorsPaySchedules.Any(Function(c) c.ID = obj.ID And c.Invoice = obj.Invoice) Then
        '        _db.Entry(obj).State = EntityState.Modified
        '    Else
        '        _db.Entry(obj).State = EntityState.Added
        '    End If

        'End Sub

        'Public Sub Update(obj As List(Of DebtorFollowUp))
        '    For Each item In obj
        '        Update(item)
        '    Next
        'End Sub

        'Public Sub Update(obj As DebtorFollowUp)
        '    If _db.DebtorFollowUps.Any(Function(c) c.ID = obj.ID And c.CustId = obj.CustId) Then
        '        _db.Entry(obj).State = EntityState.Modified
        '    Else
        '        _db.Entry(obj).State = EntityState.Added
        '    End If
        'End Sub

#Region "DELETE"
        'Public Sub Delete(obj As SysproPurchaseOrderPost)
        '    If _db.SysproPurchaseOrderPosts.Any(Function(c) c.PurchaseOrder = obj.PurchaseOrder _
        '                                              And c.SysproLine = obj.SysproLine _
        '                                              And c.Requisition = obj.Requisition _
        '                                              And c.ReqLine = obj.ReqLine) Then
        '        SetObjectDeleted(obj)
        '    End If
        'End Sub

        'Public Sub Delete(obj As Entity.ReqMaster)
        '    If _db.ReqMasters.Any(Function(c) c.Requisition = obj.Requisition) Then
        '        SetObjectDeleted(obj)
        '    End If
        'End Sub
        Public Function FillReqmaster() As List(Of ReqMaster)
            Return _db.ReqMasters.ToList()
        End Function
        Public Function FillUsers() As List(Of User)
            Return _db.Users.ToList()
        End Function
        Public Sub DeleteUsers(user As User)
            SetObjectDeleted(user)
        End Sub
        Public Function FillSupplier() As List(Of SupplierMaster)
            Return _db.SupplierMasters.ToList()
        End Function
        Public Function FillReqDetail() As List(Of ReqDetail)
            Return _db.ReqDetails.ToList()
        End Function
        Public Function FillReMainder() As List(Of vw_Remainder)
            Return _db.vw_Remainder.ToList()
        End Function
        Public Function FillReminder() As List(Of ReminderDTO)
            Dim query =
        (From r In _db.ReqDetails
         Join u In _db.Users On r.Holder Equals u.Username
         Where r.LinkValid = True AndAlso r.ReqnStatus = 30 AndAlso r.Approved = False
         Select New ReminderDTO With {
             .Status = "YetApproved1",
             .WebLink = r.WebLink,
             .Email = u.Email,
             .FirstName = u.FirstName
         }).Union(
            From r In _db.ReqDetails
            Join u In _db.Users On r.Holder Equals u.Username
            Where r.LinkValid = True AndAlso r.ReqnStatus = 30 AndAlso r.Approved = True
            Select New ReminderDTO With {
                .Status = "YetRouted1",
                .WebLink = r.WebLink,
                .Email = u.Email,
                .FirstName = u.FirstName
            }
        ).Union(
            From r In _db.ReqDetails
            Join u In _db.Users On r.Holder Equals u.Username
            Where r.LinkValid = True AndAlso r.ReqnStatus = 31 AndAlso r.Approved2 Is Nothing
            Select New ReminderDTO With {
                .Status = "YetApproved2",
                .WebLink = r.WebLink,
                .Email = u.Email,
                .FirstName = u.FirstName
            }
        ).Union(
            From r In _db.ReqDetails
            Join u In _db.Users On r.Holder Equals u.Username
            Where r.LinkValid = True AndAlso r.ReqnStatus = 25 And r.Approved2 IsNot Nothing AndAlso r.Approved2 = True
            Select New ReminderDTO With {
                .Status = "YetRouted2",
                .WebLink = r.WebLink,
                .Email = u.Email,
                .FirstName = u.FirstName
            }
        )

            Return query.ToList()
        End Function

        Public Function FillInventory() As List(Of Inventory)
            Return _db.Inventories.ToList()
        End Function
        Public Function FillJob() As List(Of ReqMaster)
            Return _db.ReqMasters.ToList()
        End Function
        Public Sub Delete(obj As ReqDetail)
            If _db.ReqDetails.Any(Function(c) c.Requisition = obj.Requisition And c.Line = obj.Line) Then
                SetObjectDeleted(obj)
            End If
        End Sub

        Public Sub Delete(obj As List(Of ReqDetail))
            For Each item In obj
                Update(item)
            Next
        End Sub
#End Region

#Region "IDisposable Support"
        Private disposedValue As Boolean ' To detect redundant calls

        ' IDisposable
        Protected Overridable Sub Dispose(disposing As Boolean)
            If Not disposedValue Then
                If disposing Then
                    ' TODO: dispose managed state (managed objects).
                End If

                ' TODO: free unmanaged resources (unmanaged objects) and override Finalize() below.
                ' TODO: set large fields to null.
            End If
            disposedValue = True
        End Sub

        ' TODO: override Finalize() only if Dispose(disposing As Boolean) above has code to free unmanaged resources.
        'Protected Overrides Sub Finalize()
        '    ' Do not change this code.  Put cleanup code in Dispose(disposing As Boolean) above.
        '    Dispose(False)
        '    MyBase.Finalize()
        'End Sub

        ' This code added by Visual Basic to correctly implement the disposable pattern.
        Public Sub Dispose() Implements IDisposable.Dispose
            ' Do not change this code.  Put cleanup code in Dispose(disposing As Boolean) above.
            Dispose(True)
            ' TODO: uncomment the following line if Finalize() is overridden above.
            ' GC.SuppressFinalize(Me)
        End Sub
#End Region

    End Class

End Namespace

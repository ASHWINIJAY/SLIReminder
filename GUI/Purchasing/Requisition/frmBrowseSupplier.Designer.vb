<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmBrowseSupplier
    Inherits DevExpress.XtraEditors.XtraForm

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(frmBrowseSupplier))
        Me.GroupControl1 = New DevExpress.XtraEditors.GroupControl()
        Me.GridControl1 = New DevExpress.XtraGrid.GridControl()
        Me.BindingSource1 = New System.Windows.Forms.BindingSource(Me.components)
        Me.GridView1 = New DevExpress.XtraGrid.Views.Grid.GridView()
        Me.rowCode = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.rowName = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.repSupplierName = New DevExpress.XtraEditors.Repository.RepositoryItemTextEdit()
        Me.rowOnHold = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.colCurrency = New DevExpress.XtraGrid.Columns.GridColumn()
        Me.btnProcess = New DevExpress.XtraEditors.SimpleButton()
        Me.GroupControl3 = New DevExpress.XtraEditors.GroupControl()
        Me.MemoEdit1 = New DevExpress.XtraEditors.MemoEdit()
        Me.GroupControl2 = New DevExpress.XtraEditors.GroupControl()
        Me.lblSupplier = New DevExpress.XtraEditors.LabelControl()
        Me.repTaxable = New DevExpress.XtraEditors.CheckEdit()
        Me.btnCancel = New DevExpress.XtraEditors.SimpleButton()
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl1.SuspendLayout()
        CType(Me.GridControl1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.repSupplierName, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl3.SuspendLayout()
        CType(Me.MemoEdit1.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.GroupControl2.SuspendLayout()
        CType(Me.repTaxable.Properties, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'GroupControl1
        '
        Me.GroupControl1.Controls.Add(Me.GridControl1)
        Me.GroupControl1.Location = New System.Drawing.Point(12, 42)
        Me.GroupControl1.Name = "GroupControl1"
        Me.GroupControl1.Size = New System.Drawing.Size(383, 246)
        Me.GroupControl1.TabIndex = 0
        Me.GroupControl1.Text = "Vendors"
        '
        'GridControl1
        '
        Me.GridControl1.DataSource = Me.BindingSource1
        Me.GridControl1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.GridControl1.Location = New System.Drawing.Point(2, 29)
        Me.GridControl1.MainView = Me.GridView1
        Me.GridControl1.Name = "GridControl1"
        Me.GridControl1.RepositoryItems.AddRange(New DevExpress.XtraEditors.Repository.RepositoryItem() {Me.repSupplierName})
        Me.GridControl1.Size = New System.Drawing.Size(379, 215)
        Me.GridControl1.TabIndex = 0
        Me.GridControl1.ViewCollection.AddRange(New DevExpress.XtraGrid.Views.Base.BaseView() {Me.GridView1})
        '
        'GridView1
        '
        Me.GridView1.Columns.AddRange(New DevExpress.XtraGrid.Columns.GridColumn() {Me.rowCode, Me.rowName, Me.rowOnHold, Me.colCurrency})
        Me.GridView1.GridControl = Me.GridControl1
        Me.GridView1.Name = "GridView1"
        Me.GridView1.OptionsBehavior.Editable = False
        Me.GridView1.OptionsBehavior.ReadOnly = True
        Me.GridView1.OptionsView.ShowAutoFilterRow = True
        Me.GridView1.OptionsView.ShowFilterPanelMode = DevExpress.XtraGrid.Views.Base.ShowFilterPanelMode.Never
        Me.GridView1.OptionsView.ShowGroupPanel = False
        '
        'rowCode
        '
        Me.rowCode.Caption = "Code"
        Me.rowCode.FieldName = "Supplier"
        Me.rowCode.Name = "rowCode"
        Me.rowCode.OptionsColumn.AllowSize = False
        Me.rowCode.OptionsColumn.FixedWidth = True
        Me.rowCode.Visible = True
        Me.rowCode.VisibleIndex = 0
        Me.rowCode.Width = 65
        '
        'rowName
        '
        Me.rowName.Caption = "Name"
        Me.rowName.ColumnEdit = Me.repSupplierName
        Me.rowName.FieldName = "SupplierName"
        Me.rowName.Name = "rowName"
        Me.rowName.Visible = True
        Me.rowName.VisibleIndex = 1
        Me.rowName.Width = 236
        '
        'repSupplierName
        '
        Me.repSupplierName.AutoHeight = False
        Me.repSupplierName.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.repSupplierName.Name = "repSupplierName"
        '
        'rowOnHold
        '
        Me.rowOnHold.FieldName = "OnHold"
        Me.rowOnHold.Name = "rowOnHold"
        Me.rowOnHold.Visible = True
        Me.rowOnHold.VisibleIndex = 2
        Me.rowOnHold.Width = 55
        '
        'colCurrency
        '
        Me.colCurrency.FieldName = "Currency"
        Me.colCurrency.Name = "colCurrency"
        Me.colCurrency.Visible = True
        Me.colCurrency.VisibleIndex = 3
        '
        'btnProcess
        '
        Me.btnProcess.ImageOptions.SvgImage = CType(resources.GetObject("btnProcess.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnProcess.Location = New System.Drawing.Point(24, 3)
        Me.btnProcess.Name = "btnProcess"
        Me.btnProcess.Size = New System.Drawing.Size(38, 33)
        Me.btnProcess.TabIndex = 3
        '
        'GroupControl3
        '
        Me.GroupControl3.Controls.Add(Me.MemoEdit1)
        Me.GroupControl3.Location = New System.Drawing.Point(12, 352)
        Me.GroupControl3.Name = "GroupControl3"
        Me.GroupControl3.Size = New System.Drawing.Size(383, 146)
        Me.GroupControl3.TabIndex = 5
        Me.GroupControl3.Text = "Purchase Order Notes"
        '
        'MemoEdit1
        '
        Me.MemoEdit1.Dock = System.Windows.Forms.DockStyle.Fill
        Me.MemoEdit1.Location = New System.Drawing.Point(2, 29)
        Me.MemoEdit1.Name = "MemoEdit1"
        Me.MemoEdit1.Properties.CharacterCasing = System.Windows.Forms.CharacterCasing.Upper
        Me.MemoEdit1.Size = New System.Drawing.Size(379, 115)
        Me.MemoEdit1.TabIndex = 0
        '
        'GroupControl2
        '
        Me.GroupControl2.Controls.Add(Me.lblSupplier)
        Me.GroupControl2.Location = New System.Drawing.Point(14, 295)
        Me.GroupControl2.Name = "GroupControl2"
        Me.GroupControl2.Size = New System.Drawing.Size(381, 51)
        Me.GroupControl2.TabIndex = 6
        Me.GroupControl2.Text = "Selected Supplier"
        '
        'lblSupplier
        '
        Me.lblSupplier.Appearance.Font = New System.Drawing.Font("Segoe UI", 8.25!, System.Drawing.FontStyle.Bold)
        Me.lblSupplier.Appearance.Options.UseFont = True
        Me.lblSupplier.Location = New System.Drawing.Point(10, 28)
        Me.lblSupplier.Name = "lblSupplier"
        Me.lblSupplier.Size = New System.Drawing.Size(169, 23)
        Me.lblSupplier.TabIndex = 0
        Me.lblSupplier.Text = "No Supplier Selected"
        '
        'repTaxable
        '
        Me.repTaxable.Location = New System.Drawing.Point(310, 13)
        Me.repTaxable.Name = "repTaxable"
        Me.repTaxable.Properties.Caption = "Non-Taxable"
        Me.repTaxable.Size = New System.Drawing.Size(82, 21)
        Me.repTaxable.TabIndex = 7
        '
        'btnCancel
        '
        Me.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel
        Me.btnCancel.ImageOptions.SvgImage = CType(resources.GetObject("btnCancel.ImageOptions.SvgImage"), DevExpress.Utils.Svg.SvgImage)
        Me.btnCancel.Location = New System.Drawing.Point(68, 3)
        Me.btnCancel.Name = "btnCancel"
        Me.btnCancel.Size = New System.Drawing.Size(40, 33)
        Me.btnCancel.TabIndex = 8
        '
        'frmBrowseSupplier
        '
        Me.AcceptButton = Me.btnProcess
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.CancelButton = Me.btnCancel
        Me.ClientSize = New System.Drawing.Size(407, 510)
        Me.ControlBox = False
        Me.Controls.Add(Me.btnCancel)
        Me.Controls.Add(Me.repTaxable)
        Me.Controls.Add(Me.GroupControl2)
        Me.Controls.Add(Me.GroupControl3)
        Me.Controls.Add(Me.GroupControl1)
        Me.Controls.Add(Me.btnProcess)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "frmBrowseSupplier"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Select Supplier"
        CType(Me.GroupControl1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl1.ResumeLayout(False)
        CType(Me.GridControl1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.BindingSource1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.repSupplierName, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl3.ResumeLayout(False)
        CType(Me.MemoEdit1.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.GroupControl2, System.ComponentModel.ISupportInitialize).EndInit()
        Me.GroupControl2.ResumeLayout(False)
        Me.GroupControl2.PerformLayout()
        CType(Me.repTaxable.Properties, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents GroupControl1 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents GridControl1 As DevExpress.XtraGrid.GridControl
    Friend WithEvents GridView1 As DevExpress.XtraGrid.Views.Grid.GridView
    Friend WithEvents rowCode As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents rowName As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents btnProcess As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents GroupControl3 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents MemoEdit1 As DevExpress.XtraEditors.MemoEdit
    Friend WithEvents GroupControl2 As DevExpress.XtraEditors.GroupControl
    Friend WithEvents lblSupplier As DevExpress.XtraEditors.LabelControl
    Friend WithEvents repTaxable As DevExpress.XtraEditors.CheckEdit
    Friend WithEvents BindingSource1 As BindingSource
    Friend WithEvents rowOnHold As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents btnCancel As DevExpress.XtraEditors.SimpleButton
    Friend WithEvents colCurrency As DevExpress.XtraGrid.Columns.GridColumn
    Friend WithEvents repSupplierName As DevExpress.XtraEditors.Repository.RepositoryItemTextEdit
End Class

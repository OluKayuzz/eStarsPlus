<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class TaxAuditDataImport
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.LinkLabel1 = New System.Windows.Forms.LinkLabel
        Me.LinkLabel2 = New System.Windows.Forms.LinkLabel
        Me.lnkImport = New System.Windows.Forms.LinkLabel
        Me.LinkLabel4 = New System.Windows.Forms.LinkLabel
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.lblYear = New System.Windows.Forms.Label
        Me.lblAgentName = New System.Windows.Forms.Label
        Me.lblAgentNo = New System.Windows.Forms.Label
        Me.GroupBox2 = New System.Windows.Forms.GroupBox
        Me.lblInformation = New System.Windows.Forms.Label
        Me.lblExcelFile = New System.Windows.Forms.Label
        Me.ImportProgress = New System.Windows.Forms.ProgressBar
        Me.GroupBox1.SuspendLayout()
        Me.GroupBox2.SuspendLayout()
        Me.SuspendLayout()
        '
        'LinkLabel1
        '
        Me.LinkLabel1.AutoSize = True
        Me.LinkLabel1.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline
        Me.LinkLabel1.Location = New System.Drawing.Point(6, 0)
        Me.LinkLabel1.Name = "LinkLabel1"
        Me.LinkLabel1.Size = New System.Drawing.Size(89, 13)
        Me.LinkLabel1.TabIndex = 0
        Me.LinkLabel1.TabStop = True
        Me.LinkLabel1.Text = "Select Tax Agent"
        '
        'LinkLabel2
        '
        Me.LinkLabel2.AutoSize = True
        Me.LinkLabel2.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline
        Me.LinkLabel2.Location = New System.Drawing.Point(6, 0)
        Me.LinkLabel2.Name = "LinkLabel2"
        Me.LinkLabel2.Size = New System.Drawing.Size(131, 13)
        Me.LinkLabel2.TabIndex = 3
        Me.LinkLabel2.TabStop = True
        Me.LinkLabel2.Text = "Select Excel File to Import"
        '
        'lnkImport
        '
        Me.lnkImport.AutoSize = True
        Me.lnkImport.Enabled = False
        Me.lnkImport.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline
        Me.lnkImport.Location = New System.Drawing.Point(12, 221)
        Me.lnkImport.Name = "lnkImport"
        Me.lnkImport.Size = New System.Drawing.Size(39, 13)
        Me.lnkImport.TabIndex = 6
        Me.lnkImport.TabStop = True
        Me.lnkImport.Text = "Import"
        '
        'LinkLabel4
        '
        Me.LinkLabel4.AutoSize = True
        Me.LinkLabel4.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline
        Me.LinkLabel4.Location = New System.Drawing.Point(57, 221)
        Me.LinkLabel4.Name = "LinkLabel4"
        Me.LinkLabel4.Size = New System.Drawing.Size(33, 13)
        Me.LinkLabel4.TabIndex = 7
        Me.LinkLabel4.TabStop = True
        Me.LinkLabel4.Text = "Close"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblYear)
        Me.GroupBox1.Controls.Add(Me.lblAgentName)
        Me.GroupBox1.Controls.Add(Me.lblAgentNo)
        Me.GroupBox1.Controls.Add(Me.LinkLabel1)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 22)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(349, 87)
        Me.GroupBox1.TabIndex = 8
        Me.GroupBox1.TabStop = False
        '
        'lblYear
        '
        Me.lblYear.AutoSize = True
        Me.lblYear.Location = New System.Drawing.Point(7, 62)
        Me.lblYear.Name = "lblYear"
        Me.lblYear.Size = New System.Drawing.Size(39, 13)
        Me.lblYear.TabIndex = 7
        Me.lblYear.Text = "lblYear"
        '
        'lblAgentName
        '
        Me.lblAgentName.Location = New System.Drawing.Point(6, 41)
        Me.lblAgentName.Name = "lblAgentName"
        Me.lblAgentName.Size = New System.Drawing.Size(336, 13)
        Me.lblAgentName.TabIndex = 6
        Me.lblAgentName.Text = "lblAgentName"
        '
        'lblAgentNo
        '
        Me.lblAgentNo.Location = New System.Drawing.Point(7, 21)
        Me.lblAgentNo.Name = "lblAgentNo"
        Me.lblAgentNo.Size = New System.Drawing.Size(319, 13)
        Me.lblAgentNo.TabIndex = 5
        Me.lblAgentNo.Text = "lblAgentNo"
        '
        'GroupBox2
        '
        Me.GroupBox2.Controls.Add(Me.lblInformation)
        Me.GroupBox2.Controls.Add(Me.lblExcelFile)
        Me.GroupBox2.Controls.Add(Me.LinkLabel2)
        Me.GroupBox2.Location = New System.Drawing.Point(12, 140)
        Me.GroupBox2.Name = "GroupBox2"
        Me.GroupBox2.Size = New System.Drawing.Size(349, 74)
        Me.GroupBox2.TabIndex = 9
        Me.GroupBox2.TabStop = False
        '
        'lblInformation
        '
        Me.lblInformation.AutoSize = True
        Me.lblInformation.Location = New System.Drawing.Point(6, 55)
        Me.lblInformation.Name = "lblInformation"
        Me.lblInformation.Size = New System.Drawing.Size(0, 13)
        Me.lblInformation.TabIndex = 8
        '
        'lblExcelFile
        '
        Me.lblExcelFile.Location = New System.Drawing.Point(6, 18)
        Me.lblExcelFile.Name = "lblExcelFile"
        Me.lblExcelFile.Size = New System.Drawing.Size(336, 25)
        Me.lblExcelFile.TabIndex = 6
        Me.lblExcelFile.Text = "lblExcelFileName"
        '
        'ImportProgress
        '
        Me.ImportProgress.Location = New System.Drawing.Point(128, 222)
        Me.ImportProgress.Name = "ImportProgress"
        Me.ImportProgress.Size = New System.Drawing.Size(233, 12)
        Me.ImportProgress.TabIndex = 10
        Me.ImportProgress.Visible = False
        '
        'frmTaxAuditDataImport
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(374, 243)
        Me.Controls.Add(Me.ImportProgress)
        Me.Controls.Add(Me.GroupBox2)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.LinkLabel4)
        Me.Controls.Add(Me.lnkImport)
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Name = "frmTaxAuditDataImport"
        Me.ShowIcon = False
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Import Tax Audit Data"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GroupBox2.ResumeLayout(False)
        Me.GroupBox2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents LinkLabel1 As System.Windows.Forms.LinkLabel
    Friend WithEvents LinkLabel2 As System.Windows.Forms.LinkLabel
    Friend WithEvents lnkImport As System.Windows.Forms.LinkLabel
    Friend WithEvents LinkLabel4 As System.Windows.Forms.LinkLabel
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents lblYear As System.Windows.Forms.Label
    Friend WithEvents lblAgentName As System.Windows.Forms.Label
    Friend WithEvents lblAgentNo As System.Windows.Forms.Label
    Friend WithEvents GroupBox2 As System.Windows.Forms.GroupBox
    Friend WithEvents lblExcelFile As System.Windows.Forms.Label
    Friend WithEvents lblInformation As System.Windows.Forms.Label
    Friend WithEvents ImportProgress As System.Windows.Forms.ProgressBar
End Class

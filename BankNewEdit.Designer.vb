<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BankNewEdit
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
        Me.txtAccountNo = New System.Windows.Forms.TextBox
        Me.txtBankName = New System.Windows.Forms.TextBox
        Me.txtBankAddress = New System.Windows.Forms.TextBox
        Me.dtDate = New System.Windows.Forms.DateTimePicker
        Me.cmbTaxOffice = New System.Windows.Forms.ComboBox
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.Label10 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label8 = New System.Windows.Forms.Label
        Me.Label7 = New System.Windows.Forms.Label
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtContactWeb = New System.Windows.Forms.TextBox
        Me.txtContacteMail = New System.Windows.Forms.TextBox
        Me.txtContactFax = New System.Windows.Forms.TextBox
        Me.txtContactPhone = New System.Windows.Forms.TextBox
        Me.txtContact = New System.Windows.Forms.TextBox
        Me.chkActive = New System.Windows.Forms.CheckBox
        Me.chkShow = New System.Windows.Forms.CheckBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.Label2 = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.Label4 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.LinkLabel2 = New System.Windows.Forms.LinkLabel
        Me.LinkLabel1 = New System.Windows.Forms.LinkLabel
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'txtAccountNo
        '
        Me.txtAccountNo.Location = New System.Drawing.Point(113, 30)
        Me.txtAccountNo.MaxLength = 10
        Me.txtAccountNo.Name = "txtAccountNo"
        Me.txtAccountNo.Size = New System.Drawing.Size(150, 21)
        Me.txtAccountNo.TabIndex = 1
        '
        'txtBankName
        '
        Me.txtBankName.Location = New System.Drawing.Point(113, 56)
        Me.txtBankName.MaxLength = 70
        Me.txtBankName.Name = "txtBankName"
        Me.txtBankName.Size = New System.Drawing.Size(275, 21)
        Me.txtBankName.TabIndex = 3
        '
        'txtBankAddress
        '
        Me.txtBankAddress.Location = New System.Drawing.Point(113, 82)
        Me.txtBankAddress.Multiline = True
        Me.txtBankAddress.Name = "txtBankAddress"
        Me.txtBankAddress.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.txtBankAddress.Size = New System.Drawing.Size(275, 62)
        Me.txtBankAddress.TabIndex = 5
        '
        'dtDate
        '
        Me.dtDate.Location = New System.Drawing.Point(113, 150)
        Me.dtDate.Name = "dtDate"
        Me.dtDate.Size = New System.Drawing.Size(150, 21)
        Me.dtDate.TabIndex = 7
        '
        'cmbTaxOffice
        '
        Me.cmbTaxOffice.DisplayMember = "TaxOffCode"
        Me.cmbTaxOffice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cmbTaxOffice.FormattingEnabled = True
        Me.cmbTaxOffice.Location = New System.Drawing.Point(113, 176)
        Me.cmbTaxOffice.Name = "cmbTaxOffice"
        Me.cmbTaxOffice.Size = New System.Drawing.Size(150, 21)
        Me.cmbTaxOffice.TabIndex = 9
        Me.cmbTaxOffice.ValueMember = "TaxOffCode"
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.Label10)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.txtContactWeb)
        Me.GroupBox1.Controls.Add(Me.txtContacteMail)
        Me.GroupBox1.Controls.Add(Me.txtContactFax)
        Me.GroupBox1.Controls.Add(Me.txtContactPhone)
        Me.GroupBox1.Controls.Add(Me.txtContact)
        Me.GroupBox1.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.GroupBox1.Location = New System.Drawing.Point(116, 203)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(272, 174)
        Me.GroupBox1.TabIndex = 5
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Bank Contact Details"
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label10.Location = New System.Drawing.Point(6, 139)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(93, 13)
        Me.Label10.TabIndex = 20
        Me.Label10.Text = "Coy We&b Address"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label9.Location = New System.Drawing.Point(6, 113)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(95, 13)
        Me.Label9.TabIndex = 18
        Me.Label9.Text = "Coy e&Mail Address"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label8.Location = New System.Drawing.Point(6, 87)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(87, 13)
        Me.Label8.TabIndex = 16
        Me.Label8.Text = "Coy Fa&x Number"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label7.Location = New System.Drawing.Point(6, 61)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(59, 13)
        Me.Label7.TabIndex = 14
        Me.Label7.Text = "Coy P&hone"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label6.Location = New System.Drawing.Point(6, 35)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(81, 13)
        Me.Label6.TabIndex = 12
        Me.Label6.Text = "Contact &Person"
        '
        'txtContactWeb
        '
        Me.txtContactWeb.Location = New System.Drawing.Point(116, 136)
        Me.txtContactWeb.MaxLength = 100
        Me.txtContactWeb.Name = "txtContactWeb"
        Me.txtContactWeb.Size = New System.Drawing.Size(150, 21)
        Me.txtContactWeb.TabIndex = 21
        '
        'txtContacteMail
        '
        Me.txtContacteMail.Location = New System.Drawing.Point(116, 110)
        Me.txtContacteMail.MaxLength = 100
        Me.txtContacteMail.Name = "txtContacteMail"
        Me.txtContacteMail.Size = New System.Drawing.Size(150, 21)
        Me.txtContacteMail.TabIndex = 19
        '
        'txtContactFax
        '
        Me.txtContactFax.Location = New System.Drawing.Point(116, 84)
        Me.txtContactFax.MaxLength = 20
        Me.txtContactFax.Name = "txtContactFax"
        Me.txtContactFax.Size = New System.Drawing.Size(150, 21)
        Me.txtContactFax.TabIndex = 17
        '
        'txtContactPhone
        '
        Me.txtContactPhone.Location = New System.Drawing.Point(116, 58)
        Me.txtContactPhone.MaxLength = 20
        Me.txtContactPhone.Name = "txtContactPhone"
        Me.txtContactPhone.Size = New System.Drawing.Size(150, 21)
        Me.txtContactPhone.TabIndex = 15
        '
        'txtContact
        '
        Me.txtContact.Location = New System.Drawing.Point(116, 32)
        Me.txtContact.MaxLength = 25
        Me.txtContact.Name = "txtContact"
        Me.txtContact.Size = New System.Drawing.Size(150, 21)
        Me.txtContact.TabIndex = 13
        '
        'chkActive
        '
        Me.chkActive.AutoSize = True
        Me.chkActive.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkActive.Location = New System.Drawing.Point(269, 154)
        Me.chkActive.Name = "chkActive"
        Me.chkActive.Size = New System.Drawing.Size(108, 17)
        Me.chkActive.TabIndex = 10
        Me.chkActive.Text = "Acco&unt is Active"
        Me.chkActive.UseVisualStyleBackColor = True
        '
        'chkShow
        '
        Me.chkShow.AutoSize = True
        Me.chkShow.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.chkShow.Location = New System.Drawing.Point(269, 176)
        Me.chkShow.Name = "chkShow"
        Me.chkShow.Size = New System.Drawing.Size(104, 17)
        Me.chkShow.TabIndex = 11
        Me.chkShow.Text = "Sho&w in Reports"
        Me.chkShow.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label1.Location = New System.Drawing.Point(15, 33)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(86, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "A&ccount Number"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label2.Location = New System.Drawing.Point(15, 59)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(60, 13)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Bank &Name"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label3.Location = New System.Drawing.Point(15, 85)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(85, 13)
        Me.Label3.TabIndex = 4
        Me.Label3.Text = "&Address of Bank"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label4.Location = New System.Drawing.Point(15, 154)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(72, 13)
        Me.Label4.TabIndex = 6
        Me.Label4.Text = "&Date Created"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.ForeColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label5.Location = New System.Drawing.Point(15, 177)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(98, 13)
        Me.Label5.TabIndex = 8
        Me.Label5.Text = "Nearest Tax &Office"
        '
        'LinkLabel2
        '
        Me.LinkLabel2.AutoSize = True
        Me.LinkLabel2.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LinkLabel2.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline
        Me.LinkLabel2.Location = New System.Drawing.Point(55, 393)
        Me.LinkLabel2.Name = "LinkLabel2"
        Me.LinkLabel2.Size = New System.Drawing.Size(42, 14)
        Me.LinkLabel2.TabIndex = 23
        Me.LinkLabel2.TabStop = True
        Me.LinkLabel2.Text = "Canc&el"
        '
        'LinkLabel1
        '
        Me.LinkLabel1.AutoSize = True
        Me.LinkLabel1.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LinkLabel1.LinkBehavior = System.Windows.Forms.LinkBehavior.NeverUnderline
        Me.LinkLabel1.Location = New System.Drawing.Point(13, 393)
        Me.LinkLabel1.Name = "LinkLabel1"
        Me.LinkLabel1.Size = New System.Drawing.Size(33, 14)
        Me.LinkLabel1.TabIndex = 22
        Me.LinkLabel1.TabStop = True
        Me.LinkLabel1.Text = "Sa&ve"
        '
        'frmBankNewEdit
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(405, 427)
        Me.Controls.Add(Me.LinkLabel2)
        Me.Controls.Add(Me.LinkLabel1)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.chkShow)
        Me.Controls.Add(Me.chkActive)
        Me.Controls.Add(Me.GroupBox1)
        Me.Controls.Add(Me.cmbTaxOffice)
        Me.Controls.Add(Me.dtDate)
        Me.Controls.Add(Me.txtBankAddress)
        Me.Controls.Add(Me.txtBankName)
        Me.Controls.Add(Me.txtAccountNo)
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MaximizeBox = False
        Me.MaximumSize = New System.Drawing.Size(421, 463)
        Me.MinimizeBox = False
        Me.MinimumSize = New System.Drawing.Size(421, 463)
        Me.Name = "frmBankNewEdit"
        Me.ShowInTaskbar = False
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Revenue Accounts Details"
        Me.TopMost = True
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents txtAccountNo As System.Windows.Forms.TextBox
    Friend WithEvents txtBankName As System.Windows.Forms.TextBox
    Friend WithEvents txtBankAddress As System.Windows.Forms.TextBox
    Friend WithEvents dtDate As System.Windows.Forms.DateTimePicker
    Friend WithEvents cmbTaxOffice As System.Windows.Forms.ComboBox
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txtContactFax As System.Windows.Forms.TextBox
    Friend WithEvents txtContactPhone As System.Windows.Forms.TextBox
    Friend WithEvents txtContact As System.Windows.Forms.TextBox
    Friend WithEvents txtContactWeb As System.Windows.Forms.TextBox
    Friend WithEvents txtContacteMail As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents chkActive As System.Windows.Forms.CheckBox
    Friend WithEvents chkShow As System.Windows.Forms.CheckBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents LinkLabel2 As System.Windows.Forms.LinkLabel
    Friend WithEvents LinkLabel1 As System.Windows.Forms.LinkLabel
End Class

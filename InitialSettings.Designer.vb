<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class InitialSettings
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(InitialSettings))
        Me.Label1 = New System.Windows.Forms.Label
        Me.txtSvrName = New System.Windows.Forms.TextBox
        Me.lblSave = New System.Windows.Forms.LinkLabel
        Me.lblCancel = New System.Windows.Forms.LinkLabel
        Me.txtSvrPW = New System.Windows.Forms.TextBox
        Me.lblPW = New System.Windows.Forms.Label
        Me.Label3 = New System.Windows.Forms.Label
        Me.txtSvrPWC = New System.Windows.Forms.TextBox
        Me.lblPWC = New System.Windows.Forms.Label
        Me.chkPassworded = New System.Windows.Forms.CheckBox
        Me.tabClient = New System.Windows.Forms.TabControl
        Me.TabPage1 = New System.Windows.Forms.TabPage
        Me.GroupBox1 = New System.Windows.Forms.GroupBox
        Me.txtClientPrf = New System.Windows.Forms.TextBox
        Me.Label9 = New System.Windows.Forms.Label
        Me.Label5 = New System.Windows.Forms.Label
        Me.txtClientURL = New System.Windows.Forms.TextBox
        Me.Label6 = New System.Windows.Forms.Label
        Me.txtClientaddress = New System.Windows.Forms.TextBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.txtClientName = New System.Windows.Forms.TextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.TabPage2 = New System.Windows.Forms.TabPage
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.tabClient.SuspendLayout()
        Me.TabPage1.SuspendLayout()
        Me.GroupBox1.SuspendLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(9, 75)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(91, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "SQL Server Name"
        '
        'txtSvrName
        '
        Me.txtSvrName.Location = New System.Drawing.Point(172, 75)
        Me.txtSvrName.Name = "txtSvrName"
        Me.txtSvrName.Size = New System.Drawing.Size(172, 21)
        Me.txtSvrName.TabIndex = 0
        '
        'lblSave
        '
        Me.lblSave.AutoSize = True
        Me.lblSave.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSave.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lblSave.Location = New System.Drawing.Point(374, 354)
        Me.lblSave.Name = "lblSave"
        Me.lblSave.Size = New System.Drawing.Size(36, 14)
        Me.lblSave.TabIndex = 8
        Me.lblSave.TabStop = True
        Me.lblSave.Text = "Save"
        '
        'lblCancel
        '
        Me.lblCancel.AutoSize = True
        Me.lblCancel.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCancel.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lblCancel.Location = New System.Drawing.Point(459, 354)
        Me.lblCancel.Name = "lblCancel"
        Me.lblCancel.Size = New System.Drawing.Size(46, 14)
        Me.lblCancel.TabIndex = 9
        Me.lblCancel.TabStop = True
        Me.lblCancel.Text = "Cancel"
        '
        'txtSvrPW
        '
        Me.txtSvrPW.Location = New System.Drawing.Point(172, 120)
        Me.txtSvrPW.Name = "txtSvrPW"
        Me.txtSvrPW.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtSvrPW.Size = New System.Drawing.Size(172, 21)
        Me.txtSvrPW.TabIndex = 2
        '
        'lblPW
        '
        Me.lblPW.AutoSize = True
        Me.lblPW.Location = New System.Drawing.Point(9, 120)
        Me.lblPW.Name = "lblPW"
        Me.lblPW.Size = New System.Drawing.Size(110, 13)
        Me.lblPW.TabIndex = 12
        Me.lblPW.Text = "SQL Server Password"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Maroon
        Me.Label3.Location = New System.Drawing.Point(8, 9)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(153, 23)
        Me.Label3.TabIndex = 22
        Me.Label3.Text = "Initial Settings"
        '
        'txtSvrPWC
        '
        Me.txtSvrPWC.Location = New System.Drawing.Point(172, 147)
        Me.txtSvrPWC.Name = "txtSvrPWC"
        Me.txtSvrPWC.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtSvrPWC.Size = New System.Drawing.Size(172, 21)
        Me.txtSvrPWC.TabIndex = 3
        '
        'lblPWC
        '
        Me.lblPWC.AutoSize = True
        Me.lblPWC.Location = New System.Drawing.Point(9, 147)
        Me.lblPWC.Name = "lblPWC"
        Me.lblPWC.Size = New System.Drawing.Size(150, 13)
        Me.lblPWC.TabIndex = 23
        Me.lblPWC.Text = "SQL Server Password Confirm"
        '
        'chkPassworded
        '
        Me.chkPassworded.AutoSize = True
        Me.chkPassworded.Location = New System.Drawing.Point(172, 102)
        Me.chkPassworded.Name = "chkPassworded"
        Me.chkPassworded.Size = New System.Drawing.Size(123, 17)
        Me.chkPassworded.TabIndex = 1
        Me.chkPassworded.Text = "Sever has Password"
        Me.chkPassworded.UseVisualStyleBackColor = True
        '
        'tabClient
        '
        Me.tabClient.Controls.Add(Me.TabPage1)
        Me.tabClient.Controls.Add(Me.TabPage2)
        Me.tabClient.Location = New System.Drawing.Point(12, 176)
        Me.tabClient.Name = "tabClient"
        Me.tabClient.SelectedIndex = 0
        Me.tabClient.Size = New System.Drawing.Size(497, 174)
        Me.tabClient.TabIndex = 27
        '
        'TabPage1
        '
        Me.TabPage1.Controls.Add(Me.GroupBox1)
        Me.TabPage1.Location = New System.Drawing.Point(4, 22)
        Me.TabPage1.Name = "TabPage1"
        Me.TabPage1.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage1.Size = New System.Drawing.Size(489, 148)
        Me.TabPage1.TabIndex = 0
        Me.TabPage1.Text = "Client Info"
        Me.TabPage1.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.txtClientPrf)
        Me.GroupBox1.Controls.Add(Me.Label9)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.txtClientURL)
        Me.GroupBox1.Controls.Add(Me.Label6)
        Me.GroupBox1.Controls.Add(Me.txtClientaddress)
        Me.GroupBox1.Controls.Add(Me.Label8)
        Me.GroupBox1.Controls.Add(Me.txtClientName)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Location = New System.Drawing.Point(7, 5)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(475, 137)
        Me.GroupBox1.TabIndex = 27
        Me.GroupBox1.TabStop = False
        '
        'txtClientPrf
        '
        Me.txtClientPrf.Location = New System.Drawing.Point(160, 103)
        Me.txtClientPrf.Name = "txtClientPrf"
        Me.txtClientPrf.Size = New System.Drawing.Size(305, 21)
        Me.txtClientPrf.TabIndex = 7
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(7, 103)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(125, 13)
        Me.Label9.TabIndex = 31
        Me.Label9.Text = "Client State/Name Prefix"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(7, 103)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(88, 13)
        Me.Label5.TabIndex = 32
        Me.Label5.Text = "Server Password"
        '
        'txtClientURL
        '
        Me.txtClientURL.Location = New System.Drawing.Point(160, 76)
        Me.txtClientURL.Name = "txtClientURL"
        Me.txtClientURL.Size = New System.Drawing.Size(305, 21)
        Me.txtClientURL.TabIndex = 6
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(7, 76)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(56, 13)
        Me.Label6.TabIndex = 29
        Me.Label6.Text = "Client URL"
        '
        'txtClientaddress
        '
        Me.txtClientaddress.Location = New System.Drawing.Point(160, 50)
        Me.txtClientaddress.Name = "txtClientaddress"
        Me.txtClientaddress.Size = New System.Drawing.Size(305, 21)
        Me.txtClientaddress.TabIndex = 5
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(7, 50)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(76, 13)
        Me.Label8.TabIndex = 26
        Me.Label8.Text = "Client Address"
        '
        'txtClientName
        '
        Me.txtClientName.Location = New System.Drawing.Point(160, 23)
        Me.txtClientName.Name = "txtClientName"
        Me.txtClientName.Size = New System.Drawing.Size(305, 21)
        Me.txtClientName.TabIndex = 4
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(7, 23)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(64, 13)
        Me.Label7.TabIndex = 22
        Me.Label7.Text = "Client Name"
        '
        'TabPage2
        '
        Me.TabPage2.Location = New System.Drawing.Point(4, 22)
        Me.TabPage2.Name = "TabPage2"
        Me.TabPage2.Padding = New System.Windows.Forms.Padding(3)
        Me.TabPage2.Size = New System.Drawing.Size(489, 148)
        Me.TabPage2.TabIndex = 1
        Me.TabPage2.Text = "Basics"
        Me.TabPage2.UseVisualStyleBackColor = True
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.eStarsPlus.My.Resources.Resources.lace13
        Me.PictureBox1.InitialImage = CType(resources.GetObject("PictureBox1.InitialImage"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(1, 2)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(526, 56)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 28
        Me.PictureBox1.TabStop = False
        '
        'InitialSettings
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(510, 373)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.tabClient)
        Me.Controls.Add(Me.chkPassworded)
        Me.Controls.Add(Me.txtSvrPWC)
        Me.Controls.Add(Me.lblPWC)
        Me.Controls.Add(Me.txtSvrPW)
        Me.Controls.Add(Me.lblPW)
        Me.Controls.Add(Me.lblSave)
        Me.Controls.Add(Me.lblCancel)
        Me.Controls.Add(Me.txtSvrName)
        Me.Controls.Add(Me.Label1)
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "InitialSettings"
        Me.Text = "Initial Settings"
        Me.tabClient.ResumeLayout(False)
        Me.TabPage1.ResumeLayout(False)
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents txtSvrName As System.Windows.Forms.TextBox
    Friend WithEvents lblSave As System.Windows.Forms.LinkLabel
    Friend WithEvents lblCancel As System.Windows.Forms.LinkLabel
    Friend WithEvents txtSvrPW As System.Windows.Forms.TextBox
    Friend WithEvents lblPW As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents txtSvrPWC As System.Windows.Forms.TextBox
    Friend WithEvents lblPWC As System.Windows.Forms.Label
    Friend WithEvents chkPassworded As System.Windows.Forms.CheckBox
    Friend WithEvents tabClient As System.Windows.Forms.TabControl
    Friend WithEvents TabPage1 As System.Windows.Forms.TabPage
    Friend WithEvents GroupBox1 As System.Windows.Forms.GroupBox
    Friend WithEvents txtClientPrf As System.Windows.Forms.TextBox
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents txtClientURL As System.Windows.Forms.TextBox
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents txtClientaddress As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtClientName As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents TabPage2 As System.Windows.Forms.TabPage
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
End Class

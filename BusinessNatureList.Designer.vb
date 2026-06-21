<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class BusinessNatureList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(BusinessNatureList))
        Me.lblDelete = New System.Windows.Forms.LinkLabel
        Me.LinkLabel5 = New System.Windows.Forms.LinkLabel
        Me.lblClose = New System.Windows.Forms.LinkLabel
        Me.lblEdit = New System.Windows.Forms.LinkLabel
        Me.lblNew = New System.Windows.Forms.LinkLabel
        Me.ltvStaffList = New System.Windows.Forms.ListView
        Me.BusinessCode = New System.Windows.Forms.ColumnHeader
        Me.BusinessDescription = New System.Windows.Forms.ColumnHeader
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.Label1 = New System.Windows.Forms.Label
        Me.lblStaffName = New System.Windows.Forms.Label
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblDelete
        '
        Me.lblDelete.AutoSize = True
        Me.lblDelete.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDelete.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lblDelete.Location = New System.Drawing.Point(222, 376)
        Me.lblDelete.Name = "lblDelete"
        Me.lblDelete.Size = New System.Drawing.Size(46, 14)
        Me.lblDelete.TabIndex = 30
        Me.lblDelete.TabStop = True
        Me.lblDelete.Text = "Delete"
        '
        'LinkLabel5
        '
        Me.LinkLabel5.AutoSize = True
        Me.LinkLabel5.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LinkLabel5.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.LinkLabel5.Location = New System.Drawing.Point(13, 376)
        Me.LinkLabel5.Name = "LinkLabel5"
        Me.LinkLabel5.Size = New System.Drawing.Size(37, 14)
        Me.LinkLabel5.TabIndex = 28
        Me.LinkLabel5.TabStop = True
        Me.LinkLabel5.Text = "Print"
        '
        'lblClose
        '
        Me.lblClose.AutoSize = True
        Me.lblClose.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClose.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lblClose.Location = New System.Drawing.Point(297, 376)
        Me.lblClose.Name = "lblClose"
        Me.lblClose.Size = New System.Drawing.Size(39, 14)
        Me.lblClose.TabIndex = 27
        Me.lblClose.TabStop = True
        Me.lblClose.Text = "Close"
        '
        'lblEdit
        '
        Me.lblEdit.AutoSize = True
        Me.lblEdit.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEdit.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lblEdit.Location = New System.Drawing.Point(185, 376)
        Me.lblEdit.Name = "lblEdit"
        Me.lblEdit.Size = New System.Drawing.Size(31, 14)
        Me.lblEdit.TabIndex = 26
        Me.lblEdit.TabStop = True
        Me.lblEdit.Text = "Edit"
        '
        'lblNew
        '
        Me.lblNew.AutoSize = True
        Me.lblNew.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNew.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lblNew.Location = New System.Drawing.Point(146, 376)
        Me.lblNew.Name = "lblNew"
        Me.lblNew.Size = New System.Drawing.Size(33, 14)
        Me.lblNew.TabIndex = 25
        Me.lblNew.TabStop = True
        Me.lblNew.Text = "New"
        '
        'ltvStaffList
        '
        Me.ltvStaffList.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.BusinessCode, Me.BusinessDescription})
        Me.ltvStaffList.FullRowSelect = True
        Me.ltvStaffList.GridLines = True
        Me.ltvStaffList.Location = New System.Drawing.Point(16, 83)
        Me.ltvStaffList.Name = "ltvStaffList"
        Me.ltvStaffList.Size = New System.Drawing.Size(320, 282)
        Me.ltvStaffList.TabIndex = 24
        Me.ltvStaffList.UseCompatibleStateImageBehavior = False
        Me.ltvStaffList.View = System.Windows.Forms.View.Details
        '
        'BusinessCode
        '
        Me.BusinessCode.Text = "Staff No"
        Me.BusinessCode.Width = 83
        '
        'BusinessDescription
        '
        Me.BusinessDescription.Text = "Business Description"
        Me.BusinessDescription.Width = 214
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.eStarsPlus.My.Resources.Resources.lace13
        Me.PictureBox1.InitialImage = CType(resources.GetObject("PictureBox1.InitialImage"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(-1, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(526, 56)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 32
        Me.PictureBox1.TabStop = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.SystemColors.ButtonFace
        Me.Label1.ForeColor = System.Drawing.Color.Maroon
        Me.Label1.Location = New System.Drawing.Point(281, 67)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(55, 13)
        Me.Label1.TabIndex = 34
        Me.Label1.Text = "List Count"
        '
        'lblStaffName
        '
        Me.lblStaffName.AutoSize = True
        Me.lblStaffName.BackColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblStaffName.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStaffName.ForeColor = System.Drawing.Color.Maroon
        Me.lblStaffName.Location = New System.Drawing.Point(12, 9)
        Me.lblStaffName.Name = "lblStaffName"
        Me.lblStaffName.Size = New System.Drawing.Size(209, 23)
        Me.lblStaffName.TabIndex = 33
        Me.lblStaffName.Text = "Business Description"
        '
        'BusinessNatureList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(349, 396)
        Me.Controls.Add(Me.lblStaffName)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.lblDelete)
        Me.Controls.Add(Me.LinkLabel5)
        Me.Controls.Add(Me.lblClose)
        Me.Controls.Add(Me.lblEdit)
        Me.Controls.Add(Me.lblNew)
        Me.Controls.Add(Me.ltvStaffList)
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Name = "BusinessNatureList"
        Me.Text = "BusinessNatureList"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents lblDelete As System.Windows.Forms.LinkLabel
    Friend WithEvents LinkLabel5 As System.Windows.Forms.LinkLabel
    Friend WithEvents lblClose As System.Windows.Forms.LinkLabel
    Friend WithEvents lblEdit As System.Windows.Forms.LinkLabel
    Friend WithEvents lblNew As System.Windows.Forms.LinkLabel
    Friend WithEvents ltvStaffList As System.Windows.Forms.ListView
    Friend WithEvents BusinessCode As System.Windows.Forms.ColumnHeader
    Friend WithEvents BusinessDescription As System.Windows.Forms.ColumnHeader
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lblStaffName As System.Windows.Forms.Label
End Class

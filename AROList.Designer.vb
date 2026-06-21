<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class AROList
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
        Me.components = New System.ComponentModel.Container
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(AROList))
        Me.ltvAROlist = New System.Windows.Forms.ListView
        Me.SN = New System.Windows.Forms.ColumnHeader
        Me.Code = New System.Windows.Forms.ColumnHeader
        Me.AROName = New System.Windows.Forms.ColumnHeader
        Me.Address = New System.Windows.Forms.ColumnHeader
        Me.ShowInReport = New System.Windows.Forms.ColumnHeader
        Me.lblNew = New System.Windows.Forms.LinkLabel
        Me.lblEdit = New System.Windows.Forms.LinkLabel
        Me.lblRefresh = New System.Windows.Forms.LinkLabel
        Me.lblClose = New System.Windows.Forms.LinkLabel
        Me.LinkLabel5 = New System.Windows.Forms.LinkLabel
        Me.lblDelete = New System.Windows.Forms.LinkLabel
        Me.Label1 = New System.Windows.Forms.Label
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.lblAROName = New System.Windows.Forms.Label
        Me.Timer1 = New System.Windows.Forms.Timer(Me.components)
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ltvAROlist
        '
        Me.ltvAROlist.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.SN, Me.Code, Me.AROName, Me.Address, Me.ShowInReport})
        Me.ltvAROlist.Font = New System.Drawing.Font("Microsoft Sans Serif", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ltvAROlist.ForeColor = System.Drawing.Color.Maroon
        Me.ltvAROlist.FullRowSelect = True
        Me.ltvAROlist.GridLines = True
        Me.ltvAROlist.Location = New System.Drawing.Point(9, 81)
        Me.ltvAROlist.Name = "ltvAROlist"
        Me.ltvAROlist.Size = New System.Drawing.Size(463, 249)
        Me.ltvAROlist.TabIndex = 0
        Me.ltvAROlist.UseCompatibleStateImageBehavior = False
        Me.ltvAROlist.View = System.Windows.Forms.View.Details
        '
        'SN
        '
        Me.SN.Text = "S/N"
        Me.SN.Width = 30
        '
        'Code
        '
        Me.Code.Text = "Code"
        '
        'AROName
        '
        Me.AROName.Text = "Name"
        Me.AROName.Width = 150
        '
        'Address
        '
        Me.Address.Text = "Address"
        Me.Address.Width = 150
        '
        'ShowInReport
        '
        Me.ShowInReport.Text = "Report"
        Me.ShowInReport.Width = 50
        '
        'lblNew
        '
        Me.lblNew.AutoSize = True
        Me.lblNew.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNew.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lblNew.Location = New System.Drawing.Point(192, 344)
        Me.lblNew.Name = "lblNew"
        Me.lblNew.Size = New System.Drawing.Size(33, 14)
        Me.lblNew.TabIndex = 1
        Me.lblNew.TabStop = True
        Me.lblNew.Text = "New"
        '
        'lblEdit
        '
        Me.lblEdit.AutoSize = True
        Me.lblEdit.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEdit.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lblEdit.Location = New System.Drawing.Point(232, 344)
        Me.lblEdit.Name = "lblEdit"
        Me.lblEdit.Size = New System.Drawing.Size(31, 14)
        Me.lblEdit.TabIndex = 2
        Me.lblEdit.TabStop = True
        Me.lblEdit.Text = "Edit"
        '
        'lblRefresh
        '
        Me.lblRefresh.AutoSize = True
        Me.lblRefresh.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRefresh.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lblRefresh.Location = New System.Drawing.Point(329, 344)
        Me.lblRefresh.Name = "lblRefresh"
        Me.lblRefresh.Size = New System.Drawing.Size(54, 14)
        Me.lblRefresh.TabIndex = 3
        Me.lblRefresh.TabStop = True
        Me.lblRefresh.Text = "Refresh"
        '
        'lblClose
        '
        Me.lblClose.AutoSize = True
        Me.lblClose.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClose.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lblClose.Location = New System.Drawing.Point(433, 344)
        Me.lblClose.Name = "lblClose"
        Me.lblClose.Size = New System.Drawing.Size(39, 14)
        Me.lblClose.TabIndex = 4
        Me.lblClose.TabStop = True
        Me.lblClose.Text = "Close"
        '
        'LinkLabel5
        '
        Me.LinkLabel5.AutoSize = True
        Me.LinkLabel5.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.LinkLabel5.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.LinkLabel5.Location = New System.Drawing.Point(6, 344)
        Me.LinkLabel5.Name = "LinkLabel5"
        Me.LinkLabel5.Size = New System.Drawing.Size(37, 14)
        Me.LinkLabel5.TabIndex = 5
        Me.LinkLabel5.TabStop = True
        Me.LinkLabel5.Text = "Print"
        '
        'lblDelete
        '
        Me.lblDelete.AutoSize = True
        Me.lblDelete.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDelete.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lblDelete.Location = New System.Drawing.Point(269, 344)
        Me.lblDelete.Name = "lblDelete"
        Me.lblDelete.Size = New System.Drawing.Size(46, 14)
        Me.lblDelete.TabIndex = 7
        Me.lblDelete.TabStop = True
        Me.lblDelete.Text = "Delete"
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.Transparent
        Me.Label1.Location = New System.Drawing.Point(424, 65)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(54, 13)
        Me.Label1.TabIndex = 8
        Me.Label1.Text = "List Count"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.eStarsPlus.My.Resources.Resources.lace13
        Me.PictureBox1.InitialImage = CType(resources.GetObject("PictureBox1.InitialImage"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(-1, 1)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(526, 56)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 17
        Me.PictureBox1.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Maroon
        Me.Label3.Location = New System.Drawing.Point(5, 9)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(93, 23)
        Me.Label3.TabIndex = 23
        Me.Label3.Text = "ARO List"
        '
        'lblAROName
        '
        Me.lblAROName.AutoSize = True
        Me.lblAROName.BackColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblAROName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAROName.Location = New System.Drawing.Point(6, 32)
        Me.lblAROName.Name = "lblAROName"
        Me.lblAROName.Size = New System.Drawing.Size(64, 13)
        Me.lblAROName.TabIndex = 24
        Me.lblAROName.Text = "List Count"
        '
        'Timer1
        '
        Me.Timer1.Enabled = True
        Me.Timer1.Interval = 15000
        '
        'AROList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(490, 365)
        Me.Controls.Add(Me.lblAROName)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.lblDelete)
        Me.Controls.Add(Me.LinkLabel5)
        Me.Controls.Add(Me.lblClose)
        Me.Controls.Add(Me.lblRefresh)
        Me.Controls.Add(Me.lblEdit)
        Me.Controls.Add(Me.lblNew)
        Me.Controls.Add(Me.ltvAROlist)
        Me.Controls.Add(Me.PictureBox1)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "AROList"
        Me.Text = "Area Revenue Office (ARO) List"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ltvAROlist As System.Windows.Forms.ListView
    Friend WithEvents lblNew As System.Windows.Forms.LinkLabel
    Friend WithEvents lblEdit As System.Windows.Forms.LinkLabel
    Friend WithEvents lblRefresh As System.Windows.Forms.LinkLabel
    Friend WithEvents lblClose As System.Windows.Forms.LinkLabel
    Friend WithEvents LinkLabel5 As System.Windows.Forms.LinkLabel
    Friend WithEvents SN As System.Windows.Forms.ColumnHeader
    Friend WithEvents Code As System.Windows.Forms.ColumnHeader
    Friend WithEvents AROName As System.Windows.Forms.ColumnHeader
    Friend WithEvents Address As System.Windows.Forms.ColumnHeader
    Friend WithEvents ShowInReport As System.Windows.Forms.ColumnHeader
    Friend WithEvents lblDelete As System.Windows.Forms.LinkLabel
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents lblAROName As System.Windows.Forms.Label
    Friend WithEvents Timer1 As System.Windows.Forms.Timer
End Class

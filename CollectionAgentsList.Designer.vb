<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CollectionAgentsList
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(CollectionAgentsList))
        Me.ltvAgentList = New System.Windows.Forms.ListView
        Me.AgentNo = New System.Windows.Forms.ColumnHeader
        Me.AROName = New System.Windows.Forms.ColumnHeader
        Me.Address = New System.Windows.Forms.ColumnHeader
        Me.DateIn = New System.Windows.Forms.ColumnHeader
        Me.BusinessNature = New System.Windows.Forms.ColumnHeader
        Me.lblListCount = New System.Windows.Forms.Label
        Me.lblDelete = New System.Windows.Forms.LinkLabel
        Me.lblPrint = New System.Windows.Forms.LinkLabel
        Me.lblClose = New System.Windows.Forms.LinkLabel
        Me.lblRefresh = New System.Windows.Forms.LinkLabel
        Me.lblEdit = New System.Windows.Forms.LinkLabel
        Me.lblNew = New System.Windows.Forms.LinkLabel
        Me.lblStaffList = New System.Windows.Forms.LinkLabel
        Me.PictureBox1 = New System.Windows.Forms.PictureBox
        Me.Label3 = New System.Windows.Forms.Label
        Me.lblAgentName = New System.Windows.Forms.Label
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'ltvAgentList
        '
        Me.ltvAgentList.Columns.AddRange(New System.Windows.Forms.ColumnHeader() {Me.AgentNo, Me.AROName, Me.Address, Me.DateIn, Me.BusinessNature})
        Me.ltvAgentList.Font = New System.Drawing.Font("Tahoma", 6.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ltvAgentList.FullRowSelect = True
        Me.ltvAgentList.GridLines = True
        Me.ltvAgentList.Location = New System.Drawing.Point(4, 62)
        Me.ltvAgentList.Name = "ltvAgentList"
        Me.ltvAgentList.Size = New System.Drawing.Size(672, 357)
        Me.ltvAgentList.TabIndex = 1
        Me.ltvAgentList.UseCompatibleStateImageBehavior = False
        Me.ltvAgentList.View = System.Windows.Forms.View.Details
        '
        'AgentNo
        '
        Me.AgentNo.Text = "Agent No"
        Me.AgentNo.Width = 70
        '
        'AROName
        '
        Me.AROName.Text = "Name"
        Me.AROName.Width = 200
        '
        'Address
        '
        Me.Address.Text = "Address"
        Me.Address.Width = 180
        '
        'DateIn
        '
        Me.DateIn.Text = "Date"
        Me.DateIn.Width = 70
        '
        'BusinessNature
        '
        Me.BusinessNature.Text = "Business Nature"
        Me.BusinessNature.Width = 130
        '
        'lblListCount
        '
        Me.lblListCount.AutoSize = True
        Me.lblListCount.ForeColor = System.Drawing.Color.Maroon
        Me.lblListCount.Location = New System.Drawing.Point(584, 41)
        Me.lblListCount.Name = "lblListCount"
        Me.lblListCount.Size = New System.Drawing.Size(136, 13)
        Me.lblListCount.TabIndex = 16
        Me.lblListCount.Text = "Record ..... of ...... Count"
        '
        'lblDelete
        '
        Me.lblDelete.AutoSize = True
        Me.lblDelete.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblDelete.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lblDelete.Location = New System.Drawing.Point(304, 430)
        Me.lblDelete.Name = "lblDelete"
        Me.lblDelete.Size = New System.Drawing.Size(46, 14)
        Me.lblDelete.TabIndex = 15
        Me.lblDelete.TabStop = True
        Me.lblDelete.Text = "Delete"
        '
        'lblPrint
        '
        Me.lblPrint.AutoSize = True
        Me.lblPrint.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPrint.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lblPrint.Location = New System.Drawing.Point(4, 430)
        Me.lblPrint.Name = "lblPrint"
        Me.lblPrint.Size = New System.Drawing.Size(37, 14)
        Me.lblPrint.TabIndex = 13
        Me.lblPrint.TabStop = True
        Me.lblPrint.Text = "Print"
        '
        'lblClose
        '
        Me.lblClose.AutoSize = True
        Me.lblClose.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblClose.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lblClose.Location = New System.Drawing.Point(637, 430)
        Me.lblClose.Name = "lblClose"
        Me.lblClose.Size = New System.Drawing.Size(39, 14)
        Me.lblClose.TabIndex = 12
        Me.lblClose.TabStop = True
        Me.lblClose.Text = "Close"
        '
        'lblRefresh
        '
        Me.lblRefresh.AutoSize = True
        Me.lblRefresh.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblRefresh.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lblRefresh.Location = New System.Drawing.Point(576, 430)
        Me.lblRefresh.Name = "lblRefresh"
        Me.lblRefresh.Size = New System.Drawing.Size(54, 14)
        Me.lblRefresh.TabIndex = 11
        Me.lblRefresh.TabStop = True
        Me.lblRefresh.Text = "Refresh"
        '
        'lblEdit
        '
        Me.lblEdit.AutoSize = True
        Me.lblEdit.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblEdit.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lblEdit.Location = New System.Drawing.Point(267, 430)
        Me.lblEdit.Name = "lblEdit"
        Me.lblEdit.Size = New System.Drawing.Size(31, 14)
        Me.lblEdit.TabIndex = 10
        Me.lblEdit.TabStop = True
        Me.lblEdit.Text = "Edit"
        '
        'lblNew
        '
        Me.lblNew.AutoSize = True
        Me.lblNew.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblNew.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lblNew.Location = New System.Drawing.Point(228, 430)
        Me.lblNew.Name = "lblNew"
        Me.lblNew.Size = New System.Drawing.Size(33, 14)
        Me.lblNew.TabIndex = 9
        Me.lblNew.TabStop = True
        Me.lblNew.Text = "New"
        '
        'lblStaffList
        '
        Me.lblStaffList.AutoSize = True
        Me.lblStaffList.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStaffList.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lblStaffList.Location = New System.Drawing.Point(356, 430)
        Me.lblStaffList.Name = "lblStaffList"
        Me.lblStaffList.Size = New System.Drawing.Size(60, 14)
        Me.lblStaffList.TabIndex = 17
        Me.lblStaffList.TabStop = True
        Me.lblStaffList.Text = "StaffList"
        '
        'PictureBox1
        '
        Me.PictureBox1.Image = Global.eStarsPlus.My.Resources.Resources.lace13
        Me.PictureBox1.InitialImage = CType(resources.GetObject("PictureBox1.InitialImage"), System.Drawing.Image)
        Me.PictureBox1.Location = New System.Drawing.Point(0, 0)
        Me.PictureBox1.Name = "PictureBox1"
        Me.PictureBox1.Size = New System.Drawing.Size(679, 56)
        Me.PictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage
        Me.PictureBox1.TabIndex = 33
        Me.PictureBox1.TabStop = False
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label3.Font = New System.Drawing.Font("Tahoma", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.Color.Maroon
        Me.Label3.Location = New System.Drawing.Point(3, 9)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(117, 23)
        Me.Label3.TabIndex = 34
        Me.Label3.Text = "Agents List"
        '
        'lblAgentName
        '
        Me.lblAgentName.AutoSize = True
        Me.lblAgentName.BackColor = System.Drawing.Color.FromArgb(CType(CType(153, Byte), Integer), CType(CType(205, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.lblAgentName.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAgentName.Location = New System.Drawing.Point(4, 41)
        Me.lblAgentName.Name = "lblAgentName"
        Me.lblAgentName.Size = New System.Drawing.Size(64, 13)
        Me.lblAgentName.TabIndex = 35
        Me.lblAgentName.Text = "List Count"
        '
        'CollectionAgentsList
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(680, 452)
        Me.Controls.Add(Me.lblAgentName)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.lblListCount)
        Me.Controls.Add(Me.PictureBox1)
        Me.Controls.Add(Me.lblStaffList)
        Me.Controls.Add(Me.lblDelete)
        Me.Controls.Add(Me.lblPrint)
        Me.Controls.Add(Me.lblClose)
        Me.Controls.Add(Me.lblRefresh)
        Me.Controls.Add(Me.lblEdit)
        Me.Controls.Add(Me.lblNew)
        Me.Controls.Add(Me.ltvAgentList)
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Name = "CollectionAgentsList"
        Me.Text = "CollectionsAgent"
        CType(Me.PictureBox1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents ltvAgentList As System.Windows.Forms.ListView
    Friend WithEvents AgentNo As System.Windows.Forms.ColumnHeader
    Friend WithEvents AROName As System.Windows.Forms.ColumnHeader
    Friend WithEvents Address As System.Windows.Forms.ColumnHeader
    Friend WithEvents DateIn As System.Windows.Forms.ColumnHeader
    Friend WithEvents lblListCount As System.Windows.Forms.Label
    Friend WithEvents lblDelete As System.Windows.Forms.LinkLabel
    Friend WithEvents lblPrint As System.Windows.Forms.LinkLabel
    Friend WithEvents lblClose As System.Windows.Forms.LinkLabel
    Friend WithEvents lblRefresh As System.Windows.Forms.LinkLabel
    Friend WithEvents lblEdit As System.Windows.Forms.LinkLabel
    Friend WithEvents lblNew As System.Windows.Forms.LinkLabel
    Friend WithEvents BusinessNature As System.Windows.Forms.ColumnHeader
    Friend WithEvents lblStaffList As System.Windows.Forms.LinkLabel
    Friend WithEvents PictureBox1 As System.Windows.Forms.PictureBox
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents lblAgentName As System.Windows.Forms.Label
End Class

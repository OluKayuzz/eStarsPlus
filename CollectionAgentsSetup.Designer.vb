<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class CollectionAgentsSetup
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
        Me.cboBusinessNature = New System.Windows.Forms.ComboBox
        Me.BusNatureBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.txtFaxNo = New System.Windows.Forms.TextBox
        Me.Label4 = New System.Windows.Forms.Label
        Me.txtPhoneNo = New System.Windows.Forms.TextBox
        Me.Label5 = New System.Windows.Forms.Label
        Me.Label9 = New System.Windows.Forms.Label
        Me.txtAddress = New System.Windows.Forms.TextBox
        Me.Label8 = New System.Windows.Forms.Label
        Me.txtName = New System.Windows.Forms.TextBox
        Me.Label7 = New System.Windows.Forms.Label
        Me.cmdBusNatSetup = New System.Windows.Forms.Button
        Me.cboARO = New System.Windows.Forms.ComboBox
        Me.TaxOfficeBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        Me.Label1 = New System.Windows.Forms.Label
        Me.lblSave = New System.Windows.Forms.LinkLabel
        Me.lblCancel = New System.Windows.Forms.LinkLabel
        Me.EStarsDataSetBindingSource = New System.Windows.Forms.BindingSource(Me.components)
        CType(Me.BusNatureBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.TaxOfficeBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.EStarsDataSetBindingSource, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'cboBusinessNature
        '
        Me.cboBusinessNature.DataSource = Me.BusNatureBindingSource
        Me.cboBusinessNature.DisplayMember = "Description"
        Me.cboBusinessNature.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboBusinessNature.FormattingEnabled = True
        Me.cboBusinessNature.Location = New System.Drawing.Point(124, 150)
        Me.cboBusinessNature.Name = "cboBusinessNature"
        Me.cboBusinessNature.Size = New System.Drawing.Size(224, 21)
        Me.cboBusinessNature.TabIndex = 56
        '
        'BusNatureBindingSource
        '
        Me.BusNatureBindingSource.DataMember = "BusNature"
        '
        'EStarsDataSet1
        '
        '
        'txtFaxNo
        '
        Me.txtFaxNo.Location = New System.Drawing.Point(124, 204)
        Me.txtFaxNo.Name = "txtFaxNo"
        Me.txtFaxNo.Size = New System.Drawing.Size(224, 21)
        Me.txtFaxNo.TabIndex = 53
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(24, 204)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(45, 13)
        Me.Label4.TabIndex = 55
        Me.Label4.Text = "Fax No."
        '
        'txtPhoneNo
        '
        Me.txtPhoneNo.Location = New System.Drawing.Point(124, 177)
        Me.txtPhoneNo.Name = "txtPhoneNo"
        Me.txtPhoneNo.Size = New System.Drawing.Size(224, 21)
        Me.txtPhoneNo.TabIndex = 52
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(24, 177)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(57, 13)
        Me.Label5.TabIndex = 54
        Me.Label5.Text = "Phone No."
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Location = New System.Drawing.Point(24, 150)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(84, 13)
        Me.Label9.TabIndex = 51
        Me.Label9.Text = "Business Nature"
        '
        'txtAddress
        '
        Me.txtAddress.Location = New System.Drawing.Point(124, 68)
        Me.txtAddress.Multiline = True
        Me.txtAddress.Name = "txtAddress"
        Me.txtAddress.Size = New System.Drawing.Size(224, 47)
        Me.txtAddress.TabIndex = 48
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(24, 68)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(46, 13)
        Me.Label8.TabIndex = 50
        Me.Label8.Text = "Address"
        '
        'txtName
        '
        Me.txtName.Location = New System.Drawing.Point(124, 41)
        Me.txtName.Name = "txtName"
        Me.txtName.Size = New System.Drawing.Size(224, 21)
        Me.txtName.TabIndex = 47
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(24, 41)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(34, 13)
        Me.Label7.TabIndex = 49
        Me.Label7.Text = "Name"
        '
        'cmdBusNatSetup
        '
        Me.cmdBusNatSetup.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.cmdBusNatSetup.Location = New System.Drawing.Point(356, 148)
        Me.cmdBusNatSetup.Name = "cmdBusNatSetup"
        Me.cmdBusNatSetup.Size = New System.Drawing.Size(28, 23)
        Me.cmdBusNatSetup.TabIndex = 57
        Me.cmdBusNatSetup.Text = "..."
        Me.cmdBusNatSetup.UseVisualStyleBackColor = True
        '
        'cboARO
        '
        Me.cboARO.DataSource = Me.TaxOfficeBindingSource
        Me.cboARO.DisplayMember = "StationName"
        Me.cboARO.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.cboARO.FormattingEnabled = True
        Me.cboARO.Location = New System.Drawing.Point(124, 122)
        Me.cboARO.Name = "cboARO"
        Me.cboARO.Size = New System.Drawing.Size(224, 21)
        Me.cboARO.TabIndex = 59
        '
        'TaxOfficeBindingSource
        '
        Me.TaxOfficeBindingSource.DataMember = "TaxOffice"
        '
        'EStarsDataSet
        '
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(24, 122)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(29, 13)
        Me.Label1.TabIndex = 58
        Me.Label1.Text = "ARO"
        '
        'lblSave
        '
        Me.lblSave.AutoSize = True
        Me.lblSave.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSave.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lblSave.Location = New System.Drawing.Point(236, 234)
        Me.lblSave.Name = "lblSave"
        Me.lblSave.Size = New System.Drawing.Size(36, 14)
        Me.lblSave.TabIndex = 61
        Me.lblSave.TabStop = True
        Me.lblSave.Text = "Save"
        '
        'lblCancel
        '
        Me.lblCancel.AutoSize = True
        Me.lblCancel.Font = New System.Drawing.Font("Tahoma", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblCancel.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline
        Me.lblCancel.Location = New System.Drawing.Point(302, 234)
        Me.lblCancel.Name = "lblCancel"
        Me.lblCancel.Size = New System.Drawing.Size(46, 14)
        Me.lblCancel.TabIndex = 60
        Me.lblCancel.TabStop = True
        Me.lblCancel.Text = "Cancel"
        '
        'TaxOfficeTableAdapter
        '
        '
        'EStarsDataSetBindingSource
        '
        Me.EStarsDataSetBindingSource.Position = 0
        '
        'BusNatureTableAdapter
        '
        '
        'CollectionAgentsSetup
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(396, 254)
        Me.Controls.Add(Me.lblSave)
        Me.Controls.Add(Me.lblCancel)
        Me.Controls.Add(Me.cboARO)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.cmdBusNatSetup)
        Me.Controls.Add(Me.cboBusinessNature)
        Me.Controls.Add(Me.txtFaxNo)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtPhoneNo)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.txtAddress)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.txtName)
        Me.Controls.Add(Me.Label7)
        Me.Font = New System.Drawing.Font("Tahoma", 8.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "CollectionAgentsSetup"
        Me.Text = "CollectionsAgentSetup"
        CType(Me.BusNatureBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.TaxOfficeBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.EStarsDataSetBindingSource, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents cboBusinessNature As System.Windows.Forms.ComboBox
    Friend WithEvents txtFaxNo As System.Windows.Forms.TextBox
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents txtPhoneNo As System.Windows.Forms.TextBox
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents txtAddress As System.Windows.Forms.TextBox
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents txtName As System.Windows.Forms.TextBox
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents cmdBusNatSetup As System.Windows.Forms.Button
    Friend WithEvents cboARO As System.Windows.Forms.ComboBox
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents lblSave As System.Windows.Forms.LinkLabel
    Friend WithEvents lblCancel As System.Windows.Forms.LinkLabel
    Friend WithEvents TaxOfficeBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents EStarsDataSetBindingSource As System.Windows.Forms.BindingSource
    Friend WithEvents BusNatureBindingSource As System.Windows.Forms.BindingSource
End Class

Public Class DeductionNewEdit

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        ' first check if item already exist in the list before adding
        Dim xDedItem As New ListViewItem
        If deductAddFlag = False Then ' validate this only when adding new record
            For i = 0 To Reliefs.lvwReliefs.Items.Count - 1
                xDedItem = Deductions.lvwDeductions.Items(i)
                If xDedItem.SubItems(1).Text = cmbDeductionsList.Text Then
                    MessageBox.Show("Item already exists in the List", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    cmbDeductionsList.Focus()
                    Exit Sub
                End If
            Next
        End If
        If Deductions.lvwDeductions.Items.Count - 1 = 5 Then Exit Sub ' silence here I'll address later (more fields will be created in table)
        ' ready to add new record
        Dim NewDedItem As New ListViewItem
        NewDedItem.Text = Deductions.lvwDeductions.Items.Count + 1
        NewDedItem.SubItems.Add(cmbDeductionsList.Text)
        NewDedItem.SubItems.Add(Val(txtRate.Text))
        ' merge all selected variables together
        Dim allSelections As String = ""
        For x = 0 To chkVariableList.CheckedItems.Count - 1
            allSelections = allSelections & chkVariableList.CheckedItems(x).ToString & ","
        Next x
        ' remove last character if it's a comma
        If Microsoft.VisualBasic.Right(allSelections, 1) = "," Then
            allSelections = Microsoft.VisualBasic.Left(allSelections, Len(allSelections) - 1)
        End If
        NewDedItem.SubItems.Add(allSelections)
        Deductions.lvwDeductions.Items.Add(NewDedItem)
        Deductions.LinkLabel1.Text = "Sa&ve"
        cmbDeductionsList.Text = ""
        txtRate.Text = ""
        chkVariableList.Refresh()
    End Sub

    Private Sub frmDeductionNewEdit_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.ForeColor = Color.FromArgb(ColorRed, ColorGreen, ColorBlue)
        Dim rstLoader As New ADODB.Recordset
        rstLoader.Open("Select * from Deductions", Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        chkVariableList.Items.Clear()
        For i = 0 To 8
            chkVariableList.Items.Add(rstLoader.Fields(i).Name)
        Next
        rstLoader.Close()
    End Sub

    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Me.Close()
    End Sub
End Class
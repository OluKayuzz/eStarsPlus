Public Class BudgetNewEdit

    Private Sub frmBudgetNewEdit_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.ForeColor = Color.FromArgb(ColorRed, ColorGreen, ColorBlue)
        ' populate the description combo from Revenue Item
        Dim xPop As New ADODB.Recordset
        xPop.Open("Select * from Revenuetype order by Description", Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        cmbDescription.Items.Clear()
        With xPop
            While Not .EOF
                cmbDescription.Items.Add(.Fields(2).Value)
                .MoveNext()
            End While
        End With
        xPop.Close()
        If budgetAddFlag = False Then
            'txtRevCode.Text = MemArray(0, 0) 'xCode
            cmbDescription.Text = MemArray(1, 3) 'xDescription
            txtMonthly.Text = RemoveComma(MemArray(2, 3))
            txtAnnual.Text = RemoveComma(MemArray(3, 3))
        End If

    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        ' save changes to file
        If cmbDescription.Text = "" Then
            MsgBox("Blank Revenue Description not allowed", MsgBoxStyle.Critical, "Error")
            cmbDescription.Focus()
        End If
        ' check if it already exist
        Dim xItem As ListViewItem

        For i = 0 To Budget.lvwBudget.Items.Count - 1
            xItem = Budget.lvwBudget.Items(i)
            If xItem.SubItems(2).Text = cmbDescription.Text Then
                MessageBox.Show("Revenue Code already in List", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                cmbDescription.Focus()
                Exit Sub
            End If
        Next
        Dim rsChanges As New ADODB.Recordset, rsRevenue As New ADODB.Recordset
        rsRevenue.Open("Select * from RevenueType", Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        Dim newBudgetItem As New ListViewItem
        newBudgetItem.Text = Budget.lvwBudget.Items.Count + 1
        newBudgetItem.SubItems.Add(GetCode(rsRevenue, "Description", cmbDescription.Text, 1))
        newBudgetItem.SubItems.Add(cmbDescription.Text)
        newBudgetItem.SubItems.Add(Format(Val(txtMonthly.Text), "#,##0.00"))
        newBudgetItem.SubItems.Add(Format(Val(txtAnnual.Text), "#,##0.00"))
        Budget.lvwBudget.Items.Add(newBudgetItem)
        Budget.LinkLabel1.Text = "&Save"
        cmbDescription.Text = ""
        txtAnnual.Text = ""
        txtMonthly.Text = ""
        cmbDescription.Focus()
    End Sub

    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Me.Close()
    End Sub

    Private Sub txtMonthly_ModifiedChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtMonthly.ModifiedChanged

    End Sub

    Private Sub txtMonthly_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtMonthly.TextChanged
        txtAnnual.Text = Val(txtMonthly.Text) * 12
    End Sub
End Class
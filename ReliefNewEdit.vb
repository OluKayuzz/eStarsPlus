Public Class ReliefNewEdit

    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Me.Close()
    End Sub

    Private Sub frmReliefNewEdit_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        cmbPersons.Items.Clear()
        For i = 1 To 100
            cmbPersons.Items.Add(i)
        Next
        If reliefEditFlag = False Then
            cmbReliefItem.Text = MemArray(0, 2)
            txtAmount.Text = MemArray(1, 2)
            cmbPersons.Text = MemArray(2, 2)
            txtPerc.Text = MemArray(3, 2)
            cmbVariable.Text = MemArray(4, 2)
        End If

    End Sub

    Private Sub cmbReliefType_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbReliefType.SelectedIndexChanged
        Select Case cmbReliefType.Text
            Case "Fixed"
                cmbVariable.Enabled = False
                txtPerc.Enabled = False
                txtAmount.Enabled = True
                txtAmount.Focus()
            Case "Variable"
                cmbVariable.Enabled = True
                txtPerc.Enabled = True
                txtAmount.Enabled = False
                txtPerc.Focus()
            Case "Both"
                cmbVariable.Enabled = True
                txtPerc.Enabled = True
                txtAmount.Enabled = True
                txtAmount.Focus()
        End Select
    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        'to add this entry to the list view, we must
        ' 1 - check if entry already added
        ' 2 - Check that the right items are selected
        Dim dItem As ListViewItem
        If reliefEditFlag = False Then ' validate this only when adding new record
            For i = 0 To Reliefs.lvwReliefs.Items.Count - 1
                dItem = Reliefs.lvwReliefs.Items(i)
                If dItem.SubItems(1).Text = cmbReliefItem.Text Then
                    MessageBox.Show("Item already exists in the List", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    cmbReliefItem.Focus()
                    Exit Sub
                End If
            Next
        End If
        '
        If cmbReliefType.Text = "Fixed" And Val(txtAmount.Text) <= 0 Then
            MessageBox.Show("Invalid Amount not Accepted", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            txtAmount.Focus()
            Exit Sub
        End If
        If cmbReliefType.Text = "Variable" And (cmbVariable.Text = "" Or Val(txtPerc.Text) <= 0) Then
            MessageBox.Show("Please make sure the Percentage and Variable are in place", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            cmbVariable.Focus()
            Exit Sub
        End If
        ' now lets add it to the listview
        ' first delete the edited row from the database
        If reliefEditFlag = True Then
            Cnn.Execute("Delete from relieftable where charindex(" & cmbReliefItem.Text & ",querylink)> 0")
            ' it is assumed it has been removed from the listview
        End If
        Dim NewReliefItem As New ListViewItem
        NewReliefItem.Text = Reliefs.lvwReliefs.Items.Count + 1
        NewReliefItem.SubItems.Add(cmbReliefItem.Text)
        NewReliefItem.SubItems.Add(txtAmount.Text)
        NewReliefItem.SubItems.Add(cmbPersons.Text)
        NewReliefItem.SubItems.Add(txtPerc.Text)
        NewReliefItem.SubItems.Add(cmbVariable.Text)
        Reliefs.lvwReliefs.Items.Add(NewReliefItem)
        Reliefs.LinkLabel1.Text = "&Save"
        ' clear the objects again
        cmbReliefItem.Text = ""
        cmbReliefType.Text = ""
        txtAmount.Text = ""
        txtPerc.Text = ""
        cmbPersons.Text = ""
        cmbVariable.Text = ""
    End Sub
End Class
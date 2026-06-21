Public Class TaxTable
    Dim rstTaxTable As New ADODB.Recordset
    Dim LastPos As Integer, LastHighRange As Single, LastCumPayable As Single, LastLowRange As Single
    Private Sub frmTaxTable_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        For i = 1980 To Year(Today) + 1
            cmbYear.Items.Add(i)
        Next
    End Sub

    Private Sub BackgroundWorker1_DoWork(ByVal sender As System.Object, ByVal e As System.ComponentModel.DoWorkEventArgs)

    End Sub

    Private Sub cmbYear_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbYear.SelectedIndexChanged
        rstTaxTable.Open("select * from TaxTable where year=" & Val(cmbYear.Text), Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        lvwTaxTable.Items.Clear()
        Dim canter As Integer = 0
        While Not rstTaxTable.EOF
            Dim viewItem As New ListViewItem
            canter = canter + 1

            viewItem.Text = canter
            viewItem.SubItems.Add(rstTaxTable.Fields(7).Value)
            viewItem.SubItems.Add(rstTaxTable.Fields(3).Value * 100)
            viewItem.SubItems.Add(rstTaxTable.Fields(5).Value)
            viewItem.SubItems.Add(rstTaxTable.Fields(1).Value)
            viewItem.SubItems.Add(rstTaxTable.Fields(2).Value)
            viewItem.SubItems.Add(rstTaxTable.Fields(4).Value)
            lvwTaxTable.Items.Add(viewItem)
            LastHighRange = rstTaxTable.Fields(2).Value
            LastPos = canter
            rstTaxTable.MoveNext()
            lnkDelete.Enabled = True
        End While
        rstTaxTable.Close()
    End Sub

    Private Sub LinkLabel5_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkDelete.LinkClicked
        If MessageBox.Show("Permanently Delete Tax Table for " & cmbYear.Text, "Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question) = Windows.Forms.DialogResult.Yes Then
            Cnn.Execute("Delete from TaxTable Where Year=" & Val(cmbYear.Text))
            lvwTaxTable.Items.Clear()
            LastPos = LastHighRange = LastCumPayable = LastLowRange = 0
        End If
    End Sub

    Private Sub lnkAdd_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkAdd.LinkClicked
        ' canot save if year is not selected
        If cmbYear.Text = "" Then
            MessageBox.Show("Please select assessment Year", "Wait", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            cmbYear.Focus()
            Exit Sub
        End If
        If txtTaxBand.Text = "" Or Val(txtTaxBand.Text) = 0 Or Val(txtTaxBand.Text) < 0 Then
            MessageBox.Show("Please enter a valid amount in the Tax Band", "Wait", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtTaxBand.Focus()
            Exit Sub
        End If
        If txtRate.Text = "" Or Val(txtRate.Text) = 0 Or Val(txtRate.Text) < 0 Then
            MessageBox.Show("Please enter a valid Rate", "Wait", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtRate.Focus()
            Exit Sub
        End If
        ' check if the HRange is ) which signifies that the table is already loaded with a 
        ' tax table. Reject the request
        If LastHighRange = 0 And LastPos > 1 Then
            MessageBox.Show("You cannot add to this Table because it already contains" & Chr(13) & _
                            LastPos & " Lines of closed Tax Table Definitions", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
            Exit Sub
        End If
        ' ready to add to the list
        ' first check that the user did not select Last band option as first option
        If chkLastBand.Checked = True And LastCumPayable = 0 Then
            MessageBox.Show("Your first line cannot be the Last Band", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            chkLastBand.Focus()
            Exit Sub
        End If
        ' add item to listview
        Dim newItem As New ListViewItem
        LastPos = LastPos + 1
        newItem.Text = LastPos
        newItem.SubItems.Add(txtTaxBand.Text)
        newItem.SubItems.Add(Val(txtRate.Text))
        If LastCumPayable = 0 Then
            LastCumPayable = Val(txtTaxBand.Text) * (Val(txtRate.Text) / 100)
        Else
            LastCumPayable = LastCumPayable + (Val(txtTaxBand.Text) * (Val(txtRate.Text) / 100))
        End If
        newItem.SubItems.Add(LastCumPayable)
        If LastPos = 1 Then
            LastLowRange = 0
        Else
            LastLowRange = LastHighRange + 0.01
        End If
        If chkLastBand.Checked = True Then
            LastHighRange = 0
        Else
            LastHighRange = Val(txtTaxBand.Text) + LastHighRange
        End If
        newItem.SubItems.Add(LastLowRange)
        newItem.SubItems.Add(LastHighRange)
        newItem.SubItems.Add(Val(txtTaxBand.Text) * (Val(txtRate.Text) / 100))
        lvwTaxTable.Items.Add(newItem)
        lnkSave.Enabled = True
    End Sub

    Private Sub lnkSave_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkSave.LinkClicked
        ' data ready to be saved into the table
        Dim xItem As ListViewItem
        rstTaxTable.Open("Select * from TaxTable where year=" & Val(cmbYear.Text), Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        For i = 0 To lvwTaxTable.Items.Count - 1
            xItem = lvwTaxTable.Items(i)
            With rstTaxTable
                .AddNew()
                .Fields(7).Value = Val(xItem.SubItems(1).Text)
                .Fields(3).Value = Val(xItem.SubItems(2).Text)
                .Fields(5).Value = Val(xItem.SubItems(3).Text) / 100
                .Fields(1).Value = Val(xItem.SubItems(4).Text)
                .Fields(2).Value = Val(xItem.SubItems(5).Text)
                .Fields(4).Value = Val(xItem.SubItems(6).Text)
                .Fields(6).Value = Val(cmbYear.Text)
                .Fields(0).Value = i
                .Update()
            End With
        Next
        rstTaxTable.Clone()
        lnkSave.Enabled = False
    End Sub

    Private Sub LinkLabel3_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked
        Me.Close()
    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Reliefs.Show()
    End Sub

    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Deductions.ShowDialog()
    End Sub

    Private Sub lvwTaxTable_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvwTaxTable.SelectedIndexChanged

    End Sub
End Class
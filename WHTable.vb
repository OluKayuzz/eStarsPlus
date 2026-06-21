Public Class WHTable
    Dim rstWht As New ADODB.Recordset
    Private Sub lnkAdd_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkAdd.LinkClicked
        ' canot save if year is not selected
        If cmbYear.Text = "" Then
            MessageBox.Show("Please select Assessment Year", "Wait", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            cmbYear.Focus()
            Exit Sub
        End If
        If txtExpenditure.Text = "" Then
            MessageBox.Show("Expenditure Category is expected", "Wait", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtExpenditure.Focus()
            Exit Sub
        End If
        If txtRate.Text = "" Or Val(txtRate.Text) = 0 Or Val(txtRate.Text) < 0 Then
            MessageBox.Show("Please enter a valid Rate", "Wait", MessageBoxButtons.OK, MessageBoxIcon.Information)
            txtRate.Focus()
            Exit Sub
        End If
        ' check if the entry is already there for the year
        Dim dItem As ListViewItem
        For i = 0 To lvwWHT.Items.Count - 1
            dItem = lvwWHT.Items(i)
            If dItem.SubItems(1).Text = txtExpenditure.Text Then
                MessageBox.Show("Item already exists in the List", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                txtExpenditure.Focus()
                Exit Sub
            End If
        Next
        ' add item to listview
        Dim newItem As New ListViewItem
        newItem.Text = lvwWHT.Items.Count
        newItem.SubItems.Add(txtExpenditure.Text)
        newItem.SubItems.Add(Val(txtRate.Text))
        lvwWHT.Items.Add(newItem)
        lnkSave.Enabled = True
    End Sub

    Private Sub lnkSave_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkSave.LinkClicked
        ' remove the table for the assessement year before saving a new data
        Cnn.Execute("Delete from Wht Where fYear=" & Val(cmbYear.Text))
        '---------------
        ' data ready to be saved into the table
        Dim xItem As ListViewItem
        rstWht.Open("Select * from wht where fyear=" & Val(cmbYear.Text), Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        For i = 0 To lvwWHT.Items.Count - 1
            xItem = lvwWHT.Items(i)
            With rstWht
                .AddNew()
                .Fields(0).Value = xItem.SubItems(1).Text
                .Fields(1).Value = Val(xItem.SubItems(2).Text)
                .Fields(2).Value = Val(cmbYear.Text)
                .Update()
            End With
        Next
        rstWht.Clone()
        lnkSave.Enabled = False
    End Sub

    Private Sub cmbYear_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbYear.SelectedIndexChanged
        rstWht.Open("select * from wht where fyear=" & Val(cmbYear.Text), Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        lvwWHT.Items.Clear()
        Dim canter As Integer = 0
        While Not rstWht.EOF
            Dim viewItem As New ListViewItem
            canter = canter + 1

            viewItem.Text = canter
            viewItem.SubItems.Add(rstWht.Fields(0).Value)
            viewItem.SubItems.Add(rstWht.Fields(1).Value)
            lvwWHT.Items.Add(viewItem)
            rstWht.MoveNext()
            lnkDelete.Enabled = True
        End While
        rstWht.Close()
    End Sub

    Private Sub lnkDelete_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkDelete.LinkClicked
        If lvwWHT.SelectedItems.Count = 0 Then Exit Sub
        Dim xIndex As Integer = 0
        xIndex = lvwWHT.SelectedItems(0).Index
        Dim WhatCode As String = lvwWHT.Items(xIndex).SubItems(1).Text
        If MsgBox("Remove " & lvwWHT.Items(xIndex).SubItems(1).Text & " from List?", MsgBoxStyle.YesNo, "Delete") = MsgBoxResult.Yes Then
            lvwWHT.Items(xIndex).Remove()
            Cnn.Execute("Delete from wht Where charindex('" & WhatCode & "',name) >0 and fyear=" & Val(cmbYear.Text))
            lnkSave.Enabled = True
        End If

    End Sub

    Private Sub frmWHTable_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        For i = 1980 To Year(Today) + 1
            cmbYear.Items.Add(i)
        Next
    End Sub

    Private Sub LinkLabel3_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked
        Me.Close()
    End Sub
End Class
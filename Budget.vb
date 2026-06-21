Public Class Budget
    Dim rstBudget As New ADODB.Recordset
    Private Sub LinkLabel4_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel4.LinkClicked
        Dim myStream As String = Nothing
        Dim openFileDialog1 As New OpenFileDialog()

        openFileDialog1.InitialDirectory = "c:\"
        openFileDialog1.Filter = "MsExcel files (*.xls)|*.xls|All files (*.*)|*.*"
        openFileDialog1.FilterIndex = 2
        openFileDialog1.RestoreDirectory = True

        If openFileDialog1.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
            Try
                myStream = openFileDialog1.FileName
                If (myStream IsNot Nothing) Then
                    ' Insert code to read the stream here.
                End If
            Catch Ex As Exception
                MessageBox.Show("Cannot read file from disk. Original error: " & Ex.Message)
            Finally
                ' Check this again, since we need to make sure we didn't throw an exception on open.
                If (myStream IsNot Nothing) Then
                    '
                End If
            End Try
        End If
    End Sub

    Private Sub frmBudget_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.ForeColor = Color.FromArgb(ColorRed, ColorGreen, ColorBlue)
        For i = 1989 To Year(Today) + 1
            cmbYear.Items.Add(i)
        Next
    End Sub

    Private Sub cmbYear_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbYear.SelectedIndexChanged
        LoadBudget()
    End Sub

    Private Sub LoadBudget()
        rstBudget.Open("select * from revenueBudget where revyear=" & Val(cmbYear.Text), Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        lvwBudget.Items.Clear()
        Dim canter As Integer = 0
        While Not rstBudget.EOF
            Dim viewItem As New ListViewItem
            canter = canter + 1
            viewItem.Text = canter
            viewItem.SubItems.Add(rstBudget.Fields(0).Value)
            viewItem.SubItems.Add(rstBudget.Fields(1).Value)
            viewItem.SubItems.Add(Format(rstBudget.Fields(3).Value, "#,##0.00"))
            viewItem.SubItems.Add(Format(rstBudget.Fields(4).Value, "#,##0.00"))
            lvwBudget.Items.Add(viewItem)
            rstBudget.MoveNext()
        End While
        rstBudget.Close()
    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Select Case LinkLabel1.Text
            Case "&New"
                BudgetNewEdit.ShowDialog()
            Case "&Save"
                ' save item code is here
                ' start forming the query links
                If cmbYear.Text = "" Then
                    MessageBox.Show("Please specify Year of assessment", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    cmbYear.Focus()
                    Exit Sub
                End If
                Dim InList As New ListViewItem
                'Try
                'before saving, first exponge the year from database
                Cnn.Execute("Delete from revenueBudget where revyear=" & Val(cmbYear.Text))
                rstBudget.Open("Select * from revenueBudget where revyear=" & Val(cmbYear.Text), Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
                For i = 0 To lvwBudget.Items.Count - 1
                    InList = lvwBudget.Items(i)
                    ' save the information into the database
                    With rstBudget
                        .AddNew()
                        .Fields(0).Value = InList.SubItems(1).Text
                        .Fields(1).Value = InList.SubItems(2).Text
                        .Fields(2).Value = Val(cmbYear.Text)
                        .Fields(3).Value = Val(RemoveComma(InList.SubItems(3).Text))
                        .Fields(4).Value = Val(RemoveComma(InList.SubItems(4).Text))
                        .Update()
                    End With
                Next
                rstBudget.Close()
                MessageBox.Show("Data Successfully saved...", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information)
                LinkLabel1.Text = "&New"
                'Catch ReliefErr As Exception
                'MessageBox.Show(ReliefErr.Message, Me.Text)
                'End Try
        End Select
    End Sub


    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        If lvwBudget.SelectedItems.Count = 0 Then Exit Sub
        Dim xIndex As Integer = 0
        xIndex = lvwBudget.SelectedItems(0).Index
        Dim WhatCode As String = lvwBudget.Items(xIndex).SubItems(1).Text
        If MsgBox("Remove " & lvwBudget.Items(xIndex).SubItems(1).Text & " from List?", MsgBoxStyle.YesNo, "Delete") = MsgBoxResult.Yes Then
            lvwBudget.Items(xIndex).Remove()
            Cnn.Execute("Delete from revenueBudget Where revcode='" & WhatCode & "' and revyear=" & Val(cmbYear.Text))
        End If
    End Sub

    Private Sub lvwBudget_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles lvwBudget.MouseDoubleClick
        If lvwBudget.SelectedItems.Count = 0 Then Exit Sub
        Dim xIndex As Integer = 0
        xIndex = lvwBudget.SelectedItems(0).Index
        ' get the items and pass to the details form
        MemArray(0, 3) = lvwBudget.Items(xIndex).SubItems(1).Text ' item
        MemArray(1, 3) = lvwBudget.Items(xIndex).SubItems(2).Text ' amount
        MemArray(2, 3) = lvwBudget.Items(xIndex).SubItems(3).Text ' no of persons
        MemArray(3, 3) = lvwBudget.Items(xIndex).SubItems(4).Text ' percentage
        lvwBudget.Items(xIndex).Remove() ' delete the item from the list
        LinkLabel1.Enabled = True
        LinkLabel1.Text = "&Save"
        budgetAddFlag = False
        BudgetNewEdit.ShowDialog()
    End Sub

    Private Sub lvwBudget_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvwBudget.SelectedIndexChanged

    End Sub

    Private Sub LinkLabel3_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked
        If LinkLabel1.Text = "&Save" Then
            If MessageBox.Show("Discard changes made to List?", "Wait", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) = Windows.Forms.DialogResult.Yes Then
                Me.Close()
            End If
        Else
            Me.Close()
        End If
    End Sub
End Class
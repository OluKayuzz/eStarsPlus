Public Class Deductions
    Private Sub ListView1_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvwDeductions.SelectedIndexChanged

    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Select Case LinkLabel1.Text
            Case "&New"
                If lvwDeductions.Items.Count - 1 = 5 Then
                    Exit Sub
                End If
                deductAddFlag = True
                DeductionNewEdit.ShowDialog()
            Case "Sa&ve"
                ' save changes to the database
                ' save item code is here
                ' start forming the query links
                If cmbYear.Text = "" Then
                    MessageBox.Show("Please specify Year of assessment", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    cmbYear.Focus()
                    Exit Sub
                End If
                Dim InList As New ListViewItem
                Dim rstDeductions As New ADODB.Recordset
                Try
                    'before saving, first exponge the year from database
                    Cnn.Execute("Delete from Deductions where fyear=" & Val(cmbYear.Text))
                    rstDeductions.Open("Select * from Deductions where fyear=" & Val(cmbYear.Text), Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
                    For i = 0 To lvwDeductions.Items.Count - 1
                        InList = lvwDeductions.Items(i)
                        ' save the information into the database
                        With rstDeductions
                            .AddNew()
                            .Fields(9).Value = Val(cmbYear.Text)
                            .Fields(10).Value = InList.SubItems(1).Text
                            .Fields(11).Value = Val(InList.SubItems(2).Text) / 100
                            ' write the rest of the variables
                            If StringPos(InList.SubItems(3).Text, "BasicSalary") > 0 Then .Fields(0).Value = True Else .Fields(0).Value = False
                            If StringPos(InList.SubItems(3).Text, "Housing") > 0 Then .Fields(1).Value = True Else .Fields(1).Value = False
                            If StringPos(InList.SubItems(3).Text, "Transport") > 0 Then .Fields(2).Value = True Else .Fields(2).Value = False
                            If StringPos(InList.SubItems(3).Text, "Utility") > 0 Then .Fields(3).Value = True Else .Fields(3).Value = False
                            If StringPos(InList.SubItems(3).Text, "Meal") > 0 Then .Fields(4).Value = True Else .Fields(4).Value = False
                            If StringPos(InList.SubItems(3).Text, "Entertainment") > 0 Then .Fields(5).Value = True Else .Fields(5).Value = False
                            If StringPos(InList.SubItems(3).Text, "Leave") > 0 Then .Fields(6).Value = True Else .Fields(6).Value = False
                            If StringPos(InList.SubItems(3).Text, "OtherIncome") > 0 Then .Fields(7).Value = True Else .Fields(7).Value = False
                            If StringPos(InList.SubItems(3).Text, "TotalIncome") > 0 Then .Fields(8).Value = True Else .Fields(8).Value = False

                            .Update()
                        End With
                    Next
                    rstDeductions.Close()
                    MessageBox.Show("Data Successfully saved...", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    LinkLabel1.Text = "&New"
                Catch ReliefErr As Exception
                    MessageBox.Show(ReliefErr.Message, Me.Text)
                End Try
        End Select
    End Sub

    Private Sub frmDeductions_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.ForeColor = Color.FromArgb(ColorRed, ColorGreen, ColorBlue)
        For i = 1989 To Year(Today) + 1
            cmbYear.Items.Add(i)
        Next
    End Sub

    Private Sub cmbYear_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbYear.SelectedIndexChanged
        ReloadDeductions()
    End Sub
    Private Sub ReloadDeductions()
        If cmbYear.Text = "" Then
            MessageBox.Show("Please Select a valid Assessment Year", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbYear.Focus()
            Exit Sub
        End If
        Dim rstDeductions As New ADODB.Recordset
        rstDeductions.Open("Select * from Deductions where fYear=" & Val(cmbYear.Text), Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        Dim canter As Integer = 0
        Dim xVariables As String = ""
        lvwDeductions.Items.Clear()
        While Not rstDeductions.EOF
            Dim viewItem As New ListViewItem
            canter = canter + 1

            viewItem.Text = canter
            viewItem.SubItems.Add(rstDeductions.Fields(10).Value)
            viewItem.SubItems.Add(rstDeductions.Fields(11).Value * 100)
            ' form a return variabe list to the listview
            xVariables = ""
            With rstDeductions
                For j = 0 To 8
                    If .Fields(j).Value = True Then ' indicates that variable was selected
                        xVariables = xVariables & .Fields(j).Name & ", "
                    End If
                Next
                ' remove last comma
                xVariables = Microsoft.VisualBasic.Left(xVariables, Len(xVariables) - 2)
                rstDeductions.MoveNext()
            End With
            viewItem.SubItems.Add(xVariables)
            lvwDeductions.Items.Add(viewItem)
        End While
    End Sub
    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        If lvwDeductions.SelectedItems.Count = 0 Then Exit Sub
        Dim xIndex As Integer = 0
        xIndex = lvwDeductions.SelectedItems(0).Index
        Dim WhatCode As String = lvwDeductions.Items(xIndex).SubItems(1).Text
        If MsgBox("Remove " & lvwDeductions.Items(xIndex).SubItems(1).Text & " from List?", MsgBoxStyle.YesNo, "Delete") = MsgBoxResult.Yes Then
            lvwDeductions.Items(xIndex).Remove()
            Cnn.Execute("Delete from Deductions Where SDT ='" & WhatCode & "' and fyear=" & Val(cmbYear.Text))
        End If
    End Sub

    Private Sub LinkLabel3_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked
        Me.Close()
    End Sub

    Private Sub lnkRefresh_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkRefresh.LinkClicked
        ReloadDeductions()
    End Sub
End Class
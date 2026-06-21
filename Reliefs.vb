Public Class Reliefs

    Private Sub frmReliefs_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.ForeColor = Color.FromArgb(ColorRed, ColorGreen, ColorBlue)
        For j = 1980 To Year(Today) + 1
            cmbYear.Items.Add(j)
        Next
    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Select Case LinkLabel1.Text
            Case "&New"
                ReliefNewEdit.ShowDialog()
            Case "&Save"
                ' save item code is here
                ' start forming the query links
                If cmbYear.Text = "" Then
                    MessageBox.Show("Please specify Year of assessment", "Error", MessageBoxButtons.OK, MessageBoxIcon.Hand)
                    cmbYear.Focus()
                    Exit Sub
                End If
                Dim InList As New ListViewItem, Pos1, QueryLink
                Dim xReliefItem As String, xFAmount As Single, xNo As Integer, xPercent As Single, xVar As String
                Dim rstRelief As New ADODB.Recordset
                Try
                    'before saving, first exponge the year from database
                    Cnn.Execute("Delete from Relieftable where year=" & Val(cmbYear.Text))
                    rstRelief.Open("Select * from ReliefTable where year=" & Val(cmbYear.Text), Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
                    For i = 0 To lvwReliefs.Items.Count - 1
                        InList = lvwReliefs.Items(i)
                        Pos1 = StringPos("(", InList.SubItems(1).Text)
                        xReliefItem = Mid(InList.SubItems(1).Text, Pos1 + 1, 2)
                        xFAmount = Val(InList.SubItems(2).Text)
                        xNo = Val(InList.SubItems(3).Text)
                        xPercent = Val(InList.SubItems(4).Text)
                        xVar = InList.SubItems(5).Text
                        QueryLink = xReliefItem & "="
                        QueryLink = QueryLink & xFAmount & IIf(xNo > 0, "x" & xNo, "")
                        QueryLink = QueryLink & IIf(xPercent > 0, "+" & xPercent & "% of " & xVar, "")
                        ' save the information into the database
                        With rstRelief
                            .AddNew()
                            .Fields(0).Value = QueryLink
                            .Fields(1).Value = Val(cmbYear.Text)
                            .Update()
                        End With
                    Next
                    rstRelief.Close()
                    MessageBox.Show("Data Successfully saved...", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information)
                    LinkLabel1.Text = "&New"
                Catch ReliefErr As Exception
                    MessageBox.Show(ReliefErr.Message, Me.Text)
                End Try
        End Select
    End Sub

    Private Sub cmbYear_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbYear.SelectedIndexChanged
        ReloadRelief()
    End Sub
    Private Sub ReloadRelief()
        If cmbYear.Text = "" Then
            MessageBox.Show("Please Select a valid Assessment Year", "Error", MessageBoxButtons.OK, MessageBoxIcon.Information)
            cmbYear.Focus()
            Exit Sub
        End If
        Dim rstRelief As New ADODB.Recordset
        Dim c1, c2, c3, c4, c5, xLink
        Dim canter As Integer = 0
        Try
            rstRelief.Open("select * from ReliefTable where year=" & Val(cmbYear.Text), Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            lvwReliefs.Items.Clear()
            While Not rstRelief.EOF
                Dim viewItem As New ListViewItem
                canter = canter + 1
                viewItem.Text = canter
                xLink = rstRelief.Fields(0).Value
                c5 = ""
                c1 = Mid(xLink, 1, 2)
                Select Case c1
                    Case "PA"
                        c1 = "Personal Allowance (PA)"
                    Case "CA"
                        c1 = "Children Allowance (CA)"
                    Case "DA"
                        c1 = "Dependant Relative Allowance (DA)"
                    Case "IN"
                        c1 = "Insurance Allowance (IN)"
                    Case "HA"
                        c1 = "Housing Allowance (HA)"
                    Case "TA"
                        c1 = "Transport Allowance (TA)"
                    Case "EA"
                        c1 = "Entertainment Allowance (EA)"
                    Case "MS"
                        c1 = "Meal Subsidy (MS)"
                    Case "LA"
                        c1 = "Leave Allowance (LA)"
                End Select
                ' check if 'x' is in query
                c2 = StringPos("x", xLink)
                If c2 > 0 Then
                    If Val(Mid(xLink, c2 + 2, 1)) = 0 Then
                        'meaning end of No of Person. xtract it
                        c5 = Mid(xLink, 4, c2 - 4)
                        c2 = Mid(xLink, c2 + 1, 1)
                    End If
                Else
                    ' no multiplication
                    ' check for '%' in xlink before concluding that its only a fixed
                    ' amount
                    c2 = ""
                    c5 = StringPos("%", xLink)
                    If c5 = 0 Then
                        c5 = Val(Mid(xLink, 4, Len(xLink)))
                    Else
                        c5 = ""
                    End If

                End If
                c3 = StringPos("%", xLink)
                If c3 > 0 Then
                    c3 = Mid(xLink, c3 - 2, 2)
                    ' get the variable from xlink
                    ' first locate 'of, in xlink
                    c4 = StringPos("of", xLink)
                    If c4 > 0 Then ' which will be
                        c4 = Mid(xLink, c4 + 3, Len(xLink))
                    End If
                Else
                    c3 = ""
                    c4 = ""
                End If
                viewItem.SubItems.Add(c1)
                viewItem.SubItems.Add(c5)
                viewItem.SubItems.Add(c2)
                viewItem.SubItems.Add(c3)
                viewItem.SubItems.Add(c4)
                lvwReliefs.Items.Add(viewItem)

                rstRelief.MoveNext()
            End While
        Catch ex As Exception
            MessageBox.Show("Sorry, an Error just occured in the Relief Table", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
        rstRelief.Close()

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

    Private Sub lvwReliefs_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles lvwReliefs.MouseDoubleClick
        If lvwReliefs.SelectedItems.Count = 0 Then Exit Sub
        Dim xIndex As Integer = 0
        xIndex = lvwReliefs.SelectedItems(0).Index
        ' get the items and pass to the details form
        MemArray(0, 2) = lvwReliefs.Items(xIndex).SubItems(1).Text ' item
        MemArray(1, 2) = lvwReliefs.Items(xIndex).SubItems(2).Text ' amount
        MemArray(2, 2) = lvwReliefs.Items(xIndex).SubItems(3).Text ' no of persons
        MemArray(3, 2) = lvwReliefs.Items(xIndex).SubItems(4).Text ' percentage
        MemArray(4, 2) = lvwReliefs.Items(xIndex).SubItems(5).Text ' variable
        lvwReliefs.Items(xIndex).Remove() ' delete the item from the list
        LinkLabel1.Enabled = True
        LinkLabel1.Text = "&Save"
        reliefEditFlag = False
        ReliefNewEdit.ShowDialog()

    End Sub


    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        If lvwReliefs.SelectedItems.Count = 0 Then Exit Sub
        Dim xIndex As Integer = 0
        xIndex = lvwReliefs.SelectedItems(0).Index
        Dim WhatCode As String = lvwReliefs.Items(xIndex).SubItems(1).Text
        If MsgBox("Remove " & lvwReliefs.Items(xIndex).SubItems(1).Text & " from List?", MsgBoxStyle.YesNo, "Delete") = MsgBoxResult.Yes Then
            lvwReliefs.Items(xIndex).Remove()
            Cnn.Execute("Delete from relieftable Where charindex('" & WhatCode & "',querylink) >0 and year=" & Val(cmbYear.Text))
        End If
    End Sub

    Private Sub LinkLabel4_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel4.LinkClicked
        Deductions.ShowDialog()
    End Sub

    Private Sub lvwReliefs_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvwReliefs.SelectedIndexChanged

    End Sub

    Private Sub lnkRefresh_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkRefresh.LinkClicked
        ReloadRelief()
    End Sub
End Class
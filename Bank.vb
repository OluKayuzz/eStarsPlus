Public Class Bank

    Private Sub frmBank_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.ForeColor = Color.FromArgb(ColorRed, ColorGreen, ColorBlue)
        Dim bTooltip As New ToolTip
        bTooltip.SetToolTip(Me.lvwBanks, "Double Click to EDIT the record")
        bTooltip.ShowAlways = True
        ReloadGrid()
    End Sub
    Private Sub ReloadGrid()
        Dim rstBank As New ADODB.Recordset
        rstBank.Open("Select * from Banks order by BankName", Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        lvwBanks.Items.Clear()
        Label2.Text = ""
        Dim canter As Integer = 0
        While Not rstBank.EOF
            Dim viewItem As New ListViewItem
            canter = canter + 1

            viewItem.Text = canter
            viewItem.SubItems.Add(rstBank.Fields(3).Value)
            viewItem.SubItems.Add(rstBank.Fields(4).Value)
            viewItem.SubItems.Add(rstBank.Fields(2).Value)

            viewItem.SubItems.Add(rstBank.Fields(0).Value)
            'viewItem.SubItems.Add(rstBank.Fields(1).Value)
            viewItem.SubItems.Add(rstBank.Fields(5).Value)
            viewItem.SubItems.Add(rstBank.Fields(6).Value)
            viewItem.SubItems.Add(rstBank.Fields(7).Value)
            viewItem.SubItems.Add(rstBank.Fields(8).Value)
            viewItem.SubItems.Add(rstBank.Fields(9).Value)
            viewItem.SubItems.Add(rstBank.Fields(10).Value)
            viewItem.SubItems.Add(rstBank.Fields(11).Value)
            'viewItem.SubItems.Add(rstBank.Fields(12).Value)
            'viewItem.SubItems.Add(rstBank.Fields(13).Value)
            'viewItem.SubItems.Add(rstBank.Fields(14).Value)
            'viewItem.SubItems.Add(rstBank.Fields(15).Value)

            lvwBanks.Items.Add(viewItem)
            viewItem = Nothing

            rstBank.MoveNext()
        End While

    End Sub

    Private Sub lvwBanks_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles lvwBanks.DoubleClick
        If lvwBanks.SelectedItems.Count = 0 Then Exit Sub
        Dim xIndex As Integer = 0
        xIndex = lvwBanks.SelectedItems(0).Index
        ' get the items and pass to the details form
        MemArray(0, 1) = lvwBanks.Items(xIndex).SubItems(4).Text
        MemArray(1, 1) = lvwBanks.Items(xIndex).SubItems(3).Text
        MemArray(2, 1) = lvwBanks.Items(xIndex).SubItems(1).Text
        MemArray(3, 1) = lvwBanks.Items(xIndex).SubItems(2).Text
        MemArray(4, 1) = lvwBanks.Items(xIndex).SubItems(5).Text
        MemArray(5, 1) = lvwBanks.Items(xIndex).SubItems(6).Text
        MemArray(6, 1) = lvwBanks.Items(xIndex).SubItems(7).Text
        MemArray(7, 1) = lvwBanks.Items(xIndex).SubItems(8).Text
        MemArray(8, 1) = lvwBanks.Items(xIndex).SubItems(9).Text
        MemArray(9, 1) = lvwBanks.Items(xIndex).SubItems(10).Text
        MemArray(10, 1) = lvwBanks.Items(xIndex).SubItems(11).Text
        MemArray(11, 1) = lvwBanks.Items(xIndex).SubItems(12).Text
        ' load the detail window
        'frmBankNewEdit.MdiParent = frmMain
        BankAddFlag = False
        BankNewEdit.ShowDialog()

    End Sub

    Private Sub lvwBanks_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvwBanks.SelectedIndexChanged
        If lvwBanks.SelectedItems.Count = 0 Then Exit Sub
        Dim xIndex As Integer = 0
        xIndex = lvwBanks.SelectedItems(0).Index
        Label2.Text = lvwBanks.Items(xIndex).SubItems(1).Text
    End Sub

    Private Sub LinkLabel3_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked
        Me.Close()
    End Sub

    Private Sub lnkRefresh_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkRefresh.LinkClicked
        ReloadGrid()
    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        BankAddFlag = True
        BankNewEdit.ShowDialog()
    End Sub

    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        If lvwBanks.SelectedItems.Count = 0 Then Exit Sub
        Dim xIndex As Integer = 0
        xIndex = lvwBanks.SelectedItems(0).Index
        Dim WhatCode As String = lvwBanks.Items(xIndex).SubItems(3).Text
        If MsgBox("Remove " & lvwBanks.Items(xIndex).SubItems(1).Text & " from List?", MsgBoxStyle.YesNo, "Delete") = MsgBoxResult.Yes Then
            lvwBanks.Items(xIndex).Remove()
            Cnn.Execute("Delete from banks Where accountno ='" & WhatCode & "'")
        End If

    End Sub
End Class
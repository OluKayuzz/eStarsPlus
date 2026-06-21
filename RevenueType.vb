Imports System.Data.SqlDbType
Public Class RevenueType

    Private Sub frmRevenueType_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'EStarsDataSet.RevenueType' table. You can move, or remove it, as needed.
        ReloadGrid()
    End Sub

    Private Sub ReloadGrid()
        Dim rstRev As New ADODB.Recordset
        rstRev.Open("Select * from Revenuetype order by description", Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        lvRevenue.Items.Clear()
        Label2.Text = ""
        Dim canter As Integer = 0
        While Not rstRev.EOF
            Dim viewItem As New ListViewItem
            canter = canter + 1

            viewItem.Text = canter
            viewItem.SubItems.Add(rstRev.Fields(1).Value)
            viewItem.SubItems.Add(rstRev.Fields(2).Value)
            If rstRev.Fields(3).Value = 0 Then
                viewItem.SubItems.Add("0")
            Else
                viewItem.SubItems.Add(rstRev.Fields(3).Value)
            End If
            'viewItem.SubItems.Add(rstRev.Fields(4).Value)
            If rstRev.Fields(5).Value = True Then
                viewItem.SubItems.Add(True)
            Else
                viewItem.SubItems.Add(False)
            End If
            lvRevenue.Items.Add(viewItem)
            viewItem = Nothing

            rstRev.MoveNext()
        End While

    End Sub
    Private Sub lvRevenue_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles lvRevenue.MouseDoubleClick
        If lvRevenue.SelectedItems.Count = 0 Then Exit Sub
        Dim xIndex As Integer = 0
        xIndex = lvRevenue.SelectedItems(0).Index
        ' get the items and pass to the details form

        'xCode = lvRevenue.Items(xIndex).SubItems(1).Text
        'xDescription = lvRevenue.Items(xIndex).SubItems(2).Text
        'xTag = lvRevenue.Items(xIndex).SubItems(3).Text
        'xInRep = lvRevenue.Items(xIndex).SubItems(4).Text
        MemArray(0, 0) = lvRevenue.Items(xIndex).SubItems(1).Text
        MemArray(1, 0) = lvRevenue.Items(xIndex).SubItems(2).Text
        MemArray(2, 0) = lvRevenue.Items(xIndex).SubItems(3).Text
        MemArray(3, 0) = lvRevenue.Items(xIndex).SubItems(4).Text

        ' load the detail window
        revenueAddFlag = False
        RevenueItemNewEdit.ShowDialog(Me)
    End Sub

    Private Sub lvRevenue_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvRevenue.SelectedIndexChanged
        If lvRevenue.SelectedItems.Count = 0 Then Exit Sub
        Dim xIndex As Integer = 0
        xIndex = lvRevenue.SelectedItems(0).Index
        Label2.Text = lvRevenue.Items(xIndex).SubItems(2).Text
    End Sub

    Private Sub LinkLabel3_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked
        Me.Close()
    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        revenueAddFlag = True
        RevenueItemNewEdit.ShowDialog(Me)
    End Sub

    Private Sub lnkRefresh_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkRefresh.LinkClicked
        ReloadGrid()
    End Sub

    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        If lvRevenue.SelectedItems.Count = 0 Then Exit Sub
        Dim xIndex As Integer = 0
        xIndex = lvRevenue.SelectedItems(0).Index
        Dim WhatCode As String = lvRevenue.Items(xIndex).SubItems(1).Text
        If MsgBox("Remove " & lvRevenue.Items(xIndex).SubItems(2).Text & " from List?", MsgBoxStyle.YesNo, "Delete") = MsgBoxResult.Yes Then
            lvRevenue.Items(xIndex).Remove()
            Cnn.Execute("Delete from RevenueType Where RevCode ='" & WhatCode & "'")
        End If
    End Sub
End Class

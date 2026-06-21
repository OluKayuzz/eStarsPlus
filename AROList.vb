Public Class AROList
    Dim rstARO As ADODB.Recordset
    Dim NewEdit As Boolean = True
    Dim xIndex As Integer = 0
    Dim ee As System.Windows.Forms.LinkLabelLinkClickedEventArgs

    Private Sub lblClose_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lblClose.LinkClicked
        Me.Close()
    End Sub

    Private Sub AROList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        LoadARO()
        lblAROName.Text = ""
    End Sub

    Private Sub LoadARO()
        rstARO = New ADODB.Recordset
        rstARO.Open("Select * from TaxOffice order by TaxOffcode", Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        rstARO.MoveFirst()
        ltvAROlist.Items.Clear()
        For i = 1 To rstARO.RecordCount
            Dim ltvAROlistN As New ListViewItem
            ltvAROlistN.Text = i.ToString
            ltvAROlistN.SubItems.Add(UCase(rstARO.Fields(9).Value)) 'ARO Code in DB
            ltvAROlistN.SubItems.Add(UCase(rstARO.Fields(0).Value)) 'Station or TaxOffice Name in DB
            ltvAROlistN.SubItems.Add(UCase(rstARO.Fields(1).Value)) 'TaxOffice Address in DB
            ltvAROlistN.SubItems.Add(rstARO.Fields(10).Value) 'InRpt in DB
            ltvAROlist.Items.Add(ltvAROlistN)
            ltvAROlistN = Nothing
            rstARO.MoveNext()
        Next
    End Sub

    Private Sub ltvAROlist_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles ltvAROlist.DoubleClick
        lblEdit_LinkClicked(Me, ee)
    End Sub

    Private Sub ltvAROlist_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles ltvAROlist.GotFocus
        ltvAROlist_SelectedIndexChanged(Me, e)
    End Sub

    Private Sub ltvAROlist_LostFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles ltvAROlist.LostFocus
        lblAROName.Text = ""
    End Sub

    Private Sub ltvAROlist_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ltvAROlist.SelectedIndexChanged
        If ltvAROlist.SelectedItems.Count = 0 Then Exit Sub
        xIndex = ltvAROlist.SelectedItems(0).Index
        lblAROName.Text = ltvAROlist.Items(xIndex).SubItems(2).Text
    End Sub

    Private Sub lblNew_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lblNew.LinkClicked
        NewEditG = True
        AROsetup.MdiParent = Main
        AROsetup.Show()
    End Sub

    Private Sub lblEdit_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lblEdit.LinkClicked
        NewEditG = False
        If ltvAROlist.SelectedItems.Count = 0 Then Exit Sub
        'Dim xIndex As Integer = 0
        RecLocationG = ltvAROlist.SelectedItems(0).Index

        'Collect the content of subitems into the textbox objects in form AROsetup
        AROsetup.txtCode.Text = ltvAROlist.Items(RecLocationG).SubItems(1).Text
        AROsetup.txtName.Text = ltvAROlist.Items(RecLocationG).SubItems(2).Text
        AROsetup.txtAddress.Text = ltvAROlist.Items(RecLocationG).SubItems(3).Text
        If ltvAROlist.Items(RecLocationG).SubItems(4).Text = "True" Then
            AROsetup.chkInReport.CheckState = 1
        Else
            AROsetup.chkInReport.CheckState = 0
        End If
        AROsetup.MdiParent = Main
        AROsetup.Show()
    End Sub

    Friend Sub lblRefresh_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lblRefresh.LinkClicked
        LoadARO()
    End Sub

    Private Sub LinkLabel5_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel5.LinkClicked

    End Sub

    Private Sub lblDelete_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lblDelete.LinkClicked

    End Sub

    Private Sub Timer1_Tick(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Timer1.Tick
        If ActiveChild = "AROsetup" Then
            LoadARO()
        End If
    End Sub
End Class
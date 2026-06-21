Public Class CollectionAgentsList
    Dim NewEdit As Boolean
    Dim ListCount As Integer
    Dim rstAgents As New ADODB.Recordset

    Private Sub CollectionAgentsList_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        rstAgents.Open("Select * from Agents", Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        Dim rstAgentsList As New ADODB.Recordset, Date1 As Date
        rstAgentsList.Open("SELECT Agents.AgentNo, Agents.AgentName, Agents.Address, Agents.regDate, BusNature.Description FROM Agents INNER JOIN BusNature ON Agents.NatureOfBusiness = BusNature.NatureCode Order By Agents.AgentName" _
            , Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        rstAgentsList.MoveFirst()
        For i = 1 To rstAgentsList.RecordCount
            Dim ltvAgentslistN As New ListViewItem
            ltvAgentslistN.Text = rstAgentsList.Fields(0).Value
            ltvAgentslistN.SubItems.Add(UCase(rstAgentsList.Fields(1).Value))
            ltvAgentslistN.SubItems.Add(UCase(rstAgentsList.Fields(2).Value))
            If Not IsDBNull(rstAgentsList.Fields(3).Value) Then
                Date1 = rstAgentsList.Fields(3).Value
                ltvAgentslistN.SubItems.Add(DateTime.Parse(Date1.ToString))
            End If
            ltvAgentslistN.SubItems.Add(UCase(rstAgentsList.Fields(4).Value))
            ltvAgentList.Items.Add(ltvAgentslistN)
            ltvAgentslistN = Nothing
            rstAgentsList.MoveNext()
        Next
        lblAgentName.Text = ""
        ListCount = rstAgentsList.RecordCount
        lblListCount.Text = ListCount.ToString & " Records"
    End Sub

    Private Sub lblClose_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lblClose.LinkClicked
        Close()
    End Sub

    Private Sub ltvAgentList_DoubleClick(ByVal sender As Object, ByVal e As System.EventArgs) Handles ltvAgentList.DoubleClick
        If ltvAgentList.SelectedItems.Count = 0 Then Exit Sub
        Dim xIndex As Integer = 0
        'Dim xCollectionAgentsSetup As New CollectionAgentsSetup
        xIndex = ltvAgentList.SelectedItems(0).Index
        'Collect the cotent of subitems into the textbox objects in form AROsetup
        CollectionAgentsSetup.txtName.Text = ltvAgentList.Items(xIndex).SubItems(1).Text
        CollectionAgentsSetup.txtAddress.Text = ltvAgentList.Items(xIndex).SubItems(2).Text
        CollectionAgentsSetup.cboBusinessNature.Text = ltvAgentList.Items(xIndex).SubItems(4).Text
        ''AROsetup.chkInReport = ltvAROlist.Items(xIndex).SubItems(2)
        CollectionAgentsSetup.MdiParent = Main
        CollectionAgentsSetup.Show()
    End Sub

    Private Sub ltvAgentList_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles ltvAgentList.GotFocus
        ltvAgentList_SelectedIndexChanged(Me, e)
    End Sub

    Private Sub ltvAgentList_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles ltvAgentList.SelectedIndexChanged
        If ltvAgentList.SelectedItems.Count = 0 Then Exit Sub
        Dim xIndex As Integer = 0
        xIndex = ltvAgentList.SelectedItems(0).Index
        lblAgentName.Text = ltvAgentList.Items(xIndex).SubItems(1).Text
        lblListCount.Text = "Record " & (xIndex + 1).ToString & " of " & ListCount.ToString
    End Sub

    Private Sub lblStaffList_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lblStaffList.LinkClicked
        CollectionAgentsStaffList.MdiParent = Main
        CollectionAgentsStaffList.Show()
    End Sub
End Class
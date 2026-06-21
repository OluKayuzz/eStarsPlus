Public Class CollectionAgentsSetup

    Private Sub CollectionAgentsSetup_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        'TODO: This line of code loads data into the 'EStarsDataSet1.BusNature' table. You can move, or remove it, as needed.
        'TODO: This line of code loads data into the 'EStarsDataSet.TaxOffice' table. You can move, or remove it, as needed.

    End Sub

    Private Sub cmdBusNatSetup_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdBusNatSetup.Click
        Dim xBusinessNatureSetup As New BusinessNatureSetup
        xBusinessNatureSetup.MdiParent = Main
        xBusinessNatureSetup.Show()
    End Sub
End Class
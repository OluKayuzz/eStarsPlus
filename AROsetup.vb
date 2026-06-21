Public Class AROsetup
    Dim NewEdit As Boolean = NewEditG
    Dim RecLocation As Integer = RecLocationG

    Private Sub lblSave_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lblSave.LinkClicked
        txtCode.Text = UCase(txtCode.Text)
        txtName.Text = UCase(txtName.Text)
        txtAddress.Text = UCase(txtAddress.Text)
        If InValid() Then Exit Sub
        SaveIn()
        'AROList.lblRefresh_LinkClicked(Me, e)
        txtCode.Text = ""
        txtName.Text = ""
        txtAddress.Text = ""
        chkInReport.CheckState = 2
    End Sub

    Private Sub lblCancel_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lblCancel.LinkClicked
        AROList.Enabled = True
        Me.Close()
    End Sub

    Private Sub AROsetup_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load

    End Sub

    Private Sub SaveIn()
        rstARO = New ADODB.Recordset
        rstARO.Open("Select * from TaxOffice order by TaxOffcode", Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        If NewEdit Then rstARO.Addnew()
        If Not NewEdit Then rstARO.absoluteposition = RecLocation + 1
        rstARO.Fields(9).Value = UCase(txtCode.Text) 'ARO Code in DB
        rstARO.Fields(0).Value = UCase(txtName.Text) 'Station or TaxOffice Name in DB
        rstARO.Fields(1).Value = UCase(txtAddress.Text) 'TaxOffice Address in DB
        rstARO.Fields(10).Value = chkInReport.Checked  'InRpt in DB
        rstARO.update()
        '///////////////////////////////////////////////////////////////////////////
        'Reload the listview on ARO List form to refresh viewing
        'rstARO.MoveFirst()
        'AROList.ltvAROlist.Items.Clear()
        'For i = 1 To rstARO.RecordCount
        '    Dim ltvAROlistN As New ListViewItem
        '    ltvAROlistN.Text = i.ToString
        '    ltvAROlistN.SubItems.Add(UCase(rstARO.Fields(9).Value)) 'ARO Code in DB
        '    ltvAROlistN.SubItems.Add(UCase(rstARO.Fields(0).Value)) 'Station or TaxOffice Name in DB
        '    ltvAROlistN.SubItems.Add(UCase(rstARO.Fields(1).Value)) 'TaxOffice Address in DB
        '    ltvAROlistN.SubItems.Add(rstARO.Fields(10).Value) 'InRpt in DB
        '    AROList.ltvAROlist.Items.Add(ltvAROlistN)
        '    AROList.ltvAROlist.Update()
        '    AROList.ltvAROlist.Refresh()
        '    ltvAROlistN = Nothing
        '    rstARO.MoveNext()
        'Next
    End Sub

    Private Function InValid() As Boolean
        InValid = True
        If Trim(txtCode.Text) = "" Then
            MsgBox("ARO 3 letters short code is Required.", vbInformation + vbCritical, "Error")
            txtCode.Focus()
            Exit Function
        ElseIf NewEdit And RecordFound("TaxOffice", "TaxOffCode", txtCode.Text) Then
            MsgBox("ARO Code is existing.", vbInformation + vbCritical, "Error")
            txtCode.Focus()
            Exit Function
        ElseIf Trim(txtName.Text) = "" Then
            MsgBox("ARO Name is Required.", vbInformation + vbCritical, "Error")
            txtName.Focus()
            Exit Function
        ElseIf NewEdit And RecordFound("TaxOffice", "StationName", txtName.Text) Then
            MsgBox("ARO Name is existing.", vbInformation + vbCritical, "Error")
            txtCode.Focus()
            Exit Function
        ElseIf Trim(txtAddress.Text) = "" Then
            MsgBox("ARO Address is Required.", vbInformation + vbCritical, "Error")
            txtAddress.Focus()
            Exit Function
        ElseIf chkInReport.CheckState = 2 Then
            MsgBox("Report Status is Required.", vbInformation + vbCritical, "Error")
            chkInReport.Focus()
            Exit Function
        End If
        InValid = False
    End Function

End Class

Public Class RevenueItemNewEdit

    Private Sub frmRevenueItemNewEdit_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If revenueAddFlag = False Then
            txtRevCode.Text = MemArray(0, 0) 'xCode
            txtRevDescription.Text = MemArray(1, 0) 'xDescription
            cmbRevTag.SelectedIndex = MemArray(2, 0) - 1 'xTag - 1
            chkShow.Checked = IIf(MemArray(3, 0) = "True", True, False)
        End If
        If revenueAddFlag = False Then ' disable the code when editing
            txtRevCode.Enabled = False
        End If
    End Sub

    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Me.Close()
    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        ' save changes to file
        If txtRevCode.Text = Nothing Then
            MsgBox("Blank Revenue Code not allowed", MsgBoxStyle.Critical, "Error")
            txtRevCode.Focus()
        End If
        If txtRevDescription.Text = Nothing Then
            MsgBox("Blank Revenue Description not allowed", MsgBoxStyle.Critical, "Error")
            txtRevDescription.Focus()
        End If
        Dim rsChanges As New ADODB.Recordset
        rsChanges.Open("Select * from RevenueType", Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        Select Case revenueAddFlag
            Case True
                ' add new record
                ' check for duplicate revene code
                If RecordFound("RevenueType", "RevCode", txtRevCode.Text) = False Then
                    rsChanges.AddNew()
                    rsChanges.Fields(1).Value = txtRevCode.Text
                    rsChanges.Fields(2).Value = txtRevDescription.Text
                    rsChanges.Fields(3).Value = cmbRevTag.SelectedIndex + 1
                    rsChanges.Fields(5).Value = chkShow.Checked
                    rsChanges.Update()
                    Me.Close()
                Else
                    MessageBox.Show("Revenue Code already Exist", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    txtRevCode.Focus()
                End If
            Case False
                ' just save changes made to entry without the revenue code
                rsChanges.Find("RevCode='" & txtRevCode.Text & "'", , ADODB.SearchDirectionEnum.adSearchForward, 1)
                If rsChanges.EOF = False Then
                    rsChanges.Fields(2).Value = txtRevDescription.Text
                    rsChanges.Fields(3).Value = cmbRevTag.SelectedIndex + 1
                    rsChanges.Fields(5).Value = chkShow.Checked
                    rsChanges.Update()
                    Me.Close()
                End If
        End Select
    End Sub
End Class
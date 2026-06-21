Public Class TaxAuditOptions

    Private Sub frmTaxAuditOptions_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        chkNHF.Checked = IsNHF
        chkNSITF.Checked = IsNSITF
        chkPension.Checked = IsPension
        chkHIS.Checked = isHIS
        If IsAutoNum Then
            RadioButton1.Checked = True
        Else
            RadioButton2.Checked = True
        End If
        TrackBar1.Value = MaxNumLen
    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        ' retrieve the company file number and save the changes made
        IsNHF = chkNHF.Checked
        IsNSITF = chkNSITF.Checked
        IsPension = chkPension.Checked
        isHIS = chkHIS.Checked
        IsAutoNum = RadioButton1.Checked
        MaxNumLen = TrackBar1.Value
        Cnn.Execute("Update AuditAdmin SET useNHF=" & IIf(IsNHF = True, 1, 0) & " WHERE FileNo='" & TaxAudit.lblAgentNo.Text & "' and StartPeriod=" & Val(TaxAudit.lblYear.Text))
        Cnn.Execute("Update AuditAdmin SET useNSITF=" & IIf(IsNSITF = True, 1, 0) & " WHERE FileNo='" & TaxAudit.lblAgentNo.Text & "' and StartPeriod=" & Val(TaxAudit.lblYear.Text))
        Cnn.Execute("Update AuditAdmin SET usePension=" & IIf(IsPension = True, 1, 0) & " WHERE FileNo='" & TaxAudit.lblAgentNo.Text & "' and StartPeriod=" & Val(TaxAudit.lblYear.Text))
        Cnn.Execute("Update AuditAdmin SET useHIS=" & IIf(isHIS = True, 1, 0) & " WHERE FileNo='" & TaxAudit.lblAgentNo.Text & "' and StartPeriod=" & Val(TaxAudit.lblYear.Text))
        Cnn.Execute("Update AuditAdmin SET NumSystem=" & IIf(IsAutoNum = True, 1, 2) & " WHERE FileNo='" & TaxAudit.lblAgentNo.Text & "' and StartPeriod=" & Val(TaxAudit.lblYear.Text))
        Cnn.Execute("Update AuditAdmin SET NumLen=" & MaxNumLen & " WHERE FileNo='" & TaxAudit.lblAgentNo.Text & "' and StartPeriod=" & Val(TaxAudit.lblYear.Text))
        Me.Close()
    End Sub

    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Me.Close()
    End Sub

    Private Sub TrackBar1_Scroll(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles TrackBar1.Scroll
        lblTracker.Text = TrackBar1.Value
    End Sub

    Private Sub chkHIS_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkHIS.CheckedChanged

    End Sub

    Private Sub RadioButton2_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton2.CheckedChanged
        If RadioButton2.Checked = True Then
            TrackBar1.Enabled = False
        End If
    End Sub

    Private Sub RadioButton1_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles RadioButton1.CheckedChanged
        If RadioButton1.Checked = True Then
            TrackBar1.Enabled = True
        End If
    End Sub
End Class
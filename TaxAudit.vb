Imports System
Imports DataDynamics.ActiveReports
Imports DataDynamics.ActiveReports.Document
Public Class TaxAudit

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        TaxAuditCoySelect.LinkLabel1.Text = "S&elect"
        TaxAuditCoySelect.ShowDialog()
    End Sub

    Private Sub LinkLabel5_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel5.LinkClicked
        auditADDflag = True
        If IsAutoNum Then
            AuditDataAdd.lblInfo.Text = "Auto Numbering is Enabled"
            AuditDataAdd.txtEmpNo.Enabled = False
        Else
            AuditDataAdd.lblInfo.Text = ""
            AuditDataAdd.txtEmpNo.Enabled = True
        End If
        ClearAuditForm()
        AuditDataAdd.ShowDialog()
    End Sub

    Private Sub ClearAuditForm()
        AuditDataAdd.txtEmpNo.Text = ""
        AuditDataAdd.txtEmpName.Text = ""
        AuditDataAdd.txtBasic.Text = "0.00"
        AuditDataAdd.txtHousing.Text = "0.00"
        AuditDataAdd.txtTransport.Text = "0.00"
        AuditDataAdd.txtEntertain.Text = "0.00"
        AuditDataAdd.txtMeal.Text = "0.00"
        AuditDataAdd.txtLeave.Text = "0.00"
        AuditDataAdd.txtUtility.Text = "0.00"
        AuditDataAdd.txtNPI.Text = "0.00"
        AuditDataAdd.txtTaxDeducted.Text = "0.00"
        AuditDataAdd.txtTaxPayable.Text = "0.00"
        AuditDataAdd.txtTaxIncome.Text = "0.00"
        AuditDataAdd.txtMonths.Text = "12"
        AuditDataAdd.cmbCategory.Text = "0.00"
        AuditDataAdd.txtNHF.Text = "0.00"
        AuditDataAdd.txtNSITF.Text = "0.00"
        AuditDataAdd.txtPension.Text = "0.00"
        ' remember health insurance (amend data first)
        AuditDataAdd.txtTotalRel.Text = "0.00"
        AuditDataAdd.txtTaxIncome.Text = "0.00"
        AuditDataAdd.txtUnderDeduct.Text = "0.00"
        AuditDataAdd.txtPersonalAllow.Text = "0.00"
        AuditDataAdd.txtDependAllow.Text = "0.00"
        AuditDataAdd.txtChildAllow.Text = "0.00"
        AuditDataAdd.txtHealth.Text = "0.00" ' represented as LifeAA in database
        AuditDataAdd.txtOtherAllow.Text = "0.00" ' other allowance

    End Sub
    Private Sub LinkLabel4_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel4.LinkClicked
        If lvwAuditList.SelectedItems.Count = 0 Then Exit Sub
        Dim xIndex As Integer = 0
        xIndex = lvwAuditList.SelectedItems(0).Index
        Dim WhatCode As String = lvwAuditList.Items(xIndex).SubItems(1).Text
        If MsgBox("Remove '" & lvwAuditList.Items(xIndex).SubItems(2).Text & "' from List?", MsgBoxStyle.YesNo, "Delete") = MsgBoxResult.Yes Then
            lvwAuditList.Items(xIndex).Remove()
            Cnn.Execute("Delete from auditreturn Where assno='" & WhatCode & "' and fYear=" & Val(lblYear.Text) & " and AgentNo='" & lblAgentNo.Text & "'")
        End If
    End Sub

    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        If Len(lblAgentNo.Text) > 0 Then
            TaxAuditOptions.Text = "Tax Audit Options for " & lblCoyName.Text
            TaxAuditOptions.ShowDialog()
        Else
            MessageBox.Show("Please Browse to select a company", "Wait", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End If
    End Sub

    Private Sub frmTaxAudit_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.ForeColor = Color.FromArgb(ColorRed, ColorGreen, ColorBlue)
    End Sub


    Private Sub cmbCategory_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbCategory.SelectedIndexChanged
        Dim ListQuery As String
        If cmbCategory.Text = "All Records" Then
            ListQuery = "Select * from AuditReturn Where AgentNo='" & lblAgentNo.Text & "' and fyear=" & Val(lblYear.Text) & " Order by TpName"
        Else
            ListQuery = "Select * from AuditReturn Where Nation='" & cmbCategory.Text & "' and AgentNo='" & lblAgentNo.Text & "' and fyear=" & Val(lblYear.Text) & " Order by TpName"
        End If
        Dim rstReload As New ADODB.Recordset
        rstReload.Open(ListQuery, Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        Dim canter As Integer = 0, totRecords As Integer = rstReload.RecordCount
        lvwAuditList.Items.Clear()
        With rstReload
            While Not .EOF
                Dim AuditList As New ListViewItem
                canter = canter + 1
                AuditList.Text = canter
                AuditList.SubItems.Add(.Fields(1).Value) ' file no
                AuditList.SubItems.Add(.Fields(16).Value) ' employee name
                AuditList.SubItems.Add(Format(.Fields(5).Value, "#,##0.00")) ' Total Income
                If Microsoft.VisualBasic.IsDBNull(.Fields(20).Value) = False Then
                    AuditList.SubItems.Add(Format(.Fields(20).Value, "#,##0.00")) ' Total Relief
                Else
                    AuditList.SubItems.Add("0.00")
                End If

                AuditList.SubItems.Add(Format(.Fields(23).Value, "#,##0.00")) ' Tax Payable
                If Microsoft.VisualBasic.IsDBNull(.Fields(24).Value) = False Then
                    AuditList.SubItems.Add(Format(.Fields(24).Value, "#,##0.00")) ' Tax Deducted
                Else
                    AuditList.SubItems.Add("0.00") ' Tax Deducted
                End If
                AuditList.SubItems.Add(.Fields(34).Value) ' Months
                AuditList.SubItems.Add(.Fields(33).Value) ' Nation
                lvwAuditList.Items.Add(AuditList)
                .MoveNext()
            End While
        End With
    End Sub

    Private Sub LinkLabel7_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel7.LinkClicked
        TaxAuditDataImport.ShowDialog()
    End Sub

    Private Sub lvwAuditList_MouseDoubleClick(ByVal sender As Object, ByVal e As System.Windows.Forms.MouseEventArgs) Handles lvwAuditList.MouseDoubleClick
        If lvwAuditList.SelectedItems.Count = 0 Then Exit Sub
        Dim xIndex As Integer = 0
        xIndex = lvwAuditList.SelectedItems(0).Index
        TaxAuditSelectedRec = lvwAuditList.Items(xIndex).SubItems(1).Text
        ' retrieve record set from database and load to form
        Dim rsLoader As New ADODB.Recordset
        rsLoader.Open("select * from auditreturn where assno='" & TaxAuditSelectedRec & "' and AgentNo='" & lblAgentNo.Text & "' and fYear=" & Val(lblYear.Text), Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockPessimistic)
        If rsLoader.EOF = False Then
            With rsLoader
                ' load the entire record to the add/edit form
                AuditDataAdd.txtEmpNo.Text = .Fields(1).Value
                AuditDataAdd.txtEmpName.Text = .Fields(16).Value
                AuditDataAdd.txtBasic.Text = .Fields(18).Value
                AuditDataAdd.txtHousing.Text = .Fields(32).Value
                AuditDataAdd.txtTransport.Text = .Fields(26).Value
                AuditDataAdd.txtEntertain.Text = IIf(Microsoft.VisualBasic.IsDBNull(.Fields(28).Value), 0, .Fields(28).Value)
                AuditDataAdd.txtMeal.Text = .Fields(29).Value
                AuditDataAdd.txtLeave.Text = .Fields(30).Value
                AuditDataAdd.txtUtility.Text = .Fields(27).Value
                AuditDataAdd.txtNPI.Text = .Fields(6).Value
                AuditDataAdd.txtTaxDeducted.Text = .Fields(24).Value
                AuditDataAdd.txtTaxPayable.Text = .Fields(23).Value
                AuditDataAdd.txtTaxIncome.Text = .Fields(19).Value
                AuditDataAdd.txtMonths.Text = .Fields(34).Value
                AuditDataAdd.cmbCategory.Text = .Fields(33).Value
                AuditDataAdd.txtNHF.Text = .Fields(8).Value
                AuditDataAdd.txtNSITF.Text = .Fields(9).Value
                AuditDataAdd.txtPension.Text = .Fields(7).Value
                AuditDataAdd.txtHealth.Text = IIf(Microsoft.VisualBasic.IsDBNull(.Fields(13).Value), 0, .Fields(13).Value)
                AuditDataAdd.txtOtherAllow.Text = IIf(Microsoft.VisualBasic.IsDBNull(.Fields(14).Value), 0, .Fields(14).Value)
                AuditDataAdd.txtUnderDeduct.Text = .Fields(25).Value

                ' other fields not listed will perorm auto-compute
            End With
            auditADDflag = False
            If IsAutoNum Then
                AuditDataAdd.lblInfo.Text = "Auto Numbering is Enabled"
                AuditDataAdd.txtEmpNo.Enabled = False
            Else
                AuditDataAdd.lblInfo.Text = ""
                AuditDataAdd.txtEmpNo.Enabled = True
            End If
            AuditDataAdd.ShowDialog()
        End If
    End Sub

    Private Sub LinkLabel3_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked
        Me.Close()
    End Sub

    Private Sub lvwAuditList_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvwAuditList.SelectedIndexChanged

    End Sub

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim xpt As New rptAgentList, dt As New DataDynamics.ActiveReports.DataSources.OleDBDataSource()
        dt.ConnectionString = ""
        xpt.Show()
    End Sub

    Private Sub LinkLabel9_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel9.LinkClicked
        If Len(lblAgentNo.Text) > 0 Then
            AuditReCompute.lblAgentName.Text = lblCoyName.Text
            AuditReCompute.lblYear.Text = lblYear.Text
            AuditReCompute.ShowDialog()
        Else
            MessageBox.Show("Please Browse to select a company", "Wait", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End If
    End Sub
End Class
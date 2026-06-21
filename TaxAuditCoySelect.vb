Public Class TaxAuditCoySelect
    Dim rstAuditList As New ADODB.Recordset
    Private Sub frmTaxAuditCoySelect_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.ForeColor = Color.FromArgb(ColorRed, ColorGreen, ColorBlue)
        rstAuditList.Open("Select * from AuditAdmin order by Agent", Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        Dim xPos As Integer = 0
        With rstAuditList
            While Not .EOF
                Dim xList As New ListViewItem
                xPos = xPos + 1
                xList.Text = xPos
                xList.SubItems.Add(.Fields(0).Value)
                xList.SubItems.Add(.Fields(1).Value)
                xList.SubItems.Add(.Fields(4).Value)
                xList.SubItems.Add(.Fields(7).Value)
                xList.SubItems.Add(.Fields(2).Value)
                If Microsoft.VisualBasic.IsDBNull(.Fields(11).Value) Then ' nhf
                    xList.SubItems.Add(False)
                Else
                    xList.SubItems.Add(.Fields(11).Value)
                End If
                If Microsoft.VisualBasic.IsDBNull(.Fields(12).Value) Then ' nsitf
                    xList.SubItems.Add(False)
                Else
                    xList.SubItems.Add(.Fields(12).Value)
                End If
                If Microsoft.VisualBasic.IsDBNull(.Fields(13).Value) Then ' pension
                    xList.SubItems.Add(False)
                Else
                    xList.SubItems.Add(.Fields(13).Value)
                End If
                If Microsoft.VisualBasic.IsDBNull(.Fields(14).Value) Then ' HIS
                    xList.SubItems.Add(False)
                Else
                    xList.SubItems.Add(.Fields(14).Value)
                End If
                If Microsoft.VisualBasic.IsDBNull(.Fields(15).Value) Then ' autonum
                    xList.SubItems.Add(False)
                Else
                    xList.SubItems.Add(.Fields(15).Value)
                End If
                If Microsoft.VisualBasic.IsDBNull(.Fields(16).Value) Then ' num len
                    xList.SubItems.Add(False)
                Else
                    xList.SubItems.Add(.Fields(16).Value)
                End If
                If Microsoft.VisualBasic.IsDBNull(.Fields(17).Value) Then ' Last Number
                    xList.SubItems.Add(False)
                Else
                    xList.SubItems.Add(.Fields(17).Value)
                End If
                lvwCoySelect.Items.Add(xList)
                .MoveNext()
            End While
        End With
        rstAuditList.Close()
        FileLoadProgress.Visible = False
    End Sub

    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Me.Close()
    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        If lvwCoySelect.SelectedItems.Count = 0 Then Exit Sub
        Try
            Dim xIndex As Integer = 0, nameSearch As String = "", yearSearch As Integer = 0
            xIndex = lvwCoySelect.SelectedItems(0).Index
            nameSearch = lvwCoySelect.Items(xIndex).SubItems(5).Text
            yearSearch = Val(lvwCoySelect.Items(xIndex).SubItems(3).Text)
            Select Case LinkLabel1.Text
                Case "S&elect" ' this is used with tax audit agent select
                    ' 
                    TaxAudit.lblAgentNo.Text = lvwCoySelect.Items(xIndex).SubItems(5).Text
                    TaxAudit.lblCoyAddress.Text = lvwCoySelect.Items(xIndex).SubItems(2).Text
                    TaxAudit.lblYear.Text = lvwCoySelect.Items(xIndex).SubItems(3).Text
                    TaxAudit.lblCoyName.Text = lvwCoySelect.Items(xIndex).SubItems(1).Text
                    ' retrieve deductions rules
                    IsNHF = IIf(lvwCoySelect.Items(xIndex).SubItems(6).Text = True, True, False)
                    IsNSITF = IIf(lvwCoySelect.Items(xIndex).SubItems(7).Text = True, True, False)
                    IsPension = IIf(lvwCoySelect.Items(xIndex).SubItems(8).Text = True, True, False)
                    isHIS = IIf(lvwCoySelect.Items(xIndex).SubItems(9).Text = True, True, False)
                    IsAutoNum = IIf(lvwCoySelect.Items(xIndex).SubItems(10).Text = 1, True, False)
                    MaxNumLen = Val(lvwCoySelect.Items(xIndex).SubItems(11).Text)
                    AuditLastRecNumber = Val(lvwCoySelect.Items(xIndex).SubItems(12).Text)
                    '
                    ' lets load the records into the main window
                    Dim rstRecords As New ADODB.Recordset
                    TaxAudit.lvwAuditList.Items.Clear()
                    rstRecords.Open("Select * from AuditReturn where AgentNo='" & nameSearch & "' and fYear=" & yearSearch & " Order by TpName", Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
                    Dim Canter As Integer = 0, TotRecords As Integer = rstRecords.RecordCount
                    FileLoadProgress.Visible = True
                    With rstRecords
                        While Not .EOF
                            Dim AuditList As New ListViewItem
                            Canter = Canter + 1
                            FileLoadProgress.Value = (Canter / TotRecords) * 100
                            AuditList.Text = Canter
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
                            TaxAudit.lvwAuditList.Items.Add(AuditList)
                            .MoveNext()
                        End While
                    End With
                Case "U&se" ' this is used only with import
                    TaxAuditDataImport.lblAgentNo.Text = lvwCoySelect.Items(xIndex).SubItems(5).Text
                    TaxAuditDataImport.lblYear.Text = yearSearch
                    TaxAuditDataImport.lblAgentName.Text = lvwCoySelect.Items(xIndex).SubItems(1).Text
            End Select
        Catch ex As Exception
            MessageBox.Show("Data manipulation error just occured:" & Chr(13) & _
                            ex.Message, "Error", MessageBoxButtons.OK)
        End Try
        Me.Close()
    End Sub

    Private Sub lvwCoySelect_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles lvwCoySelect.SelectedIndexChanged

    End Sub
End Class
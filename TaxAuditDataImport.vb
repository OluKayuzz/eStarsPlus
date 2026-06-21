Public Class TaxAuditDataImport
    Dim fileToExport As String = ""
    Private Sub frmTaxAuditDataImport_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.ForeColor = Color.FromArgb(ColorRed, ColorGreen, ColorBlue)
        lblAgentName.Text = ""
        lblAgentNo.Text = ""
        lblYear.Text = ""
        lblExcelFile.Text = ""

    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        TaxAuditCoySelect.LinkLabel1.Text = "U&se"
        TaxAuditCoySelect.ShowDialog()
    End Sub

    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Dim NewFile As New OpenFileDialog
        NewFile.DefaultExt = "Excel File|*.xls"
        NewFile.Title = "Select MSExcel file to Import"
        NewFile.ShowDialog()
        lblExcelFile.Text = NewFile.FileName
        Try
            If Len(lblExcelFile.Text) > 2 Then
                fileToExport = NewFile.FileName
                lnkImport.Enabled = True
                Dim con As New ADODB.Connection
                Dim rs As New ADODB.Recordset

                With con
                    .CursorLocation = ADODB.CursorLocationEnum.adUseClient
                    .Provider = "Microsoft.Jet.OLEDB.4.0"
                    .ConnectionString = "Data Source=" & lblExcelFile.Text & ";Extended Properties=Excel 8.0;"
                    .Open()
                End With

                rs.Open("Select * from [Sheet1$]", con, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockBatchOptimistic)
                lblInformation.Text = "File contains " & rs.RecordCount & " record(s)"
                rs.Close()
                con.Close()
            End If
        Catch ex As Exception
            MessageBox.Show("Error in Excel Database, please check your data", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End Try
    End Sub

    Private Sub lnkImport_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkImport.LinkClicked
        ' open the excel file
        Try
            Dim con As New ADODB.Connection
            Dim rs As New ADODB.Recordset

            With con
                .CursorLocation = ADODB.CursorLocationEnum.adUseClient
                .Provider = "Microsoft.Jet.OLEDB.4.0"
                .ConnectionString = "Data Source=" & lblExcelFile.Text & ";Extended Properties=Excel 8.0;"
                .Open()
            End With

            rs.Open("Select * from [Sheet1$]", con, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockBatchOptimistic)

            If rs.RecordCount = 0 Then
                MsgBox("Sorry, no record is found to import")
                rs.Close()
                con.Close()
            End If
            ' start importing the table
            Dim totCnt As Integer = rs.RecordCount
            ' test for validity of the data before comencing import
            ' field must be in the following order:
            'EmployeeName,Basic,housing,transport,entertainment,utiliy,meal,leave,other,tax deducted,Months
            ' totalling 11 fields in all
            '----employee number will be automatically allocated
            '
            ' first check total field
            If rs.Fields.Count < 11 Or rs.Fields.Count > 11 Then
                MessageBox.Show("Required field count not detected, please check your data again", "Error", MessageBoxButtons.OK)
                rs.Close()
                Exit Sub
            End If
            'check the field types 
            For i = 1 To 9
                If rs.Fields(i).Type <> ADODB.DataTypeEnum.adCurrency Then
                    MessageBox.Show("Currency type expected in field number " & i & Chr(13) & _
                                    "Operation is hereby aborted..", "Error", MessageBoxButtons.OK)
                    Exit Sub
                End If
            Next
            ' data should now be ready for export now
            ' open the recordset
            Dim rsTarget As New ADODB.Recordset, SourceCount As Integer = 0
            Dim rstUpdate As New ADODB.Recordset, newNum As Integer = 0
            rstUpdate.Open("Select * from AuditAdmin where fileno='" & lblAgentNo.Text & "' and StartPeriod=" & Val(lblYear.Text), Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            If rstUpdate.EOF = False Then
                AuditLastRecNumber = IIf(Microsoft.VisualBasic.IsDBNull(rstUpdate.Fields(17).Value) = True, 0, rstUpdate.Fields(17).Value)
            End If
            rsTarget.Open("Select * from AuditReturn where AgentNo='" & lblAgentNo.Text & "' and fYear=" & Val(lblYear.Text), Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            ImportProgress.Visible = True
            With rs
                While Not .EOF
                    SourceCount = +1
                    ImportProgress.Value = (SourceCount / totCnt) * 100
                    rsTarget.AddNew()
                    rsTarget.Fields(16).Value = .Fields(0).Value
                    rsTarget.Fields(18).Value = .Fields(1).Value
                    rsTarget.Fields(32).Value = .Fields(2).Value
                    rsTarget.Fields(26).Value = .Fields(3).Value
                    rsTarget.Fields(28).Value = .Fields(4).Value
                    rsTarget.Fields(27).Value = .Fields(5).Value
                    rsTarget.Fields(29).Value = .Fields(6).Value
                    rsTarget.Fields(30).Value = .Fields(7).Value
                    rsTarget.Fields(14).Value = .Fields(8).Value
                    rsTarget.Fields(24).Value = .Fields(9).Value
                    rsTarget.Fields(34).Value = .Fields(10).Value
                    ' attach identification details
                    rsTarget.Fields(2).Value = lblAgentNo.Text
                    rsTarget.Fields(4).Value = Val(lblYear.Text)
                    ' Import uses auto numbering on each records imported
                    '----------------
                    ' generate auto numbering based on definition
                    ' retrieve a fresh last number from the auditadmin file
                    ' in case data entry mode is in multi-user environment
                    AuditLastRecNumber = AuditLastRecNumber + 1
                    newNum = Trim(Str(AuditLastRecNumber))
                    If Len(newNum) < 5 Then
                        newNum = StrDup(5 - Len(newNum), "0") & newNum
                    End If
                    rsTarget.Fields(1).Value = newNum
                    rsTarget.Update()
                    .MoveNext()
                End While
                ' update agent header information
                rstUpdate.Fields(16).Value = 5
                rstUpdate.Fields(17).Value = AuditLastRecNumber
                rstUpdate.Update()
                rstUpdate.Close()
                '--------------------------------
                MaxNumLen = 5
                lblInformation.Text = "Import completed successfully, open the file and RE-COMPUTE..."
                ImportProgress.Visible = False
                lnkImport.Enabled = False
                rs.Close()
                rsTarget.Close()
            End With
        Catch ex As Exception
            MessageBox.Show("The following Error Just Occured:" & Chr(13) & _
                            ex.Message, "Error", MessageBoxButtons.OK)
            Exit Sub
        End Try

    End Sub
End Class
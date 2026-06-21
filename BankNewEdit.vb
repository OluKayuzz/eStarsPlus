Imports System.Data.SqlClient

Public Class BankNewEdit

    Private Sub frmBankNewEdit_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Me.ForeColor = Color.FromArgb(ColorRed, ColorGreen, ColorBlue)
        'TODO: This line of code loads data into the 'OfficeDataSet.TaxOffice' table. You can move, or remove it, as needed.
        Dim rsTaxOff As New ADODB.Recordset
        Try
            rsTaxOff.Open("Select * from TaxOffice order by StationName", Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            With rsTaxOff
                While Not .EOF
                    cmbTaxOffice.Items.Add(.Fields(0).Value)
                    .MoveNext()
                End While
            End With
        Catch BankErr As Exception
            MessageBox.Show(BankErr.Message, Me.Text)
        End Try

        If BankAddFlag = False Then
            txtAccountNo.Text = MemArray(1, 1)
            txtBankName.Text = MemArray(2, 1)
            txtBankAddress.Text = MemArray(3, 1)
            dtDate.Text = MemArray(5, 1)
            cmbTaxOffice.Text = MemArray(0, 1)
            chkActive.Checked = IIf(MemArray(11, 1) = 1, True, False)
            chkShow.Checked = IIf(MemArray(4, 1) = True, True, False)
            txtContact.Text = MemArray(10, 1)
            txtContactPhone.Text = MemArray(6, 1)
            txtContactFax.Text = MemArray(7, 1)
            txtContacteMail.Text = MemArray(8, 1)
            txtContactWeb.Text = MemArray(9, 1)

        End If
        If BankAddFlag = False Then ' disable the code when editing
            txtAccountNo.Enabled = False
        End If

    End Sub

    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Me.Close()
    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        Dim rsTaxOff As New ADODB.Recordset
        ' check for entries that should be there
        If txtAccountNo.Text = "" Then
            MessageBox.Show("Blank Account number is not allowed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            txtAccountNo.Focus()
        End If
        If txtBankName.Text = "" Then
            MessageBox.Show("Blank Bank Name is not allowed", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop)
            txtBankName.Focus()
        End If
        Dim rstBankChanges As New ADODB.Recordset
        rstBankChanges.Open("Select * from Banks", Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        Select Case BankAddFlag
            Case True ' add new record
                ' check for duplicate
                If RecordFound("Banks", "BankCode", txtAccountNo.Text) = False Then
                    With rstBankChanges
                        .AddNew()
                        .Fields(2).Value = txtAccountNo.Text
                        .Fields(3).Value = txtBankName.Text
                        .Fields(4).Value = txtBankAddress.Text
                        .Fields(6).Value = dtDate.Value
                        .Fields(0).Value = cmbTaxOffice.Text
                        .Fields(12).Value = IIf(chkActive.Checked = True, True, False)
                        .Fields(5).Value = IIf(chkShow.Checked = True, True, False)
                        .Fields(11).Value = txtContact.Text
                        .Fields(7).Value = txtContactPhone.Text
                        .Fields(8).Value = txtContactFax.Text
                        .Fields(9).Value = txtContacteMail.Text
                        .Fields(10).Value = txtContactWeb.Text
                        .Update()
                        ClearForm()
                        txtAccountNo.Focus()
                    End With
                Else
                    MessageBox.Show("Account number already exist", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                    txtAccountNo.Focus()
                End If
            Case False ' editing is in progress
                rstBankChanges.Find("AccountNo='" & txtAccountNo.Text & "'", , ADODB.SearchDirectionEnum.adSearchForward, 1)
                If rstBankChanges.EOF = False Then
                    With rstBankChanges
                        .Fields(2).Value = txtAccountNo.Text
                        .Fields(3).Value = txtBankName.Text
                        .Fields(4).Value = txtBankAddress.Text
                        .Fields(6).Value = dtDate.Text
                        .Fields(0).Value = GetCode(rsTaxOff, "StationName", cmbTaxOffice.Text, 0)
                        .Fields(12).Value = IIf(chkActive.Checked = True, True, False)
                        .Fields(5).Value = IIf(chkShow.Checked = True, True, False)
                        .Fields(11).Value = txtContact.Text
                        .Fields(7).Value = txtContactPhone.Text
                        .Fields(8).Value = txtContactFax.Text
                        .Fields(9).Value = txtContacteMail.Text
                        .Fields(10).Value = txtContactWeb.Text
                        .Update()
                    End With
                    Me.Close()
                End If
        End Select

    End Sub
    Private Sub ClearForm()
        txtAccountNo.Text = ""
        txtBankName.Text = ""
        txtBankAddress.Text = ""
        dtDate.Text = Today()
        cmbTaxOffice.Text = ""
        chkActive.Checked = False
        chkShow.Checked = False
        txtContact.Text = ""
        txtContactPhone.Text = ""
        txtContactFax.Text = ""
        txtContacteMail.Text = ""
        txtContactWeb.Text = ""
    End Sub

End Class
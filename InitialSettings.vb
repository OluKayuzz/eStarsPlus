Imports System.IO
Public Class InitialSettings

    Private Sub InitialSetting_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        If AtLoading Then
            If GetSetConnectionInfo() Then
                OpenConnection()
                If ConnectionOpen Then
                    LogOn.Show()
                    Me.Close()
                    Exit Sub
                End If
            End If
        End If
        txtSvrName.Text = svrName
        If Passworded Then
            chkPassworded.CheckState = CheckState.Checked
            chkPassworded_CheckedChanged(Me, e)
            txtSvrPW.Text = svrPW
            txtSvrPWC.Text = svrPW
        ElseIf Not Passworded Then
            chkPassworded.CheckState = CheckState.Unchecked
            chkPassworded_CheckedChanged(Me, e)
        End If
        txtClientName.Text = ClientName
        txtClientaddress.Text = ClientAddress
        txtClientURL.Text = ClientURL
        txtClientPrf.Text = ClientPrf
    End Sub

    Private Sub lblSave_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lblSave.LinkClicked
        If Valid() Then
            svrName = UCase(txtSvrName.Text)
            svrPW = txtSvrPW.Text
            'Passworded had been set in the chkPassworded Change Event
            ClientName = UCase(txtClientName.Text)
            ClientAddress = UCase(txtClientaddress.Text)
            ClientURL = txtClientURL.Text
            ClientPrf = UCase(txtClientPrf.Text)
            If File.Exists("001qct.bin") Then File.Delete("001qct.bin")
            If AtLoading Then
                AtLoading = False
                If GetSetConnectionInfo() Then
                    OpenConnection()
                    If ConnectionOpen Then
                        If MsgBox("Information Saved and connection established." & vbCrLf & "Do you want to continue loading application?", _
                                  MsgBoxStyle.Information + MsgBoxStyle.YesNo, "eStars") = MsgBoxResult.Yes Then
                            LogOn.Show()
                            Me.Close()
                        Else
                            End
                        End If
                    ElseIf Not ConnectionOpen Then
                        MsgBox("Information Saved but Connection could not be establshed." & vbCrLf & "Please reload application to establish valid connection", _
                                  MsgBoxStyle.Information, "eStars")
                        End
                    End If
                End If
            ElseIf Not AtLoading Then
                If GetSetConnectionInfo() Then
                    MsgBox("Settings Saved." & vbCrLf & vbCrLf & _
                           "Note: New Connection Settings shall be applied on the next loading of the application. However the new Client Settings have been applied.", MsgBoxStyle.Information, "Notice")
                Else
                    MsgBox("An Error occured. Unable to save Settings." & vbCrLf & vbCrLf & _
                           "Note: Please contact your administrator and report this error." & vbCrLf & _
                           "Please maintain the current working application Settings.", MsgBoxStyle.Information, "Notice")
                End If
            End If
        End If
    End Sub

    Private Function Valid() As Boolean
        If Trim(txtSvrName.Text) = "" Then
            MsgBox("Server Name is Required.", vbInformation + vbCritical, "Error")
            Valid = False
            txtSvrName.Focus()
            Exit Function
        ElseIf Passworded Then
            If Trim(txtSvrPW.Text) = "" Then
                MsgBox("Server Password is Required.", vbInformation + vbCritical, "Error")
                txtSvrPW.Focus()
                Valid = False
                Exit Function
            ElseIf Trim(txtSvrPWC.Text) = "" Then
                MsgBox("Server Password Confirmation is Required.", vbInformation + vbCritical, "Error")
                txtSvrPWC.Focus()
                Valid = False
                Exit Function
            End If
        ElseIf Trim(txtSvrPWC.Text) <> Trim(txtSvrPW.Text) Then
            MsgBox("Server Password can not be confirmed.", vbInformation + vbCritical, "Error")
            txtSvrPWC.Focus()
            Valid = False
            Exit Function
        ElseIf Trim(txtClientName.Text) = "" Then
            MsgBox("Client Name is Required", vbInformation + vbCritical, "Error")
            Valid = False
            txtClientName.Focus()
            Exit Function
        ElseIf Trim(txtClientaddress.Text) = "" Then
            MsgBox("Client Address is Required", vbInformation + vbCritical, "Error")
            Valid = False
            txtClientaddress.Focus()
            Exit Function
        ElseIf Trim(txtClientURL.Text) = "" Then
            MsgBox("Client URL is Required", vbInformation + vbCritical, "Error")
            Valid = False
            txtClientURL.Focus()
            Exit Function
        ElseIf Trim(txtClientPrf.Text) = "" Then
            MsgBox("Client Prefix is Required", vbInformation + vbCritical, "Error")
            Valid = False
            txtClientPrf.Focus()
            Exit Function
        End If
        Valid = True
    End Function

    Private Sub txtSvrPWC_Validating(ByVal sender As Object, ByVal e As System.ComponentModel.CancelEventArgs) Handles txtSvrPWC.Validating
        If Trim(txtSvrPW.Text) = "" And Trim(txtSvrPWC.Text) <> "" Then
            MsgBox("Server Password is Required.", vbInformation + vbCritical, "Error")
            txtSvrPW.Focus()
            Exit Sub
        ElseIf Trim(txtSvrPWC.Text) = "" And Trim(txtSvrPW.Text) <> "" Then
            MsgBox("Server Password Confirmation is Required.", vbInformation + vbCritical, "Error")
            txtSvrPWC.Focus()
            Exit Sub
        ElseIf Trim(txtSvrPWC.Text) <> Trim(txtSvrPW.Text) Then
            MsgBox("Server Password can not be confirmed.", vbInformation + vbCritical, "Error")
            txtSvrPWC.Focus()
            Exit Sub
        End If
    End Sub

    Private Sub lblCancel_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lblCancel.LinkClicked
        If AtLoading And Not ConnectionOpen Then
            End
        ElseIf Not AtLoading Then
            Close()
        End If
    End Sub

    Private Sub chkPassworded_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles chkPassworded.CheckedChanged
        Select Case chkPassworded.CheckState
            Case CheckState.Checked
                txtSvrPW.Text = ""
                txtSvrPWC.Text = ""
                txtSvrPW.Enabled = True
                txtSvrPWC.Enabled = True
                lblPW.Enabled = True
                lblPWC.Enabled = True
                Passworded = True
                txtSvrPW.Focus()
            Case CheckState.Indeterminate And CheckState.Unchecked
                txtSvrPW.Text = ""
                txtSvrPWC.Text = ""
                txtSvrPW.Enabled = False
                txtSvrPWC.Enabled = False
                lblPW.Enabled = False
                lblPWC.Enabled = False
                Passworded = False
        End Select
    End Sub
End Class
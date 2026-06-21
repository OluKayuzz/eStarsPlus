Public Class LogOn

    ' TODO: Insert code to perform custom authentication using the provided username and password 
    ' (See http://go.microsoft.com/fwlink/?LinkId=35339).  
    ' The custom principal can then be attached to the current thread's principal as follows: 
    '     My.User.CurrentPrincipal = CustomPrincipal
    ' where CustomPrincipal is the IPrincipal implementation used to perform authentication. 
    ' Subsequently, My.User will return identity information encapsulated in the CustomPrincipal object
    ' such as the username, display name, etc.
    Dim rstUsers As New ADODB.Recordset

    Private Sub cmdOK_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmdOk.Click
        Main.Show()
        Me.Close()
    End Sub

    Private Sub Cancel_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Cancel.Click
        Me.Close()
        End
    End Sub

    Private Sub frmLogOn_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Try
            rstUsers.Open("Select * from sysSecure order by UserName", Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            With rstUsers
                While Not .EOF
                    cmbUserList.Items.Add(Decode(rstUsers.Fields(0).Value))
                    rstUsers.MoveNext()
                End While
            End With
        Catch expErr As Exception
            MessageBox.Show(expErr.Message, Me.Text)
        End Try
        InitialSettings.Visible = False
    End Sub

    Private Sub PasswordTextBox_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles PasswordTextBox.TextChanged
        If UsernameLabel.Visible = True Then
            ' ordinary users
            rstUsers.Find("UserName='" & Decode(cmbUserList.SelectedItem) & "'", , ADODB.SearchDirectionEnum.adSearchForward, 1)
            If rstUsers.EOF = False Then
                If rstUsers.Fields(1).Value = Decode(PasswordTextBox.Text) Then
                    cmdOk.Enabled = True
                Else
                    cmdOk.Enabled = False
                End If
            Else
                cmdOk.Enabled = False
            End If
        Else
            'system admin
            rstUsers.Find("AccessCode ='" & Decode(PasswordTextBox.Text) & "'", , ADODB.SearchDirectionEnum.adSearchForward, 1)
            If rstUsers.EOF = False Then
                If rstUsers.Fields(14).Value = True Then
                    cmdOk.Enabled = True
                Else
                    cmdOk.Enabled = False
                End If
            Else
                cmdOk.Enabled = False
            End If
        End If
    End Sub

    Private Sub cmbUserList_SelectedIndexChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles cmbUserList.SelectedIndexChanged

    End Sub

    Private Sub lnkAdmin_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles lnkAdmin.LinkClicked
        If UsernameLabel.Visible = True Then
            UsernameLabel.Visible = False
            cmbUserList.Visible = False
            lnkAdmin.Left = 241
            lnkAdmin.Top = 53
            PasswordTextBox.Focus()
        Else
            UsernameLabel.Visible = True
            cmbUserList.Visible = True
            lnkAdmin.Left = 308
            lnkAdmin.Top = 9
            cmbUserList.Focus()
        End If
    End Sub
End Class

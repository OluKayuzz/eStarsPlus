Public Class AuditReCompute
    Dim r_PersonalAllow, r_ChildAllow, r_DependAllow, r_HouseAllow, r_TransportAllow, r_EntertainAllow, r_MealAllow, r_LeaveAllow, r_OtherAllow
    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        TaxAuditOptions.ShowDialog()
    End Sub

    Private Sub frmAuditReCompute_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
        Dim CalYear As Integer = Val(TaxAudit.lblYear.Text)
        Me.ForeColor = Color.FromArgb(ColorRed, ColorGreen, ColorBlue)
        Me.Text = "Tax Audit Data Entry Mode - " & Microsoft.VisualBasic.Left(TaxAudit.lblCoyName.Text, 40) & "..., " & CalYear
        ' load the requested relief table into memory

        Dim rstRelief As New ADODB.Recordset
        Dim c1, c2, c3, c4, c5, xLink
        'Dim canter As Integer = 0
        rstRelief.Open("select * from ReliefTable where year=" & CalYear, Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        While Not rstRelief.EOF
            xLink = rstRelief.Fields(0).Value
            c5 = ""
            c1 = Mid(xLink, 1, 2)
            ' check if 'x' is in query
            c2 = StringPos("x", xLink)
            If c2 > 0 Then
                If Val(Mid(xLink, c2 + 2, 1)) = 0 Then
                    'meaning end of No of Person. xtract it
                    c5 = Mid(xLink, 4, c2 - 4)
                    c2 = Mid(xLink, c2 + 1, 1)
                End If
            Else
                ' no multiplication
                ' check for '%' in xlink before concluding that its only a fixed
                ' amount
                c2 = ""
                c5 = StringPos("%", xLink)
                If c5 = 0 Then
                    c5 = Val(Mid(xLink, 4, Len(xLink)))
                Else
                    c5 = ""
                End If

            End If
            c3 = StringPos("%", xLink)
            If c3 > 0 Then
                c3 = Mid(xLink, c3 - 2, 2)
                ' get the variable from xlink
                ' first locate 'of, in xlink
                c4 = StringPos("of", xLink)
                If c4 > 0 Then ' which will be
                    c4 = Mid(xLink, c4 + 3, Len(xLink))
                End If
            Else
                c3 = ""
                c4 = ""
            End If
            Select Case c1
                Case "PA"
                    r_PersonalAllow = Format(Val(c5), "########0.00")
                    LinkPersonal = xLink
                Case "CA"
                    r_ChildAllow = Format(Val(c5) * Val(c2), "#######0.00")
                    linkChild = xLink
                    gloChild = Val(r_ChildAllow)
                Case "DA"
                    r_DependAllow = Format(Val(c5) * Val(c2), "#######0.00")
                    linkDependant = xLink
                    gloDependant = Val(r_DependAllow)
                Case "IN"
                    linkInsurance = xLink
                Case "HA"
                    r_HouseAllow = Format(c5, "#######0.00")
                    linkHouse = xLink
                    gloHouse = Val(r_HouseAllow)
                Case "TA"
                    r_TransportAllow = Format(c5, "#######0.00")
                    linkTransport = xLink
                    gloTransport = Val(r_TransportAllow)
                Case "EA"
                    r_EntertainAllow = Format(c5, "#######0.00")
                    linkEntertain = xLink
                    gloEntertain = Val(r_EntertainAllow)
                Case "MS"
                    r_MealAllow = Format(c5, "#######0.00")
                    linkMeal = xLink
                    gloMeal = Val(r_MealAllow)
                Case "LA"
                    r_LeaveAllow = Format(c5, "#######0.00")
                    linkLeave = xLink
                    gloLeave = Val(r_LeaveAllow)
            End Select
            rstRelief.MoveNext()
        End While
        rstRelief.Close()
        '
        ' force excess relief mode
        '
        ' compute excess reliefs here
        '
        '-----------
        'Compute_Total_Income()
        '      Relief_Components(LinkPersonal, "PA")
        '      Relief_Components(linkChild, "CA")
        '      Relief_Components(linkDependant, "DA")
        '      Relief_Components(linkInsurance, "IN")
        '      Relief_Components(linkTransport, "TA")
        '      Relief_Components(linkHouse, "HA")
        '      Relief_Components(linkEntertain, "EA")
        '      Relief_Components(linkMeal, "MS")
        '      Relief_Components(linkLeave, "LA")
        '      Compute_Deductions()
        '      Compute_Reliefs()
        '      Compute_TaxPayable()
    End Sub


    Private Sub LinkLabel3_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked
        Me.Close()
    End Sub

    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        ' computation starts here

    End Sub


End Class
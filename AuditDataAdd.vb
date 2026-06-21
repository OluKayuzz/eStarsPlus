Public Class AuditDataAdd
    Dim linkHouse, linkTransport, linkMeal, LinkPersonal, linkChild, linkEntertain, linkLeave, _
    linkDependant, linkInsurance
    Dim gloHouse, gloTransport, gloMeal, gloUtility, gloLeave, gloEntertain, gloChild, gloDependant
    Dim rstDeduct As New ADODB.Recordset
    Private Sub frmAuditDataAdd_Load(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.Load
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
                    txtPersonalAllow.Text = Format(Val(c5), "########0.00")
                    LinkPersonal = xLink
                Case "CA"
                    txtChildAllow.Text = Format(Val(c5) * Val(c2), "#######0.00")
                    linkChild = xLink
                    gloChild = Val(txtChildAllow.Text)
                Case "DA"
                    txtDependAllow.Text = Format(Val(c5) * Val(c2), "#######0.00")
                    linkDependant = xLink
                    gloDependant = Val(txtDependAllow.Text)
                Case "IN"
                    linkInsurance = xLink
                Case "HA"
                    txtHouseRel.Text = Format(c5, "#######0.00")
                    linkHouse = xLink
                    gloHouse = Val(txtHouseRel.Text)
                Case "TA"
                    txtTransportRel.Text = Format(c5, "#######0.00")
                    linkTransport = xLink
                    gloTransport = Val(txtTransportRel.Text)
                Case "EA"
                    txtEntertainRel.Text = Format(c5, "#######0.00")
                    linkEntertain = xLink
                    gloEntertain = Val(txtEntertainRel.Text)
                Case "MS"
                    txtMealRel.Text = Format(c5, "#######0.00")
                    linkMeal = xLink
                    gloMeal = Val(txtMealRel.Text)
                Case "LA"
                    txtLeaveRel.Text = Format(c5, "#######0.00")
                    linkLeave = xLink
                    gloLeave = Val(txtLeaveRel.Text)
            End Select
            rstRelief.MoveNext()
        End While
        rstRelief.Close()
        '
        ' force excess relief mode
        '
        Dim ef As New System.EventArgs
        txtHousing_TextChanged(txtHousing, ef)
        txtTransport_TextChanged(txtTransport, ef)
        txtUtility_TextChanged(txtUtility, ef)
        txtMeal_TextChanged(txtMeal, ef)
        txtEntertain_TextChanged(txtEntertain, ef)
        txtLeave_TextChanged(txtLeave, ef)
        txtNPI_TextChanged(txtNPI, ef)
        '
        '-----------
        Compute_Total_Income()
        Relief_Components(LinkPersonal, "PA")
        Relief_Components(linkChild, "CA")
        Relief_Components(linkDependant, "DA")
        Relief_Components(linkInsurance, "IN")
        Relief_Components(linkTransport, "TA")
        Relief_Components(linkHouse, "HA")
        Relief_Components(linkEntertain, "EA")
        Relief_Components(linkMeal, "MS")
        Relief_Components(linkLeave, "LA")
        Compute_Deductions()
        Compute_Reliefs()
        Compute_TaxPayable()
    End Sub

    Private Sub txtEmpNo_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtEmpNo.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send(Chr(&H9))
        End If
    End Sub

    Private Sub txtEmpName_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtEmpName.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send(Chr(&H9))
        End If
    End Sub

    Private Sub txtMonths_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtMonths.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send(Chr(&H9))
        End If
    End Sub

    Private Sub cmbCategory_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles cmbCategory.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send(Chr(&H9))
        End If
    End Sub

    Private Sub txtBasic_GotFocus(ByVal sender As Object, ByVal e As System.EventArgs) Handles txtBasic.GotFocus
        txtBasic.SelectionStart = 0
        txtBasic.SelectionLength = Len(txtBasic.Text)
    End Sub

    Private Sub txtBasic_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtBasic.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send(Chr(&H9))
        End If
    End Sub

    Private Sub txtHousing_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtHousing.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send(Chr(&H9))
        End If
    End Sub

    Private Sub txtTransport_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTransport.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send(Chr(&H9))
        End If
    End Sub

    Private Sub txtUtility_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtUtility.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send(Chr(&H9))
        End If
    End Sub

    Private Sub txtEntertain_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtEntertain.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send(Chr(&H9))
        End If
    End Sub

    Private Sub txtMeal_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtMeal.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send(Chr(&H9))
        End If
    End Sub

    Private Sub txtLeave_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtLeave.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send(Chr(&H9))
        End If
    End Sub

    Private Sub txtNPI_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtNPI.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send(Chr(&H9))
        End If
    End Sub

    Private Sub txtTaxDeducted_KeyPress(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles txtTaxDeducted.KeyPress
        If e.KeyChar = Chr(13) Then
            SendKeys.Send(Chr(&H9))
        End If
    End Sub


    Private Sub txtBasic_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtBasic.TextChanged
        txtBasicTax.Text = Format(Val(txtBasic.Text), "#######0.00")
        Compute_Total_Income()
        Relief_Components(LinkPersonal, "PA")
        Relief_Components(linkChild, "CA")
        Relief_Components(linkDependant, "DA")
        Relief_Components(linkInsurance, "IN")
        Relief_Components(linkTransport, "TA")
        Relief_Components(linkHouse, "HA")
        Relief_Components(linkEntertain, "EA")
        Relief_Components(linkMeal, "MS")
        Relief_Components(linkLeave, "LA")
        Compute_Deductions()
        Compute_Reliefs()
        Compute_TaxPayable()
    End Sub

    Private Sub txtHousing_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtHousing.TextChanged
        If Val(txtHousing.Text) > Val(txtHouseRel.Text) Then
            txtHousingTax.Text = Format(Val(txtHousing.Text) - Val(txtHouseRel.Text), "#######0.00")
        Else
            txtHousingTax.Text = "0.00"
        End If
        Compute_Total_Income()
        Relief_Components(LinkPersonal, "PA")
        Relief_Components(linkChild, "CA")
        Relief_Components(linkDependant, "DA")
        Relief_Components(linkInsurance, "IN")
        Relief_Components(linkTransport, "TA")
        Relief_Components(linkHouse, "HA")
        Relief_Components(linkEntertain, "EA")
        Relief_Components(linkMeal, "MS")
        Relief_Components(linkLeave, "LA")
        Compute_Deductions()
        Compute_Reliefs()
        Compute_TaxPayable()
    End Sub

    Private Sub txtTransport_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTransport.TextChanged
        If Val(txtTransport.Text) > Val(txtTransportRel.Text) Then
            txtTransportTax.Text = Format(Val(txtTransport.Text) - Val(txtTransportRel.Text), "#######0.00")
        Else
            txtTransportTax.Text = "0.00"
        End If
        Compute_Total_Income()
        Relief_Components(LinkPersonal, "PA")
        Relief_Components(linkChild, "CA")
        Relief_Components(linkDependant, "DA")
        Relief_Components(linkInsurance, "IN")
        Relief_Components(linkTransport, "TA")
        Relief_Components(linkHouse, "HA")
        Relief_Components(linkEntertain, "EA")
        Relief_Components(linkMeal, "MS")
        Relief_Components(linkLeave, "LA")
        Compute_Deductions()
        Compute_Reliefs()
        Compute_TaxPayable()
    End Sub

    Private Sub txtUtility_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtUtility.TextChanged
        If Val(txtUtility.Text) > Val(txtUtilityRel.Text) Then
            txtUtilityTax.Text = Format(Val(txtUtility.Text) - Val(txtUtilityRel.Text), "#######0.00")
        Else
            txtUtilityTax.Text = "0.00"
        End If
        Compute_Total_Income()
        Relief_Components(LinkPersonal, "PA")
        Relief_Components(linkChild, "CA")
        Relief_Components(linkDependant, "DA")
        Relief_Components(linkInsurance, "IN")
        Relief_Components(linkTransport, "TA")
        Relief_Components(linkHouse, "HA")
        Relief_Components(linkEntertain, "EA")
        Relief_Components(linkMeal, "MS")
        Relief_Components(linkLeave, "LA")
        Compute_Deductions()
        Compute_Reliefs()
        Compute_TaxPayable()
    End Sub

    Private Sub txtEntertain_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtEntertain.TextChanged
        If Val(txtEntertain.Text) > Val(txtEntertainRel.Text) Then
            txtEntertainTax.Text = Format(Val(txtEntertain.Text) - Val(txtEntertainRel.Text), "#######0.00")
        Else
            txtEntertainTax.Text = "0.00"
        End If
        Compute_Total_Income()
        Relief_Components(LinkPersonal, "PA")
        Relief_Components(linkChild, "CA")
        Relief_Components(linkDependant, "DA")
        Relief_Components(linkInsurance, "IN")
        Relief_Components(linkTransport, "TA")
        Relief_Components(linkHouse, "HA")
        Relief_Components(linkEntertain, "EA")
        Relief_Components(linkMeal, "MS")
        Relief_Components(linkLeave, "LA")
        Compute_Deductions()
        Compute_Reliefs()
        Compute_TaxPayable()
    End Sub

    Private Sub txtMeal_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtMeal.TextChanged
        If Val(txtMeal.Text) > Val(txtMealRel.Text) Then
            txtMealTax.Text = Format(Val(txtMeal.Text) - Val(txtMealRel.Text), "#######0.00")
        Else
            txtMealTax.Text = "0.00"
        End If
        Compute_Total_Income()
        Relief_Components(LinkPersonal, "PA")
        Relief_Components(linkChild, "CA")
        Relief_Components(linkDependant, "DA")
        Relief_Components(linkInsurance, "IN")
        Relief_Components(linkTransport, "TA")
        Relief_Components(linkHouse, "HA")
        Relief_Components(linkEntertain, "EA")
        Relief_Components(linkMeal, "MS")
        Relief_Components(linkLeave, "LA")
        Compute_Deductions()
        Compute_Reliefs()
        Compute_TaxPayable()
    End Sub

    Private Sub txtLeave_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtLeave.TextChanged
        If Val(txtLeave.Text) > Val(txtLeaveRel.Text) Then
            txtLeaveTax.Text = Format(Val(txtLeave.Text) - Val(txtLeaveRel.Text), "#######0.00")
        Else
            txtLeaveTax.Text = "0.00"
        End If
        Compute_Total_Income()
        Relief_Components(LinkPersonal, "PA")
        Relief_Components(linkChild, "CA")
        Relief_Components(linkDependant, "DA")
        Relief_Components(linkInsurance, "IN")
        Relief_Components(linkTransport, "TA")
        Relief_Components(linkHouse, "HA")
        Relief_Components(linkEntertain, "EA")
        Relief_Components(linkMeal, "MS")
        Relief_Components(linkLeave, "LA")
        Compute_Deductions()
        Compute_Reliefs()
        Compute_TaxPayable()
    End Sub

    Private Sub txtNPI_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtNPI.TextChanged
        Dim NpiStore As Single = Val(txtNPI.Text)
        txtNPItax.Text = Format(NpiStore, "#######0.00")
        Compute_Total_Income()
        Relief_Components(LinkPersonal, "PA")
        Relief_Components(linkChild, "CA")
        Relief_Components(linkDependant, "DA")
        Relief_Components(linkInsurance, "IN")
        Relief_Components(linkTransport, "TA")
        Relief_Components(linkHouse, "HA")
        Relief_Components(linkEntertain, "EA")
        Relief_Components(linkMeal, "MS")
        Relief_Components(linkLeave, "LA")
        Compute_Deductions()
        Compute_Reliefs()
        Compute_TaxPayable()
    End Sub

    Private Sub txtTaxDeducted_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtTaxDeducted.TextChanged
        txtUnderDeduct.Text = Format(Val(txtTaxPayable.Text) - Val(txtTaxDeducted.Text), "#######0.00")
    End Sub

    Private Sub Relief_Components(ByVal LinkVariable As String, ByVal xID As String)
        ' All allowance will be computed from the
        ' already stored variable called xLink
        '
        ' formula will be translated and computed here
        Dim c1, c2, c3, c4, c5
        'Dim canter As Integer = 0
        c5 = ""
        c1 = Mid(LinkVariable, 1, 2)
        ' check if 'x' is in query
        c2 = StringPos("x", LinkVariable)
        If c2 > 0 Then
            If Val(Mid(LinkVariable, c2 + 2, 1)) = 0 Then
                'meaning end of No of Person. xtract it
                c5 = Mid(LinkVariable, 4, c2 - 4) ' fixed value
                c2 = Mid(LinkVariable, c2 + 1, 1) ' no of person where applicable
            End If
        Else
            ' no multiplication
            ' check for '%' in linkvariable before concluding that its only a fixed
            ' amount
            c2 = ""
            c5 = StringPos("%", LinkVariable)
            If c5 = 0 Then
                c5 = Val(Mid(LinkVariable, 4, Len(LinkVariable))) ' percentage value
            Else
                c5 = ""
            End If
        End If
        c3 = StringPos("%", LinkVariable)
        If c3 > 0 Then
            c3 = Mid(LinkVariable, c3 - 2, 2)
            ' get the variable from linkvariable
            ' first locate 'of, in linkvariable
            c4 = StringPos("of", LinkVariable)
            If c4 > 0 Then ' which will be
                c4 = Mid(LinkVariable, c4 + 3, Len(LinkVariable))
            End If
        Else
            c3 = ""
            c4 = ""
        End If
        ' lets decode
        Dim totAllowances As Single = Val(txtPersonalAllow.Text) + Val(txtChildAllow.Text) + Val(txtDependAllow.Text) + Val(txtLeaveAllow.Text) + Val(txtOtherAllow.Text)
        Select Case xID
            Case "PA"
                txtPersonalAllow.Text = c5
                If Val(c2) > 0 Then ' meaning that number of persons apply
                    txtPersonalAllow.Text = Val(txtPersonalAllow.Text) * Val(c2)
                End If
                If Val(c3) > 0 Then ' meaning percentage apply 
                    ' get the value to use from c4
                    Select Case c4
                        Case "Salaries & Allowances"
                            txtPersonalAllow.Text = Format(Val(txtPersonalAllow.Text) + (Val(c3) / 100 * (Val(txtBasicTax.Text) + totAllowances)), "#######0.00")
                        Case "Trade/Prof/Vocation"
                            txtPersonalAllow.Text = Format(Val(txtPersonalAllow.Text) + (Val(c3) / 100 * Val(txtPersonalAllow.Text)), "#######0.00")
                        Case "Earned Income"
                            txtPersonalAllow.Text = Format(Val(txtPersonalAllow.Text) + (Val(c3) / 100 * Val(txtTotalIncome.Text)), "#######0.00")
                        Case "Unearned Income"
                            txtPersonalAllow.Text = Format(Val(txtPersonalAllow.Text) + (Val(c3) / 100 * Val(txtTotalDeduction.Text)), "#######0.00")
                        Case "Basic Salary"
                            txtPersonalAllow.Text = Format(Val(txtPersonalAllow.Text) + ((Val(c3) / 100 * Val(txtBasicTax.Text)) / Val(txtMonths.Text)) * 12, "#######0.00")
                        Case "Gross Income"
                            txtPersonalAllow.Text = Format(Val(txtPersonalAllow.Text) + (Val(c3) / 100 * (Val(txtTotalIncome.Text) + totAllowances)), "#######0.00")
                        Case "Chargeable Income"
                            txtPersonalAllow.Text = Format(Val(txtPersonalAllow.Text) + (Val(c3) / 100 * Val(txtTotalTaxable.Text)), "#######0.00")
                    End Select
                End If
            Case "CA"
                txtChildAllow.Text = c5
                If Val(c2) > 0 Then ' meaning that number of persons apply
                    txtChildAllow.Text = Val(txtChildAllow.Text) * Val(c2)
                End If
                If Val(c3) > 0 Then ' meaning percentage apply 
                    ' get the value to use from c4
                    Select Case c4
                        Case "Salaries & Allowances"
                            txtChildAllow.Text = Format(Val(txtChildAllow.Text) + (Val(c3) / 100 * (Val(txtBasicTax.Text) + totAllowances)), "#######0.00")
                        Case "Trade/Prof/Vocation"
                            txtChildAllow.Text = Format(Val(txtChildAllow.Text) + (Val(c3) / 100 * Val(txtPersonalAllow.Text)), "#######0.00")
                        Case "Earned Income"
                            txtChildAllow.Text = Format(Val(txtChildAllow.Text) + (Val(c3) / 100 * Val(txtTotalIncome.Text)), "#######0.00")
                        Case "Unearned Income"
                            txtChildAllow.Text = Format(Val(txtChildAllow.Text) + (Val(c3) / 100 * Val(txtTotalDeduction.Text)), "#######0.00")
                        Case "Basic Salary"
                            txtChildAllow.Text = Format(Val(txtChildAllow.Text) + ((Val(c3) / 100 * Val(txtBasicTax.Text)) / Val(txtMonths.Text)) * 12, "#######0.00")
                        Case "Gross Income"
                            txtChildAllow.Text = Format(Val(txtChildAllow.Text) + (Val(c3) / 100 * (Val(txtTotalIncome.Text) + totAllowances)), "#######0.00")
                        Case "Chargeable Income"
                            txtChildAllow.Text = Format(Val(txtChildAllow.Text) + (Val(c3) / 100 * Val(txtTotalTaxable.Text)), "#######0.00")
                    End Select
                End If
            Case "DA"
                txtDependAllow.Text = c5
                If Val(c2) > 0 Then ' meaning that number of persons apply
                    txtDependAllow.Text = Val(txtDependAllow.Text) * Val(c2)
                End If
                If Val(c3) > 0 Then ' meaning percentage apply 
                    ' get the value to use from c4
                    Select Case c4
                        Case "Salaries & Allowances"
                            txtDependAllow.Text = Format(Val(txtDependAllow.Text) + (Val(c3) / 100 * (Val(txtBasicTax.Text) + totAllowances)), "#######0.00")
                        Case "Trade/Prof/Vocation"
                            txtDependAllow.Text = Format(Val(txtDependAllow.Text) + (Val(c3) / 100 * Val(txtPersonalAllow.Text)), "#######0.00")
                        Case "Earned Income"
                            txtDependAllow.Text = Format(Val(txtDependAllow.Text) + (Val(c3) / 100 * Val(txtTotalIncome.Text)), "#######0.00")
                        Case "Unearned Income"
                            txtDependAllow.Text = Format(Val(txtDependAllow.Text) + (Val(c3) / 100 * Val(txtTotalDeduction.Text)), "#######0.00")
                        Case "Basic Salary"
                            txtDependAllow.Text = Format(Val(txtDependAllow.Text) + ((Val(c3) / 100 * Val(txtBasicTax.Text)) / Val(txtMonths.Text)) * 12, "#######0.00")
                        Case "Gross Income"
                            txtDependAllow.Text = Format(Val(txtDependAllow.Text) + (Val(c3) / 100 * (Val(txtTotalIncome.Text) + totAllowances)), "#######0.00")
                        Case "Chargeable Income"
                            txtDependAllow.Text = Format(Val(txtDependAllow.Text) + (Val(c3) / 100 * Val(txtTotalTaxable.Text)), "#######0.00")
                    End Select
                End If
            Case "IN"
                txtOtherAllow.Text = c5
                If Val(c2) > 0 Then ' meaning that number of persons apply
                    txtOtherAllow.Text = Val(txtOtherAllow.Text) * Val(c2)
                End If
                If Val(c3) > 0 Then ' meaning percentage apply 
                    ' get the value to use from c4
                    Select Case c4
                        Case "Salaries & Allowances"
                            txtOtherAllow.Text = Format(Val(txtOtherAllow.Text) + (Val(c3) / 100 * (Val(txtBasicTax.Text) + totAllowances)), "#######0.00")
                        Case "Trade/Prof/Vocation"
                            txtOtherAllow.Text = Format(Val(txtOtherAllow.Text) + (Val(c3) / 100 * Val(txtPersonalAllow.Text)), "#######0.00")
                        Case "Earned Income"
                            txtOtherAllow.Text = Format(Val(txtOtherAllow.Text) + (Val(c3) / 100 * Val(txtTotalIncome.Text)), "#######0.00")
                        Case "Unearned Income"
                            txtOtherAllow.Text = Format(Val(txtOtherAllow.Text) + (Val(c3) / 100 * Val(txtTotalDeduction.Text)), "#######0.00")
                        Case "Basic Salary"
                            txtOtherAllow.Text = Format(Val(txtOtherAllow.Text) + ((Val(c3) / 100 * Val(txtBasicTax.Text)) / Val(txtMonths.Text)) * 12, "#######0.00")
                        Case "Gross Income"
                            txtOtherAllow.Text = Format(Val(txtOtherAllow.Text) + (Val(c3) / 100 * (Val(txtTotalIncome.Text) + totAllowances)), "#######0.00")
                        Case "Chargeable Income"
                            txtOtherAllow.Text = Format(Val(txtOtherAllow.Text) + (Val(c3) / 100 * Val(txtTotalTaxable.Text)), "#######0.00")
                    End Select
                End If
            Case "LA"
                txtOtherAllow.Text = c5
                If Val(c2) > 0 Then ' meaning that number of persons apply
                    txtOtherAllow.Text = Val(txtOtherAllow.Text) * Val(c2)
                End If
                If Val(c3) > 0 Then ' meaning percentage apply 
                    ' get the value to use from c4
                    Select Case c4
                        Case "Salaries & Allowances"
                            txtOtherAllow.Text = Format(Val(txtOtherAllow.Text) + (Val(c3) / 100 * (Val(txtBasicTax.Text) + totAllowances)), "#######0.00")
                        Case "Trade/Prof/Vocation"
                            txtOtherAllow.Text = Format(Val(txtOtherAllow.Text) + (Val(c3) / 100 * Val(txtPersonalAllow.Text)), "#######0.00")
                        Case "Earned Income"
                            txtOtherAllow.Text = Format(Val(txtOtherAllow.Text) + (Val(c3) / 100 * Val(txtTotalIncome.Text)), "#######0.00")
                        Case "Unearned Income"
                            txtOtherAllow.Text = Format(Val(txtOtherAllow.Text) + (Val(c3) / 100 * Val(txtTotalDeduction.Text)), "#######0.00")
                        Case "Basic Salary"
                            txtOtherAllow.Text = Format(Val(txtOtherAllow.Text) + ((Val(c3) / 100 * Val(txtBasicTax.Text)) / Val(txtMonths.Text)) * 12, "#######0.00")
                        Case "Gross Income"
                            txtOtherAllow.Text = Format(Val(txtOtherAllow.Text) + (Val(c3) / 100 * (Val(txtTotalIncome.Text) + totAllowances)), "#######0.00")
                        Case "Chargeable Income"
                            txtOtherAllow.Text = Format(Val(txtOtherAllow.Text) + (Val(c3) / 100 * Val(txtTotalTaxable.Text)), "#######0.00")
                    End Select
                End If
        End Select
    End Sub

    Private Sub Compute_Deductions()
        ' Compute all related deductions like NHF,NSITF, Pension etc
        ' from file Deductions

        Dim sumOfAllComponents As Single
        rstDeduct.Open("Select * from Deductions where fyear=" & Val(TaxAudit.lblYear.Text), Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        With rstDeduct
            While Not .EOF
                sumOfAllComponents = GetComponents()
                Select Case .Fields(10).Value
                    Case "National Housing Fund"
                        If IsNHF Then
                            txtNHF.Text = Format(.Fields(11).Value * sumOfAllComponents, "#######0.00")
                        End If
                    Case "NSITF"
                        If IsNSITF Then
                            txtNSITF.Text = Format(.Fields(11).Value * sumOfAllComponents, "#######0.00")
                        End If
                    Case "Pension"
                        If IsPension Then
                            txtPension.Text = Format(.Fields(11).Value * sumOfAllComponents, "#######0.00")
                        End If
                    Case "Health Insurance"
                        If isHIS Then
                            txtHealth.Text = Format(.Fields(11).Value * sumOfAllComponents, "#######0.00")
                        End If
                        ' remember other cases here (promise to treat later)
                End Select
                .MoveNext()
            End While
            txtTotalDeduction.Text = Format(Val(txtNHF.Text) + Val(txtNSITF.Text) + Val(txtPension.Text) + Val(txtHealth.Text) + Val(txtOthers.Text), "#######0.00")
            .Close()
        End With
    End Sub

    Private Function GetComponents() As Single
        GetComponents = 0
        For i = 0 To 8
            If rstDeduct.Fields(i).Value = True Then
                Select Case rstDeduct.Fields(i).Name
                    Case "BasicSalary"
                        GetComponents = GetComponents + Val(txtBasic.Text)
                    Case "Housing"
                        GetComponents = GetComponents + Val(txtHousing.Text)
                    Case "Transport"
                        GetComponents = GetComponents + Val(txtTransport.Text)
                    Case "Utility"
                        GetComponents = GetComponents + Val(txtUtility.Text)
                    Case "Meal"
                        GetComponents = GetComponents + Val(txtMeal.Text)
                    Case "Entertainment"
                        GetComponents = GetComponents + Val(txtEntertain.Text)
                    Case "Leave"
                        GetComponents = GetComponents + Val(txtLeave.Text)
                    Case "OtherIncome"
                        GetComponents = GetComponents + Val(txtNPI.Text)
                    Case "TotalIncome"
                        GetComponents = GetComponents + Val(txtTotalIncome.Text)
                End Select
            End If
        Next
    End Function

    Private Sub Compute_Reliefs()
        ' compute all reliefs
        Dim totRelief As Single = 0
        '
        ' update loaded reliefs
        '
        txtHouseRel.Text = Format((gloHouse / 12) * Val(txtMonths.Text), "#######0.00")
        txtTransportRel.Text = Format((gloTransport / 12) * Val(txtMonths.Text), "########0.00")
        txtMealRel.Text = Format((gloMeal / 12) * Val(txtMonths.Text), "#######0.00")
        txtEntertainRel.Text = Format((gloEntertain / 12) * Val(txtMonths.Text), "########0.00")
        txtLeaveRel.Text = Format((gloLeave / 12) * Val(txtMonths.Text), "########0.00")
        txtUtilityRel.Text = Format((gloUtility / 12) * Val(txtMonths.Text), "########0.00")
        txtChildAllow.Text = Format((gloChild / 12) * Val(txtMonths.Text), "########0.00")
        txtDependAllow.Text = Format((gloDependant / 12) * Val(txtMonths.Text), "########0.00")
        '
        totRelief = totRelief + IIf(Val(txtHousing.Text) < Val(txtHouseRel.Text), Val(txtHousing.Text), Val(txtHouseRel.Text))
        totRelief = totRelief + IIf(Val(txtTransport.Text) < Val(txtTransportRel.Text), Val(txtTransport.Text), Val(txtTransportRel.Text))
        totRelief = totRelief + IIf(Val(txtEntertain.Text) < Val(txtEntertainRel.Text), Val(txtEntertain.Text), Val(txtEntertainRel.Text))
        totRelief = totRelief + IIf(Val(txtMeal.Text) < Val(txtMealRel.Text), Val(txtMeal.Text), Val(txtMealRel.Text))
        totRelief = totRelief + IIf(Val(txtLeave.Text) < Val(txtLeaveRel.Text), Val(txtLeave.Text), Val(txtLeaveRel.Text))
        totRelief = totRelief + IIf(Val(txtNPI.Text) < Val(txtNPIrel.Text), Val(txtNPI.Text), Val(txtNPIrel.Text))
        '
        ' add other computed allowances
        totRelief = totRelief + Val(txtPersonalAllow.Text) + Val(txtChildAllow.Text) + Val(txtDependAllow.Text) + _
        Val(txtLeaveAllow.Text) + Val(txtOtherAllow.Text)
        ' 
        ' add all other statutory deductions as computed
        totRelief = totRelief + Val(txtNHF.Text) + Val(txtNSITF.Text) + Val(txtPension.Text) + Val(txtHealth.Text) + Val(txtOthers.Text)
        '
        txtTotalRel.Text = Format(totRelief, "#######0.00")

    End Sub

    Private Sub Compute_TaxPayable()
        ' compute tax payable
        '
        Dim xMonths As Integer = 0, rCount As Integer = 0, mHr, mLr, mBand, xCum, xFullTax, relDif As Single
        relDif = Val(txtTotalIncome.Text) - Val(txtTotalRel.Text)
        txtTaxIncome.Text = Format(IIf(relDif < 0, 0, relDif), "#######0.00")
        xMonths = Val(txtMonths.Text) / 12 ' Factor to multiply the final tax

        If Val(txtTaxIncome.Text) = 0 Then
            ' compute minimum tax
            txtTaxPayable.Text = Format(0.005 * IIf((Val(txtTotalIncome.Text) - Val(txtTotalDeduction.Text)) < 0, "0", Val(txtTotalIncome.Text) - Val(txtTotalDeduction.Text)), "#######0.00")
            Exit Sub
        End If
        'Get tax for last complete tax bracket
        Dim rstTable As New ADODB.Recordset
        rstTable.Open("select * From taxtable where Year= " & Val(TaxAudit.lblYear.Text) & " And Hrange>0 and HRange <= " & Val(txtTaxIncome.Text), Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        rCount = rstTable.RecordCount

        If rCount = 0 Then
            rstTable.Close()
            rstTable.Open("select * From taxtable where Year= " & Val(TaxAudit.lblYear.Text) & " And Lrange<= " & Val(txtTaxIncome.Text) & " and HRange >= " & Val(txtTaxIncome.Text), Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        End If

        With rstTable
            If Not .EOF Then .MoveLast()
            mHr = rstTable.Fields(2).Value ' HRange
            mLr = rstTable.Fields(1).Value ' LRange
            mBand = rstTable.Fields(4).Value 'bandTax
            xCum = rstTable.Fields(5).Value 'cumTax
        End With
        xFullTax = xCum
        rstTable.Close()

        'Get tax for the fraction after complete tax bracket
        Dim rstTaxFraction As New ADODB.Recordset, nTax As Single, nAmt As Single, xBalTax As Single, mCtax As Single
        rstTaxFraction.Open("select * From taxtable where Year= " & Val(TaxAudit.lblYear.Text) & " And Lrange <= " & Val(txtTaxIncome.Text) & " Order by BandNo", Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

        With rstTaxFraction
            If Not .EOF Then .MoveLast()
            nTax = rstTaxFraction.Fields(3).Value
            nAmt = Val(txtTaxIncome.Text) - mHr
            xBalTax = nAmt * nTax
        End With
        rstTaxFraction.Close()
        'Add the two together and factor to the number of months in employment
        mCtax = xFullTax + xBalTax
        'mCtax = mCtax * xMonths

        txtTaxPayable.Text = Format(mCtax, "########0.00")
        txtUnderDeduct.Text = Format(Val(txtTaxPayable.Text) - Val(txtTaxDeducted.Text), "#######0.00")
    End Sub

    Private Sub Compute_Total_Income()
        txtTotalIncome.Text = Format(Val(txtBasic.Text) + Val(txtHousing.Text) + Val(txtTransport.Text) + _
        Val(txtEntertain.Text) + Val(txtMeal.Text) + Val(txtUtility.Text) + Val(txtNPI.Text) + Val(txtLeave.Text), "#######0.00")
        txtTotalTaxable.Text = Format(Val(txtBasicTax.Text) + Val(txtHousingTax.Text) + Val(txtTransportTax.Text) + _
        Val(txtEntertainTax.Text) + Val(txtMealTax.Text) + Val(txtUtilityTax.Text) + Val(txtNPItax.Text), "#######0.00")
    End Sub

    Private Sub LinkLabel3_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel3.LinkClicked
        If Len(TaxAudit.lblAgentNo.Text) > 0 Then
            TaxAuditOptions.Text = "Tax Audit Options for " & TaxAudit.lblCoyName.Text
            TaxAuditOptions.ShowDialog()
        Else
            MessageBox.Show("Please Browse to select a company", "Wait", MessageBoxButtons.OK, MessageBoxIcon.Stop)
        End If
    End Sub

    Private Sub LinkLabel2_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel2.LinkClicked
        Me.Close()
    End Sub

    Private Sub txtMonths_TextChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles txtMonths.TextChanged
        Compute_Total_Income()
        Relief_Components(LinkPersonal, "PA")
        Relief_Components(linkChild, "CA")
        Relief_Components(linkDependant, "DA")
        Relief_Components(linkInsurance, "IN")
        Relief_Components(linkTransport, "TA")
        Relief_Components(linkHouse, "HA")
        Relief_Components(linkEntertain, "EA")
        Relief_Components(linkMeal, "MS")
        Relief_Components(linkLeave, "LA")
        Compute_Deductions()
        Compute_Reliefs()
        Compute_TaxPayable()
    End Sub

    Private Sub LinkLabel1_LinkClicked(ByVal sender As System.Object, ByVal e As System.Windows.Forms.LinkLabelLinkClickedEventArgs) Handles LinkLabel1.LinkClicked
        ' save changes to Disk
        Dim rstNewRecord As New ADODB.Recordset
        Try
            rstNewRecord.Open("Select * from AuditReturn where AssNo='" & txtEmpNo.Text & "' and AgentNo='" & TaxAudit.lblAgentNo.Text & "' and fYear=" & Val(TaxAudit.lblYear.Text) & " Order by TpName", Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
            Dim Canter As Integer = 0, TotRecords As Integer = rstNewRecord.RecordCount
            With rstNewRecord
                If auditADDflag Then
                    .AddNew()
                    If IsAutoNum Then
                        ' generate auto numbering based on definition
                        ' retrieve a fresh last number from the auditadmin file
                        ' in case data entry mode is in multi-user environment
                        Dim rstUpdate As New ADODB.Recordset, newNum As Integer = 0
                        rstUpdate.Open("Select * from AuditAdmin where fileno='" & TaxAudit.lblAgentNo.Text & "' and StartPeriod=" & Val(TaxAudit.lblYear.Text), Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
                        If rstUpdate.EOF = False Then
                            AuditLastRecNumber = IIf(Microsoft.VisualBasic.IsDBNull(rstUpdate.Fields(17).Value) = True, 0, rstUpdate.Fields(17).Value)
                        End If
                        rstUpdate.Close()
                        AuditLastRecNumber = AuditLastRecNumber + 1
                        newNum = Trim(Str(AuditLastRecNumber))
                        If Len(newNum) < MaxNumLen Then
                            newNum = StrDup(MaxNumLen - Len(newNum), "0") & newNum
                        End If
                        .Fields(1).Value = newNum
                    Else
                        .Fields(1).Value = txtEmpNo.Text ' manual record numbering
                    End If
                End If
                .Fields(16).Value = txtEmpName.Text
                .Fields(18).Value = Val(txtBasic.Text)
                .Fields(32).Value = Val(txtHousing.Text)
                .Fields(26).Value = Val(txtTransport.Text)
                .Fields(28).Value = Val(txtEntertain.Text)
                .Fields(29).Value = Val(txtMeal.Text)
                .Fields(30).Value = Val(txtLeave.Text)
                .Fields(27).Value = Val(txtUtility.Text)
                .Fields(6).Value = Val(txtNPI.Text)
                .Fields(24).Value = Val(txtTaxDeducted.Text)
                .Fields(23).Value = Val(txtTaxPayable.Text)
                .Fields(19).Value = Val(txtTaxIncome.Text)
                .Fields(34).Value = Val(txtMonths.Text)
                .Fields(33).Value = cmbCategory.Text
                .Fields(8).Value = Val(txtNHF.Text)
                .Fields(9).Value = Val(txtNSITF.Text)
                .Fields(7).Value = Val(txtPension.Text)
                ' remember health insurance (amend data first)
                .Fields(20).Value = Val(txtTotalRel.Text)
                .Fields(19).Value = Val(txtTaxIncome.Text)
                .Fields(25).Value = Val(txtUnderDeduct.Text)
                .Fields(15).Value = Val(txtPersonalAllow.Text)
                .Fields(12).Value = Val(txtDependAllow.Text)
                .Fields(11).Value = Val(txtChildAllow.Text)
                .Fields(13).Value = Val(txtHealth.Text) ' represented as LifeAA in database
                .Fields(14).Value = Val(txtOtherAllow.Text) ' other allowance
                .UpdateBatch(ADODB.AffectEnum.adAffectCurrent)
                ' write back the new number for others
                Cnn.Execute("Update AuditAdmin SET LastRecNo=" & AuditLastRecNumber & " WHERE FileNo='" & TaxAudit.lblAgentNo.Text & "' and StartPeriod=" & Val(TaxAudit.lblYear.Text))
                '
            End With
            rstNewRecord.Close()
            If auditADDflag = False Then
                Me.Close()
            Else
                ' clear form for another entry
                ClearAuditForm()
            End If
        Catch ex As Exception
            MessageBox.Show("An Error Just Occurred:" & Chr(13) & ex.Message, "Error", MessageBoxButtons.OK)
        End Try

    End Sub
    Private Sub ClearAuditForm()
        txtEmpNo.Text = ""
        txtEmpName.Text = ""
        txtBasic.Text = "0.00"
        txtHousing.Text = "0.00"
        txtTransport.Text = "0.00"
        txtEntertain.Text = "0.00"
        txtMeal.Text = "0.00"
        txtLeave.Text = "0.00"
        txtUtility.Text = "0.00"
        txtNPI.Text = "0.00"
        txtTaxDeducted.Text = "0.00"
        txtTaxPayable.Text = "0.00"
        txtTaxIncome.Text = "0.00"
        txtMonths.Text = "12"
        cmbCategory.Text = "0.00"
        txtNHF.Text = "0.00"
        txtNSITF.Text = "0.00"
        txtPension.Text = "0.00"
        ' remember health insurance (amend data first)
        txtTotalRel.Text = "0.00"
        txtTaxIncome.Text = "0.00"
        txtUnderDeduct.Text = "0.00"
        txtPersonalAllow.Text = "0.00"
        txtDependAllow.Text = "0.00"
        txtChildAllow.Text = "0.00"
        txtHealth.Text = "0.00" ' represented as LifeAA in database
        txtOtherAllow.Text = "0.00" ' other allowance
        If IsAutoNum Then
            txtEmpName.Focus()
        Else
            txtEmpNo.Focus()
        End If
    End Sub
End Class
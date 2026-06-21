Module eStarsPlus
    ' public variables for Revenue Item Detail Edit
    Public revenueAddFlag As Boolean, BankAddFlag As Boolean, auditADDflag As Boolean
    Public reliefEditFlag As Boolean, deductAddFlag As Boolean, budgetAddFlag As Boolean
    Public ColorRed As Integer = 199, ColorGreen As Integer = 0, ColorBlue As Integer = 0
    Public IsNHF As Boolean, IsNSITF As Boolean, IsPension As Boolean, isHIS As Boolean
    Public IsAutoNum As Boolean, MaxNumLen As Integer, AuditLastRecNumber As Integer
    Public MemArray(0 To 20, 0 To 20) ' type not defined (even variant)
    Public TaxAuditSelectedRec As String = ""
    Public AtLoading As Boolean = True
    Public NewEditG As Boolean 'NewEditGlobal carries and trasfers the entry state for all forms entry
    Public RecLocationG As Integer = 0
    Public ActiveChild As String

    ' memarray usage
    ' column 0 is used to hold Revenue Item details
    ' column 1 - Revenue Accounts Details
    ' Column 2 - Relief table edit details
    ' Column 3 - Revenue Budget Edit Details
    ' connection string
    'Public Cnn As New ADODB.Connection

    Public Function Decode(ByVal xString As String) As String
        ' encrypts ClientName
        Dim xText As String = "", OneChar As String = ""
        For i = 1 To Len(xString)
            OneChar = Mid(xString, i, 1)
            xText = xText + Chr(251 - Asc(OneChar))
        Next
        Decode = xText

    End Function

    Public Function RecordFound(ByVal InTable As String, ByVal InField As String, ByVal InSearch As String) As Boolean
        Dim funRec As New ADODB.Recordset, expr As String
        funRec.Open("Select * from " & InTable, Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)
        expr = InField & "='" & InSearch & "'"
        funRec.Find(expr, , ADODB.SearchDirectionEnum.adSearchForward, 1)
        If funRec.EOF = False Then
            RecordFound = True
        Else
            RecordFound = False
        End If
    End Function

    Public Function GetCode(ByRef xRst As ADODB.Recordset, ByVal xfToSearch As String, ByVal xSearch As String, ByVal xNo As Integer) As String
        Dim expr As String
        expr = xfToSearch & "='" & xSearch & "'"
        With xRst
            .Find(expr, , ADODB.SearchDirectionEnum.adSearchForward, 1)
            If .EOF = False Then
                GetCode = .Fields(xNo).Value
            Else
                GetCode = ""
            End If
        End With
    End Function

    Public Function StringPos(ByVal xWhat As String, ByVal xPres As String) As Integer
        Dim xTract As String
        For i = 1 To Len(xPres)
            xTract = Mid(xPres, i, Len(xWhat))
            If xTract = xWhat Then
                StringPos = i
                Exit Function
            End If
        Next
        StringPos = 0
    End Function

    Public Function RemoveComma(ByVal xMoney As String) As String
        Dim newMoney As String = "", xChar As String
        For i = 1 To Len(xMoney)
            xChar = Mid(xMoney, i, 1)
            If xChar <> "," Then
                newMoney = newMoney & xChar
            End If
        Next
        RemoveComma = newMoney
    End Function

    Public Sub DisableActiveFormControls()
        ' Create an instance of a form and assign it the currently active form.
        Dim currentForm As Form = Form.ActiveForm

        ' Loop through all the controls on the active form.
        Dim i As Integer
        For i = 0 To currentForm.Controls.Count - 1
            ' Disable each control in the active form's control collection.
            currentForm.Controls(i).Enabled = False
        Next i
    End Sub 'DisableActiveFormControls
End Module

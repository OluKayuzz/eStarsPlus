Imports System.IO

Module eStarsPlusCnn
    Public ReadOnly Cnn As New ADODB.Connection
    Public ReadOnly rst As New ADODB.Recordset
    Public ConnectionOpen As Boolean
    Public Passworded As Boolean

    'User-defined Structure
    Friend Structure ConnectionInfo
        Dim svrNamex As String
        Dim svrPWx As String
        Dim CName As String
        Dim CAddress As String
        Dim CURL As String
        Dim CPrf As String
    End Structure

    Dim Connex As ConnectionInfo
    Public svrName As String
    Public svrPW As String
    Public ClientName As String
    Public ClientPrf As String
    Public ClientAddress As String
    Public ClientURL As String

    Public Function GetSetConnectionInfo() As Boolean
        GetSetConnectionInfo = False
        'check if file exist
        If File.Exists("001qct.bin") Then
            ' Open file.
            Dim BR As BinaryReader
            Dim FS As FileStream
            FS = New System.IO.FileStream("001qct.bin", FileMode.Open, FileAccess.Read)
            BR = New System.IO.BinaryReader(FS)
            BR.BaseStream.Seek(0, SeekOrigin.Begin)
            Dim Connex As New ConnectionInfo()
            Dim c As Integer
            c = BR.PeekChar
            While FS.Position < FS.Length
                Connex = Nothing
                ' Read fields and populate structure
                Connex.svrNamex = BR.ReadString
                Connex.svrPWx = BR.ReadString
                Connex.CName = BR.ReadString
                Connex.CAddress = BR.ReadString
                Connex.CURL = BR.ReadString
                Connex.CPrf = BR.ReadString
                c = BR.PeekChar
            End While
            svrName = Connex.svrNamex
            svrPW = Connex.svrPWx
            ClientName = Connex.CName
            ClientAddress = Connex.CAddress
            ClientURL = Connex.CURL
            ClientPrf = Connex.CPrf
            If Trim(svrPW) <> "" Then Passworded = True
            If Trim(svrPW) = "" Then Passworded = False
            BR.Close()
            FS.Close()
            GetSetConnectionInfo = True
        ElseIf Not File.Exists("001qct.bin") Then
            If AtLoading Then
                If MsgBox("No Connection settings detected. Set it now?" _
                    , MsgBoxStyle.Information + MsgBoxStyle.YesNo, "eStars") = MsgBoxResult.Yes Then
                    ConnectionOpen = False
                    Exit Function
                Else
                    End
                End If
            End If
            Dim BW As BinaryWriter
            Dim FS As FileStream
            FS = New FileStream("001qct.bin", System.IO.FileMode.OpenOrCreate, System.IO.FileAccess.Write)
            BW = New BinaryWriter(FS)
            BW.BaseStream.Seek(0, SeekOrigin.Begin)
            Dim Connex As New ConnectionInfo()
            ' Save first record
            Connex.svrNamex = svrName
            Connex.svrPWx = svrPW
            Connex.CName = ClientName
            Connex.CAddress = ClientAddress
            Connex.CURL = ClientURL
            Connex.CPrf = ClientPrf
            SaveRecord(BW, Connex)
            GetSetConnectionInfo = True
            BW.Close()
            FS.Close()
        End If
    End Function

    Sub SaveRecord(ByVal Writer As BinaryWriter, ByVal xRecord As ConnectionInfo)
        Writer.Write(xRecord.svrNamex)
        Writer.Write(xRecord.svrPWx)
        Writer.Write(xRecord.CName)
        Writer.Write(xRecord.CAddress)
        Writer.Write(xRecord.CURL)
        Writer.Write(xRecord.CPrf)
    End Sub

    Public Sub OpenConnection()
        Try
            If Passworded Then Cnn.ConnectionString = "Provider=SQLOLEDB.1;Persist Security Info=False;User ID=sa;password=" & svrPW & ";Initial Catalog=eStars;Data Source=" & svrName
            If Not Passworded Then Cnn.ConnectionString = "Provider=SQLOLEDB.1;Integrated Security=SSPI;Persist Security Info=False;Initial Catalog=eStars;Data Source=" & svrName
            Cnn.CursorLocation = ADODB.CursorLocationEnum.adUseClient
            Cnn.Open()
            ConnectionOpen = True
            rst.Open("Select * from sysOptions", Cnn, ADODB.CursorTypeEnum.adOpenDynamic, ADODB.LockTypeEnum.adLockOptimistic)

            rst.Close()

        Catch ex As Exception
            If Err.Number = -2147467259 Then
                If MsgBox("Server not available" & vbCrLf & ex.Message & vbCrLf & _
                    vbCrLf & "Do you want to load the Application Intial Setting and" & vbCrLf & _
                    "complete the correct connecton setting?", MsgBoxStyle.Information + MsgBoxStyle.YesNo, "Notice") = MsgBoxResult.Yes Then
                    ConnectionOpen = False
                    Exit Sub
                Else
                    End
                End If
            ElseIf Err.Number = -2147217843 Then
                If MsgBox("Incorrect SQL server username or password" & vbCrLf & ex.Message & vbCrLf & _
                    vbCrLf & "Do you want to load the Application Intial Setting and" & vbCrLf & _
                    "complete the correct connecton setting?", MsgBoxStyle.Information + MsgBoxStyle.YesNo, "Notice") = MsgBoxResult.Yes Then
                    ConnectionOpen = False
                    Exit Sub
                Else
                    End
                End If
            End If
        End Try
    End Sub


End Module


Option Explicit On

Imports System.Diagnostics.Eventing
Imports System.Diagnostics.Eventing.Reader
Imports System.Reflection
Imports System.Runtime.InteropServices
Imports System.Security.Cryptography
Imports System.Text
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class IdeasRW
    Public keySlot As Long = 9
    <DllImport("MifareAPI.dll")>
    Private Shared Function usbConnect() As UShort
    End Function

    <DllImport("MifareAPI.dll")>
    Private Shared Function DisconnectAll() As Boolean
    End Function
    <DllImport("MifareAPI.dll")>
    Private Shared Function GetDevCnt() As Short
    End Function

    <DllImport("MifareAPI.dll")>
    Private Shared Function GetLUID() As Short
    End Function

    <DllImport("MifareAPI.dll")>
    Private Shared Function GetDID() As Short
    End Function

    <DllImport("MifareAPI.dll")>
    Private Shared Function getCfgFlags2_bEnableBeepF() As Short
    End Function

    <DllImport("MifareAPI.dll")>
    Private Shared Function MF_ReadCardBlock_byte(ByVal dwBlkAdr As UShort, ByVal dwSlot As UShort, ByVal dwKeyAB As UShort, ByVal index As Byte) As UShort
    End Function
    <DllImport("MifareAPI.dll")>
    Public Shared Function MF_WriteCardBlock_byte(ByVal dwBlkAdr As UShort, ByVal dwSlot As UShort, ByVal dwKeyAB As UShort, ByVal index As UShort, ByVal d As Byte) As UShort
    End Function

    <DllImport("mifareapi.dll", CallingConvention:=CallingConvention.StdCall, ExactSpelling:=True, SetLastError:=False)>
    Public Shared Function MF_GetCardUID(ByVal dwRspBufSz As UInteger, <Out> ByVal pRspBuf As IntPtr) As UInteger
    End Function
    <DllImport("mifareapi.dll")>
    Public Shared Function WriteCfg() As Short
    End Function
    <DllImport("mifareapi.dll")>
    Public Shared Function setCfgFlags2_bEnableBeepF(ByVal value As Short) As UShort
    End Function
    Public Function ConnectUSBDevice() As Boolean

        Dim isConnected As Boolean

        DisconnectAll()
        isConnected = usbConnect()

        ConnectUSBDevice = isConnected

    End Function
    Public Function DisconnectUSBDevice() As Boolean

        DisconnectUSBDevice = DisconnectAll()

    End Function
    Public Function DeviceCount() As Short

        DeviceCount = GetDevCnt()

    End Function
    Public Function GetCardID()
        Dim theid As Short
        theid = GetDID()
    End Function

    Public Function ReadData_ORG() As String

        Dim startBlk As [String] = "4" 'blocknumber.Value.ToString()
        Dim blk1 As Byte = CByte(Convert.ToInt16(startBlk))

        blk1 = blk1 And &HFC

        Dim aB As UInteger = 0
        ' Use KEY-A
        ' If RadioKeyB.Checked Then
        '  aB = 1
        ' End If

        Dim s1 As String
        Dim textChar As String
        Dim textString As String = ""
        Dim delimiter As String = ""  ' | = 7C

        Dim blk As Byte
        Dim exitLoop As Boolean
        'For blk As Byte = blk1 To (blk1 + 5)

        startBlk = ""
        While blk1 <= 63 And exitLoop = False

            Dim rc As Integer = MF_ReadCardBlock_byte(blk, keySlot, aB, 255)

            If (rc And &H84) <> &H84 Then
                s1 = [String].Format("Error Code = {0:X} ", rc)
                textString = s1
            Else
                Dim skipBlk As Integer = ((blk Mod 4) + 4) Mod 4
                If skipBlk <> 3 And blk >= 4 Then

                    For i As Byte = 0 To 15

                        Dim d As Byte
                        ' Tag Type:|NFC-MMFYB-55|Tag ID:|60E40812|Object ID:|ILAa100001|

                        d = CByte(MF_ReadCardBlock_byte(0, 0, 0, i))
                        s1 = [String].Format("{0:X2} ", d) 'X2 format as hexadecimal (X) with 2 digits

                        textChar = Encoding.ASCII.GetString(New Byte() {d})
                        textString = textString & textChar
                        startBlk = startBlk & s1

                        If s1.Trim = "23" Then
                            exitLoop = True
                            Exit For
                        End If
                    Next

                    startBlk += vbCr & vbLf

                End If

            End If
            ' Next
            blk += 1
        End While

        ReadData_ORG = textString

    End Function
    Public Function ReadData2() As String

        Dim startBlk As [String] = "4" 'blocknumber.Value.ToString()

        Dim blk As Byte = CByte(Convert.ToInt16(startBlk))
        blk = blk And &HFC

        Dim blockPtr As Integer = blk

        Dim aB As UInteger = 0
        'Dim aB(15) As Byte
        ' Use KEY-A
        ' If RadioKeyB.Checked Then
        '  aB = 1
        ' End If

        Dim sErrorCode As String
        Dim sDataStr As String
        Dim textChar As String
        Dim textString As String = ""
        Dim exitLoop As Boolean

        Const SUCCESS_MASK As Integer = &H84

        startBlk = ""
        While blockPtr <= 63 AndAlso Not exitLoop

            Dim rc As Integer = MF_ReadCardBlock_byte(blockPtr, keySlot, aB, 255)

            If (rc And SUCCESS_MASK) = SUCCESS_MASK Then

                Dim skipBlk As Integer = ((blockPtr Mod 4) + 4) Mod 4
                If skipBlk <> 3 And blockPtr >= 4 Then

                    For i As Byte = 0 To 15

                        Dim dataByte As Byte
                        ' Tag Type:|NFC-MMFYB-55|Tag ID:|60E40812|Object ID:|ILAa100001|

                        dataByte = CByte(MF_ReadCardBlock_byte(0, 0, 0, i))
                        sDataStr = [String].Format("{0:X2} ", dataByte) 'X2 format as hexadecimal (X) with 2 digits

                        'For dev purposes only
                        textChar = Encoding.ASCII.GetString(New Byte() {dataByte})
                        textString = textString & textChar
                        startBlk = startBlk & sDataStr

                        If sDataStr.Trim = "23" Then
                            exitLoop = True
                            Exit For
                        End If
                    Next

                    startBlk += vbCr & vbLf

                End If

            Else
                sErrorCode = [String].Format("Error Code = {0:X} ", rc)
                textString = sErrorCode
            End If

            blockPtr += 1

        End While

        ReadData2 = textString

    End Function

    Public Function WriteData(dataString As String) As Boolean

        Dim blk As Integer = 4
        Dim chunkSize As Integer = 16

        Dim dataStringSize As Integer = dataString.Length
        Dim totalBlocks As Integer = Math.Ceiling(dataString.Length / chunkSize)
        Dim dataToWrite As Byte() = System.Text.Encoding.ASCII.GetBytes(dataString)
        ' Array.Resize(dataToWrite, 16)

        Dim s As [String] = blk.ToString()
        Dim blk1 As UInteger = CUInt(Convert.ToInt16(s))

        blk1 = blk1 And &HFC

        Dim aB As UInteger = 0
        ' use Key-A
        'If RadioKeyB.Checked Then
        'aB = 1
        'End If

        Dim textString As String = ""
        For i As Integer = 0 To totalBlocks - 1

            Dim chunk As Byte() = dataToWrite.Skip(i * chunkSize).Take(chunkSize).ToArray

            Array.Resize(chunk, 16) ' Ensure 16 bytes
            blk = blk1 + i ' Example starting block

            Dim skipBlk As Integer = ((blk Mod 4) + 4) Mod 4

            Dim j As Integer
            If (blk - 3) Mod 4 = 0 Then
                MessageBox.Show($"Match found at counter = {blk}")
                blk = blk1 + 1
                '  chunk = dataToWrite.Skip(((i + 1) * chunkSize)).Take(chunkSize).ToArray
                'i = i + 1
                For j = 0 To 15

                    Dim textChar As String
                    textChar = Encoding.ASCII.GetString(New Byte() {chunk(j)})
                    textString = textString & textChar

                    MF_WriteCardBlock_byte(11, keySlot, aB, j, chunk(j))
                    Debug.Print(chunk(j))
                Next
            Else

                For j = 0 To 15
                    Dim textChar As String

                    textChar = Encoding.ASCII.GetString(New Byte() {chunk(j)})
                    textString = textString & textChar

                    MF_WriteCardBlock_byte(blk, keySlot, aB, j, chunk(j))
                    Debug.Print(chunk(j))
                Next

            End If

        Next



        Return WriteData

    End Function

    Public Function WriteData2(dataString As String) As Boolean

        'Dim data0 As Byte() = New Byte(15) {}
        'Dim data1 As Byte() = New Byte(15) {}
        'Dim data2 As Byte() = New Byte(15) {}
        'Dim now As DateTime = DateTime.Now

        'For i As Integer = 0 To 15
        '    data0(i) = CByte(i)
        '    data1(i) = CByte(16 + i)
        '    data2(i) = CByte(32 + i)
        'Next

        Dim blockNumber As Integer = 4
        Dim chunkSize As Integer = 16

        Dim dataStringSize As Integer = dataString.Length
        Dim totalChunks As Integer = Math.Ceiling(dataString.Length / chunkSize)
        Dim dataToWrite As Byte() = System.Text.Encoding.ASCII.GetBytes(dataString)



        Dim s As [String] = blockNumber.ToString()
        Dim blk1 As UInteger = CUInt(Convert.ToInt16(s))

        blk1 = blk1 And &HFC

        Dim blockPtr As Integer = blk1

        Dim aB As UInteger = 0
        ' use Key-A
        'If RadioKeyB.Checked Then
        'aB = 1
        'End If

        Dim textString As String = ""
        For i As Integer = 0 To totalChunks - 1

            ' Build the current 16-byte chunk
            Dim chunk As Byte() = dataToWrite.Skip(i * chunkSize).Take(chunkSize).ToArray
            Array.Resize(chunk, 16) ' Ensure 16 bytes
            '  blockNumber = blk1 + i ' Example starting block

            ' Skip manufacturer block 0 (optional)
            If blockPtr = 0 Then
                blockPtr += 1
            End If


            ' Skip sector trailers: blocks where block Mod 4 = 3 (i.e., 3,7,11,15,...)
            If (blockPtr Mod 4) = 3 Then
                ' Don't write; just move to the next block
                blockPtr += 1
            End If



            ' Authenticate the block (example)
            'Dim authOK As Boolean = Reader.Authenticate("A", New Byte() {&HFF, &HFF, &HFF, &HFF, &HFF, &HFF}, blockPtr)
            'If Not authOK Then
            '    Console.WriteLine($"Auth failed at block {blockPtr}, skipping.")
            '    ' Move past this block and retry next chunk
            '    blockPtr += 1
            '    Continue For
            'End If

            For j As Integer = 0 To 15
                Dim textChar As String

                textChar = Encoding.ASCII.GetString(New Byte() {chunk(j)})
                textString = textString & textChar


                MF_WriteCardBlock_byte(blockPtr, keySlot, aB, j, chunk(j))
            Next

            ' Move to the next block for the next chunk
            blockPtr += 1


            'If (blockNumber - 3) Mod 4 = 0 Then
            '    MessageBox.Show($"Match found at counter = {blockNumber}")
            '    blockNumber = blk1 + (i + 1)
            '    For j = 0 To 15
            '        MF_WriteCardBlock_byte(blockNumber, keySlot, aB, j, chunk(j))
            '        Debug.Print(chunk(j))
            '    Next
            'Else
            '    For j = 0 To 15
            '        MF_WriteCardBlock_byte(blockNumber, keySlot, aB, j, chunk(j))
            '        Debug.Print(chunk(j))
            '    Next

            'End If


        Next

        ' TextBox2.Text = "Read card sector to see new data written" & vbCr & vbLf & "Block #1 has date/time as first 7 bytes"

        Return WriteData2

    End Function

    Public Function ReadUid(Optional maxLen As Integer = 16) As Byte()

        Dim pBuf As IntPtr = Marshal.AllocHGlobal(maxLen)
        Try
            Dim ret As UInteger = MF_GetCardUID(CUInt(maxLen), pBuf)

            ' If the function returns the UID length, ret should be small (4, 7, 10)
            If ret = 0UI Then
                Return Array.Empty(Of Byte)()
            End If
            If ret > CUInt(maxLen) Then
                Throw New InvalidOperationException($"Unexpected UID length/status: {ret}")
            End If

            Dim uidLen As Integer = CInt(ret)
            Dim uid As Byte() = New Byte(uidLen - 1) {}
            Marshal.Copy(pBuf, uid, 0, uidLen)
            Return uid
        Finally
            Marshal.FreeHGlobal(pBuf)
        End Try

    End Function

    Public Function ReadCardUIDManaged() As String

        'Dim bufferSize As UInteger = 8
        'Dim responseBuffer(bufferSize - 1) As Byte

        '' Call the native function
        'Dim result As UInteger = MF_GetCardUID(bufferSize, responseBuffer)

        '' Check result (assuming 0 = success)
        'If result <> 0UI Then
        '    Throw New Exception("MF_GetCardUID failed with error code: " & result)
        'End If

        '' Convert the UID bytes to a hex string
        'Dim sb As New StringBuilder()
        'For Each b As Byte In responseBuffer
        '    sb.Append(b.ToString("X2")) ' Two-digit hex
        'Next

        'Return sb.ToString()

    End Function

    Public Function IsCardBlankManaged(maxLen As Integer) As Boolean

        'Dim buf As Byte() = New Byte(maxLen - 1) {}
        'Dim ret As UInteger = MF_GetCardUID(CUInt(maxLen), buf)
        'Return (ret = 0UI)

    End Function


    Public Function ToggleBeep() As Boolean

        Dim en As Short
        en = 0
        'If (CheckBeep.Checked) Then
        '    en = 1
        'End If
        setCfgFlags2_bEnableBeepF(en)
        WriteCfg()

        Return ToggleBeep

    End Function

End Class

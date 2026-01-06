Imports System.Reflection
Imports System.Runtime.InteropServices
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

    Public Function ReadData() As String

        Dim s As [String] = "4" 'blocknumber.Value.ToString()
        Dim blk1 As Byte = CByte(Convert.ToInt16(s))
        blk1 = blk1 And &HFC

        Dim aB As UInteger = 0
        ' Use KEY-A
        ' If RadioKeyB.Checked Then
        'aB = 1
        'End If

        Dim s1 As String
        Dim textChar As String
        Dim textString As String = ""
        Dim delimiter As String = ""  ' | = 7C
        's = ""
        Dim exitLoop As Boolean
        For blk As Byte = blk1 To (blk1 + 5)

            Dim rc As Integer = MF_ReadCardBlock_byte(blk, keySlot, aB, 255)

            If (rc And &H84) <> &H84 Then

                s1 = [String].Format("Error Code = {0:X} ", rc)
                'TextBox2.Text = s1
                'TextBox2.Refresh()
            Else


                'Dim skippedBlk As Integer = ((counter Mod 4) + 4) Mod 4
                'If skippedBlk = 3 Then
                '    MessageBox.Show($"Match found at counter = {counter}")
                'End If

                Dim skipBlk As Integer = ((blk Mod 4) + 4) Mod 4
                If skipBlk <> 3 And blk >= 4 Then

                    For i As Byte = 0 To 15

                        Dim d As Byte
                        ' Tag Type:|NFC-MMFYB-55|Tag ID:|60E40812|Object ID:|ILAa100001|

                        d = CByte(MF_ReadCardBlock_byte(0, 0, 0, i))
                        s1 = [String].Format("{0:X2} ", d) 'X2 format as hexadecimal (X) with 2 digits

                        textChar = Encoding.ASCII.GetString(New Byte() {d})
                        textString = textString & textChar
                        s = s & s1

                        If s1 = "23 " Then
                            exitLoop = True
                        End If
                    Next

                    s += vbCr & vbLf

                End If

            End If
        Next

        ReadData = textString

    End Function
    Public Function WriteData(dataString As String) As Boolean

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
        Dim totalBlocks As Integer = Math.Ceiling(dataString.Length / chunkSize)
        Dim dataToWrite As Byte() = System.Text.Encoding.ASCII.GetBytes(dataString)
        ' Array.Resize(dataToWrite, 16)

        Dim s As [String] = blockNumber.ToString()
        Dim blk1 As UInteger = CUInt(Convert.ToInt16(s))

        blk1 = blk1 And &HFC

        Dim aB As UInteger = 0
        ' use Key-A
        'If RadioKeyB.Checked Then
        'aB = 1
        'End If


        For i As Integer = 0 To totalBlocks - 1
            Dim chunk As Byte() = dataToWrite.Skip(i * chunkSize).Take(chunkSize).ToArray

            Array.Resize(chunk, 16) ' Ensure 16 bytes
            blockNumber = blk1 + i ' Example starting block

            If (blockNumber - 3) Mod 4 = 0 Then
                MessageBox.Show($"Match found at counter = {blockNumber}")
                blockNumber = blk1 + (i + 1)
                For j = 0 To 15
                    MF_WriteCardBlock_byte(blockNumber, keySlot, aB, j, chunk(j))
                    Debug.Print(chunk(j))
                Next
            Else
                For j = 0 To 15
                    MF_WriteCardBlock_byte(blockNumber, keySlot, aB, j, chunk(j))
                    Debug.Print(chunk(j))
                Next

            End If


        Next

        ' TextBox2.Text = "Read card sector to see new data written" & vbCr & vbLf & "Block #1 has date/time as first 7 bytes"

        Return WriteData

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



End Class

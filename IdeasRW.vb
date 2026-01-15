
Option Explicit On

Imports System.Diagnostics.Eventing
Imports System.Diagnostics.Eventing.Reader
Imports System.Net.NetworkInformation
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

    <DllImport("MifareAPI.dll", EntryPoint:="MF_ReadCardBlock", CallingConvention:=CallingConvention.StdCall, CharSet:=CharSet.Ansi)>
    Private Shared Function MF_ReadCardBlock(
        ByVal dwBlkAdr As UInteger,
        ByVal dwSlot As UInteger,
        ByVal dwKeyAB As UInteger,
        ByVal dwRspBufSz As UInteger,
        <[Out], MarshalAs(UnmanagedType.LPArray, SizeParamIndex:=3)>
        ByVal pRspBuf As Byte()
    ) As Integer ' MFSTATUS
    End Function

    <DllImport("MifareAPI.dll")>
    Private Shared Function MF_ReadCardBlock_byte(ByVal dwBlkAdr As UShort, ByVal dwSlot As UShort, ByVal dwKeyAB As UShort, ByVal index As Byte) As UShort
    End Function
    <DllImport("mifareapi.dll", CallingConvention:=CallingConvention.StdCall)>
    Public Shared Function MF_GetCardUID(dwRspBufSz As UInteger, pRspBuf As Byte()) As Byte
    End Function
    <DllImport("mifareapi.dll", CallingConvention:=CallingConvention.StdCall)>
    Public Shared Function MF_GetCardStatus() As Byte
    End Function
    <DllImport("MifareAPI.dll")>
    Public Shared Function MF_WriteCardBlock_byte(ByVal dwBlkAdr As UShort, ByVal dwSlot As UShort, ByVal dwKeyAB As UShort, ByVal index As UShort, ByVal d As Byte) As UShort
    End Function

    <DllImport("mifareapi.dll")>
    Public Shared Function WriteCfg() As Short
    End Function
    <DllImport("mifareapi.dll")>
    Public Shared Function setCfgFlags2_bEnableBeepF(ByVal value As Short) As UShort
    End Function
    Public Enum MFSTATUS As Byte

        AlwaysOne_B7 = &H80  ' Bit 7 (always 1)
        AntennaFault_B6 = &H40  ' Bit 6
        AlwaysZero_B5 = &H20  ' Bit 5 always 0
        AlwaysZero_B4 = &H10  ' Bit 4 always 0
        RS232Error_B3 = &H8  ' Bit 3
        RxOk_B2 = &H4  ' Bit 2
        CardOk_B1 = &H2  ' Bit 1
        EepromError_B0 = &H1  ' Bit 0

    End Enum

    Public Function ConnectUSBDWriter() As Boolean

        Dim isConnected As Boolean

        DisconnectAll()
        isConnected = usbConnect()

        ConnectUSBDWriter = isConnected

    End Function
    Public Function DisconnectUSBDevice() As Boolean

        DisconnectUSBDevice = DisconnectAll()
        Return True

    End Function
    Public Function GetDeviceCount() As Short

        GetDeviceCount = GetDevCnt()

    End Function
    Public Function GetCardID()

        Dim theid As Short
        theid = GetDID()

    End Function

    Public Function ReadData2() As StringBuilder

        Dim startBlk As [String] = "4" 'blocknumber.Value.ToString()

        Dim blk As Byte = CByte(Convert.ToInt16(startBlk))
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
        Dim textString As New StringBuilder()

        Dim exitLoop As Boolean

        Const SUCCESS_MASK As Integer = &H84

        blk = blk And &HFC

        startBlk = ""
        While blockPtr <= 63 AndAlso Not exitLoop

            Dim rc As Integer = MF_ReadCardBlock_byte(blockPtr, keySlot, aB, 255)

            If (rc And SUCCESS_MASK) = SUCCESS_MASK Then

                Dim skipBlk As Integer = ((blockPtr Mod 4) + 4) Mod 4

                If skipBlk <> 3 And blockPtr >= 4 Then

                    For i As Byte = 0 To 15

                        Dim dataByte As Byte
                        ' Tag Type:|NFC-MMFYB-55|Tag ID:|60E40812|Object ID:|ILAa100001|

                        '  dataByte = CByte(MF_ReadCardBlock_byte(0, 0, 0, i))
                        dataByte = CByte(MF_ReadCardBlock_byte(blockPtr, keySlot, aB, i))
                        ' Dim blockData(15) As Byte
                        ' Assume MF_ReadCardBlock returns an array of 16 bytes
                        ' blockData = MF_ReadCardBlock(blockPtr, keySlot, aB, 16)

                        sDataStr = [String].Format("{0:X2} ", dataByte) 'X2 format as hexadecimal (X) with 2 digits

                        ''For dev purposes only
                        textChar = Encoding.ASCII.GetString(New Byte() {dataByte})
                        textString.Append(textChar)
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
                ' textString = sErrorCode
            End If

            blockPtr += 1

        End While

        ReadData2 = textString

    End Function
    Public Function CheckForBlankCard() As Boolean

        Dim startBlk As Integer = 4 'blocknumber.Value.ToString()
        Dim blockPtr As Integer = startBlk And &HFC
        Dim useKeyA As UInteger = 0UI

        Dim blockAdr As UInteger = 4UI           ' example block address
        Dim slot As UInteger = 9UI               ' reader/key slot, per your SDK
        Dim keyAB As UInteger = 0UI              ' 0 = Key A, 1 = Key B (check SDK)
        Dim bufSize As UInteger = 16UI
        Dim buffer(CInt(bufSize) - 1) As Byte

        Const MaxBlock As Integer = 63
        Const TrailerIndex As Integer = 3 ' every 4th block is trailer
        Const SUCCESS_MASK As Integer = &H84
        Const blocksize As Integer = 16
        Dim status As Boolean

        Dim asciiOut As New StringBuilder(capacity:=1024)

        Dim exitLoop As Boolean = False
        Dim blockData(blocksize - 1) As Byte
        status = True
        While blockPtr <= MaxBlock AndAlso status
            ' Skip trailer blocks (access bits/keys) and the first sector (0–3) if desired
            If (blockPtr Mod 4) <> TrailerIndex Then
                ' Read entire block once
                Dim rc As Integer = MF_ReadCardBlock(blockPtr, slot, keyAB, blocksize, blockData)

                Dim allZero As Boolean = True
                For i As Integer = 0 To blocksize - 1
                    If blockData(i) <> 0 Then
                        allZero = False
                        Exit For
                    End If
                Next

                If Not allZero Then
                    status = False
                    Exit While
                End If


                'If Not blockData.All(Function(b) b = 0) Then
                '    status = False
                '    Exit While
                'End If
            Else

            End If

            blockPtr += 1

        End While

        Return status

    End Function
    Public Function ReadData() As StringBuilder

        Dim startBlk As Integer = 4 'blocknumber.Value.ToString()
        Dim blockPtr As Integer = startBlk And &HFC
        Dim useKeyA As UInteger = 0UI

        Dim blockAdr As UInteger = 4UI           ' example block address
        Dim slot As UInteger = 9UI               ' reader/key slot, per your SDK
        Dim keyAB As UInteger = 0UI              ' 0 = Key A, 1 = Key B (check SDK)
        Dim bufSize As UInteger = 16UI
        Dim buffer(CInt(bufSize) - 1) As Byte

        Const MaxBlock As Integer = 63
        Const TrailerIndex As Integer = 3 ' every 4th block is trailer
        Const SUCCESS_MASK As Integer = &H84
        Const blocksize As Integer = 16

        Dim asciiOut As New StringBuilder(capacity:=1024)

        Dim exitLoop As Boolean = False
        While blockPtr <= MaxBlock AndAlso Not exitLoop
            ' Skip trailer blocks (access bits/keys) and the first sector (0–3) if desired
            If (blockPtr Mod 4) <> TrailerIndex AndAlso blockPtr >= 4 Then
                ' Read entire block once
                Dim blockData(blocksize - 1) As Byte
                Dim rc As Integer = MF_ReadCardBlock(blockPtr, slot, keyAB, blocksize, blockData)

                If (rc And SUCCESS_MASK) = SUCCESS_MASK Then
                    ' Look for 0x23 ('#') in the raw bytes
                    'Dim hashIndex As Integer = -1
                    Dim hashIndex As Integer = Array.IndexOf(blockData, CByte(&H23))
                    For i As Integer = 0 To blocksize - 1
                        If blockData(i) = &H23 Then
                            hashIndex = i
                            Exit For
                        End If
                    Next

                    If hashIndex >= 0 Then
                        ' Append up to (and including) '#'
                        asciiOut.Append(Encoding.ASCII.GetString(blockData, 0, hashIndex + 1))
                        exitLoop = True
                    Else
                        ' Append the whole block in one shot
                        asciiOut.Append(Encoding.ASCII.GetString(blockData))
                    End If
                Else
                    ' Optional: log the error to see why nothing is appended
                    MessageBox.Show($"Read error at block {blockPtr}: 0x{rc:X}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

                    Exit While
                End If
            End If

            blockPtr += 1

        End While

        Return asciiOut

    End Function
    Public Function WriteData(dataString As String) As Boolean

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

        Dim Status As Boolean = True
        Dim textString As String = ""
        Try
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

                'Move to the next block for the next chunk
                blockPtr += 1

            Next
        Catch ex As Exception
            Status = False
        End Try

        Return Status

    End Function


    'Public Function IsCardBlankManaged(maxLen As Integer) As Boolean

    '    'Dim buf As Byte() = New Byte(maxLen - 1) {}
    '    'Dim ret As UInteger = MF_GetCardUID(CUInt(maxLen), buf)
    '    'Return (ret = 0UI)

    'End Function


    Public Function ToggleBeep(enable As Short) As Boolean

        setCfgFlags2_bEnableBeepF(enable)
        WriteCfg()

        MessageBox.Show("Beep set to : " & enable, "Beep Status...", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Return ToggleBeep

    End Function
    Public Function GetBeepState() As Short

        GetBeepState = getCfgFlags2_bEnableBeepF()

    End Function
    Public Function GetCardStatus() As String

        Dim Status As Byte = MF_GetCardStatus()

        GetCardStatus = DecodeStatus(Status)

    End Function

    Public Function DecodeStatus(status As Byte) As String

        Dim list As New List(Of String)

        list.Add($"0x{status:X2}")

        If (status And MFSTATUS.AntennaFault_B6) <> 0 Then list.Add("Antenna Fault")
        If (status And MFSTATUS.RS232Error_B3) <> 0 Then list.Add("RS232 Error")
        If (status And MFSTATUS.RxOk_B2) <> 0 Then list.Add("Rx OK")
        If (status And MFSTATUS.CardOk_B1) <> 0 Then list.Add("Card OK")
        If (status And MFSTATUS.EepromError_B0) <> 0 Then list.Add("EEPROM Error")

        Return String.Join("; ", list)

    End Function
    Public Function GetCardUidHex() As String


        Dim buffer As Byte() = New Byte(7) {} ' 8 bytes
        Dim status As Integer = MF_GetCardUID(CUInt(buffer.Length), buffer)

        Dim uid As Byte()
        Dim hexString As String

        If status <> 0 Then
            uid = buffer
            '  Change order of bytes in array
            Array.Reverse(uid)

            Dim lastNonZero As Integer = uid.Length - 1
            While lastNonZero >= 0 AndAlso uid(lastNonZero) = 0
                lastNonZero -= 1
            End While

            Array.Resize(uid, lastNonZero + 1)
            hexString = BitConverter.ToString(uid).Replace("-", "")
        Else
            Return False
        End If
        'If TryGetCardUid(uid) Then
        '    'Formats the byte array uid into an uppercase hex string

        '    hexString = BitConverter.ToString(uid).Replace("-", "")

        'End If

        GetCardUidHex = hexString

    End Function
    Public Function TryGetCardUid(ByRef uidBytes As Byte()) As Boolean

        ' Allocate >= 8 bytes; SDK currently returns 56 bits (7 bytes) but requires buffer of 8+
        Dim buffer As Byte() = New Byte(7) {} ' 8 bytes
        Dim status As Integer = MF_GetCardUID(CUInt(buffer.Length), buffer)
        Dim hexString As String = ""
        If status <> 0 Then
            uidBytes = buffer
            '  Change order of bytes in array
            Array.Reverse(uidBytes)

            Dim lastNonZero As Integer = uidBytes.Length - 1


            While lastNonZero >= 0 AndAlso uidBytes(lastNonZero) = 0
                lastNonZero -= 1
            End While

            Array.Resize(uidBytes, lastNonZero + 1)
            hexString = BitConverter.ToString(uidBytes).Replace("-", "")
            Return True
        Else
            uidBytes = Nothing
            Return False
        End If

    End Function


End Class

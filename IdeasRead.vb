Option Explicit On

Imports System.Diagnostics.Eventing
Imports System.Diagnostics.Eventing.Reader
Imports System.Net.NetworkInformation
Imports System.Reflection
Imports System.Runtime.InteropServices
Imports System.Security.Cryptography
Imports System.Text
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class IdeasRead
    Public keySlot As Long = 9

    <DllImport("MifareAPI.dll")>
    Private Shared Function DisconnectAll() As Boolean
    End Function

    <DllImport("LogRdrAPI.dll")>
    Private Shared Function usbConnect() As UShort
    End Function

    <DllImport("LogRdrAPI.dll")>
    Private Shared Function GetDevCnt() As Short
    End Function
    <DllImport("LogRdrAPI.dll")>
    Private Shared Function MF_ReadCardBlock(ByVal dwBlkAdr As UInteger, ByVal dwSlot As UInteger, ByVal dwKeyAB As UInteger, dwRspBufSz As UInteger, ByRef pRspBuf As Byte()) As Integer
    End Function
    <DllImport("LogRdrAPI.dll")>
    Private Shared Function MF_ReadCardBlock_byte(ByVal dwBlkAdr As UShort, ByVal dwSlot As UShort, ByVal dwKeyAB As UShort, ByVal index As Byte) As UShort
    End Function

    <DllImport("LogRdrAPI.dll", CharSet:=CharSet.Ansi, CallingConvention:=CallingConvention.StdCall, BestFitMapping:=False, ThrowOnUnmappableChar:=True, SetLastError:=False)>
    Private Shared Function rf_GetDevName(ByVal szName As StringBuilder) As UShort
    End Function

    Public Function ConnectUSBReader() As Boolean

        Dim isConnected As UShort

        DisconnectUSBReader
        If usbConnect() = 1 Then
            isConnected = True

        Else
            isConnected = False
        End If

        ConnectUSBReader = isConnected

    End Function
    Public Function DisconnectUSBReader() As Boolean

        DisconnectUSBReader = DisconnectAll()

    End Function
    Public Function GetDeviceCountReader() As Short

        GetDeviceCountReader = GetDevCnt()

    End Function

    Public Function GetDeviceName() As StringBuilder


        Dim nameBuf As New StringBuilder(127)  ' capacity must be large enough for the device name
        Dim status As UShort = rf_GetDevName(nameBuf)

        If status <> 0 Then ' assuming 0 means success; check your API docs
            Dim devName As String = nameBuf.ToString()
            Debug.Print("Device Name: " & devName)
        Else
            Debug.Print("rf_GetDevName failed with status: " & status)
        End If

        Return nameBuf

    End Function

End Class

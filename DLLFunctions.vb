Module DLLFunctions
    Public keySlot As Long = 9
    Public Declare Function CommConnectPort Lib "MifareAPI.dll" (ByVal comport As UShort) As UShort
    Public Declare Sub DisconnectAll Lib "MifareAPI.dll" ()
    Public Declare Function GetActDev Lib "MifareAPI.dll" () As Short
    Public Declare Function GetDID Lib "MifareAPI.dll" () As Short
    Public Declare Function GetDevCnt Lib "MifareAPI.dll" () As Short
    Public Declare Function GetDevRdrType Lib "MifareAPI.dll" () As UShort
    Public Declare Function GetEEBlock_byte Lib "MifareAPI.dll" (ByVal wBlkNum As UShort, ByVal index As UShort) As UShort
    Public Declare Function GetHIDGuid_char Lib "MifareAPI.dll" (ByVal index As UShort) As Char
    Public Declare Function GetLUID Lib "MifareAPI.dll" () As Short
    Public Declare Function GetLastDevErr Lib "MifareAPI.dll" () As ULong
    Public Declare Function GetLastLibErr Lib "MifareAPI.dll" () As ULong
    Public Declare Function GetLastMFSWErr_char Lib "MifareAPI.dll" (ByVal index As UShort) As Char
    Public Declare Function MF_CardOK Lib "MifareAPI.dll" (ByVal wRetCode As UShort) As UShort
    Public Declare Function MF_GetCardStatus Lib "MifareAPI.dll" () As UShort
    Public Declare Function MF_GetTypeID_byte Lib "MifareAPI.dll" (ByVal i As Byte) As UShort
    Public Declare Function MF_ReadCardBlock_byte Lib "MifareAPI.dll" (ByVal dwBlkAdr As UShort, ByVal dwSlot As UShort, ByVal dwKeyAB As UShort, ByVal index As Byte) As UShort
    Public Declare Function MF_StoreKey_byte Lib "MifareAPI.dll" (ByVal dwSlot As UShort, ByVal index As UShort, ByVal ch As Byte) As UShort
    Public Declare Function MF_WriteCardBlock_byte Lib "MifareAPI.dll" (ByVal dwBlkAdr As UShort, ByVal dwSlot As UShort, ByVal dwKeyAB As UShort, ByVal index As UShort, ByVal d As Byte) As UShort
    Public Declare Function MF_WriteCardBlock Lib "MifareAPI.dll" (ByVal dwBlkAdr As UShort, ByVal dwSlot As UShort, ByVal dwKeyAB As UShort, ByVal index As UShort, ByVal d As Byte) As UShort
    Public Declare Function ReadCfg Lib "MifareAPI.dll" () As UShort
    Public Declare Function ResetFactoryDflts Lib "MifareAPI.dll" () As UShort
    Public Declare Function SetActDev Lib "MifareAPI.dll" (ByVal iNdx As Short) As UShort
    Public Declare Function SetDevTypeSrch Lib "MifareAPI.dll" (ByVal iSrchType As Short) As UShort
    Public Declare Function SetEEBlock_byte Lib "MifareAPI.dll" (ByVal wBlkNum As UShort, ByVal index As UShort, ByVal v As Byte) As UShort
    Public Declare Function SetLUID Lib "MifareAPI.dll" (ByVal LUID As Short) As UShort
    Public Declare Function WriteCfg Lib "MifareAPI.dll" () As UShort
    Public Declare Function getCfgFlags2_bDspHex Lib "MifareAPI.dll" () As Short
    Public Declare Function getCfgFlags2_bEnableBeepF Lib "MifareAPI.dll" () As Short
    Public Declare Function getCfgFlags2_bRevBytes Lib "MifareAPI.dll" () As Short
    Public Declare Function getCfgFlags2_bRevWiegBits Lib "MifareAPI.dll" () As Short
    Public Declare Function getCfgFlags2_bUseInvDataF Lib "MifareAPI.dll" () As Short
    Public Declare Function getCfgFlags2_bUseLeadChrs Lib "MifareAPI.dll" () As Short
    Public Declare Function getCfgFlags2_bWiegInvData Lib "MifareAPI.dll" () As Short
    Public Declare Function getCfgFlags2_iPad7 Lib "MifareAPI.dll" () As Short
    Public Declare Function getLEDCtrl_bAppCtrlsLED Lib "MifareAPI.dll" () As Short
    Public Declare Function getLEDCtrl_bVolatile Lib "MifareAPI.dll" () As Short
    Public Declare Function getLEDCtrl_iGrnLEDState Lib "MifareAPI.dll" () As Short
    Public Declare Function getLEDCtrl_iPad3 Lib "MifareAPI.dll" () As Short
    Public Declare Function getLEDCtrl_iPad4 Lib "MifareAPI.dll" () As Short
    Public Declare Function getLEDCtrl_iPad5 Lib "MifareAPI.dll" () As Short
    Public Declare Function getLEDCtrl_iPad6 Lib "MifareAPI.dll" () As Short
    Public Declare Function getLEDCtrl_iRedLEDState Lib "MifareAPI.dll" () As Short
    Public Declare Function getLibVersion_Build Lib "MifareAPI.dll" () As Short
    Public Declare Function getLibVersion_Major Lib "MifareAPI.dll" () As Short
    Public Declare Function getLibVersion_Minor Lib "MifareAPI.dll" () As Short
    Public Declare Function rf_GetDevName_char Lib "MifareAPI.dll" (ByVal index As UShort) As Char
    Public Declare Function rf_GetDevType Lib "MifareAPI.dll" () As Short
    Public Declare Function setCfgFlags2_bDspHex Lib "MifareAPI.dll" (ByVal value As Short) As UShort
    Public Declare Function setCfgFlags2_bEnableBeepF Lib "MifareAPI.dll" (ByVal value As Short) As UShort
    Public Declare Function setCfgFlags2_bRevBytes Lib "MifareAPI.dll" (ByVal value As Short) As UShort
    Public Declare Function setCfgFlags2_bRevWiegBits Lib "MifareAPI.dll" (ByVal value As Short) As UShort
    Public Declare Function setCfgFlags2_bUseInvDataF Lib "MifareAPI.dll" (ByVal value As Short) As UShort
    Public Declare Function setCfgFlags2_bUseLeadChrs Lib "MifareAPI.dll" (ByVal value As Short) As UShort
    Public Declare Function setCfgFlags2_bWiegInvData Lib "MifareAPI.dll" (ByVal value As Short) As UShort
    Public Declare Function setCfgFlags2_iPad7 Lib "MifareAPI.dll" (ByVal value As Short) As UShort
    Public Declare Function setLEDCtrl_bAppCtrlsLED Lib "MifareAPI.dll" (ByVal value As Short) As UShort
    Public Declare Function setLEDCtrl_bVolatile Lib "MifareAPI.dll" (ByVal value As Short) As UShort
    Public Declare Function setLEDCtrl_iGrnLEDState Lib "MifareAPI.dll" (ByVal value As Short) As UShort
    Public Declare Function setLEDCtrl_iPad3 Lib "MifareAPI.dll" (ByVal value As Short) As UShort
    Public Declare Function setLEDCtrl_iPad4 Lib "MifareAPI.dll" (ByVal value As Short) As UShort
    Public Declare Function setLEDCtrl_iPad5 Lib "MifareAPI.dll" (ByVal value As Short) As UShort
    Public Declare Function setLEDCtrl_iPad6 Lib "MifareAPI.dll" (ByVal value As Short) As UShort
    Public Declare Function setLEDCtrl_iRedLEDState Lib "MifareAPI.dll" (ByVal value As Short) As UShort
    Public Declare Function usbConnect Lib "MifareAPI.dll" () As UShort
End Module

Option Explicit On

Imports System.Diagnostics.Eventing.Reader
Imports System.Net.Http.Headers
Imports System.Reflection.Emit
Imports System.Runtime.InteropServices
Imports System.Runtime.InteropServices.WindowsRuntime
Imports System.Runtime.Remoting.Channels
Imports System.Security.Permissions
Imports System.Security.Policy
Imports System.Text
Imports System.Windows.Forms.VisualStyles
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports System.Windows.Forms.VisualStyles.VisualStyleElement.Window
Imports BLB_RfidUtility.IdeasRW

Imports FormTextboxes = System.Windows.Forms.TextBox

Public Class MainForm
    Private myRectangles As New List(Of Rectangle)()
    Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim RWConnect As New IdeasRW

        myRectangles.Add(New Rectangle(25, 25, 355, 520))
        myRectangles.Add(New Rectangle(400, 25, 355, 520))


        ' Force the form to repaint to show the initial boxes
        Me.Invalidate()

        'RFIDTimer1.Interval = 500   ' check every half second
        'RFIDTimer1.Start()

        'Dim beepStatus = RWConnect.GetBeepState
        'MessageBox.Show(beepStatus)
        DisplayUSBDeviceStatus()

    End Sub
    Private Sub MainForm_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint

        ' Create a Pen object to define the color and width of the lines
        Using blackPen As New Pen(Color.Black, 2)
            ' Loop through the list of rectangles and draw each one
            For Each rect As Rectangle In myRectangles
                e.Graphics.DrawRectangle(blackPen, rect)
            Next
        End Using

    End Sub

    Private Sub RFIDTimer1_Tick(sender As Object, e As EventArgs) Handles RFIDTimer1.Tick

        Dim CardStatus As New IdeasRW
        Dim StatusCode As String

        StatusCode = CardStatus.GetCardStatus()

        If StatusCode = "0x80" Then
            '    MessageBox.Show("RFID reader present... No RFID tag detected!", "Check RFID Tag!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.LblTagStatus.Text = "RFID Status: Tag not detected!"

        Else
            Me.LblTagStatus.Text = "RFID Status: Card Present!"
            Me.LblDetectedUID.Text = "UID"

            ' Call GetUID()

        End If
        ' Example: beep when card is detected
        'If (StatusCode And MFSTATUS.CardOk_B1) <> 0 Then
        '    Console.Beep()
        'End If

    End Sub

    Private Sub TextBox_TextChanged(sender As Object, e As EventArgs) _
    Handles txtIDSN.TextChanged, txtTagType.TextChanged, txtObjectID.TextChanged, txtOwner.TextChanged, txtSource.TextChanged,
            txtMessage.TextChanged

        Me.txtWriteStatus.Text = ""
        Dim totalChars As Integer = GetTotalCharacters(Me)

        Me.txtWriteStatus.Text = "Total characters: " & totalChars.ToString()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnWrite.Click

        'Dim Test1 As String = "Tag Type:|NFC-MMFYB-55|Tag ID:|60E40812|Object ID:|ILAa100001|Owner ID:|John Sirico|#"
        'Dim Test2 As String = "Tag Type:|NFC-MMFYB-55|Tag ID:|60E40812|Object ID:|ILAa100001|Owner ID:|John Sirico|Source ID:|Grandpa|Message:|Hello John, please enjoy this book a book from Grandpa!|#"

        'Dim datastring2 As String = Test2
        Dim Response As DialogResult = MessageBox.Show("Please verify USB writer is connected and RFID tag is placed on the writer.  Continue with the write process?",
                                                       "Continue Writing?", MessageBoxButtons.OKCancel, MessageBoxIcon.Information)

        If Response = DialogResult.OK Then

            Dim RWData As New IdeasRW
            Dim dataString As String = GetFormData()

            If RWData.WriteData(dataString) <> False Then
                MessageBox.Show("Data successfully written to RFID tag.  Select ""Read Tag"" to confirm data contents", "Tag Complete!", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("There was an error writing data to the RFID tag!", "Tag Incomplete!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            End If
        Else
            MessageBox.Show("RFID Tag write process canceled!", "Canceled!", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If

    End Sub
    Private Function DisplayUSBDeviceStatus() As Boolean

        Dim RWConnect As New IdeasRW
        Dim DeviceStatus As Boolean

        Dim NumDevices As Short

        If RWConnect.ConnectUSBDWriter() = True Then
            NumDevices = RWConnect.GetDeviceCount
            txtWriteStatus.ForeColor = Color.Green
            txtWriteStatus.Text = String.Format("Writer Connected! Number of devices found: {0:D}", NumDevices)

            DeviceStatus = True
        Else
            NumDevices = 0
            DeviceStatus = False
            txtWriteStatus.ForeColor = Color.Red
            txtWriteStatus.Text = String.Format("Writer NOT found!! Number of devices found: {0:D}", NumDevices)
        End If

        Return DeviceStatus

    End Function
    Private Function GetTotalCharacters(parent As Control) As Integer

        Dim total As Integer = 0


        For Each ctrl As Control In parent.Controls

            If TypeOf ctrl Is FormTextboxes Then
                total += CType(ctrl, FormTextboxes).Text.Length
            ElseIf ctrl.HasChildren Then
                total += GetTotalCharacters(ctrl)
            End If

        Next

        Return total

    End Function

    Private Sub BtnConnect_Click(sender As Object, e As EventArgs) Handles btnConnect.Click

        DisplayUSBDeviceStatus()

    End Sub

    Private Sub BtnGetID_Click(sender As Object, e As EventArgs) Handles btnGetID.Click

        If DisplayUSBDeviceStatus() <> False Then

            Dim UniquieID As String = DisplayCardUID()
            MessageBox.Show("The Unique ID is: " & UniquieID, "UID", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Else
            MessageBox.Show("Please check the status of the USB Writer!", "Check Status!", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End If

    End Sub
    Private Sub BtnReadTag_Click(sender As Object, e As EventArgs) Handles btnReadTag.Click

        Dim ReadCardData As New IdeasRW
        Dim RWConnect As New IdeasRW

        If RWConnect.ConnectUSBDWriter <> True Then
            MessageBox.Show("Connection to USB writer not found!", "USB Writer Not Detected...", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
            Dim NumDevices As Short = 1

            txtWriteStatus.Text = String.Format("Writer Connected! Number of devices found: {0:D}", NumDevices)
        End If


        Dim delimString As StringBuilder
        delimString = ReadCardData.ReadData

        Dim parseString() As String
        parseString = delimString.ToString.Split("|")

        PutFormData(parseString)

        MessageBox.Show("Read Complete")

    End Sub

    Private Function GetFormData() As String

        Const DELIM = "|"
        Const EOS = "#"

        Dim fieldBuilder As New StringBuilder()
        Dim WriteDate As Date = Now

        ' Append text from multiple textboxes
        fieldBuilder.Append("Tag Type:").Append(DELIM).Append(txtTagType.Text)
        fieldBuilder.Append(DELIM).Append("Tag ID:").Append(DELIM).Append(txtIDSN.Text)
        fieldBuilder.Append(DELIM).Append("Object ID:").Append(DELIM).Append(txtObjectID.Text)
        fieldBuilder.Append(DELIM).Append("Owner ID:").Append(DELIM).Append(txtOwner.Text)
        fieldBuilder.Append(DELIM).Append("Source ID:").Append(DELIM).Append(txtSource.Text)
        fieldBuilder.Append(DELIM).Append("Message:").Append(DELIM).Append(txtMessage.Text)
        fieldBuilder.Append(DELIM).Append("Tag Write Date:").Append(WriteDate)
        fieldBuilder.Append(DELIM).Append(EOS)

        ' Convert to string
        Dim result As String = fieldBuilder.ToString()

        ' Show the result (e.g., in a Label or MessageBox)
        MessageBox.Show(result, "Combined Info")
        Return result

    End Function
    Private Function PutFormData(TagData() As String)

        Dim ReadTextboxes = {txtRTagType, txtRIDSN, txtRObjectID, txtROwner, txtRSource, txtRMessage}

        ReadTextboxes(0).Text = TagData(1)
        ReadTextboxes(1).Text = TagData(3)
        ReadTextboxes(2).Text = TagData(5)
        ReadTextboxes(3).Text = TagData(7)
        ReadTextboxes(4).Text = TagData(9)
        ReadTextboxes(5).Text = TagData(11)

        Return Nothing

    End Function

    Private Function DisplayCardUID() As String

        Dim CardUId As New IdeasRW
        Dim CardStatus As New IdeasRW

        CardStatus.GetCardStatus()

        Dim uidHex As String = CardUId.GetCardUidHex

        If uidHex Is Nothing Then
            LblTagStatus.Text = "No RFID tag detected or read failed."
        Else
            LblTagStatus.Text = "Card UID: " & uidHex
            LblDetectedUID.Text = "Card UID: " & uidHex
            txtIDSN.Text = uidHex
        End If

        DisplayCardUID = uidHex

    End Function

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Me.Close()
    End Sub

    Private Sub BtnBuildStr_Click(sender As Object, e As EventArgs) Handles btnBuildStr.Click

        Dim FormData As String = GetFormData()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs)

        For counter As Integer = 0 To 63
            'Dim skippedBlk As Integer = (counter) Mod 4 = 3
            Dim skippedBlk As Integer = ((counter Mod 4) + 4) Mod 4
            If skippedBlk = 3 Then
                MessageBox.Show($"Match found at counter = {counter}")
            End If
        Next

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs)

        Dim ControlBeep As New IdeasRW

        Dim beepStatus = ControlBeep.GetBeepState
        MessageBox.Show(beepStatus)

    End Sub

    Private Sub BtnPreload_Click(sender As Object, e As EventArgs) Handles BtnPreload.Click

        ' "Tag Type:|NFC-MMFYB-55|Tag ID:|60E40812|Object ID:|ILAa100001|Owner ID:|John Sirico|Source ID:|Grandpa|#" 

        Dim UniqueID As String = DisplayCardUID()

        Me.txtTagType.Text = "NFC-MMFYB-55"
        Me.txtIDSN.Text = UniqueID
        Me.txtObjectID.Text = "ILAa100001"
        Me.txtOwner.Text = "John Sirico"
        Me.txtSource.Text = "Grandpa"
        Me.txtMessage.Text = "We are so proud of your achievments!  I hope enjoy your time with BetterLetter Books."

        Me.txtIDSN.Refresh()

    End Sub

    Private Sub BtnCardStatus_Click(sender As Object, e As EventArgs) Handles BtnCardStatus.Click

        Dim CardStatus As New IdeasRW
        Dim StatusCode As String

        StatusCode = CardStatus.GetCardStatus()

        If StatusCode = "0x80" Or StatusCode = "0xEA" Then
            MessageBox.Show("RFID reader present... No RFID tag detected!", "Check RFID Tag!", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.LblTagStatus.Text = "RFID Status: Tag not detected!"
        Else
            MessageBox.Show("RFID Tag Found!", "Tag Found...", MessageBoxButtons.OK, MessageBoxIcon.Information)
        End If

    End Sub

    Private Sub BtnGetActiveDevices_Click(sender As Object, e As EventArgs)

        Dim TotalDevCount As New IdeasRW

        Dim totalDevices As Short = TotalDevCount.GetDeviceCount()

    End Sub

    Private Sub BtnConnectR_Click(sender As Object, e As EventArgs)

        Dim RConnect As New IdeasRead

        If RConnect.ConnectUSBReader() = True Then
            Dim NumDevices As Short = RConnect.GetDeviceCountReader
            txtReaderStatus.Text = String.Format("Playback READER Connected! Number of devices found: {0:D}", NumDevices)
        Else
            txtReaderStatus.Text = String.Format("Playback READER Not Connected! Number of devices found: {0:D}", 0)
        End If

    End Sub
    Private Sub GetDeviceName()

        Dim gDeviceNames As New IdeasRead
        Dim devicenames As StringBuilder = gDeviceNames.GetDeviceName

    End Sub


    Private Sub FileToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles FileToolStripMenuItem.Click

    End Sub

    Private Sub EnableBeepToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EnableBeepToolStripMenuItem.Click

    End Sub

    Private Sub EnableToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles EnableToolStripMenuItem.Click

        Dim ControlBeep As New IdeasRW

        '1 = enable
        ControlBeep.ToggleBeep(1)

        DisableToolStripMenuItem.Checked = False
        EnableToolStripMenuItem.Checked = True

    End Sub

    Private Sub DisableToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DisableToolStripMenuItem.Click

        Dim ControlBeep As New IdeasRW

        '0= enable
        ControlBeep.ToggleBeep(0)

        DisableToolStripMenuItem.Checked = True
        EnableToolStripMenuItem.Checked = False

    End Sub

    Private Sub BtnCheckBlank_Click(sender As Object, e As EventArgs) Handles BtnCheckBlank.Click

        Dim IsBlank As New IdeasRW

        If IsBlank.CheckForBlankCard = False Then
            MessageBox.Show("RFID Card is NOT BLANK!")
        Else
            MessageBox.Show("RFID Card is BLANK!")
        End If

    End Sub

    Private Sub BtnDisconWriter_Click(sender As Object, e As EventArgs) Handles BtnDisconWriter.Click

        Dim USBDevice As New IdeasRW
        Dim numDevices As Integer = 0

        If USBDevice.DisconnectUSBDevice <> False Then

            txtWriteStatus.ForeColor = Color.Red
            txtWriteStatus.Text = String.Format("RFID WRITER Disconnected! Number of devices found: {0:D}", numDevices)

        End If
    End Sub
End Class
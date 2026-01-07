Option Explicit On

Imports System.Text

Public Class MainForm
    Private myRectangles As New List(Of Rectangle)()
    Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim RWConnect As New IdeasRW

        ' myRectangles.Add(New Rectangle(10, 10, 100, 50))
        myRectangles.Add(New Rectangle(25, 25, 450, 575))
        ' myRectangles.Add(New Rectangle(325, 20, 50, 50))

        ' Force the form to repaint to show the initial boxes
        Me.Invalidate()

        If RWConnect.ConnectUSBDevice() <> True Then
            MessageBox.Show("Connection to USB reader not found!", "USB Device Not Detected...", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
            Me.btnReadTag.Enabled = False
            Me.btnWrite.Enabled = False
        Else
            Dim NumDevices As Short = RWConnect.DeviceCount
            txtStatus.Text = String.Format("Writer Connected! Number of devices found: {0:D}", NumDevices)
            Beep()
        End If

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

    Private Sub TextBox_TextChanged(sender As Object, e As EventArgs) _
    Handles txtIDSN.TextChanged, txtTagType.TextChanged, txtObjectID.TextChanged, txtOwner.TextChanged, txtSource.TextChanged,
            txtMessage.TextChanged

        Me.txtStatus.Text = ""
        Dim totalChars As Integer = GetTotalCharacters(Me)

        Me.txtStatus.Text = "Total characters: " & totalChars.ToString()

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnWrite.Click

        ' Dim dataString As String = "Object ID:,a,Owner:,Isabella Salerno,Grandpa Ron"
        ',Owner:,Isabella Salerno,Grandpa Ron

        Dim RWData As New IdeasRW
        Dim Test1 As String = "Tag Type:|NFC-MMFYB-55|Tag ID:|60E40812|Object ID:|ILAa100001|Owner ID:|John Sirico|#"
        Dim Test2 As String = "Tag Type:|NFC-MMFYB-55|Tag ID:|60E40812|Object ID:|ILAa100001|Owner ID:|John Sirico|Source ID:|Grandpa|#" 'Message:|Hello John, please enjoy this book a book from Grandpa!|#"

        'Dim dataString As String = GetFormData()
        Dim datastring2 As String = Test2

        RWData.WriteData2(datastring2)

    End Sub


    Private Function GetTotalCharacters(parent As Control) As Integer

        Dim total As Integer = 0

        For Each ctrl As Control In parent.Controls
            If TypeOf ctrl Is TextBox Then
                total += CType(ctrl, TextBox).Text.Length
            ElseIf ctrl.HasChildren Then
                total += GetTotalCharacters(ctrl)
            End If
        Next

        Return total


    End Function

    Private Sub BtnConnect_Click(sender As Object, e As EventArgs) Handles btnConnect.Click

        Dim RWConnect As New IdeasRW


        If RWConnect.ConnectUSBDevice() = True Then

            Dim NumDevices As Short = RWConnect.DeviceCount
            txtStatus.Text = String.Format("Writer Connected! Number of devices found: {0:D}", NumDevices)
        End If

    End Sub

    Private Sub BtnGetID_Click(sender As Object, e As EventArgs) Handles btnGetID.Click

        Dim CardID As New IdeasRW
        MessageBox.Show(CardID.GetCardID())

        Dim CardUID As New IdeasRW
        Dim theid As Byte() = CardUID.ReadUid(16)


        '  Me.txtStatus.Text = ("Card UID: " & theid)
        'Dim Blank As New IdeasRW
        'Dim isblank As Boolean = Blank.IsCardBlankManaged(16)
    End Sub

    Private Sub BtnReadTag_Click(sender As Object, e As EventArgs) Handles btnReadTag.Click

        Dim ReadCardData As New IdeasRW
        Dim RWConnect As New IdeasRW

        If RWConnect.ConnectUSBDevice() <> True Then
            MessageBox.Show("Connection to USB reader not found!", "USB Device Not Detected...", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
        Else
            Dim NumDevices As Short = RWConnect.DeviceCount

            txtStatus.Text = String.Format("Writer Connected! Number of devices found: {0:D}", NumDevices)
        End If


        Dim delimString As String
        delimString = ReadCardData.ReadData2()

        Debug.Print(delimString)

        Dim parseString() As String
        parseString = delimString.Split("|")

        For Each str As String In parseString
            Debug.Print(str)
        Next

    End Sub

    Private Function GetFormData() As String

        Const DELIM = "|"
        Const EOS = "#"

        Dim fieldBuilder As New StringBuilder()

        ' Append text from multiple textboxes
        fieldBuilder.Append("Tag Type:").Append(DELIM).Append(txtTagType.Text)
        fieldBuilder.Append(DELIM).Append("Tag ID:").Append(DELIM).Append(txtIDSN.Text)
        fieldBuilder.Append(DELIM).Append("Object ID:").Append(DELIM).Append(txtObjectID.Text)
        fieldBuilder.Append(DELIM).Append("Owner ID:").Append(DELIM).Append(txtOwner.Text)
        fieldBuilder.Append(DELIM).Append("Source ID:").Append(DELIM).Append(txtSource.Text)
        fieldBuilder.Append(DELIM).Append("Message:").Append(DELIM).Append(EOS).Append(txtMessage.Text)

        ' Convert to string
        Dim result As String = fieldBuilder.ToString()

        ' Show the result (e.g., in a Label or MessageBox)
        MessageBox.Show(result, "Combined Info")
        Return result

    End Function

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Me.Close()
    End Sub

    Private Sub btnBuildStr_Click(sender As Object, e As EventArgs) Handles btnBuildStr.Click

        Dim FormData As String = GetFormData()
        Debug.Print(FormData)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        For counter As Integer = 0 To 63
            'Dim skippedBlk As Integer = (counter) Mod 4 = 3
            Dim skippedBlk As Integer = ((counter Mod 4) + 4) Mod 4
            If skippedBlk = 3 Then
                MessageBox.Show($"Match found at counter = {counter}")
            End If
        Next

    End Sub


    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

        Dim ControlBeep As New IdeasRW

        ControlBeep.ToggleBeep()

    End Sub

End Class
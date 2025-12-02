Public Class MainForm
    Private myRectangles As New List(Of Rectangle)()
    Sub MainForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' myRectangles.Add(New Rectangle(10, 10, 100, 50))
        myRectangles.Add(New Rectangle(25, 25, 450, 575))
        ' myRectangles.Add(New Rectangle(325, 20, 50, 50))

        ' Force the form to repaint to show the initial boxes
        Me.Invalidate()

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

    Private Sub lblObjectID_Click(sender As Object, e As EventArgs) Handles lblObjectID.Click

    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles lblOwner.Click

    End Sub
End Class
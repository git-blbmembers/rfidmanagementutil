<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class MainForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Me.btnWrite = New System.Windows.Forms.Button()
        Me.lblWritePanel = New System.Windows.Forms.Label()
        Me.lblTagType = New System.Windows.Forms.Label()
        Me.txtTagType = New System.Windows.Forms.TextBox()
        Me.lblID = New System.Windows.Forms.Label()
        Me.txtIDSN = New System.Windows.Forms.TextBox()
        Me.lblObjectID = New System.Windows.Forms.Label()
        Me.txtObjectID = New System.Windows.Forms.TextBox()
        Me.lblOwner = New System.Windows.Forms.Label()
        Me.txtOwner = New System.Windows.Forms.TextBox()
        Me.lblSource = New System.Windows.Forms.Label()
        Me.txtSource = New System.Windows.Forms.TextBox()
        Me.txtMessage = New System.Windows.Forms.TextBox()
        Me.lblMessage = New System.Windows.Forms.Label()
        Me.lblTagCapacity = New System.Windows.Forms.Label()
        Me.lblBytesWrite = New System.Windows.Forms.Label()
        Me.lblBytesRemaining = New System.Windows.Forms.Label()
        Me.lblStatus = New System.Windows.Forms.Label()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.btnConnect = New System.Windows.Forms.Button()
        Me.btnGetID = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.lblTagCap = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtRMessage = New System.Windows.Forms.TextBox()
        Me.txtRSource = New System.Windows.Forms.TextBox()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.txtROwner = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.txtRObjectID = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtRIDSN = New System.Windows.Forms.TextBox()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.txtRTagType = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.lblBytesOnTag = New System.Windows.Forms.Label()
        Me.btnReadTag = New System.Windows.Forms.Button()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.FileToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.ExitToolStripMenuItem = New System.Windows.Forms.ToolStripMenuItem()
        Me.btnBuildStr = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.MenuStrip1.SuspendLayout()
        Me.SuspendLayout()
        '
        'btnWrite
        '
        Me.btnWrite.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWrite.Location = New System.Drawing.Point(345, 501)
        Me.btnWrite.Name = "btnWrite"
        Me.btnWrite.Size = New System.Drawing.Size(96, 33)
        Me.btnWrite.TabIndex = 0
        Me.btnWrite.Text = "&Write"
        Me.btnWrite.UseVisualStyleBackColor = True
        '
        'lblWritePanel
        '
        Me.lblWritePanel.AutoSize = True
        Me.lblWritePanel.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblWritePanel.Location = New System.Drawing.Point(45, 40)
        Me.lblWritePanel.Name = "lblWritePanel"
        Me.lblWritePanel.Size = New System.Drawing.Size(101, 19)
        Me.lblWritePanel.TabIndex = 1
        Me.lblWritePanel.Text = "Write Panel:"
        '
        'lblTagType
        '
        Me.lblTagType.AutoSize = True
        Me.lblTagType.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTagType.Location = New System.Drawing.Point(49, 75)
        Me.lblTagType.Name = "lblTagType"
        Me.lblTagType.Size = New System.Drawing.Size(62, 16)
        Me.lblTagType.TabIndex = 2
        Me.lblTagType.Text = "Tag Type:"
        Me.lblTagType.UseMnemonic = False
        '
        'txtTagType
        '
        Me.txtTagType.Location = New System.Drawing.Point(124, 74)
        Me.txtTagType.Name = "txtTagType"
        Me.txtTagType.Size = New System.Drawing.Size(158, 20)
        Me.txtTagType.TabIndex = 3
        '
        'lblID
        '
        Me.lblID.AutoSize = True
        Me.lblID.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblID.Location = New System.Drawing.Point(49, 105)
        Me.lblID.Name = "lblID"
        Me.lblID.Size = New System.Drawing.Size(69, 16)
        Me.lblID.TabIndex = 4
        Me.lblID.Text = "Tag ID/SN:"
        Me.lblID.UseMnemonic = False
        '
        'txtIDSN
        '
        Me.txtIDSN.Location = New System.Drawing.Point(123, 104)
        Me.txtIDSN.Name = "txtIDSN"
        Me.txtIDSN.Size = New System.Drawing.Size(159, 20)
        Me.txtIDSN.TabIndex = 5
        '
        'lblObjectID
        '
        Me.lblObjectID.AutoSize = True
        Me.lblObjectID.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblObjectID.Location = New System.Drawing.Point(49, 137)
        Me.lblObjectID.Name = "lblObjectID"
        Me.lblObjectID.Size = New System.Drawing.Size(65, 16)
        Me.lblObjectID.TabIndex = 6
        Me.lblObjectID.Text = "Object ID:"
        Me.lblObjectID.UseMnemonic = False
        '
        'txtObjectID
        '
        Me.txtObjectID.Location = New System.Drawing.Point(124, 133)
        Me.txtObjectID.Name = "txtObjectID"
        Me.txtObjectID.Size = New System.Drawing.Size(158, 20)
        Me.txtObjectID.TabIndex = 7
        '
        'lblOwner
        '
        Me.lblOwner.AutoSize = True
        Me.lblOwner.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOwner.Location = New System.Drawing.Point(49, 168)
        Me.lblOwner.Name = "lblOwner"
        Me.lblOwner.Size = New System.Drawing.Size(48, 16)
        Me.lblOwner.TabIndex = 10
        Me.lblOwner.Text = "Owner:"
        Me.lblOwner.UseMnemonic = False
        '
        'txtOwner
        '
        Me.txtOwner.Location = New System.Drawing.Point(124, 164)
        Me.txtOwner.Name = "txtOwner"
        Me.txtOwner.Size = New System.Drawing.Size(158, 20)
        Me.txtOwner.TabIndex = 11
        '
        'lblSource
        '
        Me.lblSource.AutoSize = True
        Me.lblSource.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSource.Location = New System.Drawing.Point(49, 196)
        Me.lblSource.Name = "lblSource"
        Me.lblSource.Size = New System.Drawing.Size(52, 16)
        Me.lblSource.TabIndex = 12
        Me.lblSource.Text = "Source:"
        Me.lblSource.UseMnemonic = False
        '
        'txtSource
        '
        Me.txtSource.Location = New System.Drawing.Point(123, 190)
        Me.txtSource.Name = "txtSource"
        Me.txtSource.Size = New System.Drawing.Size(159, 20)
        Me.txtSource.TabIndex = 13
        '
        'txtMessage
        '
        Me.txtMessage.Location = New System.Drawing.Point(49, 256)
        Me.txtMessage.Multiline = True
        Me.txtMessage.Name = "txtMessage"
        Me.txtMessage.Size = New System.Drawing.Size(392, 200)
        Me.txtMessage.TabIndex = 14
        '
        'lblMessage
        '
        Me.lblMessage.AutoSize = True
        Me.lblMessage.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblMessage.Location = New System.Drawing.Point(50, 228)
        Me.lblMessage.Name = "lblMessage"
        Me.lblMessage.Size = New System.Drawing.Size(64, 16)
        Me.lblMessage.TabIndex = 15
        Me.lblMessage.Text = "Message:"
        Me.lblMessage.UseMnemonic = False
        '
        'lblTagCapacity
        '
        Me.lblTagCapacity.AutoSize = True
        Me.lblTagCapacity.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTagCapacity.Location = New System.Drawing.Point(295, 74)
        Me.lblTagCapacity.Name = "lblTagCapacity"
        Me.lblTagCapacity.Size = New System.Drawing.Size(86, 16)
        Me.lblTagCapacity.TabIndex = 16
        Me.lblTagCapacity.Text = "Tag Capacity:"
        Me.lblTagCapacity.UseMnemonic = False
        '
        'lblBytesWrite
        '
        Me.lblBytesWrite.AutoSize = True
        Me.lblBytesWrite.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBytesWrite.ForeColor = System.Drawing.Color.Red
        Me.lblBytesWrite.Location = New System.Drawing.Point(97, 472)
        Me.lblBytesWrite.Name = "lblBytesWrite"
        Me.lblBytesWrite.Size = New System.Drawing.Size(98, 16)
        Me.lblBytesWrite.TabIndex = 17
        Me.lblBytesWrite.Text = "Bytes To Write"
        '
        'lblBytesRemaining
        '
        Me.lblBytesRemaining.AutoSize = True
        Me.lblBytesRemaining.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblBytesRemaining.ForeColor = System.Drawing.Color.Green
        Me.lblBytesRemaining.Location = New System.Drawing.Point(327, 472)
        Me.lblBytesRemaining.Name = "lblBytesRemaining"
        Me.lblBytesRemaining.Size = New System.Drawing.Size(114, 16)
        Me.lblBytesRemaining.TabIndex = 18
        Me.lblBytesRemaining.Text = "Bytes Remaining"
        '
        'lblStatus
        '
        Me.lblStatus.AutoSize = True
        Me.lblStatus.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblStatus.Location = New System.Drawing.Point(49, 564)
        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Size = New System.Drawing.Size(50, 16)
        Me.lblStatus.TabIndex = 19
        Me.lblStatus.Text = "Status:"
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(100, 564)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(341, 20)
        Me.txtStatus.TabIndex = 20
        '
        'btnConnect
        '
        Me.btnConnect.Location = New System.Drawing.Point(49, 510)
        Me.btnConnect.Name = "btnConnect"
        Me.btnConnect.Size = New System.Drawing.Size(85, 28)
        Me.btnConnect.TabIndex = 21
        Me.btnConnect.Text = "Connect USB"
        Me.btnConnect.UseVisualStyleBackColor = True
        '
        'btnGetID
        '
        Me.btnGetID.Location = New System.Drawing.Point(298, 125)
        Me.btnGetID.Name = "btnGetID"
        Me.btnGetID.Size = New System.Drawing.Size(64, 26)
        Me.btnGetID.TabIndex = 22
        Me.btnGetID.Text = "Get ID"
        Me.btnGetID.UseVisualStyleBackColor = True
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(298, 184)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(64, 26)
        Me.Button1.TabIndex = 36
        Me.Button1.Text = "Get ID"
        Me.Button1.UseVisualStyleBackColor = True
        '
        'lblTagCap
        '
        Me.lblTagCap.AutoSize = True
        Me.lblTagCap.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTagCap.Location = New System.Drawing.Point(714, 75)
        Me.lblTagCap.Name = "lblTagCap"
        Me.lblTagCap.Size = New System.Drawing.Size(86, 16)
        Me.lblTagCap.TabIndex = 35
        Me.lblTagCap.Text = "Tag Capacity:"
        Me.lblTagCap.UseMnemonic = False
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(469, 229)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(64, 16)
        Me.Label2.TabIndex = 34
        Me.Label2.Text = "Message:"
        Me.Label2.UseMnemonic = False
        '
        'txtRMessage
        '
        Me.txtRMessage.Location = New System.Drawing.Point(468, 257)
        Me.txtRMessage.Multiline = True
        Me.txtRMessage.Name = "txtRMessage"
        Me.txtRMessage.Size = New System.Drawing.Size(392, 200)
        Me.txtRMessage.TabIndex = 33
        '
        'txtRSource
        '
        Me.txtRSource.Location = New System.Drawing.Point(542, 191)
        Me.txtRSource.Name = "txtRSource"
        Me.txtRSource.Size = New System.Drawing.Size(159, 20)
        Me.txtRSource.TabIndex = 32
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(468, 197)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(52, 16)
        Me.Label3.TabIndex = 31
        Me.Label3.Text = "Source:"
        Me.Label3.UseMnemonic = False
        '
        'txtROwner
        '
        Me.txtROwner.Location = New System.Drawing.Point(543, 165)
        Me.txtROwner.Name = "txtROwner"
        Me.txtROwner.Size = New System.Drawing.Size(158, 20)
        Me.txtROwner.TabIndex = 30
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(468, 169)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(48, 16)
        Me.Label4.TabIndex = 29
        Me.Label4.Text = "Owner:"
        Me.Label4.UseMnemonic = False
        '
        'txtRObjectID
        '
        Me.txtRObjectID.Location = New System.Drawing.Point(543, 134)
        Me.txtRObjectID.Name = "txtRObjectID"
        Me.txtRObjectID.Size = New System.Drawing.Size(158, 20)
        Me.txtRObjectID.TabIndex = 28
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(468, 138)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(65, 16)
        Me.Label5.TabIndex = 27
        Me.Label5.Text = "Object ID:"
        Me.Label5.UseMnemonic = False
        '
        'txtRIDSN
        '
        Me.txtRIDSN.Location = New System.Drawing.Point(542, 105)
        Me.txtRIDSN.Name = "txtRIDSN"
        Me.txtRIDSN.Size = New System.Drawing.Size(159, 20)
        Me.txtRIDSN.TabIndex = 26
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(468, 106)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(69, 16)
        Me.Label6.TabIndex = 25
        Me.Label6.Text = "Tag ID/SN:"
        Me.Label6.UseMnemonic = False
        '
        'txtRTagType
        '
        Me.txtRTagType.Location = New System.Drawing.Point(543, 75)
        Me.txtRTagType.Name = "txtRTagType"
        Me.txtRTagType.Size = New System.Drawing.Size(158, 20)
        Me.txtRTagType.TabIndex = 24
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(468, 76)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(62, 16)
        Me.Label7.TabIndex = 23
        Me.Label7.Text = "Tag Type:"
        Me.Label7.UseMnemonic = False
        '
        'lblBytesOnTag
        '
        Me.lblBytesOnTag.AutoSize = True
        Me.lblBytesOnTag.Location = New System.Drawing.Point(714, 104)
        Me.lblBytesOnTag.Name = "lblBytesOnTag"
        Me.lblBytesOnTag.Size = New System.Drawing.Size(73, 13)
        Me.lblBytesOnTag.TabIndex = 37
        Me.lblBytesOnTag.Text = "Bytes on Tag:"
        '
        'btnReadTag
        '
        Me.btnReadTag.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnReadTag.Location = New System.Drawing.Point(765, 501)
        Me.btnReadTag.Name = "btnReadTag"
        Me.btnReadTag.Size = New System.Drawing.Size(93, 33)
        Me.btnReadTag.TabIndex = 38
        Me.btnReadTag.Text = "&Read Tag"
        Me.btnReadTag.UseVisualStyleBackColor = True
        '
        'MenuStrip1
        '
        Me.MenuStrip1.ImageScalingSize = New System.Drawing.Size(20, 20)
        Me.MenuStrip1.Items.AddRange(New System.Windows.Forms.ToolStripItem() {Me.FileToolStripMenuItem})
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Padding = New System.Windows.Forms.Padding(4, 2, 0, 2)
        Me.MenuStrip1.Size = New System.Drawing.Size(909, 24)
        Me.MenuStrip1.TabIndex = 39
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'FileToolStripMenuItem
        '
        Me.FileToolStripMenuItem.DropDownItems.AddRange(New System.Windows.Forms.ToolStripItem() {Me.ExitToolStripMenuItem})
        Me.FileToolStripMenuItem.Name = "FileToolStripMenuItem"
        Me.FileToolStripMenuItem.Size = New System.Drawing.Size(37, 20)
        Me.FileToolStripMenuItem.Text = "&File"
        '
        'ExitToolStripMenuItem
        '
        Me.ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        Me.ExitToolStripMenuItem.Size = New System.Drawing.Size(92, 22)
        Me.ExitToolStripMenuItem.Text = "Exit"
        '
        'btnBuildStr
        '
        Me.btnBuildStr.Location = New System.Drawing.Point(298, 98)
        Me.btnBuildStr.Name = "btnBuildStr"
        Me.btnBuildStr.Size = New System.Drawing.Size(64, 26)
        Me.btnBuildStr.TabIndex = 40
        Me.btnBuildStr.Text = "Build Str"
        Me.btnBuildStr.UseVisualStyleBackColor = True
        '
        'Button2
        '
        Me.Button2.Location = New System.Drawing.Point(298, 157)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(64, 21)
        Me.Button2.TabIndex = 41
        Me.Button2.Text = "MOD"
        Me.Button2.UseVisualStyleBackColor = True
        '
        'Button3
        '
        Me.Button3.Location = New System.Drawing.Point(368, 98)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(63, 23)
        Me.Button3.TabIndex = 42
        Me.Button3.Text = "Ctlr Beep"
        Me.Button3.UseVisualStyleBackColor = True
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(909, 635)
        Me.Controls.Add(Me.Button3)
        Me.Controls.Add(Me.Button2)
        Me.Controls.Add(Me.btnBuildStr)
        Me.Controls.Add(Me.btnReadTag)
        Me.Controls.Add(Me.lblBytesOnTag)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.lblTagCap)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.txtRMessage)
        Me.Controls.Add(Me.txtRSource)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.txtROwner)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.txtRObjectID)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.txtRIDSN)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.txtRTagType)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.btnGetID)
        Me.Controls.Add(Me.btnConnect)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.lblStatus)
        Me.Controls.Add(Me.lblBytesRemaining)
        Me.Controls.Add(Me.lblBytesWrite)
        Me.Controls.Add(Me.lblTagCapacity)
        Me.Controls.Add(Me.lblMessage)
        Me.Controls.Add(Me.txtMessage)
        Me.Controls.Add(Me.txtSource)
        Me.Controls.Add(Me.lblSource)
        Me.Controls.Add(Me.txtOwner)
        Me.Controls.Add(Me.lblOwner)
        Me.Controls.Add(Me.txtObjectID)
        Me.Controls.Add(Me.lblObjectID)
        Me.Controls.Add(Me.txtIDSN)
        Me.Controls.Add(Me.lblID)
        Me.Controls.Add(Me.txtTagType)
        Me.Controls.Add(Me.lblTagType)
        Me.Controls.Add(Me.lblWritePanel)
        Me.Controls.Add(Me.btnWrite)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "MainForm"
        Me.Text = "Better Letter Bood - RFID Management Utility"
        Me.MenuStrip1.ResumeLayout(False)
        Me.MenuStrip1.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnWrite As Button
    Friend WithEvents lblWritePanel As Label
    Friend WithEvents lblTagType As Label
    Friend WithEvents txtTagType As TextBox
    Friend WithEvents lblID As Label
    Friend WithEvents txtIDSN As TextBox
    Friend WithEvents lblObjectID As Label
    Friend WithEvents txtObjectID As TextBox
    Friend WithEvents lblOwner As Label
    Friend WithEvents txtOwner As TextBox
    Friend WithEvents lblSource As Label
    Friend WithEvents txtSource As TextBox
    Friend WithEvents txtMessage As TextBox
    Friend WithEvents lblMessage As Label
    Friend WithEvents lblTagCapacity As Label
    Friend WithEvents lblBytesWrite As Label
    Friend WithEvents lblBytesRemaining As Label
    Friend WithEvents lblStatus As Label
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents btnConnect As Button
    Friend WithEvents btnGetID As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents lblTagCap As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtRMessage As TextBox
    Friend WithEvents txtRSource As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtROwner As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtRObjectID As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtRIDSN As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtRTagType As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents lblBytesOnTag As Label
    Friend WithEvents btnReadTag As Button
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents FileToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnBuildStr As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
End Class

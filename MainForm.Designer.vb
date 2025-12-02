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
        Me.SuspendLayout()
        '
        'btnWrite
        '
        Me.btnWrite.Font = New System.Drawing.Font("Arial", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnWrite.Location = New System.Drawing.Point(345, 501)
        Me.btnWrite.Name = "btnWrite"
        Me.btnWrite.Size = New System.Drawing.Size(96, 44)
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
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(939, 615)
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
        Me.Name = "MainForm"
        Me.Text = "Better Letter Bood - RFID Management Utility"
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
End Class

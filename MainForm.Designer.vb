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
        Me.Button1 = New System.Windows.Forms.Button()
        Me.lblWritePanel = New System.Windows.Forms.Label()
        Me.lblTagType = New System.Windows.Forms.Label()
        Me.txtTagType = New System.Windows.Forms.TextBox()
        Me.lblID = New System.Windows.Forms.Label()
        Me.txtIDSN = New System.Windows.Forms.TextBox()
        Me.lblObjectID = New System.Windows.Forms.Label()
        Me.txtObjectID = New System.Windows.Forms.TextBox()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.txtStatus = New System.Windows.Forms.TextBox()
        Me.SuspendLayout()
        '
        'Button1
        '
        Me.Button1.Location = New System.Drawing.Point(626, 364)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(75, 23)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "Button1"
        Me.Button1.UseVisualStyleBackColor = True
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
        Me.txtTagType.Size = New System.Drawing.Size(208, 20)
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
        Me.txtIDSN.Location = New System.Drawing.Point(124, 104)
        Me.txtIDSN.Name = "txtIDSN"
        Me.txtIDSN.Size = New System.Drawing.Size(208, 20)
        Me.txtIDSN.TabIndex = 5
        '
        'lblObjectID
        '
        Me.lblObjectID.AutoSize = True
        Me.lblObjectID.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblObjectID.Location = New System.Drawing.Point(53, 137)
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
        Me.txtObjectID.Size = New System.Drawing.Size(208, 20)
        Me.txtObjectID.TabIndex = 7
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.ControlLight
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Location = New System.Drawing.Point(65, 203)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(218, 255)
        Me.Panel1.TabIndex = 8
        '
        'txtStatus
        '
        Me.txtStatus.Location = New System.Drawing.Point(66, 501)
        Me.txtStatus.Name = "txtStatus"
        Me.txtStatus.Size = New System.Drawing.Size(265, 20)
        Me.txtStatus.TabIndex = 9
        '
        'MainForm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(939, 603)
        Me.Controls.Add(Me.txtStatus)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.txtObjectID)
        Me.Controls.Add(Me.lblObjectID)
        Me.Controls.Add(Me.txtIDSN)
        Me.Controls.Add(Me.lblID)
        Me.Controls.Add(Me.txtTagType)
        Me.Controls.Add(Me.lblTagType)
        Me.Controls.Add(Me.lblWritePanel)
        Me.Controls.Add(Me.Button1)
        Me.Name = "MainForm"
        Me.Text = "Better Letter Bood - RFID Management Utility"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Button1 As Button
    Friend WithEvents lblWritePanel As Label
    Friend WithEvents lblTagType As Label
    Friend WithEvents txtTagType As TextBox
    Friend WithEvents lblID As Label
    Friend WithEvents txtIDSN As TextBox
    Friend WithEvents lblObjectID As Label
    Friend WithEvents txtObjectID As TextBox
    Friend WithEvents Panel1 As Panel
    Friend WithEvents txtStatus As TextBox
End Class

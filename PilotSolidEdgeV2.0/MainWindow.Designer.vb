<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class MainWindow
    Inherits System.Windows.Forms.Form

    Private components As System.ComponentModel.IContainer = Nothing

    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        If disposing AndAlso components IsNot Nothing Then
            components.Dispose()
        End If
        MyBase.Dispose(disposing)
    End Sub

    Public Sub New()
        MyBase.New()
        InitializeComponent()
    End Sub

    Private Sub InitializeComponent()
        Me.picImage = New PictureBox()
        Me.pnlTextFields = New Panel()
        Me.txtLog = New TextBox()
        Me.btnFinish = New Button()
        Me.lblStatus = New Label()

        CType(Me.picImage, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()

        Me.ClientSize = New System.Drawing.Size(800, 600)
        Me.Text = "Omega Aplikacja"
        Me.Name = "MainWindow"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.BackColor = System.Drawing.Color.White
        Me.Font = New System.Drawing.Font("Segoe UI", 9.0!)

        Dim pnlMain As New Panel()
        pnlMain.Dock = DockStyle.Fill
        pnlMain.BackColor = Color.White
        Me.Controls.Add(pnlMain)

        Dim pnlButtons As New Panel()
        pnlButtons.Height = 80
        pnlButtons.Dock = DockStyle.Top
        pnlButtons.BackColor = Color.FromArgb(240, 240, 240)
        pnlButtons.Padding = New Padding(5)
        pnlMain.Controls.Add(pnlButtons)

        Dim buttonSize As New Size(75, 30)
        Dim buttonFont As New Font("Segoe UI", 8)
        Dim xPos As Integer = 10
        Dim yPos As Integer = 5
        Dim buttonIndex As Integer = 1

        For row As Integer = 0 To 1
            xPos = 10
            For col As Integer = 0 To 4
                Dim btn As New Button()
                btn.Name = "btnCard" & buttonIndex
                btn.Text = "Karta " & buttonIndex
                btn.Size = buttonSize
                btn.Location = New Point(xPos, yPos)
                btn.Font = buttonFont
                btn.BackColor = Color.FromArgb(0, 120, 215)
                btn.ForeColor = Color.White
                btn.FlatStyle = FlatStyle.Flat
                btn.Tag = buttonIndex
                AddHandler btn.Click, AddressOf ButtonCard_Click
                pnlButtons.Controls.Add(btn)
                xPos += 85
                buttonIndex += 1
            Next
            yPos += 35
        Next

        Dim pnlContent As New Panel()
        pnlContent.Dock = DockStyle.Fill
        pnlContent.BackColor = Color.White
        pnlMain.Controls.Add(pnlContent)

        Dim pnlLeft As New Panel()
        pnlLeft.Width = CInt(pnlContent.Width * 0.667)
        pnlLeft.Dock = DockStyle.Left
        pnlLeft.BackColor = Color.FromArgb(245, 245, 245)
        pnlLeft.BorderStyle = BorderStyle.FixedSingle
        pnlContent.Controls.Add(pnlLeft)

        Me.picImage.Dock = DockStyle.Fill
        Me.picImage.SizeMode = PictureBoxSizeMode.Zoom
        Me.picImage.BackColor = Color.White
        pnlLeft.Controls.Add(Me.picImage)

        Dim pnlRight As New Panel()
        pnlRight.Dock = DockStyle.Fill
        pnlRight.BackColor = Color.White
        pnlRight.Padding = New Padding(10)
        pnlContent.Controls.Add(pnlRight)

        Me.pnlTextFields.Dock = DockStyle.Fill
        Me.pnlTextFields.AutoScroll = True
        pnlRight.Controls.Add(Me.pnlTextFields)

        Dim pnlBottom As New Panel()
        pnlBottom.Height = 120
        pnlBottom.Dock = DockStyle.Bottom
        pnlBottom.BackColor = Color.FromArgb(240, 240, 240)
        pnlBottom.Padding = New Padding(5)
        pnlBottom.BorderStyle = BorderStyle.FixedSingle
        pnlMain.Controls.Add(pnlBottom)

        Me.txtLog.Multiline = True
        Me.txtLog.ReadOnly = True
        Me.txtLog.Width = pnlBottom.Width - 20
        Me.txtLog.Height = 65
        Me.txtLog.Location = New Point(10, 5)
        Me.txtLog.Font = New Font("Consolas", 8)
        Me.txtLog.BorderStyle = BorderStyle.FixedSingle
        Me.txtLog.ScrollBars = ScrollBars.Vertical
        pnlBottom.Controls.Add(Me.txtLog)

        Dim btnStart As New Button()
        btnStart.Name = "btnStart"
        btnStart.Text = "START"
        btnStart.Size = New Size(75, 35)
        btnStart.Location = New Point(10, 78)
        btnStart.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        btnStart.BackColor = Color.FromArgb(0, 176, 80)
        btnStart.ForeColor = Color.White
        btnStart.FlatStyle = FlatStyle.Flat
        AddHandler btnStart.Click, AddressOf BtnStart_Click
        pnlBottom.Controls.Add(btnStart)

        Me.btnFinish.Name = "btnFinish"
        Me.btnFinish.Text = "ZAKOŃCZONE"
        Me.btnFinish.Size = New Size(100, 35)
        Me.btnFinish.Location = New Point(90, 78)
        Me.btnFinish.Font = New Font("Segoe UI", 9, FontStyle.Bold)
        Me.btnFinish.BackColor = Color.FromArgb(192, 0, 0)
        Me.btnFinish.ForeColor = Color.White
        Me.btnFinish.FlatStyle = FlatStyle.Flat
        Me.btnFinish.Enabled = False
        AddHandler Me.btnFinish.Click, AddressOf BtnFinish_Click
        pnlBottom.Controls.Add(Me.btnFinish)

        Me.lblStatus.Name = "lblStatus"
        Me.lblStatus.Text = "Gotowy..."
        Me.lblStatus.Location = New Point(10, 118)
        Me.lblStatus.ForeColor = Color.FromArgb(100, 100, 100)
        pnlBottom.Controls.Add(Me.lblStatus)

        CType(Me.picImage, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
    End Sub

    Friend WithEvents picImage As PictureBox
    Friend WithEvents pnlTextFields As Panel
    Friend WithEvents txtLog As TextBox
    Friend WithEvents btnFinish As Button
    Friend WithEvents lblStatus As Label

End Class
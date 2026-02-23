<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Wymagane przez Projektanta formularzy systemu Windows
    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.lblExcel = New System.Windows.Forms.Label()
        Me.txtExcelPath = New System.Windows.Forms.TextBox()
        Me.btnBrowse = New System.Windows.Forms.Button()
        Me.btnLoadExcel = New System.Windows.Forms.Button()
        Me.lblPR = New System.Windows.Forms.Label()
        Me.txtPR = New System.Windows.Forms.TextBox()
        Me.lblSO = New System.Windows.Forms.Label()
        Me.txtSO = New System.Windows.Forms.TextBox()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.btnApply = New System.Windows.Forms.Button()
        Me.btnHelp = New System.Windows.Forms.Button()
        Me.lblTemplateFolder = New System.Windows.Forms.Label()
        Me.txtTemplateFolder = New System.Windows.Forms.TextBox()
        Me.btnBrowseTemplateFolder = New System.Windows.Forms.Button()
        Me.chkASM = New System.Windows.Forms.CheckBox()
        Me.chkDFT = New System.Windows.Forms.CheckBox()
        Me.chkPAR = New System.Windows.Forms.CheckBox()
        Me.chkPSM = New System.Windows.Forms.CheckBox()
        Me.lstTemplates = New System.Windows.Forms.ListBox()
        Me.picClock = New System.Windows.Forms.PictureBox()
        Me.tmrClock = New System.Windows.Forms.Timer(Me.components)
        Me.lblDateTime = New System.Windows.Forms.Label()
        Me.lblAlarm = New System.Windows.Forms.Label()
        Me.txtAlarmTime = New System.Windows.Forms.TextBox()
        Me.btnSetAlarm = New System.Windows.Forms.Button()
        Me.btnDisableAlarm = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        CType(Me.picClock, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'lblExcel
        '
        Me.lblExcel.AutoSize = True
        Me.lblExcel.BackColor = System.Drawing.Color.LightSlateGray
        Me.lblExcel.Font = New System.Drawing.Font("Solid Edge Stencil", 11.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblExcel.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lblExcel.Location = New System.Drawing.Point(12, 15)
        Me.lblExcel.Name = "lblExcel"
        Me.lblExcel.Size = New System.Drawing.Size(71, 19)
        Me.lblExcel.TabIndex = 0
        Me.lblExcel.Text = "Plik Excel:"
        '
        'txtExcelPath
        '
        Me.txtExcelPath.Location = New System.Drawing.Point(100, 12)
        Me.txtExcelPath.Name = "txtExcelPath"
        Me.txtExcelPath.Size = New System.Drawing.Size(350, 25)
        Me.txtExcelPath.TabIndex = 1
        '
        'btnBrowse
        '
        Me.btnBrowse.BackColor = System.Drawing.Color.Yellow
        Me.btnBrowse.Font = New System.Drawing.Font("Microsoft Tai Le", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnBrowse.Location = New System.Drawing.Point(460, 10)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New System.Drawing.Size(100, 23)
        Me.btnBrowse.TabIndex = 2
        Me.btnBrowse.Text = "Wybierz Excel"
        Me.btnBrowse.UseVisualStyleBackColor = False
        '
        'btnLoadExcel
        '
        Me.btnLoadExcel.BackColor = System.Drawing.Color.LimeGreen
        Me.btnLoadExcel.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.btnLoadExcel.Location = New System.Drawing.Point(276, 49)
        Me.btnLoadExcel.Name = "btnLoadExcel"
        Me.btnLoadExcel.Size = New System.Drawing.Size(99, 55)
        Me.btnLoadExcel.TabIndex = 3
        Me.btnLoadExcel.Text = "Wczytaj dane"
        Me.btnLoadExcel.UseVisualStyleBackColor = False
        '
        'lblPR
        '
        Me.lblPR.AutoSize = True
        Me.lblPR.BackColor = System.Drawing.Color.LightSlateGray
        Me.lblPR.Font = New System.Drawing.Font("Solid Edge Stencil", 11.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblPR.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lblPR.Location = New System.Drawing.Point(12, 55)
        Me.lblPR.Name = "lblPR"
        Me.lblPR.Size = New System.Drawing.Size(28, 19)
        Me.lblPR.TabIndex = 4
        Me.lblPR.Text = "PR:"
        '
        'txtPR
        '
        Me.txtPR.Location = New System.Drawing.Point(100, 52)
        Me.txtPR.Name = "txtPR"
        Me.txtPR.Size = New System.Drawing.Size(150, 25)
        Me.txtPR.TabIndex = 5
        '
        'lblSO
        '
        Me.lblSO.AutoSize = True
        Me.lblSO.BackColor = System.Drawing.Color.LightSlateGray
        Me.lblSO.Font = New System.Drawing.Font("Solid Edge Stencil", 11.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblSO.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lblSO.Location = New System.Drawing.Point(12, 85)
        Me.lblSO.Name = "lblSO"
        Me.lblSO.Size = New System.Drawing.Size(28, 19)
        Me.lblSO.TabIndex = 6
        Me.lblSO.Text = "SO:"
        '
        'txtSO
        '
        Me.txtSO.Location = New System.Drawing.Point(100, 82)
        Me.txtSO.Name = "txtSO"
        Me.txtSO.Size = New System.Drawing.Size(150, 25)
        Me.txtSO.TabIndex = 7
        '
        'btnClear
        '
        Me.btnClear.BackColor = System.Drawing.Color.Yellow
        Me.btnClear.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.btnClear.Location = New System.Drawing.Point(520, 55)
        Me.btnClear.Margin = New System.Windows.Forms.Padding(1)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(100, 55)
        Me.btnClear.TabIndex = 8
        Me.btnClear.Text = "Wyczyść"
        Me.btnClear.UseVisualStyleBackColor = False
        '
        'btnApply
        '
        Me.btnApply.BackColor = System.Drawing.Color.LimeGreen
        Me.btnApply.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.btnApply.Location = New System.Drawing.Point(29, 412)
        Me.btnApply.Name = "btnApply"
        Me.btnApply.Size = New System.Drawing.Size(150, 40)
        Me.btnApply.TabIndex = 9
        Me.btnApply.Text = "Zapisz do szablonu"
        Me.btnApply.UseVisualStyleBackColor = False
        '
        'btnHelp
        '
        Me.btnHelp.BackColor = System.Drawing.Color.Yellow
        Me.btnHelp.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.btnHelp.Location = New System.Drawing.Point(199, 412)
        Me.btnHelp.Name = "btnHelp"
        Me.btnHelp.Size = New System.Drawing.Size(100, 40)
        Me.btnHelp.TabIndex = 10
        Me.btnHelp.Text = "Pomoc"
        Me.btnHelp.UseVisualStyleBackColor = False
        '
        'lblTemplateFolder
        '
        Me.lblTemplateFolder.AutoSize = True
        Me.lblTemplateFolder.BackColor = System.Drawing.Color.LightSlateGray
        Me.lblTemplateFolder.Font = New System.Drawing.Font("Solid Edge Stencil", 11.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblTemplateFolder.ForeColor = System.Drawing.SystemColors.WindowText
        Me.lblTemplateFolder.Location = New System.Drawing.Point(12, 130)
        Me.lblTemplateFolder.Name = "lblTemplateFolder"
        Me.lblTemplateFolder.Size = New System.Drawing.Size(124, 19)
        Me.lblTemplateFolder.TabIndex = 11
        Me.lblTemplateFolder.Text = "Folder szablonów:"
        '
        'txtTemplateFolder
        '
        Me.txtTemplateFolder.Location = New System.Drawing.Point(140, 127)
        Me.txtTemplateFolder.Name = "txtTemplateFolder"
        Me.txtTemplateFolder.Size = New System.Drawing.Size(350, 25)
        Me.txtTemplateFolder.TabIndex = 12
        '
        'btnBrowseTemplateFolder
        '
        Me.btnBrowseTemplateFolder.BackColor = System.Drawing.Color.Yellow
        Me.btnBrowseTemplateFolder.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.btnBrowseTemplateFolder.Location = New System.Drawing.Point(500, 125)
        Me.btnBrowseTemplateFolder.Name = "btnBrowseTemplateFolder"
        Me.btnBrowseTemplateFolder.Size = New System.Drawing.Size(120, 23)
        Me.btnBrowseTemplateFolder.TabIndex = 13
        Me.btnBrowseTemplateFolder.Text = "Wybierz folder"
        Me.btnBrowseTemplateFolder.UseVisualStyleBackColor = False
        '
        'chkASM
        '
        Me.chkASM.Appearance = System.Windows.Forms.Appearance.Button
        Me.chkASM.FlatAppearance.BorderSize = 0
        Me.chkASM.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chkASM.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.chkASM.ForeColor = System.Drawing.Color.Yellow
        Me.chkASM.Location = New System.Drawing.Point(221, 285)
        Me.chkASM.Name = "chkASM"
        Me.chkASM.Size = New System.Drawing.Size(80, 79)
        Me.chkASM.TabIndex = 14
        Me.chkASM.Text = "ASM"
        Me.chkASM.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.chkASM.UseVisualStyleBackColor = True
        '
        'chkDFT
        '
        Me.chkDFT.Appearance = System.Windows.Forms.Appearance.Button
        Me.chkDFT.FlatAppearance.BorderSize = 0
        Me.chkDFT.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chkDFT.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.chkDFT.ForeColor = System.Drawing.Color.Yellow
        Me.chkDFT.Location = New System.Drawing.Point(221, 170)
        Me.chkDFT.Name = "chkDFT"
        Me.chkDFT.Size = New System.Drawing.Size(80, 80)
        Me.chkDFT.TabIndex = 15
        Me.chkDFT.Text = "DFT"
        Me.chkDFT.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.chkDFT.UseVisualStyleBackColor = True
        '
        'chkPAR
        '
        Me.chkPAR.Appearance = System.Windows.Forms.Appearance.Button
        Me.chkPAR.FlatAppearance.BorderSize = 0
        Me.chkPAR.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chkPAR.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.chkPAR.ForeColor = System.Drawing.Color.Yellow
        Me.chkPAR.Location = New System.Drawing.Point(329, 170)
        Me.chkPAR.Name = "chkPAR"
        Me.chkPAR.Size = New System.Drawing.Size(80, 80)
        Me.chkPAR.TabIndex = 16
        Me.chkPAR.Text = "PAR"
        Me.chkPAR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.chkPAR.UseVisualStyleBackColor = True
        '
        'chkPSM
        '
        Me.chkPSM.Appearance = System.Windows.Forms.Appearance.Button
        Me.chkPSM.FlatAppearance.BorderSize = 0
        Me.chkPSM.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.chkPSM.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.chkPSM.ForeColor = System.Drawing.Color.Yellow
        Me.chkPSM.Location = New System.Drawing.Point(329, 284)
        Me.chkPSM.Name = "chkPSM"
        Me.chkPSM.Size = New System.Drawing.Size(80, 80)
        Me.chkPSM.TabIndex = 17
        Me.chkPSM.Text = "PSM"
        Me.chkPSM.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.chkPSM.UseVisualStyleBackColor = True
        '
        'lstTemplates
        '
        Me.lstTemplates.FormattingEnabled = True
        Me.lstTemplates.ItemHeight = 19
        Me.lstTemplates.Location = New System.Drawing.Point(69, 192)
        Me.lstTemplates.Name = "lstTemplates"
        Me.lstTemplates.Size = New System.Drawing.Size(126, 194)
        Me.lstTemplates.TabIndex = 18
        '
        'picClock
        '
        Me.picClock.Location = New System.Drawing.Point(449, 192)
        Me.picClock.Name = "picClock"
        Me.picClock.Size = New System.Drawing.Size(150, 150)
        Me.picClock.TabIndex = 19
        Me.picClock.TabStop = False
        '
        'tmrClock
        '
        Me.tmrClock.Enabled = True
        Me.tmrClock.Interval = 1000
        '
        'lblDateTime
        '
        Me.lblDateTime.AutoSize = True
        Me.lblDateTime.BackColor = System.Drawing.Color.Transparent
        Me.lblDateTime.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.lblDateTime.ForeColor = System.Drawing.Color.Yellow
        Me.lblDateTime.Location = New System.Drawing.Point(504, 229)
        Me.lblDateTime.Name = "lblDateTime"
        Me.lblDateTime.Size = New System.Drawing.Size(188, 17)
        Me.lblDateTime.TabIndex = 20
        Me.lblDateTime.Text = "Piątek, 25 kwiecień 2025"
        Me.lblDateTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        '
        'lblAlarm
        '
        Me.lblAlarm.AutoSize = True
        Me.lblAlarm.BackColor = System.Drawing.Color.Transparent
        Me.lblAlarm.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.lblAlarm.ForeColor = System.Drawing.Color.Yellow
        Me.lblAlarm.Location = New System.Drawing.Point(390, 417)
        Me.lblAlarm.Name = "lblAlarm"
        Me.lblAlarm.Size = New System.Drawing.Size(42, 13)
        Me.lblAlarm.TabIndex = 21
        Me.lblAlarm.Text = "Alarm:"
        '
        'txtAlarmTime
        '
        Me.txtAlarmTime.Location = New System.Drawing.Point(390, 432)
        Me.txtAlarmTime.Name = "txtAlarmTime"
        Me.txtAlarmTime.Size = New System.Drawing.Size(60, 25)
        Me.txtAlarmTime.TabIndex = 22
        Me.txtAlarmTime.Text = "15:00"
        '
        'btnSetAlarm
        '
        Me.btnSetAlarm.BackColor = System.Drawing.Color.Yellow
        Me.btnSetAlarm.Font = New System.Drawing.Font("Microsoft Sans Serif", 8.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.btnSetAlarm.Location = New System.Drawing.Point(455, 430)
        Me.btnSetAlarm.Name = "btnSetAlarm"
        Me.btnSetAlarm.Size = New System.Drawing.Size(80, 23)
        Me.btnSetAlarm.TabIndex = 23
        Me.btnSetAlarm.Text = "Ustaw Alarm"
        Me.btnSetAlarm.UseVisualStyleBackColor = False
        '
        'btnDisableAlarm
        '
        Me.btnDisableAlarm.BackColor = System.Drawing.Color.GreenYellow
        Me.btnDisableAlarm.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(238, Byte))
        Me.btnDisableAlarm.ForeColor = System.Drawing.Color.MediumBlue
        Me.btnDisableAlarm.Location = New System.Drawing.Point(541, 373)
        Me.btnDisableAlarm.Name = "btnDisableAlarm"
        Me.btnDisableAlarm.Size = New System.Drawing.Size(80, 80)
        Me.btnDisableAlarm.TabIndex = 24
        Me.btnDisableAlarm.Text = "Wyłącz Alarm"
        Me.btnDisableAlarm.UseVisualStyleBackColor = False
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.BackColor = System.Drawing.Color.LightSlateGray
        Me.Label1.Font = New System.Drawing.Font("Solid Edge Stencil", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Label1.Location = New System.Drawing.Point(240, 253)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(36, 20)
        Me.Label1.TabIndex = 25
        Me.Label1.Text = ".DFT"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.BackColor = System.Drawing.Color.LightSlateGray
        Me.Label2.Font = New System.Drawing.Font("Solid Edge Stencil", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Label2.Location = New System.Drawing.Point(349, 253)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(38, 20)
        Me.Label2.TabIndex = 26
        Me.Label2.Text = ".PAR"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.BackColor = System.Drawing.Color.LightSlateGray
        Me.Label3.Font = New System.Drawing.Font("Solid Edge Stencil", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Label3.Location = New System.Drawing.Point(238, 367)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(41, 20)
        Me.Label3.TabIndex = 27
        Me.Label3.Text = ".ASM"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.BackColor = System.Drawing.Color.LightSlateGray
        Me.Label4.Font = New System.Drawing.Font("Solid Edge Stencil", 12.0!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.ForeColor = System.Drawing.SystemColors.WindowText
        Me.Label4.Location = New System.Drawing.Point(348, 367)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(40, 20)
        Me.Label4.TabIndex = 28
        Me.Label4.Text = ".PSM"
        '
        'Form1
        '
        Me.BackColor = System.Drawing.Color.LightSlateGray
        Me.ClientSize = New System.Drawing.Size(630, 470)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.btnDisableAlarm)
        Me.Controls.Add(Me.btnSetAlarm)
        Me.Controls.Add(Me.txtAlarmTime)
        Me.Controls.Add(Me.lblAlarm)
        Me.Controls.Add(Me.lblDateTime)
        Me.Controls.Add(Me.picClock)
        Me.Controls.Add(Me.lstTemplates)
        Me.Controls.Add(Me.chkPSM)
        Me.Controls.Add(Me.chkPAR)
        Me.Controls.Add(Me.chkDFT)
        Me.Controls.Add(Me.chkASM)
        Me.Controls.Add(Me.btnBrowseTemplateFolder)
        Me.Controls.Add(Me.txtTemplateFolder)
        Me.Controls.Add(Me.lblTemplateFolder)
        Me.Controls.Add(Me.btnHelp)
        Me.Controls.Add(Me.btnApply)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.txtSO)
        Me.Controls.Add(Me.lblSO)
        Me.Controls.Add(Me.txtPR)
        Me.Controls.Add(Me.lblPR)
        Me.Controls.Add(Me.btnLoadExcel)
        Me.Controls.Add(Me.btnBrowse)
        Me.Controls.Add(Me.txtExcelPath)
        Me.Controls.Add(Me.lblExcel)
        Me.Font = New System.Drawing.Font("Solid Edge Stencil", 11.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ForeColor = System.Drawing.SystemColors.InfoText
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.Text = "Pilot Solid Edge – PR/SO i szablony"
        CType(Me.picClock, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblExcel As Label
    Friend WithEvents txtExcelPath As TextBox
    Friend WithEvents btnBrowse As Button
    Friend WithEvents btnLoadExcel As Button
    Friend WithEvents lblPR As Label
    Friend WithEvents txtPR As TextBox
    Friend WithEvents lblSO As Label
    Friend WithEvents txtSO As TextBox
    Friend WithEvents btnClear As Button
    Friend WithEvents btnApply As Button
    Friend WithEvents btnHelp As Button
    Friend WithEvents lblTemplateFolder As Label
    Friend WithEvents txtTemplateFolder As TextBox
    Friend WithEvents btnBrowseTemplateFolder As Button
    Friend WithEvents chkASM As CheckBox
    Friend WithEvents chkDFT As CheckBox
    Friend WithEvents chkPAR As CheckBox
    Friend WithEvents chkPSM As CheckBox
    Friend WithEvents lstTemplates As ListBox
    Friend WithEvents picClock As PictureBox
    Friend WithEvents tmrClock As Timer
    Friend WithEvents lblDateTime As Label
    Friend WithEvents lblAlarm As Label
    Friend WithEvents txtAlarmTime As TextBox
    Friend WithEvents btnSetAlarm As Button
    Friend WithEvents btnDisableAlarm As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
End Class
<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    Private components As System.ComponentModel.IContainer

    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.txtPR = New System.Windows.Forms.TextBox()
        Me.txtSO = New System.Windows.Forms.TextBox()
        Me.btnApply = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.btnHelp = New System.Windows.Forms.Button()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.txtExcelPath = New System.Windows.Forms.TextBox()
        Me.btnBrowse = New System.Windows.Forms.Button()
        Me.btnLoadExcel = New System.Windows.Forms.Button()
        Me.btnClear = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(14, 106)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(22, 13)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "PR"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(14, 132)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(22, 13)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "SO"
        '
        'txtPR
        '
        Me.txtPR.Location = New System.Drawing.Point(126, 99)
        Me.txtPR.Name = "txtPR"
        Me.txtPR.Size = New System.Drawing.Size(126, 20)
        Me.txtPR.TabIndex = 3
        '
        'txtSO
        '
        Me.txtSO.Location = New System.Drawing.Point(126, 125)
        Me.txtSO.Name = "txtSO"
        Me.txtSO.Size = New System.Drawing.Size(126, 20)
        Me.txtSO.TabIndex = 4
        '
        'btnApply
        '
        Me.btnApply.BackColor = System.Drawing.Color.Yellow
        Me.btnApply.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle))
        Me.btnApply.ForeColor = System.Drawing.Color.Red
        Me.btnApply.Location = New System.Drawing.Point(17, 188)
        Me.btnApply.Name = "btnApply"
        Me.btnApply.Size = New System.Drawing.Size(235, 42)
        Me.btnApply.TabIndex = 7
        Me.btnApply.Text = "Zapisz w Solid Edge"
        Me.btnApply.UseVisualStyleBackColor = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold)
        Me.Label4.ForeColor = System.Drawing.SystemColors.MenuHighlight
        Me.Label4.Location = New System.Drawing.Point(20, 9)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(212, 20)
        Me.Label4.TabIndex = 8
        Me.Label4.Text = "TABELA DANYCH *.DFT"
        '
        'btnHelp
        '
        Me.btnHelp.Location = New System.Drawing.Point(233, 236)
        Me.btnHelp.Name = "btnHelp"
        Me.btnHelp.Size = New System.Drawing.Size(19, 23)
        Me.btnHelp.TabIndex = 9
        Me.btnHelp.Text = "?"
        Me.btnHelp.UseVisualStyleBackColor = True
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(14, 44)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(81, 13)
        Me.Label5.TabIndex = 10
        Me.Label5.Text = "Ścieżka Excel:"
        '
        'txtExcelPath
        '
        Me.txtExcelPath.Location = New System.Drawing.Point(126, 37)
        Me.txtExcelPath.Name = "txtExcelPath"
        Me.txtExcelPath.Size = New System.Drawing.Size(126, 20)
        Me.txtExcelPath.TabIndex = 11
        '
        'btnBrowse
        '
        Me.btnBrowse.Location = New System.Drawing.Point(258, 35)
        Me.btnBrowse.Name = "btnBrowse"
        Me.btnBrowse.Size = New System.Drawing.Size(30, 23)
        Me.btnBrowse.TabIndex = 12
        Me.btnBrowse.Text = "..."
        Me.btnBrowse.UseVisualStyleBackColor = True
        '
        'btnLoadExcel
        '
        Me.btnLoadExcel.BackColor = System.Drawing.Color.LightGreen
        Me.btnLoadExcel.Location = New System.Drawing.Point(126, 63)
        Me.btnLoadExcel.Name = "btnLoadExcel"
        Me.btnLoadExcel.Size = New System.Drawing.Size(126, 23)
        Me.btnLoadExcel.TabIndex = 13
        Me.btnLoadExcel.Text = "Wczytaj z Excel"
        Me.btnLoadExcel.UseVisualStyleBackColor = False
        '
        'btnClear
        '
        Me.btnClear.Location = New System.Drawing.Point(17, 151)
        Me.btnClear.Name = "btnClear"
        Me.btnClear.Size = New System.Drawing.Size(75, 23)
        Me.btnClear.TabIndex = 14
        Me.btnClear.Text = "Wyczyść"
        Me.btnClear.UseVisualStyleBackColor = True
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.InfoText
        Me.ClientSize = New System.Drawing.Size(304, 270)
        Me.Controls.Add(Me.btnClear)
        Me.Controls.Add(Me.btnLoadExcel)
        Me.Controls.Add(Me.btnBrowse)
        Me.Controls.Add(Me.txtExcelPath)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.btnHelp)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.btnApply)
        Me.Controls.Add(Me.txtSO)
        Me.Controls.Add(Me.txtPR)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.ForeColor = System.Drawing.Color.IndianRed
        'Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.Name = "Form1"
        Me.Text = "PilotSolidEdgeV2.0"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtPR As TextBox
    Friend WithEvents txtSO As TextBox
    Friend WithEvents btnApply As Button
    Friend WithEvents Label4 As Label
    Friend WithEvents btnHelp As Button
    Friend WithEvents Label5 As Label
    Friend WithEvents txtExcelPath As TextBox
    Friend WithEvents btnBrowse As Button
    Friend WithEvents btnLoadExcel As Button
    Friend WithEvents btnClear As Button

End Class

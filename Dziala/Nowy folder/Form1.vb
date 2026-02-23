Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.IO
Imports System.Media
Imports System.Runtime.InteropServices
Imports System.Text.RegularExpressions
Imports SolidEdgeFramework
Imports Excel = Microsoft.Office.Interop.Excel

Public Class Form1

    ' Stała nazwa arkusza Excela
    Private Const ExcelSheetName As String = "Fab. Shedule"

    ' Tymczasowa zmienna przechowująca ostatnią ścieżkę
    Private LastTemplateFolderPath As String = ""

    ' Zmienna kontrolująca stan działania programu (czy Solid Edge jest aktywny)
    Private IsSolidEdgeRunning As Boolean = False

    ' Zmienna przechowująca ostatnio wybrany typ szablonu
    Private LastSelectedTemplateType As String = "DFT"

    ' ==============================================
    ' Ustawienia alarmu
    ' ==============================================
    Private AlarmTime As DateTime = DateTime.MinValue
    Private AlarmAlreadyTriggered As Boolean = False
    Private IsAlarmEnabled As Boolean = True

    ' ==============================================
    ' IKONY DLA PRZYCISKÓW LED
    ' ==============================================
    Private iconDFT As Image = Nothing
    Private iconPAR As Image = Nothing
    Private iconPSM As Image = Nothing
    Private iconASM As Image = Nothing

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' tło formularza
        Me.BackColor = Color.LightSlateGray

        CheckSolidEdgeStatus()

        ' Załaduj ikony
        Try
            Dim programFolder As String = My.Application.Info.DirectoryPath

            If File.Exists(Path.Combine(programFolder, "icon_dft.png")) Then
                iconDFT = Image.FromFile(Path.Combine(programFolder, "icon_dft.png"))
            End If
            If File.Exists(Path.Combine(programFolder, "icon_asm.png")) Then
                iconASM = Image.FromFile(Path.Combine(programFolder, "icon_asm.png"))
            End If
            If File.Exists(Path.Combine(programFolder, "icon_par.png")) Then
                iconPAR = Image.FromFile(Path.Combine(programFolder, "icon_par.png"))
            End If
            If File.Exists(Path.Combine(programFolder, "icon_psm.png")) Then
                iconPSM = Image.FromFile(Path.Combine(programFolder, "icon_psm.png"))
            End If
        Catch
            ' brak ikon -> przejdzie na tekst
        End Try

        ' Wczytujemy ostatnią ścieżkę z pliku tekstowego (jeśli istnieje)
        Dim settingsFile As String = Path.Combine(My.Application.Info.DirectoryPath, "settings.txt")
        If File.Exists(settingsFile) Then
            LastTemplateFolderPath = File.ReadAllText(settingsFile).Trim()
        End If

        ' Jeśli nie ma zapisanej ścieżki lub jest pusta/nieistniejąca — ustaw domyślną
        If String.IsNullOrWhiteSpace(LastTemplateFolderPath) OrElse Not Directory.Exists(LastTemplateFolderPath) Then
            LastTemplateFolderPath = "C:\Program Files\Siemens\Solid Edge 2025\Template\ISO Metric\"
        End If

        txtTemplateFolder.Text = LastTemplateFolderPath

        ' Domyślnie DFT
        SetTemplateMode("DFT")
        UpdateTemplateTypeLabels()
        WczytajSzablony()

        ' wymuś odrysowanie ikon
        chkASM.Invalidate()
        chkDFT.Invalidate()
        chkPAR.Invalidate()
        chkPSM.Invalidate()
    End Sub

    ' ==========================
    ' EXCEL
    ' ==========================
    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Pliki Excel (*.xlsx;*.xls;*.xlsm)|*.xlsx;*.xls;*.xlsm|Wszystkie pliki (*.*)|*.*"
            ofd.Title = "Wybierz plik Excel"
            ofd.RestoreDirectory = True
            If ofd.ShowDialog() = DialogResult.OK Then
                txtExcelPath.Text = ofd.FileName
            End If
        End Using
    End Sub

    Private Sub btnLoadExcel_Click(sender As Object, e As EventArgs) Handles btnLoadExcel.Click
        Dim path As String = txtExcelPath.Text.Trim()
        If Not File.Exists(path) Then
            MessageBox.Show("Nieprawidłowa ścieżka do pliku Excel.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Me.Cursor = Cursors.WaitCursor
        Dim excelApp As Excel.Application = Nothing
        Dim wb As Excel.Workbook = Nothing
        Dim ws As Excel.Worksheet = Nothing

        Try
            Try
                excelApp = CType(Marshal.GetActiveObject("Excel.Application"), Excel.Application)
            Catch
                excelApp = New Excel.Application()
            End Try

            wb = excelApp.Workbooks.Open(path, ReadOnly:=True)
            ws = GetWorksheetByName(wb, ExcelSheetName)

            If ws Is Nothing Then
                MessageBox.Show($"Nie znaleziono arkusza: {ExcelSheetName}", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            txtPR.Text = GetMostCommonFromMemory(ws, 3, 3, Nothing)
            txtSO.Text = GetMostCommonFromMemory(ws, 2, 3, AddressOf NormalizeSO)

        Catch ex As Exception
            MessageBox.Show("Błąd odczytu Excel: " & ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If wb IsNot Nothing Then wb.Close(False)
            If ws IsNot Nothing Then Marshal.ReleaseComObject(ws)
            If wb IsNot Nothing Then Marshal.ReleaseComObject(wb)
            If excelApp IsNot Nothing Then
                If excelApp.Workbooks.Count = 0 Then excelApp.Quit()
                Marshal.ReleaseComObject(excelApp)
            End If
            ws = Nothing : wb = Nothing : excelApp = Nothing
            GC.Collect()
            GC.WaitForPendingFinalizers()
            Me.Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtPR.Clear()
        txtSO.Clear()
    End Sub

    Private Function GetWorksheetByName(wb As Excel.Workbook, name As String) As Excel.Worksheet
        For Each s As Object In wb.Sheets
            Dim sheet As Excel.Worksheet = TryCast(s, Excel.Worksheet)
            If sheet IsNot Nothing AndAlso sheet.Name.Equals(name, StringComparison.OrdinalIgnoreCase) Then Return sheet
            If sheet IsNot Nothing Then Marshal.ReleaseComObject(sheet)
        Next
        Return Nothing
    End Function

    Private Function NormalizeSO(raw As String) As String
        Dim m As Match = Regex.Match(raw, "SO\s*-\s*(\d+)", RegexOptions.IgnoreCase)
        If m.Success Then Return m.Groups(1).Value
        Return ""
    End Function

    Private Function GetMostCommonFromMemory(ws As Excel.Worksheet, col As Integer, startRow As Integer, normalizer As Func(Of String, String)) As String
        Dim dict As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)

        Dim usedRange As Excel.Range = ws.UsedRange
        Dim rowCount As Integer = usedRange.Rows.Count
        Dim colRange As Excel.Range = ws.Range(ws.Cells(1, col), ws.Cells(rowCount, col))

        Dim values As Object = colRange.Value2
        Marshal.ReleaseComObject(colRange)
        Marshal.ReleaseComObject(usedRange)

        If values Is Nothing Then Return ""

        Dim arr(,) As Object = TryCast(values, Object(,))
        If arr Is Nothing Then
            Dim s = values.ToString().Trim()
            If normalizer IsNot Nothing Then s = normalizer(s)
            Return s
        End If

        For r As Integer = startRow To arr.GetLength(0)
            Dim val As Object = arr(r, 1)
            If val Is Nothing Then Continue For
            Dim s As String = val.ToString().Trim()
            If s = "" Then Continue For
            If normalizer IsNot Nothing Then s = normalizer(s)
            If s = "" Then Continue For

            If dict.ContainsKey(s) Then
                dict(s) += 1
            Else
                dict.Add(s, 1)
            End If
        Next

        If dict.Count = 0 Then Return ""
        Return dict.OrderByDescending(Function(x) x.Value).First().Key
    End Function

    ' ==========================
    ' FOLDER SZABLONÓW
    ' ==========================
    Private Sub btnBrowseTemplateFolder_Click(sender As Object, e As EventArgs) Handles btnBrowseTemplateFolder.Click
        Using fbd As New FolderBrowserDialog()
            fbd.Description = "Wybierz folder szablonów Solid Edge"
            If Directory.Exists(txtTemplateFolder.Text) Then
                fbd.SelectedPath = txtTemplateFolder.Text
            End If

            If fbd.ShowDialog() = DialogResult.OK Then
                txtTemplateFolder.Text = fbd.SelectedPath
                LastTemplateFolderPath = fbd.SelectedPath

                Dim settingsFile As String = Path.Combine(My.Application.Info.DirectoryPath, "settings.txt")
                File.WriteAllText(settingsFile, LastTemplateFolderPath)

                WczytajSzablony()
            End If
        End Using
    End Sub

    Private Sub txtTemplateFolder_TextChanged(sender As Object, e As EventArgs) Handles txtTemplateFolder.TextChanged
        WczytajSzablony()
    End Sub

    Private Sub WczytajSzablony()
        lstTemplates.Items.Clear()
        Dim folder As String = txtTemplateFolder.Text.Trim()
        If folder = "" OrElse Not Directory.Exists(folder) Then Exit Sub

        Dim extensions As New List(Of String)()
        If chkASM.Checked Then extensions.Add("*.asm")
        If chkDFT.Checked Then extensions.Add("*.dft")
        If chkPAR.Checked Then extensions.Add("*.par")
        If chkPSM.Checked Then extensions.Add("*.psm")

        For Each ext In extensions
            Dim files() As String = Directory.GetFiles(folder, ext)
            For Each file In files
                lstTemplates.Items.Add(Path.GetFileName(file))
            Next
        Next
    End Sub

    ' ==========================
    ' ZAPIS DO SZABLONU
    ' ==========================
    Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click
        NadpiszSzablon(txtPR.Text.Trim(), txtSO.Text.Trim(), showMessages:=True)
    End Sub

    Private Sub NadpiszSzablon(prValue As String, soValue As String, showMessages As Boolean)
        Dim folder As String = txtTemplateFolder.Text.Trim()
        If Not Directory.Exists(folder) OrElse lstTemplates.SelectedItem Is Nothing Then
            If showMessages Then MessageBox.Show("Wybierz poprawny folder i plik szablonu z listy.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Exit Sub
        End If

        Dim templateFullPath As String = Path.Combine(folder, CStr(lstTemplates.SelectedItem))
        If Not File.Exists(templateFullPath) Then
            If showMessages Then MessageBox.Show("Wybrany plik szablonu nie istnieje.", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim seApp As SolidEdgeFramework.Application = Nothing
        Dim doc As SolidEdgeFramework.SolidEdgeDocument = Nothing

        Try
            Me.Cursor = Cursors.WaitCursor
            Try
                seApp = CType(Marshal.GetActiveObject("SolidEdge.Application"), SolidEdgeFramework.Application)
            Catch
                If showMessages Then MessageBox.Show("Uruchom program Solid Edge przed zapisem.", "Brak Solid Edge", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End Try

            doc = CType(seApp.Documents.Open(templateFullPath), SolidEdgeFramework.SolidEdgeDocument)
            Dim propSets As PropertySets = CType(doc.Properties, PropertySets)
            Dim customProps As Properties = CType(propSets.Item("Custom"), Properties)

            SetCustomProperty(customProps, "PR_Info", prValue)
            SetCustomProperty(customProps, "SO_Info", soValue)

            doc.Save()
            If showMessages Then MessageBox.Show("Szablon został poprawnie zaktualizowany.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As UnauthorizedAccessException
            If showMessages Then MessageBox.Show("Odmowa dostępu. Uruchom program jako Administrator, aby nadpisać pliki w folderze Program Files.", "Brak uprawnień", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Catch ex As Exception
            If showMessages Then MessageBox.Show("Solid Edge błąd: " & ex.Message, "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If doc IsNot Nothing Then
                doc.Close()
                Marshal.ReleaseComObject(doc)
            End If
            Me.Cursor = Cursors.Default
        End Try
    End Sub

    Private Sub SetCustomProperty(props As Properties, name As String, value As String)
        For Each p As SolidEdgeFramework.Property In props
            If p.Name.Equals(name, StringComparison.OrdinalIgnoreCase) Then
                p.Value = value
                Marshal.ReleaseComObject(p)
                Return
            End If
            Marshal.ReleaseComObject(p)
        Next
        props.Add(name, value)
    End Sub

    Private Sub btnHelp_Click(sender As Object, e As EventArgs) Handles btnHelp.Click
        MessageBox.Show(
            "Excel: arkusz '" & ExcelSheetName & "'" & vbCrLf &
            "PR: kolumna C od wiersza 3" & vbCrLf &
            "SO: kolumna B (SO-12345 → 12345)" & vbCrLf & vbCrLf &
            "Szablon: Wybierz folder, określ rozszerzenie i kliknij plik na liście." & vbCrLf &
            "Uwaga: Wymagane może być uruchomienie tej aplikacji jako Administrator, " &
            "aby edytować pliki w folderze Program Files.",
            "Pomoc",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)
    End Sub

    ' ============================================================
    '  PRZYCISKI Z IKONAMI (bez ramek) - tylko rysowanie ikony/tekstu
    ' ============================================================
    Private Sub CustomRoundButtons_Paint(sender As Object, e As PaintEventArgs) Handles chkASM.Paint, chkDFT.Paint, chkPAR.Paint, chkPSM.Paint
        Dim chk As CheckBox = DirectCast(sender, CheckBox)
        Dim g As Graphics = e.Graphics

        g.Clear(Me.BackColor)
        g.SmoothingMode = SmoothingMode.AntiAlias
        g.InterpolationMode = InterpolationMode.HighQualityBicubic

        Dim btnText As String = chk.Name.Replace("chk", "")
        Dim iconToDraw As Image = Nothing

        Select Case btnText
            Case "DFT" : iconToDraw = iconDFT
            Case "ASM" : iconToDraw = iconASM
            Case "PAR" : iconToDraw = iconPAR
            Case "PSM" : iconToDraw = iconPSM
        End Select

        If iconToDraw IsNot Nothing Then
            Dim iconWidth As Integer = 80
            Dim iconHeight As Integer = 80

            Dim iconX As Integer = CInt((chk.Width \ 2) - (iconWidth \ 2))
            Dim iconY As Integer = CInt((chk.Height \ 2) - (iconHeight \ 2))

            g.DrawImage(iconToDraw, New Rectangle(iconX, iconY, iconWidth, iconHeight))
        Else
            Dim rect As New Rectangle(2, 2, chk.Width - 5, chk.Height - 5)
            TextRenderer.DrawText(g, btnText, Me.Font, rect, Color.Yellow,
                                  TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter)
        End If
    End Sub

    ' ✅ Jedna wspólna obsługa: RadioButton + odświeżanie listy + podświetlenie labeli
    Private Sub TemplateType_CheckedChanged(sender As Object, e As EventArgs) Handles chkASM.CheckedChanged, chkDFT.CheckedChanged, chkPAR.CheckedChanged, chkPSM.CheckedChanged
        Dim chk As CheckBox = DirectCast(sender, CheckBox)

        If Not chk.Checked Then Exit Sub

        Select Case chk.Name
            Case "chkDFT" : SetTemplateMode("DFT")
            Case "chkASM" : SetTemplateMode("ASM")
            Case "chkPAR" : SetTemplateMode("PAR")
            Case "chkPSM" : SetTemplateMode("PSM")
        End Select

        WczytajSzablony()
        UpdateTemplateTypeLabels()

        ' odrysuj ikony
        chkASM.Invalidate()
        chkDFT.Invalidate()
        chkPAR.Invalidate()
        chkPSM.Invalidate()
    End Sub

    Private Sub SetTemplateMode(mode As String)
        LastSelectedTemplateType = mode

        RemoveHandler chkASM.CheckedChanged, AddressOf TemplateType_CheckedChanged
        RemoveHandler chkDFT.CheckedChanged, AddressOf TemplateType_CheckedChanged
        RemoveHandler chkPAR.CheckedChanged, AddressOf TemplateType_CheckedChanged
        RemoveHandler chkPSM.CheckedChanged, AddressOf TemplateType_CheckedChanged

        chkASM.Checked = (mode = "ASM")
        chkDFT.Checked = (mode = "DFT")
        chkPAR.Checked = (mode = "PAR")
        chkPSM.Checked = (mode = "PSM")

        AddHandler chkASM.CheckedChanged, AddressOf TemplateType_CheckedChanged
        AddHandler chkDFT.CheckedChanged, AddressOf TemplateType_CheckedChanged
        AddHandler chkPAR.CheckedChanged, AddressOf TemplateType_CheckedChanged
        AddHandler chkPSM.CheckedChanged, AddressOf TemplateType_CheckedChanged
    End Sub

    ' ✅ PODŚWIETLANIE TEKSTU POD IKONĄ (Label1..Label4)
    Private Sub UpdateTemplateTypeLabels()
        Dim activeColor As Color = Color.Red
        Dim inactiveColor As Color = Color.Yellow

        ' Mapowanie na Twoje podpisy pod ikonami:
        ' Label1 = .DFT, Label2 = .PAR, Label3 = .ASM, Label4 = .PSM
        Label1.ForeColor = If(chkDFT.Checked, activeColor, inactiveColor)
        Label2.ForeColor = If(chkPAR.Checked, activeColor, inactiveColor)
        Label3.ForeColor = If(chkASM.Checked, activeColor, inactiveColor)
        Label4.ForeColor = If(chkPSM.Checked, activeColor, inactiveColor)

        Label1.Font = New Font(Label1.Font, If(chkDFT.Checked, FontStyle.Bold, FontStyle.Regular))
        Label2.Font = New Font(Label2.Font, If(chkPAR.Checked, FontStyle.Bold, FontStyle.Regular))
        Label3.Font = New Font(Label3.Font, If(chkASM.Checked, FontStyle.Bold, FontStyle.Regular))
        Label4.Font = New Font(Label4.Font, If(chkPSM.Checked, FontStyle.Bold, FontStyle.Regular))
    End Sub

    ' ============================================================
    '  ZEGAR + ALARM
    ' ============================================================
    Private Sub tmrClock_Tick(sender As Object, e As EventArgs) Handles tmrClock.Tick
        picClock.Invalidate()
        UpdateDateTimeLabel()

        Dim now As DateTime = DateTime.Now

        If IsAlarmEnabled AndAlso AlarmTime <> DateTime.MinValue Then
            If now.Hour = AlarmTime.Hour AndAlso now.Minute = AlarmTime.Minute Then
                If AlarmAlreadyTriggered = False Then
                    AlarmAlreadyTriggered = True

                    Try
                        Dim defaultSoundPath As String = "C:\Windows\Media\Windows Notify System Generic.wav"
                        If File.Exists(defaultSoundPath) Then
                            Dim player As New SoundPlayer(defaultSoundPath)
                            player.Play()
                        End If
                    Catch
                    End Try

                    MessageBox.Show("ALARM! Nadszedł ustawiony czas.", "ALARM", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                End If
            Else
                AlarmAlreadyTriggered = False
            End If
        End If
    End Sub

    Private Sub picClock_Paint(sender As Object, e As PaintEventArgs) Handles picClock.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim cx As Single = CSng(picClock.Width / 2)
        Dim cy As Single = CSng(picClock.Height / 2)
        Dim radius As Single = Math.Min(cx, cy) - 5

        g.FillEllipse(Brushes.DimGray, cx - radius, cy - radius, radius * 2, radius * 2)
        g.DrawEllipse(Pens.LightGray, cx - radius, cy - radius, radius * 2, radius * 2)

        For i As Integer = 0 To 59
            Dim angle As Double = i * 6 * Math.PI / 180
            Dim innerR As Double
            Dim penWidth As Single

            If i Mod 5 = 0 Then
                innerR = radius * 0.8
                penWidth = 4
            Else
                innerR = radius * 0.9
                penWidth = 1
            End If

            Dim p1x As Single = CSng(cx + radius * Math.Sin(angle))
            Dim p1y As Single = CSng(cy - radius * Math.Cos(angle))
            Dim p2x As Single = CSng(cx + innerR * Math.Sin(angle))
            Dim p2y As Single = CSng(cy - innerR * Math.Cos(angle))

            Using p As New Pen(Color.LightGray, penWidth)
                g.DrawLine(p, p1x, p1y, p2x, p2y)
            End Using
        Next

        Dim now As DateTime = DateTime.Now
        Dim secAngle As Double = now.Second * 6 * Math.PI / 180
        Dim minAngle As Double = (now.Minute + now.Second / 60.0) * 6 * Math.PI / 180
        Dim hrAngle As Double = (now.Hour Mod 12 + now.Minute / 60.0) * 30 * Math.PI / 180

        Dim drawHand = Sub(a As Double, r As Double, p As Pen)
                           Dim ex As Single = CSng(cx + r * Math.Sin(a))
                           Dim ey As Single = CSng(cy - r * Math.Cos(a))
                           g.DrawLine(p, cx, cy, ex, ey)
                       End Sub

        Using hp As New Pen(Color.LightGray, 5)
            hp.EndCap = LineCap.Round
            drawHand(hrAngle, radius * 0.5, hp)
        End Using

        Using mp As New Pen(Color.LightGray, 3)
            mp.EndCap = LineCap.Round
            drawHand(minAngle, radius * 0.75, mp)
        End Using

        Using sp As New Pen(Color.Red, 2)
            drawHand(secAngle, radius * 0.85, sp)
        End Using

        g.FillEllipse(Brushes.Red, cx - 4, cy - 4, 8, 8)
    End Sub

    ' ============================================================
    '  DATA I GODZINA
    ' ============================================================
    Private Sub UpdateDateTimeLabel()
        Dim now As DateTime = DateTime.Now
        Dim dayOfWeekShort As String = now.ToString("ddd", Globalization.CultureInfo.CreateSpecificCulture("pl-PL")).ToUpper()
        Dim dayOfMonth As String = now.Day.ToString()

        Dim fullDate As String = $"{dayOfMonth} {dayOfWeekShort}"
        Dim textColor As Color = If(IsSolidEdgeRunning, Color.Yellow, Color.Red)

        lblDateTime.Text = fullDate
        lblDateTime.ForeColor = textColor
        lblDateTime.Font = New Font(lblDateTime.Font, FontStyle.Bold)
    End Sub

    Private Sub CheckSolidEdgeStatus()
        Try
            Dim seApp As SolidEdgeFramework.Application = CType(Marshal.GetActiveObject("SolidEdge.Application"), SolidEdgeFramework.Application)
            IsSolidEdgeRunning = True
        Catch
            IsSolidEdgeRunning = False
        End Try
        UpdateDateTimeLabel()
    End Sub

    ' ============================================================
    '  EFEKT NAJECHANIA NA PRZYCISKI (buttony)
    ' ============================================================
    Private Sub Button_MouseEnter(sender As Object, e As EventArgs) Handles btnBrowse.MouseEnter, btnLoadExcel.MouseEnter, btnClear.MouseEnter, btnApply.MouseEnter, btnHelp.MouseEnter, btnBrowseTemplateFolder.MouseEnter, btnSetAlarm.MouseEnter, btnDisableAlarm.MouseEnter
        Dim btn As Button = DirectCast(sender, Button)
        btn.FlatAppearance.BorderSize = 2
        btn.FlatAppearance.BorderColor = Color.Red
    End Sub

    Private Sub Button_MouseLeave(sender As Object, e As EventArgs) Handles btnBrowse.MouseLeave, btnLoadExcel.MouseLeave, btnClear.MouseLeave, btnApply.MouseLeave, btnHelp.MouseLeave, btnBrowseTemplateFolder.MouseLeave, btnSetAlarm.MouseLeave, btnDisableAlarm.MouseLeave
        Dim btn As Button = DirectCast(sender, Button)
        btn.FlatAppearance.BorderSize = 0
    End Sub

    ' ============================================================
    '  ALARM
    ' ============================================================
    Private Sub btnSetAlarm_Click(sender As Object, e As EventArgs) Handles btnSetAlarm.Click
        Try
            Dim timeParts As String() = txtAlarmTime.Text.Split(":"c)
            If timeParts.Length = 2 Then
                Dim hour As Integer = CInt(timeParts(0))
                Dim minute As Integer = CInt(timeParts(1))
                AlarmTime = New DateTime(DateTime.Now.Year, DateTime.Now.Month, DateTime.Now.Day, hour, minute, 0)

                AlarmAlreadyTriggered = False
                IsAlarmEnabled = True

                MessageBox.Show($"Alarm ustawiony na {AlarmTime:HH:mm}.", "Sukces", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Nieprawidłowy format godziny. Użyj formatu HH:mm (np. 15:00).", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If
        Catch
            MessageBox.Show("Nieprawidłowa godzina. Użyj formatu HH:mm (np. 15:00).", "Błąd", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnDisableAlarm_Click(sender As Object, e As EventArgs) Handles btnDisableAlarm.Click
        IsAlarmEnabled = False
        AlarmAlreadyTriggered = False
        MessageBox.Show("Alarm został wyłączony.", "Informacja", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub

    Private Sub Form1_FormClosing(sender As Object, e As FormClosingEventArgs) Handles Me.FormClosing
        ' Zapisz ostatnią ścieżkę przed zamknięciem
        If Directory.Exists(txtTemplateFolder.Text) Then
            LastTemplateFolderPath = txtTemplateFolder.Text
            Dim settingsFile As String = Path.Combine(My.Application.Info.DirectoryPath, "settings.txt")
            File.WriteAllText(settingsFile, LastTemplateFolderPath)
        End If

        ' Nie czyścimy szablonu przy zamykaniu (żeby nie nadpisywać PR/SO pustymi).
    End Sub

End Class
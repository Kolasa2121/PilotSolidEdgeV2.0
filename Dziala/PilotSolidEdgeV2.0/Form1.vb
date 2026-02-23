Option Strict On
Option Explicit On

Imports System.IO
Imports System.Runtime.InteropServices
Imports System.Text.RegularExpressions
Imports SolidEdgeFramework
Imports Excel = Microsoft.Office.Interop.Excel

Public Class Form1

    Private Const RefreshViewsCommandId As Integer = 57814
    Private Const ExcelSheetName As String = "Fab. Shedule"

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' opcjonalnie:
        ' txtExcelPath.Text = "C:\Dane\plik.xlsx"
    End Sub

    ' ---------------------------
    ' UI
    ' ---------------------------
    Private Sub btnBrowse_Click(sender As Object, e As EventArgs) Handles btnBrowse.Click
        Using ofd As New OpenFileDialog()
            ofd.Filter = "Pliki Excel (*.xlsx;*.xls)|*.xlsx;*.xls|Wszystkie pliki (*.*)|*.*"
            ofd.Title = "Wybierz plik Excel"
            If ofd.ShowDialog() = DialogResult.OK Then
                txtExcelPath.Text = ofd.FileName
            End If
        End Using
    End Sub

    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click
        txtPR.Clear()
        txtSO.Clear()
    End Sub

    ' ---------------------------
    ' Excel
    ' ---------------------------
    Private Sub btnLoadExcel_Click(sender As Object, e As EventArgs) Handles btnLoadExcel.Click

        Dim path As String = txtExcelPath.Text.Trim()

        If path = "" OrElse Not File.Exists(path) Then
            MessageBox.Show("Nieprawidłowa ścieżka do pliku Excel.", "Błąd",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
            Exit Sub
        End If

        Dim excelApp As Excel.Application = Nothing
        Dim wb As Excel.Workbook = Nothing
        Dim ws As Excel.Worksheet = Nothing
        Dim excelWasRunning As Boolean = False

        Try
            Try
                excelApp = CType(Marshal.GetActiveObject("Excel.Application"), Excel.Application)
                excelWasRunning = True
            Catch
                excelApp = New Excel.Application()
            End Try

            wb = excelApp.Workbooks.Open(path, ReadOnly:=True)
            ws = GetWorksheetByName(wb, ExcelSheetName)

            If ws Is Nothing Then
                MessageBox.Show($"Nie znaleziono arkusza: {ExcelSheetName}", "Błąd",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            txtPR.Text = GetMostCommonFromColumn(ws, 3, 3, Nothing)
            txtSO.Text = GetMostCommonFromColumn(ws, 2, 3, AddressOf NormalizeSO)

        Catch ex As Exception
            MessageBox.Show("Błąd Excel: " & ex.Message, "Błąd",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If wb IsNot Nothing Then wb.Close(False)
            If excelApp IsNot Nothing AndAlso Not excelWasRunning Then excelApp.Quit()

            If ws IsNot Nothing Then Marshal.ReleaseComObject(ws)
            If wb IsNot Nothing Then Marshal.ReleaseComObject(wb)
            If excelApp IsNot Nothing Then Marshal.ReleaseComObject(excelApp)

            ws = Nothing : wb = Nothing : excelApp = Nothing
            GC.Collect()
            GC.WaitForPendingFinalizers()
        End Try
    End Sub

    Private Function GetWorksheetByName(wb As Excel.Workbook, name As String) As Excel.Worksheet
        For Each s As Object In wb.Sheets
            Dim ws As Excel.Worksheet = TryCast(s, Excel.Worksheet)
            If ws IsNot Nothing AndAlso ws.Name.Equals(name, StringComparison.OrdinalIgnoreCase) Then
                Return ws
            End If
            If ws IsNot Nothing Then Marshal.ReleaseComObject(ws)
        Next
        Return Nothing
    End Function

    Private Function NormalizeSO(raw As String) As String
        Dim m As Match = Regex.Match(raw, "SO\s*-\s*(\d+)", RegexOptions.IgnoreCase)
        If m.Success Then Return m.Groups(1).Value
        Return ""
    End Function

    Private Function GetMostCommonFromColumn(
        ws As Excel.Worksheet,
        col As Integer,
        startRow As Integer,
        normalizer As Func(Of String, String)) As String

        Dim dict As New Dictionary(Of String, Integer)(StringComparer.OrdinalIgnoreCase)
        Dim r As Integer = startRow

        While True
            Dim cell As Excel.Range = CType(ws.Cells(r, col), Excel.Range)
            Dim val As Object = cell.Value2
            Marshal.ReleaseComObject(cell)

            If val Is Nothing Then Exit While

            Dim s As String = val.ToString().Trim()
            If s = "" Then Exit While

            If normalizer IsNot Nothing Then s = normalizer(s)
            If s = "" Then
                r += 1
                Continue While
            End If

            If dict.ContainsKey(s) Then dict(s) += 1 Else dict.Add(s, 1)
            r += 1
        End While

        If dict.Count = 0 Then Return ""

        Return dict.OrderByDescending(Function(x) x.Value).First().Key
    End Function

    ' ---------------------------
    ' Solid Edge
    ' ---------------------------
    Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles btnApply.Click
        ZapiszDoSolidEdge()
    End Sub

    Private Sub ZapiszDoSolidEdge()

        Dim seApp As SolidEdgeFramework.Application = Nothing

        Try
            seApp = CType(Marshal.GetActiveObject("SolidEdge.Application"),
                          SolidEdgeFramework.Application)

            Dim doc As SolidEdgeFramework.SolidEdgeDocument =
                TryCast(seApp.ActiveDocument, SolidEdgeFramework.SolidEdgeDocument)

            If doc Is Nothing OrElse
               doc.Type <> DocumentTypeConstants.igDraftDocument Then

                MessageBox.Show("Otwórz rysunek *.dft w Solid Edge.", "Błąd",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Dim propSets As PropertySets = CType(doc.Properties, PropertySets)
            Dim customProps As Properties = CType(propSets.Item("Custom"), Properties)

            SetCustomProperty(customProps, "PR_Info", txtPR.Text.Trim())
            SetCustomProperty(customProps, "SO_Info", txtSO.Text.Trim())

            seApp.StartCommand(CType(RefreshViewsCommandId,
                                     SolidEdgeFramework.SolidEdgeCommandConstants))

            MessageBox.Show("Zapisano dane do Solid Edge.", "OK",
                            MessageBoxButtons.OK, MessageBoxIcon.Information)

        Catch ex As Exception
            MessageBox.Show("Solid Edge błąd: " & ex.Message, "Błąd",
                            MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            If seApp IsNot Nothing Then Marshal.ReleaseComObject(seApp)
        End Try
    End Sub

    Private Sub SetCustomProperty(props As Properties, name As String, value As String)
        For Each p As SolidEdgeFramework.[Property] In props
            If p.Name.Equals(name, StringComparison.OrdinalIgnoreCase) Then
                p.Value = value
                Return
            End If
        Next
        props.Add(name, value)
    End Sub

    ' ---------------------------
    ' Help
    ' ---------------------------
    Private Sub btnHelp_Click(sender As Object, e As EventArgs) Handles btnHelp.Click
        MessageBox.Show(
            "Excel: arkusz '" & ExcelSheetName & "'" & vbCrLf &
            "PR: kolumna C od wiersza 3" & vbCrLf &
            "SO: kolumna B (SO-12345 → 12345)" & vbCrLf & vbCrLf &
            "Solid Edge: Custom Properties PR_Info, SO_Info",
            "Pomoc",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information)
    End Sub

End Class

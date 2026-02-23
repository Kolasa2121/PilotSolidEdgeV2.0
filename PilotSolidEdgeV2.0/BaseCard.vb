'===============================================
' KLASA BAZOWA DLA WSZYSTKICH KART
' Zawiera wspólną logikę dla Card1-Card10
'===============================================

Imports System.IO

Public MustInherit Class BaseCard

    '===============================================
    ' ZMIENNE CHRONIONE - Dostępne dla klas dziedziczących
    '===============================================
    Protected textFields As Dictionary(Of String, TextBox) = New Dictionary(Of String, TextBox)()
    Protected variables As Dictionary(Of String, String) = New Dictionary(Of String, String)()
    Protected variablesList As New List(Of String)()
    Protected cardNumber As Integer
    Protected cardName As String

    '===============================================
    ' KONSTRUKTOR
    '===============================================
    Public Sub New(cardNum As Integer, cardNam As String)
        cardNumber = cardNum
        cardName = cardNam
    End Sub

    '===============================================
    ' ŁADOWANIE KARTY W PANEL
    '===============================================
    Public Overridable Sub LoadIntoPanel(pnlTextFields As Panel, picImage As PictureBox)
        Try
            ' Wczytaj obraz
            LoadImage(picImage)

            ' Wyczyść stary content
            pnlTextFields.Controls.Clear()
            textFields.Clear()

            ' Stwórz pola tekstowe
            CreateTextFields(pnlTextFields)

            ' Inicjalizuj zmienne
            InitializeVariables()

            MainWindow.Instance.LogMessage($"Karta {cardNumber} ({cardName}) załadowana pomyślnie")
        Catch ex As Exception
            MainWindow.Instance.LogMessage($"BŁĄD przy ładowaniu karty {cardNumber}: {ex.Message}")
        End Try
    End Sub

    '===============================================
    ' WCZYTANIE OBRAZU - Dopasowanie do okna
    '===============================================
    Protected Sub LoadImage(picImage As PictureBox)
        Try
            ' Ścieżka do obrazu (relatywna do exe)
            Dim imagePath As String = Path.Combine(
                AppDomain.CurrentDomain.BaseDirectory,
                "rysunki", "omega.jpg"
            )

            If File.Exists(imagePath) Then
                If picImage.Image IsNot Nothing Then
                    picImage.Image.Dispose()
                End If
                picImage.Image = Image.FromFile(imagePath)
                MainWindow.Instance.LogMessage($"Obraz załadowany: omega.jpg dla karty {cardNumber}")
            Else
                MainWindow.Instance.LogMessage($"BŁĄD: Nie znaleziono obrazu: {imagePath}")
            End If

        Catch ex As Exception
            MainWindow.Instance.LogMessage($"BŁĄD wczytywania obrazu: {ex.Message}")
        End Try
    End Sub

    '===============================================
    ' TWORZENIE PÓL TEKSTOWYCH - System KARTA_POLE
    '===============================================
    Protected Overridable Sub CreateTextFields(pnlTextFields As Panel)
        Dim yPos As Integer = 5
        Dim xPos As Integer = 5
        Dim fieldWidth As Integer = pnlTextFields.Width - 20
        Dim fieldHeight As Integer = 25
        Dim labelHeight As Integer = 15
        Dim spacing As Integer = 5

        For i As Integer = 0 To variablesList.Count - 1
            Dim varName As String = variablesList(i)

            ' ===== LABEL (nazwa zmiennej) =====
            Dim lbl As New Label()
            lbl.Text = varName
            lbl.Location = New Point(xPos, yPos)
            lbl.Size = New Size(fieldWidth, labelHeight)
            lbl.Font = New Font("Segoe UI", 8, FontStyle.Bold)
            lbl.ForeColor = Color.FromArgb(0, 120, 215)
            pnlTextFields.Controls.Add(lbl)

            yPos += labelHeight + 2

            ' ===== TEXTBOX =====
            Dim txt As New TextBox()
            txt.Name = "txt" & varName
            txt.Location = New Point(xPos, yPos)
            txt.Size = New Size(fieldWidth, fieldHeight)
            txt.Font = New Font("Segoe UI", 9)
            txt.BorderStyle = BorderStyle.FixedSingle
            txt.Tag = varName
            AddHandler txt.TextChanged, AddressOf TextField_Changed
            pnlTextFields.Controls.Add(txt)

            textFields(varName) = txt

            yPos += fieldHeight + spacing
        Next
    End Sub

    '===============================================
    ' OBSŁUGA ZMIANY TEKSTU - Synchronizacja zmiennych
    '===============================================
    Protected Sub TextField_Changed(sender As Object, e As EventArgs)
        Dim txt As TextBox = CType(sender, TextBox)
        Dim varName As String = CStr(txt.Tag)
        Dim varValue As String = txt.Text

        ' Zapisz zmianę do słownika
        If variables.ContainsKey(varName) Then
            variables(varName) = varValue
        Else
            variables.Add(varName, varValue)
        End If

        ' TODO: Tutaj później będzie automatyczny export do Excela
    End Sub

    '===============================================
    ' INICJALIZACJA ZMIENNYCH
    '===============================================
    Protected Sub InitializeVariables()
        For Each varName In variablesList
            If Not variables.ContainsKey(varName) Then
                variables.Add(varName, "")
            End If
        Next
    End Sub

    '===============================================
    ' PUBLICZNE METODY - GET/SET
    '===============================================
    Public Function GetVariable(varName As String) As String
        If variables.ContainsKey(varName) Then
            Return variables(varName)
        End If
        Return ""
    End Function

    Public Sub SetVariable(varName As String, value As String)
        If textFields.ContainsKey(varName) Then
            textFields(varName).Text = value
            If variables.ContainsKey(varName) Then
                variables(varName) = value
            Else
                variables.Add(varName, value)
            End If
        End If
    End Sub

    Public Function GetAllVariables() As Dictionary(Of String, String)
        Return variables
    End Function

    Public Function GetCardNumber() As Integer
        Return cardNumber
    End Function

    Public Function GetCardName() As String
        Return cardName
    End Function

End Class
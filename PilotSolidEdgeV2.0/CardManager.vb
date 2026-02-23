'===============================================
' MENEDŻER KART
' Zarządza ładowaniem i przełączaniem między kartami
'===============================================

Public Class CardManager

    '===============================================
    ' ZMIENNE - Słownik wszystkich kart
    '===============================================
    Private cards As Dictionary(Of Integer, BaseCard) = New Dictionary(Of Integer, BaseCard)()
    Private currentCard As BaseCard = Nothing

    '===============================================
    ' KONSTRUKTOR - INICJALIZACJA WSZYSTKICH KART
    '===============================================
    Public Sub New()
        ' Rejestruj wszystkie karty (1-10)
        RegisterCard(1, New Card1())
        RegisterCard(2, New Card2())
        RegisterCard(3, New Card3())
        RegisterCard(4, New Card4())
        RegisterCard(5, New Card5())
        RegisterCard(6, New Card6())
        RegisterCard(7, New Card7())
        RegisterCard(8, New Card8())
        RegisterCard(9, New Card9())
        RegisterCard(10, New Card10())
    End Sub

    '===============================================
    ' REJESTRACJA KARTY
    '===============================================
    Private Sub RegisterCard(cardNumber As Integer, card As BaseCard)
        cards(cardNumber) = card
    End Sub

    '===============================================
    ' ŁADOWANIE KARTY DO PANELU
    '===============================================
    Public Sub LoadCard(cardNumber As Integer, pnlTextFields As Panel, picImage As PictureBox)
        Try
            If cards.ContainsKey(cardNumber) Then
                currentCard = cards(cardNumber)
                currentCard.LoadIntoPanel(pnlTextFields, picImage)
                MainWindow.Instance.LogMessage($"Karta #{cardNumber} załadowana")
            Else
                MainWindow.Instance.LogMessage($"BŁĄD: Karta #{cardNumber} nie istnieje!")
            End If
        Catch ex As Exception
            MainWindow.Instance.LogMessage($"BŁĄD przy ładowaniu karty: {ex.Message}")
        End Try
    End Sub

    '===============================================
    ' POBIERZ AKTUALNIE ZAŁADOWANĄ KARTĘ
    '===============================================
    Public Function GetCurrentCard() As BaseCard
        Return currentCard
    End Function

    '===============================================
    ' POBIERZ KONKRETNĄ KARTĘ PO NUMERZE
    '===============================================
    Public Function GetCard(cardNumber As Integer) As BaseCard
        If cards.ContainsKey(cardNumber) Then
            Return cards(cardNumber)
        End If
        Return Nothing
    End Function

End Class
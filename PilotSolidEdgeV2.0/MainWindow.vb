'===============================================
' OKNO GŁÓWNE APLIKACJI
' Zarządza interfejsem użytkownika i kartami
'===============================================

Imports System.IO

Public Class MainWindow

    '===============================================
    ' ZMIENNE GLOBALNE
    '===============================================
    Private cardManager As CardManager = Nothing
    Private Shared _instance As MainWindow

    '===============================================
    ' SINGLETON - Instancja MainWindow
    '===============================================
    Public Shared ReadOnly Property Instance As MainWindow
        Get
            If _instance Is Nothing Then
                _instance = New MainWindow()
            End If
            Return _instance
        End Get
    End Property

    '===============================================
    ' WCZYTANIE OKNA
    '===============================================
    Private Sub MainWindow_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        _instance = Me
        InitializeComponent()

        ' Inicjalizuj menedżera kart
        cardManager = New CardManager()

        LogMessage("Aplikacja uruchomiona")
        LogMessage("Gotowy do wybrania karty...")
    End Sub

    '===============================================
    ' OBSŁUGA KLIKNIĘCIA NA PRZYCISK KARTY
    '===============================================
    Private Sub ButtonCard_Click(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        Dim cardNumber As Integer = CInt(btn.Tag)
        LogMessage($"Wybrano kartę nr {cardNumber}")
        cardManager.LoadCard(cardNumber, pnlTextFields, picImage)
    End Sub

    '===============================================
    ' OBSŁUGA PRZYCISKU START
    '===============================================
    Private Sub BtnStart_Click(sender As Object, e As EventArgs)
        LogMessage(">>> PROCES URUCHOMIONY <<<")
        Me.btnFinish.Enabled = True
        Me.lblStatus.Text = "Przetwarzanie..."
        Me.lblStatus.ForeColor = Color.Orange
    End Sub

    '===============================================
    ' OBSŁUGA PRZYCISKU ZAKOŃCZENIE
    '===============================================
    Private Sub BtnFinish_Click(sender As Object, e As EventArgs)
        LogMessage(">>> PROCES ZAKOŃCZONY <<<")
        Me.btnFinish.Enabled = False
        Me.lblStatus.Text = "Gotowy..."
        Me.lblStatus.ForeColor = Color.FromArgb(100, 100, 100)
    End Sub

    '===============================================
    ' LOGOWANIE WIADOMOŚCI - Max 8 wierszy
    '===============================================
    Public Sub LogMessage(message As String)
        Dim timestamp As String = DateTime.Now.ToString("HH:mm:ss")
        Dim fullMessage As String = $"[{timestamp}] {message}"
        Dim lines As String() = Me.txtLog.Text.Split(vbCrLf)

        If lines.Length >= 8 Then
            Dim newText As String = String.Join(vbCrLf, lines.Skip(1).ToArray())
            Me.txtLog.Text = newText & vbCrLf & fullMessage
        Else
            If Me.txtLog.Text.Length > 0 Then
                Me.txtLog.Text &= vbCrLf & fullMessage
            Else
                Me.txtLog.Text = fullMessage
            End If
        End If

        Me.txtLog.SelectionStart = Me.txtLog.Text.Length
        Me.txtLog.ScrollToCaret()
    End Sub

End Class
'===============================================
' KARTA 1 - OMEGA
' 26 pól: 1_1, 1_2, ... 1_26
'===============================================

Public Class Card1
    Inherits BaseCard

    '===============================================
    ' KONSTRUKTOR
    '===============================================
    Public Sub New()
        MyBase.New(1, "OMEGA")
        InitializeVariablesList()
    End Sub

    '===============================================
    ' DEFINICJA 26 ZMIENNYCH - Format KARTA_POLE
    '===============================================
    Private Sub InitializeVariablesList()
        variablesList = New List(Of String)()
        For i = 1 To 26
            variablesList.Add($"1_{i}")
        Next
    End Sub

End Class
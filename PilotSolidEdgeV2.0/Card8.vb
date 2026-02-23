'===============================================
' KARTA 8
' 20 pól: 8_1, 8_2, ... 8_20
'===============================================

Public Class Card8
    Inherits BaseCard

    Public Sub New()
        MyBase.New(8, "KARTA 8")
        InitializeVariablesList()
    End Sub

    Private Sub InitializeVariablesList()
        variablesList = New List(Of String)()
        For i = 1 To 20
            variablesList.Add($"8_{i}")
        Next
    End Sub

End Class
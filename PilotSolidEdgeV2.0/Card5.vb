'===============================================
' KARTA 5
' 20 pól: 5_1, 5_2, ... 5_20
'===============================================

Public Class Card5
    Inherits BaseCard

    Public Sub New()
        MyBase.New(5, "KARTA 5")
        InitializeVariablesList()
    End Sub

    Private Sub InitializeVariablesList()
        variablesList = New List(Of String)()
        For i = 1 To 20
            variablesList.Add($"5_{i}")
        Next
    End Sub

End Class
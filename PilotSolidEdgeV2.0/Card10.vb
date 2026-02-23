'===============================================
' KARTA 10
' 20 pól: 10_1, 10_2, ... 10_20
'===============================================

Public Class Card10
    Inherits BaseCard

    Public Sub New()
        MyBase.New(10, "KARTA 10")
        InitializeVariablesList()
    End Sub

    Private Sub InitializeVariablesList()
        variablesList = New List(Of String)()
        For i = 1 To 20
            variablesList.Add($"10_{i}")
        Next
    End Sub

End Class
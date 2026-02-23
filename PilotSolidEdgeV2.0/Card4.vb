'===============================================
' KARTA 4
' 20 pól: 4_1, 4_2, ... 4_20
'===============================================

Public Class Card4
    Inherits BaseCard

    Public Sub New()
        MyBase.New(4, "KARTA 4")
        InitializeVariablesList()
    End Sub

    Private Sub InitializeVariablesList()
        variablesList = New List(Of String)()
        For i = 1 To 20
            variablesList.Add($"4_{i}")
        Next
    End Sub

End Class
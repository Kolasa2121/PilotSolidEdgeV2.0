'===============================================
' KARTA 6
' 20 pól: 6_1, 6_2, ... 6_20
'===============================================

Public Class Card6
    Inherits BaseCard

    Public Sub New()
        MyBase.New(6, "KARTA 6")
        InitializeVariablesList()
    End Sub

    Private Sub InitializeVariablesList()
        variablesList = New List(Of String)()
        For i = 1 To 20
            variablesList.Add($"6_{i}")
        Next
    End Sub

End Class
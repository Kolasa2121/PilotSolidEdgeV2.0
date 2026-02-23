'===============================================
' KARTA 2
' 20 pól: 2_1, 2_2, ... 2_20
'===============================================

Public Class Card2
    Inherits BaseCard

    Public Sub New()
        MyBase.New(2, "KARTA 2")
        InitializeVariablesList()
    End Sub

    Private Sub InitializeVariablesList()
        variablesList = New List(Of String)()
        For i = 1 To 20
            variablesList.Add($"2_{i}")
        Next
    End Sub

End Class
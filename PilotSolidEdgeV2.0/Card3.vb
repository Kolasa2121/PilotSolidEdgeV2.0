'===============================================
' KARTA 3
' 20 pól: 3_1, 3_2, ... 3_20
'===============================================

Public Class Card3
    Inherits BaseCard

    Public Sub New()
        MyBase.New(3, "KARTA 3")
        InitializeVariablesList()
    End Sub

    Private Sub InitializeVariablesList()
        variablesList = New List(Of String)()
        For i = 1 To 20
            variablesList.Add($"3_{i}")
        Next
    End Sub

End Class
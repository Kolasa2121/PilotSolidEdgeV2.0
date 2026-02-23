'===============================================
' KARTA 7
' 20 pól: 7_1, 7_2, ... 7_20
'===============================================

Public Class Card7
    Inherits BaseCard

    Public Sub New()
        MyBase.New(7, "KARTA 7")
        InitializeVariablesList()
    End Sub

    Private Sub InitializeVariablesList()
        variablesList = New List(Of String)()
        For i = 1 To 20
            variablesList.Add($"7_{i}")
        Next
    End Sub

End Class
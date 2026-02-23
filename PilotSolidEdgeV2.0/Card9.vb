'===============================================
' KARTA 9
' 20 pól: 9_1, 9_2, ... 9_20
'===============================================

Public Class Card9
    Inherits BaseCard

    Public Sub New()
        MyBase.New(9, "KARTA 9")
        InitializeVariablesList()
    End Sub

    Private Sub InitializeVariablesList()
        variablesList = New List(Of String)()
        For i = 1 To 20
            variablesList.Add($"9_{i}")
        Next
    End Sub

End Class
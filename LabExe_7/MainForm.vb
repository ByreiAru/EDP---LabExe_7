Public Class MainForm
    Private Sub opnUserInputValidator_Click(sender As Object, e As EventArgs) Handles opnUserInputValidator.Click
        Dim UIV As New UserInputValidator()
        UIV.ShowDialog()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim loginSystem As New LogInSystem()
        loginSystem.ShowDialog()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim NumConv = New NumberConverter()
        NumConv.ShowDialog()
    End Sub
End Class

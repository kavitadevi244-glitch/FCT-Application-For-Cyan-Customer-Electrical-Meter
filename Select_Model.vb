Public Class Select_Model
    Private Sub Select_Model_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim f As New Form3
        Me.Hide()
        f.ShowDialog()

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim f As New Cyan_Psu
        Me.Hide()
        f.ShowDialog()

    End Sub
End Class
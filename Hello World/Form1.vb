Public Class Form1

    Dim vbred As Color = Color.Red
    Dim vbgreen As Color = Color.Green
    Dim vbyellow As Color = Color.Yellow

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Ok.Click
        MessageBox.Show("Hello World!")
    End Sub

    Private Sub Label1_Click(sender As Object, e As EventArgs) Handles Label1.Click

    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click
        Me.BackColor = vbred
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Me.BackColor = vbgreen
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles Me.Load

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.BackColor = vbyellow
    End Sub
End Class

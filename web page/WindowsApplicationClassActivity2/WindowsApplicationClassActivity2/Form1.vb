Public Class Form1
    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim Name As String = TextBox1.Text
        Dim Age As String = TextBox2.Text
        Label3.Text = "Hello " & Name & "! You are " & Age & " years old."
    End Sub
End Class

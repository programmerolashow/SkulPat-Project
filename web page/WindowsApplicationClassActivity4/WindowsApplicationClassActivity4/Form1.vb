Public Class Form1

    Private Sub Button1_Click(ByVal sender As Object, ByVal e As EventArgs) Handles Button1.Click
        Dim age As Integer

        If Integer.TryParse(TextBox1.Text, age) Then
            If age >= 18 Then
                Label2.Text = "You are eligible to vote."
            Else
                Label2.Text = "You are not eligible to vote."
            End If
        Else
            Label2.Text = "Please enter a valid number for age."
        End If
    End Sub

End Class

Public Class Form1

    Private Sub Button1_Click(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles Button1.Click
        Dim age As Integer = Val(TextBox1.Text)
        If age >= 18 Then
            Label2.Text = "Eligible to Vote"
        Else
            Label2.Text = "Not Eligible"
        End If
    End Sub
End Class

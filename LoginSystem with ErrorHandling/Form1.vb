Public Class Form1


    Private correctUsername As String = "sirIcPogi"
    Private correctPassword As String = "witwiw"
    Public Class FieldEmptyException
        Inherits Exception
        Public Sub New(msg As String)
            MyBase.New(msg)
        End Sub
    End Class
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try
            If txtUsername.Text = "" Then
                Throw New FieldEmptyException("Username field is empty.")
            End If

            If txtPassword.Text = "" Then
                Throw New FieldEmptyException("Password field is empty.")
            End If


            If txtUsername.Text = correctUsername AndAlso txtPassword.Text = correctPassword Then
                lblMessage.Text = "Login successful!"
                lblMessage.ForeColor = Color.Green
            Else
                lblMessage.Text = "Login unsuccessful!"
                lblMessage.ForeColor = Color.Red
            End If

        Catch ex As FieldEmptyException
            lblMessage.Text = ex.Message
            lblMessage.ForeColor = Color.Red
        End Try
    End Sub
End Class




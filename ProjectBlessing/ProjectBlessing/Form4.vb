Imports System.Data.OleDb

Public Class Form4
    Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\ProjectBlessing\Database1.accdb;"
    Dim conn As New OleDbConnection(connString)

    Private Sub Form4_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ActiveControl = txtUserId ' Ensure txtUserId gets focus first
        txtUserId.Focus() ' Set focus to txtUserId when the form loads
        txtUserId.Select() ' Select txtUserId to make sure it's highlighted
    End Sub

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Try
            conn.Open()
            Dim query As String = "SELECT Name FROM UserTable WHERE UserId = @UserId AND Password = @Password"
            Dim cmd As New OleDbCommand(query, conn)
            cmd.Parameters.AddWithValue("@UserId", txtUserId.Text)
            cmd.Parameters.AddWithValue("@Password", txtPassword.Text)

            Dim result As Object = cmd.ExecuteScalar()

            If result IsNot Nothing Then
                MessageBox.Show("Welcome, " & result.ToString() & "!", "Login Successful", MessageBoxButtons.OK, MessageBoxIcon.Information)

                ' Open Form2
                Dim form2 As New Form2()
                form2.Show()

                ' Hide Form4 (optional: close Form4 completely)
                Me.Hide()

            Else
                MessageBox.Show("Invalid UserId or Password!", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub
End Class

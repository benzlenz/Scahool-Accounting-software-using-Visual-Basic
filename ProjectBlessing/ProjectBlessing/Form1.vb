Imports System.Data.OleDb
Public Class Form1
    Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\ProjectBlessing\Database1.accdb;"
    Dim conn As New OleDbConnection(connString)
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Try
            conn.Open()

            Dim query As String = "INSERT INTO BSStudentTable (GrNo, Name, DoB, Grade, MobileNo, TotalFee) VALUES (@GrNo, @Name, @DoB, @Grade, @MobileNo, @TotalFee)"

            Dim cmd As New OleDbCommand(query, conn)

            cmd.Parameters.AddWithValue("@GrNo", txtGrNo.Text)
            cmd.Parameters.AddWithValue("@Name", txtName.Text)
            cmd.Parameters.AddWithValue("@DoB", txtDoB.Text)
            cmd.Parameters.AddWithValue("@Grade", txtGrade.Text)
            cmd.Parameters.AddWithValue("@MobileNo", txtMobileNo.Text)
            cmd.Parameters.AddWithValue("@TotalFee", txtTotalFee.Text)


            Dim query2 As String = "INSERT INTO BSFeeTable (GrNo, Name, Grade, TotalFee) VALUES (@GrNo, @Name, @Grade, @TotalFee)"
            Dim cmd2 As New OleDbCommand(query2, conn)
            cmd2.Parameters.AddWithValue("@GrNo", txtGrNo.Text)
            cmd2.Parameters.AddWithValue("@Name", txtName.Text)
            cmd2.Parameters.AddWithValue("@Grade", txtGrade.Text)
            cmd2.Parameters.AddWithValue("@TotalFee", txtTotalFee.Text)
            cmd2.ExecuteNonQuery()


            Dim result As Integer = cmd.ExecuteNonQuery()


            If result > 0 Then
                MessageBox.Show("Record Inserted Successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Insertion Failed.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

        Catch ex As Exception

            MessageBox.Show("Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            ' Close Connection
            conn.Close()
        End Try
    End Sub

    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles btnReset.Click
        txtGrNo.Text = ""
        txtName.Text = ""
        txtDoB.Text = ""
        txtGrade.Text = ""
        txtMobileNo.Text = ""
        txtTotalFee.Text = ""
    End Sub

    Private Sub UpdateFeeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UpdateFeeToolStripMenuItem.Click
        Me.Hide()
        Form2.Show()
    End Sub

    Private Sub ContactDevloperToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ContactDevloperToolStripMenuItem.Click
        MessageBox.Show("We hope this message finds you well. We kindly request you to contact us at +91 9879861684 or email us at cbutterflow@gmail.com for any assistance related to your fee management system. Our team is available to address your queries and ensure a seamless experience.

Thank you for your cooperation. ")
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub DueFeesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DueFeesToolStripMenuItem.Click
        Me.Hide()
        Form3.Show()
    End Sub

    Private Sub LogOutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogOutToolStripMenuItem.Click
        Me.Hide()
        Form4.Show()

    End Sub

    Private Sub MenuToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles MenuToolStripMenuItem.Click

    End Sub

    Private Sub HelpToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HelpToolStripMenuItem.Click

    End Sub
End Class

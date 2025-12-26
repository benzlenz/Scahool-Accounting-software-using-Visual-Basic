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
End Class

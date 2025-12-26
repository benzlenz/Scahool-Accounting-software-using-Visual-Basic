Imports System.Data.OleDb

Public Class Form3
    Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\ProjectBlessing\Database1.accdb;"
    Dim conn As New OleDbConnection(connString)

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Load all students with unpaid fees when the form opens
        LoadUnpaidStudents()
    End Sub

    ' Function to Load Students Based on Term Name
    Private Sub LoadUnpaidStudents(Optional ByVal term As String = "")
        Try
            conn.Open()
            Dim query As String = "SELECT GrNo, Name, Grade, TotalFee, 
                                  (FirstTerm + SecondTerm + ThirdTerm + ForthTerm) AS TotalPaid 
                                  FROM BSFeeTable 
                                  WHERE (FirstTerm = 0 OR FirstTerm IS NULL) 
                                  AND (SecondTerm = 0 OR SecondTerm IS NULL) 
                                  AND (ThirdTerm = 0 OR ThirdTerm IS NULL) 
                                  AND (ForthTerm = 0 OR ForthTerm IS NULL)"

            If term <> "" Then
                query = "SELECT GrNo, Name, Grade, TotalFee, 
                         (FirstTerm + SecondTerm + ThirdTerm + ForthTerm) AS TotalPaid 
                         FROM BSFeeTable WHERE (" & term & " = 0 OR " & term & " IS NULL)"
            End If

            Dim adapter As New OleDbDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            DataGridView1.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Function to Load Students Based on Grade
    Private Sub LoadStudentByGrade(grade As String)
        Try
            conn.Open()
            Dim query As String = "SELECT GrNo, Name, FirstTerm, SecondTerm, ThirdTerm, ForthTerm, 
                                  (FirstTerm + SecondTerm + ThirdTerm + ForthTerm) AS TotalPaid, TotalFee 
                                  FROM BSFeeTable WHERE Grade = @Grade"
            Dim cmd As New OleDbCommand(query, conn)
            cmd.Parameters.AddWithValue("@Grade", grade)
            Dim adapter As New OleDbDataAdapter(cmd)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            DataGridView1.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Button Click Events to Load Pending Students for Each Term
    Private Sub btnFirstTerm_Click(sender As Object, e As EventArgs) Handles btnFirstTerm.Click
        LoadUnpaidStudents("FirstTerm")
    End Sub

    Private Sub btnSecondTerm_Click(sender As Object, e As EventArgs) Handles btnSecondTerm.Click
        LoadUnpaidStudents("SecondTerm")
    End Sub

    Private Sub btnThirdTerm_Click(sender As Object, e As EventArgs) Handles btnThirdTerm.Click
        LoadUnpaidStudents("ThirdTerm")
    End Sub

    Private Sub btnForthTerm_Click(sender As Object, e As EventArgs) Handles btnForthTerm.Click
        LoadUnpaidStudents("ForthTerm")
    End Sub

    ' MenuStrip Class Event Handlers
    Private Sub FirstGrade_Click(sender As Object, e As EventArgs) Handles StToolStripMenuItem.Click
        LoadStudentByGrade("1st")
    End Sub

    Private Sub SecondGrade_Click(sender As Object, e As EventArgs) Handles NdToolStripMenuItem.Click
        LoadStudentByGrade("2nd")
    End Sub

    Private Sub ThirdGrade_Click(sender As Object, e As EventArgs) Handles RdToolStripMenuItem.Click
        LoadStudentByGrade("3rd")
    End Sub

    Private Sub FourthGrade_Click(sender As Object, e As EventArgs) Handles ThToolStripMenuItem.Click
        LoadStudentByGrade("4th")
    End Sub

    Private Sub FifthGrade_Click(sender As Object, e As EventArgs) Handles ThToolStripMenuItem1.Click
        LoadStudentByGrade("5th")
    End Sub

    Private Sub SixthGrade_Click(sender As Object, e As EventArgs) Handles ThToolStripMenuItem2.Click
        LoadStudentByGrade("6th")
    End Sub

    Private Sub SeventhGrade_Click(sender As Object, e As EventArgs) Handles ThToolStripMenuItem3.Click
        LoadStudentByGrade("7th")
    End Sub

    Private Sub EighthGrade_Click(sender As Object, e As EventArgs) Handles ThToolStripMenuItem8.Click
        LoadStudentByGrade("8th")
    End Sub

    Private Sub NinthGrade_Click(sender As Object, e As EventArgs) Handles ThToolStripMenuItem4.Click
        LoadStudentByGrade("9th")
    End Sub

    Private Sub TenthGrade_Click(sender As Object, e As EventArgs) Handles ThToolStripMenuItem5.Click
        LoadStudentByGrade("10th")
    End Sub

    Private Sub EleventhGrade_Click(sender As Object, e As EventArgs) Handles ThToolStripMenuItem6.Click
        LoadStudentByGrade("11th")
    End Sub

    Private Sub TwelfthGrade_Click(sender As Object, e As EventArgs) Handles ThToolStripMenuItem7.Click
        LoadStudentByGrade("12th")
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub AddStudentToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddStudentToolStripMenuItem.Click
        Me.Hide()
        Form1.Show()
    End Sub

    Private Sub UpdateFeeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UpdateFeeToolStripMenuItem.Click
        Me.Hide()
        Form2.Show()
    End Sub

    Private Sub LogOutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogOutToolStripMenuItem.Click
        Me.Hide()
        Form4.Show()
    End Sub

    Private Sub btnShow_Click(sender As Object, e As EventArgs) Handles btnshow.Click
        Try
            conn.Open()
            Dim query As String = "SELECT GrNo, Name, Grade, FirstTerm, SecondTerm, ThirdTerm, ForthTerm, TotalFee FROM BSFeeTable"
            Dim adapter As New OleDbDataAdapter(query, conn)
            Dim dt As New DataTable()
            adapter.Fill(dt)
            DataGridView1.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub ContactDeveloperToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ContactDevloperToolStripMenuItem.Click
        MessageBox.Show("We hope this message finds you well. Please contact us at +91 9879861684 or email cbutterflow@gmail.com for any assistance related to your fee management system. Our team is available to help you with your queries.")
    End Sub
End Class

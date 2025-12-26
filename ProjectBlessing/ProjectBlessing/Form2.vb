Imports System.Data.OleDb
Imports System.IO ' Import for file operations

Public Class Form2
    Dim connString As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=D:\ProjectBlessing\Database1.accdb;"
    Dim conn As New OleDbConnection(connString)

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Disable Name, TotalFee, and Balance fields to prevent manual editing
        txtName.Enabled = False
        txtTotalFee.Enabled = False
        txtBalance.Enabled = False
    End Sub

    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            conn.Open()
            Dim query As String = "SELECT Name, TotalFee, FirstTerm, SecondTerm, ThirdTerm, ForthTerm FROM BSFeeTable WHERE GrNo = @GrNo"
            Dim cmd As New OleDbCommand(query, conn)
            cmd.Parameters.AddWithValue("@GrNo", txtGrNo.Text)

            Dim reader As OleDbDataReader = cmd.ExecuteReader()

            If reader.Read() Then
                txtName.Text = reader("Name").ToString()
                txtTotalFee.Text = reader("TotalFee").ToString()
                txtFirstTerm.Text = reader("FirstTerm").ToString()
                txtSecondTerm.Text = reader("SecondTerm").ToString()
                txtThirdTerm.Text = reader("ThirdTerm").ToString()
                txtForthTerm.Text = reader("ForthTerm").ToString()

                ' Calculate Balance
                Dim totalPaid As Double = Val(txtFirstTerm.Text) + Val(txtSecondTerm.Text) + Val(txtThirdTerm.Text) + Val(txtForthTerm.Text)
                txtBalance.Text = (Val(txtTotalFee.Text) - totalPaid).ToString()
            Else
                ' Clear fields if student is not found
                txtName.Clear()
                txtTotalFee.Clear()
                txtFirstTerm.Clear()
                txtSecondTerm.Clear()
                txtThirdTerm.Clear()
                txtForthTerm.Clear()
                txtBalance.Clear()

                MessageBox.Show("Student not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            reader.Close()
        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    Private Sub btnProceed_Click(sender As Object, e As EventArgs) Handles btnProceed.Click
        Try
            conn.Open()
            ' Update BSFeeTable with new fee values
            Dim query As String = "UPDATE BSFeeTable SET FirstTerm = @FirstTerm, SecondTerm = @SecondTerm, ThirdTerm = @ThirdTerm, ForthTerm = @ForthTerm WHERE GrNo = @GrNo"
            Dim cmd As New OleDbCommand(query, conn)
            cmd.Parameters.AddWithValue("@FirstTerm", Val(txtFirstTerm.Text))
            cmd.Parameters.AddWithValue("@SecondTerm", Val(txtSecondTerm.Text))
            cmd.Parameters.AddWithValue("@ThirdTerm", Val(txtThirdTerm.Text))
            cmd.Parameters.AddWithValue("@ForthTerm", Val(txtForthTerm.Text))
            cmd.Parameters.AddWithValue("@GrNo", txtGrNo.Text)

            Dim result As Integer = cmd.ExecuteNonQuery()

            If result > 0 Then
                MessageBox.Show("Fee details updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Else
                MessageBox.Show("Update failed. Check the GrNo.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            End If

            ' Calculate total amount paid
            Dim totalAmount As Double = Val(txtFirstTerm.Text) + Val(txtSecondTerm.Text) + Val(txtThirdTerm.Text) + Val(txtForthTerm.Text)

            ' Check if GrNo already exists in TotalIncomeTable
            Dim checkQuery As String = "SELECT COUNT(*) FROM TotalIncomeTable WHERE GrNo = @GrNo"
            Dim checkCmd As New OleDbCommand(checkQuery, conn)
            checkCmd.Parameters.AddWithValue("@GrNo", txtGrNo.Text)
            Dim recordCount As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

            If recordCount > 0 Then
                ' Update existing record
                Dim updateQuery As String = "UPDATE TotalIncomeTable SET Amount = @Amount WHERE GrNo = @GrNo"
                Dim updateCmd As New OleDbCommand(updateQuery, conn)
                updateCmd.Parameters.AddWithValue("@Amount", totalAmount)
                updateCmd.Parameters.AddWithValue("@GrNo", txtGrNo.Text)
                updateCmd.ExecuteNonQuery()
            Else
                ' Insert new record
                Dim insertQuery As String = "INSERT INTO TotalIncomeTable (GrNo, Amount) VALUES (@GrNo, @Amount)"
                Dim insertCmd As New OleDbCommand(insertQuery, conn)
                insertCmd.Parameters.AddWithValue("@GrNo", txtGrNo.Text)
                insertCmd.Parameters.AddWithValue("@Amount", totalAmount)
                insertCmd.ExecuteNonQuery()
            End If

            MessageBox.Show("Amount successfully stored in TotalIncomeTable!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' Generate and save the bill as a text file
            SaveBill()

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        Finally
            conn.Close()
        End Try
    End Sub

    ' Function to generate and save the bill
    Private Sub SaveBill()
        Try
            Dim GrNo As String = txtGrNo.Text
            Dim studentName As String = txtName.Text
            Dim totalFee As Double = Val(txtTotalFee.Text)
            Dim totalPaid As Double = Val(txtFirstTerm.Text) + Val(txtSecondTerm.Text) + Val(txtThirdTerm.Text) + Val(txtForthTerm.Text)
            Dim dueFees As Double = totalFee - totalPaid
            Dim billDate As String = DateTime.Now.ToString("ddMMyyyy")
            Dim billDirectory As String = "D:\ProjectBlessing\Bills\"

            ' Ensure directory exists
            If Not Directory.Exists(billDirectory) Then
                Directory.CreateDirectory(billDirectory)
            End If

            ' Define bill file path
            Dim billFilename As String = $"{GrNo}_{billDate}.txt"
            Dim billFilePath As String = Path.Combine(billDirectory, billFilename)

            ' Prepare bill content
            Dim billContent As String = $"GrNo: {GrNo}" & Environment.NewLine &
                                        $"Name: {studentName}" & Environment.NewLine &
                                        $"Amount Paid: {totalPaid}" & Environment.NewLine &
                                        $"Due Fees: {dueFees}" & Environment.NewLine &
                                        $"Total Fees: {totalFee}"

            ' Save the bill file
            File.WriteAllText(billFilePath, billContent)

            MessageBox.Show($"Bill saved successfully at {billFilePath}!", "Bill Generated", MessageBoxButtons.OK, MessageBoxIcon.Information)
        Catch ex As Exception
            MessageBox.Show("Error while saving the bill: " & ex.Message, "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub GetBillToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles GetBillToolStripMenuItem.Click
        Me.Hide()
        Form5.Show()
    End Sub

    Private Sub DueFeesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DueFeesToolStripMenuItem.Click
        Me.Hide()
        Form3.Show()
    End Sub

    Private Sub AddStudentToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddStudentToolStripMenuItem.Click
        Me.Hide()
        Form1.Show()
    End Sub

    Private Sub UpdateFeeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UpdateFeeToolStripMenuItem.Click

    End Sub

    Private Sub HelpToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles HelpToolStripMenuItem.Click

    End Sub

    Private Sub ContactDevloperToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ContactDevloperToolStripMenuItem.Click
        MessageBox.Show("We hope this message finds you well. Please contact us at +91 9879861684 or email cbutterflow@gmail.com for any assistance related to your fee management system. Our team is available to help you with your queries.")
    End Sub

    Private Sub LogOutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogOutToolStripMenuItem.Click
        Me.Hide()
        Form4.Show()
    End Sub
End Class

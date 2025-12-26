Imports System.IO

Public Class Form5
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        Try
            Dim billsFolder As String = "D:\ProjectBlessing\Bills\" ' Change this path if needed
            If Not Directory.Exists(billsFolder) Then
                MessageBox.Show("Bills folder not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            Dim searchPattern As String = txtGrNo.Text & "_*.txt"
            Dim billFiles As String() = Directory.GetFiles(billsFolder, searchPattern)

            If billFiles.Length = 0 Then
                MessageBox.Show("No bills found for the given GrNo!", "No Records", MessageBoxButtons.OK, MessageBoxIcon.Information)
                DataGridView1.Rows.Clear()
                Exit Sub
            End If

            ' Clear existing data and set up columns
            DataGridView1.Rows.Clear()
            DataGridView1.Columns.Clear()
            DataGridView1.Columns.Add("GrNo", "GrNo")
            DataGridView1.Columns.Add("Name", "Name")
            DataGridView1.Columns.Add("AmountPaid", "Amount Paid")
            DataGridView1.Columns.Add("DueFees", "Due Fees")
            DataGridView1.Columns.Add("TotalFees", "Total Fees")

            ' Read and display bill data
            For Each filePath As String In billFiles
                Dim lines() As String = File.ReadAllLines(filePath) ' ✅ Corrected line
                If lines.Length >= 5 Then
                    Dim grNo As String = lines(0).Replace("GrNo: ", "").Trim()
                    Dim name As String = lines(1).Replace("Name: ", "").Trim()
                    Dim amountPaid As String = lines(2).Replace("Amount paid: ", "").Trim()
                    Dim dueFees As String = lines(3).Replace("Due Fees: ", "").Trim()
                    Dim totalFees As String = lines(4).Replace("Total Fees: ", "").Trim()

                    DataGridView1.Rows.Add(grNo, name, amountPaid, dueFees, totalFees)
                End If
            Next

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub btnOpen_Click(sender As Object, e As EventArgs) Handles btnOpen.Click
        Try
            ' Check if a row is selected
            If DataGridView1.SelectedRows.Count = 0 Then
                MessageBox.Show("Please select a bill from the table!", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' Get the GrNo and bill date from the selected row
            Dim grNo As String = DataGridView1.SelectedRows(0).Cells("GrNo").Value.ToString()
            Dim billsFolder As String = "D:\ProjectBlessing\Bills\" ' Change this path if needed

            ' Search for the bill file
            Dim billFiles As String() = Directory.GetFiles(billsFolder, grNo & "_*.txt")

            If billFiles.Length = 0 Then
                MessageBox.Show("Bill file not found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            ' Open the first matching file (in case multiple exist)
            Process.Start("notepad.exe", billFiles(0))

        Catch ex As Exception
            MessageBox.Show("Error: " & ex.Message, "File Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub

    Private Sub AddStudentToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AddStudentToolStripMenuItem.Click
        Me.Hide()
        Form1.Show()
    End Sub

    Private Sub UpdateFeeToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles UpdateFeeToolStripMenuItem.Click
        Me.Hide()
        Form2.Show()
    End Sub

    Private Sub DueFeesToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles DueFeesToolStripMenuItem.Click
        Me.Hide()
        Form3.Show()
    End Sub

    Private Sub LogOutToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles LogOutToolStripMenuItem.Click
        Me.Hide()
        Form4.Show()
    End Sub

    Private Sub ExitToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ExitToolStripMenuItem.Click
        Application.Exit()
    End Sub

    Private Sub ContactDevloperToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ContactDevloperToolStripMenuItem.Click
        MessageBox.Show("We hope this message finds you well. Please contact us at +91 9879861684 or email cbutterflow@gmail.com for any assistance related to your fee management system. Our team is available to help you with your queries.")
    End Sub

    Private Sub btnPrint_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Form5_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class

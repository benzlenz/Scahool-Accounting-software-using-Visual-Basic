<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form3
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        DataGridView1 = New DataGridView()
        btnFirstTerm = New Button()
        btnSecondTerm = New Button()
        btnThirdTerm = New Button()
        btnForthTerm = New Button()
        MenuStrip1 = New MenuStrip()
        MenuToolStripMenuItem = New ToolStripMenuItem()
        AddStudentToolStripMenuItem = New ToolStripMenuItem()
        UpdateFeeToolStripMenuItem = New ToolStripMenuItem()
        LogOutToolStripMenuItem = New ToolStripMenuItem()
        HelpToolStripMenuItem = New ToolStripMenuItem()
        ContactDevloperToolStripMenuItem = New ToolStripMenuItem()
        ExitToolStripMenuItem = New ToolStripMenuItem()
        ClassToolStripMenuItem = New ToolStripMenuItem()
        btnshow = New Button()
        StToolStripMenuItem = New ToolStripMenuItem()
        NdToolStripMenuItem = New ToolStripMenuItem()
        RdToolStripMenuItem = New ToolStripMenuItem()
        ThToolStripMenuItem = New ToolStripMenuItem()
        ThToolStripMenuItem1 = New ToolStripMenuItem()
        ThToolStripMenuItem2 = New ToolStripMenuItem()
        ThToolStripMenuItem3 = New ToolStripMenuItem()
        ThToolStripMenuItem4 = New ToolStripMenuItem()
        ThToolStripMenuItem5 = New ToolStripMenuItem()
        ThToolStripMenuItem6 = New ToolStripMenuItem()
        ThToolStripMenuItem7 = New ToolStripMenuItem()
        ThToolStripMenuItem8 = New ToolStripMenuItem()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.BackgroundColor = SystemColors.Control
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(92, 110)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(763, 370)
        DataGridView1.TabIndex = 0
        ' 
        ' btnFirstTerm
        ' 
        btnFirstTerm.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btnFirstTerm.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnFirstTerm.Location = New Point(245, 53)
        btnFirstTerm.Name = "btnFirstTerm"
        btnFirstTerm.Size = New Size(94, 35)
        btnFirstTerm.TabIndex = 18
        btnFirstTerm.Text = "FirstTerm"
        btnFirstTerm.UseVisualStyleBackColor = False
        ' 
        ' btnSecondTerm
        ' 
        btnSecondTerm.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btnSecondTerm.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnSecondTerm.Location = New Point(392, 53)
        btnSecondTerm.Name = "btnSecondTerm"
        btnSecondTerm.Size = New Size(115, 35)
        btnSecondTerm.TabIndex = 20
        btnSecondTerm.Text = "SecondTerm"
        btnSecondTerm.UseVisualStyleBackColor = False
        ' 
        ' btnThirdTerm
        ' 
        btnThirdTerm.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btnThirdTerm.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnThirdTerm.Location = New Point(561, 53)
        btnThirdTerm.Name = "btnThirdTerm"
        btnThirdTerm.Size = New Size(115, 35)
        btnThirdTerm.TabIndex = 21
        btnThirdTerm.Text = "ThirdTerm"
        btnThirdTerm.UseVisualStyleBackColor = False
        ' 
        ' btnForthTerm
        ' 
        btnForthTerm.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btnForthTerm.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnForthTerm.Location = New Point(740, 53)
        btnForthTerm.Name = "btnForthTerm"
        btnForthTerm.Size = New Size(115, 35)
        btnForthTerm.TabIndex = 22
        btnForthTerm.Text = "FourthTerm"
        btnForthTerm.UseVisualStyleBackColor = False
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = Color.Black
        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {MenuToolStripMenuItem, HelpToolStripMenuItem, ClassToolStripMenuItem, ExitToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(921, 28)
        MenuStrip1.TabIndex = 23
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' MenuToolStripMenuItem
        ' 
        MenuToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {AddStudentToolStripMenuItem, UpdateFeeToolStripMenuItem, LogOutToolStripMenuItem})
        MenuToolStripMenuItem.ForeColor = SystemColors.Control
        MenuToolStripMenuItem.Name = "MenuToolStripMenuItem"
        MenuToolStripMenuItem.Size = New Size(60, 24)
        MenuToolStripMenuItem.Text = "Menu"
        ' 
        ' AddStudentToolStripMenuItem
        ' 
        AddStudentToolStripMenuItem.Name = "AddStudentToolStripMenuItem"
        AddStudentToolStripMenuItem.Size = New Size(175, 26)
        AddStudentToolStripMenuItem.Text = "Add Student"
        ' 
        ' UpdateFeeToolStripMenuItem
        ' 
        UpdateFeeToolStripMenuItem.Name = "UpdateFeeToolStripMenuItem"
        UpdateFeeToolStripMenuItem.Size = New Size(175, 26)
        UpdateFeeToolStripMenuItem.Text = "Update Fee"
        ' 
        ' LogOutToolStripMenuItem
        ' 
        LogOutToolStripMenuItem.Name = "LogOutToolStripMenuItem"
        LogOutToolStripMenuItem.Size = New Size(175, 26)
        LogOutToolStripMenuItem.Text = "LogOut"
        ' 
        ' HelpToolStripMenuItem
        ' 
        HelpToolStripMenuItem.BackColor = Color.Transparent
        HelpToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {ContactDevloperToolStripMenuItem})
        HelpToolStripMenuItem.ForeColor = SystemColors.Control
        HelpToolStripMenuItem.Name = "HelpToolStripMenuItem"
        HelpToolStripMenuItem.Size = New Size(55, 24)
        HelpToolStripMenuItem.Text = "Help"
        ' 
        ' ContactDevloperToolStripMenuItem
        ' 
        ContactDevloperToolStripMenuItem.Name = "ContactDevloperToolStripMenuItem"
        ContactDevloperToolStripMenuItem.Size = New Size(208, 26)
        ContactDevloperToolStripMenuItem.Text = "Contact Devloper"
        ' 
        ' ExitToolStripMenuItem
        ' 
        ExitToolStripMenuItem.ForeColor = SystemColors.Control
        ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        ExitToolStripMenuItem.Size = New Size(47, 24)
        ExitToolStripMenuItem.Text = "Exit"
        ' 
        ' ClassToolStripMenuItem
        ' 
        ClassToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {StToolStripMenuItem, NdToolStripMenuItem, RdToolStripMenuItem, ThToolStripMenuItem, ThToolStripMenuItem1, ThToolStripMenuItem8, ThToolStripMenuItem2, ThToolStripMenuItem3, ThToolStripMenuItem4, ThToolStripMenuItem5, ThToolStripMenuItem6, ThToolStripMenuItem7})
        ClassToolStripMenuItem.ForeColor = SystemColors.Control
        ClassToolStripMenuItem.Name = "ClassToolStripMenuItem"
        ClassToolStripMenuItem.Size = New Size(56, 24)
        ClassToolStripMenuItem.Text = "Class"
        ' 
        ' btnshow
        ' 
        btnshow.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btnshow.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnshow.Location = New Point(92, 53)
        btnshow.Name = "btnshow"
        btnshow.Size = New Size(94, 35)
        btnshow.TabIndex = 24
        btnshow.Text = "Display All"
        btnshow.UseVisualStyleBackColor = False
        ' 
        ' StToolStripMenuItem
        ' 
        StToolStripMenuItem.Name = "StToolStripMenuItem"
        StToolStripMenuItem.Size = New Size(224, 26)
        StToolStripMenuItem.Text = "1st"
        ' 
        ' NdToolStripMenuItem
        ' 
        NdToolStripMenuItem.Name = "NdToolStripMenuItem"
        NdToolStripMenuItem.Size = New Size(224, 26)
        NdToolStripMenuItem.Text = "2nd"
        ' 
        ' RdToolStripMenuItem
        ' 
        RdToolStripMenuItem.Name = "RdToolStripMenuItem"
        RdToolStripMenuItem.Size = New Size(224, 26)
        RdToolStripMenuItem.Text = "3rd"
        ' 
        ' ThToolStripMenuItem
        ' 
        ThToolStripMenuItem.Name = "ThToolStripMenuItem"
        ThToolStripMenuItem.Size = New Size(224, 26)
        ThToolStripMenuItem.Text = "4th"
        ' 
        ' ThToolStripMenuItem1
        ' 
        ThToolStripMenuItem1.Name = "ThToolStripMenuItem1"
        ThToolStripMenuItem1.Size = New Size(224, 26)
        ThToolStripMenuItem1.Text = "5th"
        ' 
        ' ThToolStripMenuItem2
        ' 
        ThToolStripMenuItem2.Name = "ThToolStripMenuItem2"
        ThToolStripMenuItem2.Size = New Size(224, 26)
        ThToolStripMenuItem2.Text = "7th"
        ' 
        ' ThToolStripMenuItem3
        ' 
        ThToolStripMenuItem3.Name = "ThToolStripMenuItem3"
        ThToolStripMenuItem3.Size = New Size(224, 26)
        ThToolStripMenuItem3.Text = "8th"
        ' 
        ' ThToolStripMenuItem4
        ' 
        ThToolStripMenuItem4.Name = "ThToolStripMenuItem4"
        ThToolStripMenuItem4.Size = New Size(224, 26)
        ThToolStripMenuItem4.Text = "9th"
        ' 
        ' ThToolStripMenuItem5
        ' 
        ThToolStripMenuItem5.Name = "ThToolStripMenuItem5"
        ThToolStripMenuItem5.Size = New Size(224, 26)
        ThToolStripMenuItem5.Text = "10th"
        ' 
        ' ThToolStripMenuItem6
        ' 
        ThToolStripMenuItem6.Name = "ThToolStripMenuItem6"
        ThToolStripMenuItem6.Size = New Size(224, 26)
        ThToolStripMenuItem6.Text = "11th"
        ' 
        ' ThToolStripMenuItem7
        ' 
        ThToolStripMenuItem7.Name = "ThToolStripMenuItem7"
        ThToolStripMenuItem7.Size = New Size(224, 26)
        ThToolStripMenuItem7.Text = "12th"
        ' 
        ' ThToolStripMenuItem8
        ' 
        ThToolStripMenuItem8.Name = "ThToolStripMenuItem8"
        ThToolStripMenuItem8.Size = New Size(224, 26)
        ThToolStripMenuItem8.Text = "6th"
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.PaymentDone_6
        ClientSize = New Size(921, 492)
        Controls.Add(btnshow)
        Controls.Add(MenuStrip1)
        Controls.Add(btnForthTerm)
        Controls.Add(btnThirdTerm)
        Controls.Add(btnSecondTerm)
        Controls.Add(btnFirstTerm)
        Controls.Add(DataGridView1)
        FormBorderStyle = FormBorderStyle.FixedToolWindow
        Name = "Form3"
        Text = "Due Fees"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents btnFirstTerm As Button
    Friend WithEvents btnSecondTerm As Button
    Friend WithEvents btnThirdTerm As Button
    Friend WithEvents btnForthTerm As Button
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents MenuToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AddStudentToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UpdateFeeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogOutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HelpToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ContactDevloperToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents btnshow As Button
    Friend WithEvents ClassToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents StToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents NdToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RdToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ThToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ThToolStripMenuItem1 As ToolStripMenuItem
    Friend WithEvents ThToolStripMenuItem2 As ToolStripMenuItem
    Friend WithEvents ThToolStripMenuItem3 As ToolStripMenuItem
    Friend WithEvents ThToolStripMenuItem4 As ToolStripMenuItem
    Friend WithEvents ThToolStripMenuItem5 As ToolStripMenuItem
    Friend WithEvents ThToolStripMenuItem6 As ToolStripMenuItem
    Friend WithEvents ThToolStripMenuItem7 As ToolStripMenuItem
    Friend WithEvents ThToolStripMenuItem8 As ToolStripMenuItem
End Class

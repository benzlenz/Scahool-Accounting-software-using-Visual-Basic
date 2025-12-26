<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form1
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        btnSubmit = New Button()
        btnReset = New Button()
        Label7 = New Label()
        txtGrNo = New TextBox()
        txtName = New TextBox()
        txtDoB = New TextBox()
        txtGrade = New TextBox()
        txtMobileNo = New TextBox()
        txtTotalFee = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        MenuStrip1 = New MenuStrip()
        MenuToolStripMenuItem = New ToolStripMenuItem()
        AddStudentToolStripMenuItem = New ToolStripMenuItem()
        UpdateFeeToolStripMenuItem = New ToolStripMenuItem()
        DueFeesToolStripMenuItem = New ToolStripMenuItem()
        LogOutToolStripMenuItem = New ToolStripMenuItem()
        HelpToolStripMenuItem = New ToolStripMenuItem()
        ContactDevloperToolStripMenuItem = New ToolStripMenuItem()
        ExitToolStripMenuItem = New ToolStripMenuItem()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' btnSubmit
        ' 
        btnSubmit.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btnSubmit.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnSubmit.Location = New Point(285, 369)
        btnSubmit.Name = "btnSubmit"
        btnSubmit.Size = New Size(94, 29)
        btnSubmit.TabIndex = 12
        btnSubmit.Text = "Submit!"
        btnSubmit.UseVisualStyleBackColor = False
        ' 
        ' btnReset
        ' 
        btnReset.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btnReset.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnReset.Location = New Point(426, 369)
        btnReset.Name = "btnReset"
        btnReset.Size = New Size(94, 29)
        btnReset.TabIndex = 13
        btnReset.Text = "Reset"
        btnReset.UseVisualStyleBackColor = False
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label7.ForeColor = SystemColors.Control
        Label7.Location = New Point(149, 71)
        Label7.Name = "Label7"
        Label7.Size = New Size(558, 38)
        Label7.TabIndex = 14
        Label7.Text = "Blessing School Fee Management System"
        ' 
        ' txtGrNo
        ' 
        txtGrNo.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        txtGrNo.Location = New Point(236, 174)
        txtGrNo.Name = "txtGrNo"
        txtGrNo.Size = New Size(125, 27)
        txtGrNo.TabIndex = 0
        ' 
        ' txtName
        ' 
        txtName.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        txtName.Location = New Point(236, 229)
        txtName.Name = "txtName"
        txtName.Size = New Size(125, 27)
        txtName.TabIndex = 1
        ' 
        ' txtDoB
        ' 
        txtDoB.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        txtDoB.Location = New Point(236, 278)
        txtDoB.Name = "txtDoB"
        txtDoB.Size = New Size(125, 27)
        txtDoB.TabIndex = 2
        ' 
        ' txtGrade
        ' 
        txtGrade.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        txtGrade.Location = New Point(560, 168)
        txtGrade.Name = "txtGrade"
        txtGrade.Size = New Size(125, 27)
        txtGrade.TabIndex = 3
        ' 
        ' txtMobileNo
        ' 
        txtMobileNo.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        txtMobileNo.Location = New Point(560, 225)
        txtMobileNo.Name = "txtMobileNo"
        txtMobileNo.Size = New Size(125, 27)
        txtMobileNo.TabIndex = 4
        ' 
        ' txtTotalFee
        ' 
        txtTotalFee.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        txtTotalFee.Location = New Point(560, 289)
        txtTotalFee.Name = "txtTotalFee"
        txtTotalFee.Size = New Size(125, 27)
        txtTotalFee.TabIndex = 5
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label1.ForeColor = SystemColors.Control
        Label1.Location = New Point(145, 181)
        Label1.Name = "Label1"
        Label1.Size = New Size(51, 20)
        Label1.TabIndex = 6
        Label1.Text = "GrNo:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label2.ForeColor = SystemColors.Control
        Label2.Location = New Point(145, 236)
        Label2.Name = "Label2"
        Label2.Size = New Size(55, 20)
        Label2.TabIndex = 7
        Label2.Text = "Name:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label3.ForeColor = SystemColors.Control
        Label3.Location = New Point(145, 285)
        Label3.Name = "Label3"
        Label3.Size = New Size(43, 20)
        Label3.TabIndex = 8
        Label3.Text = "DoB:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label4.ForeColor = SystemColors.Control
        Label4.Location = New Point(469, 175)
        Label4.Name = "Label4"
        Label4.Size = New Size(55, 20)
        Label4.TabIndex = 9
        Label4.Text = "Grade:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label5.ForeColor = SystemColors.Control
        Label5.Location = New Point(469, 232)
        Label5.Name = "Label5"
        Label5.Size = New Size(82, 20)
        Label5.TabIndex = 10
        Label5.Text = "MobileNo:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        Label6.ForeColor = SystemColors.Control
        Label6.Location = New Point(469, 296)
        Label6.Name = "Label6"
        Label6.Size = New Size(72, 20)
        Label6.TabIndex = 11
        Label6.Text = "TotalFee:"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = Color.Black
        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {MenuToolStripMenuItem, HelpToolStripMenuItem, ExitToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(841, 28)
        MenuStrip1.TabIndex = 21
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' MenuToolStripMenuItem
        ' 
        MenuToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {AddStudentToolStripMenuItem, UpdateFeeToolStripMenuItem, DueFeesToolStripMenuItem, LogOutToolStripMenuItem})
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
        ' DueFeesToolStripMenuItem
        ' 
        DueFeesToolStripMenuItem.Name = "DueFeesToolStripMenuItem"
        DueFeesToolStripMenuItem.Size = New Size(175, 26)
        DueFeesToolStripMenuItem.Text = "Due Fees"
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
        ContactDevloperToolStripMenuItem.Size = New Size(224, 26)
        ContactDevloperToolStripMenuItem.Text = "Contact Devloper"
        ' 
        ' ExitToolStripMenuItem
        ' 
        ExitToolStripMenuItem.ForeColor = SystemColors.Control
        ExitToolStripMenuItem.Name = "ExitToolStripMenuItem"
        ExitToolStripMenuItem.Size = New Size(47, 24)
        ExitToolStripMenuItem.Text = "Exit"
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.AppWorkspace
        BackgroundImage = My.Resources.Resources.PaymentDone_6
        ClientSize = New Size(841, 465)
        Controls.Add(MenuStrip1)
        Controls.Add(Label7)
        Controls.Add(btnReset)
        Controls.Add(btnSubmit)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtTotalFee)
        Controls.Add(txtMobileNo)
        Controls.Add(txtGrade)
        Controls.Add(txtDoB)
        Controls.Add(txtName)
        Controls.Add(txtGrNo)
        FormBorderStyle = FormBorderStyle.FixedToolWindow
        Name = "Form1"
        Text = "Add Students"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents btnSubmit As Button
    Friend WithEvents btnReset As Button
    Friend WithEvents Label7 As Label
    Friend WithEvents txtGrNo As TextBox
    Friend WithEvents txtName As TextBox
    Friend WithEvents txtDoB As TextBox
    Friend WithEvents txtGrade As TextBox
    Friend WithEvents txtMobileNo As TextBox
    Friend WithEvents txtTotalFee As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents MenuToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AddStudentToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UpdateFeeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogOutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HelpToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ContactDevloperToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DueFeesToolStripMenuItem As ToolStripMenuItem

End Class

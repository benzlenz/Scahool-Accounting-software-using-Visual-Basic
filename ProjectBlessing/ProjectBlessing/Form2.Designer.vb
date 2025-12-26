<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form2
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
        txtGrNo = New TextBox()
        Label1 = New Label()
        btnSearch = New Button()
        txtName = New TextBox()
        Label2 = New Label()
        Label3 = New Label()
        txtFirstTerm = New TextBox()
        txtSecondTerm = New TextBox()
        Label4 = New Label()
        txtThirdTerm = New TextBox()
        Label5 = New Label()
        txtForthTerm = New TextBox()
        Label6 = New Label()
        txtBalance = New TextBox()
        Label7 = New Label()
        txtTotalFee = New TextBox()
        Label8 = New Label()
        btnProceed = New Button()
        btnBack = New Button()
        Label9 = New Label()
        MenuStrip1 = New MenuStrip()
        MenuToolStripMenuItem = New ToolStripMenuItem()
        AddStudentToolStripMenuItem = New ToolStripMenuItem()
        UpdateFeeToolStripMenuItem = New ToolStripMenuItem()
        DueFeesToolStripMenuItem = New ToolStripMenuItem()
        LogOutToolStripMenuItem = New ToolStripMenuItem()
        GetBillToolStripMenuItem = New ToolStripMenuItem()
        HelpToolStripMenuItem = New ToolStripMenuItem()
        ContactDevloperToolStripMenuItem = New ToolStripMenuItem()
        ExitToolStripMenuItem = New ToolStripMenuItem()
        Panel1 = New Panel()
        MenuStrip1.SuspendLayout()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' txtGrNo
        ' 
        txtGrNo.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        txtGrNo.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtGrNo.Location = New Point(250, 111)
        txtGrNo.Name = "txtGrNo"
        txtGrNo.Size = New Size(197, 34)
        txtGrNo.TabIndex = 0
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Transparent
        Label1.Location = New Point(152, 111)
        Label1.Name = "Label1"
        Label1.Size = New Size(67, 28)
        Label1.TabIndex = 1
        Label1.Text = "GrNo:"
        ' 
        ' btnSearch
        ' 
        btnSearch.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btnSearch.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnSearch.Location = New Point(465, 108)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(120, 40)
        btnSearch.TabIndex = 2
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = False
        ' 
        ' txtName
        ' 
        txtName.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        txtName.Location = New Point(196, 187)
        txtName.Name = "txtName"
        txtName.Size = New Size(180, 27)
        txtName.TabIndex = 3
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        Label2.ForeColor = Color.Transparent
        Label2.Location = New Point(111, 187)
        Label2.Name = "Label2"
        Label2.Size = New Size(62, 23)
        Label2.TabIndex = 4
        Label2.Text = "Name:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        Label3.ForeColor = Color.Transparent
        Label3.Location = New Point(89, 254)
        Label3.Name = "Label3"
        Label3.Size = New Size(90, 23)
        Label3.TabIndex = 5
        Label3.Text = "FirstTerm:"
        ' 
        ' txtFirstTerm
        ' 
        txtFirstTerm.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        txtFirstTerm.Location = New Point(196, 254)
        txtFirstTerm.Name = "txtFirstTerm"
        txtFirstTerm.Size = New Size(180, 27)
        txtFirstTerm.TabIndex = 6
        ' 
        ' txtSecondTerm
        ' 
        txtSecondTerm.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        txtSecondTerm.Location = New Point(196, 302)
        txtSecondTerm.Name = "txtSecondTerm"
        txtSecondTerm.Size = New Size(180, 27)
        txtSecondTerm.TabIndex = 7
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        Label4.ForeColor = Color.Transparent
        Label4.Location = New Point(69, 306)
        Label4.Name = "Label4"
        Label4.Size = New Size(113, 23)
        Label4.TabIndex = 8
        Label4.Text = "SecondTerm:"
        ' 
        ' txtThirdTerm
        ' 
        txtThirdTerm.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        txtThirdTerm.Location = New Point(497, 254)
        txtThirdTerm.Name = "txtThirdTerm"
        txtThirdTerm.Size = New Size(180, 27)
        txtThirdTerm.TabIndex = 10
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        Label5.ForeColor = SystemColors.Control
        Label5.Location = New Point(395, 257)
        Label5.Name = "Label5"
        Label5.Size = New Size(98, 23)
        Label5.TabIndex = 9
        Label5.Text = "ThirdTerm:"
        ' 
        ' txtForthTerm
        ' 
        txtForthTerm.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        txtForthTerm.Location = New Point(502, 298)
        txtForthTerm.Name = "txtForthTerm"
        txtForthTerm.Size = New Size(180, 27)
        txtForthTerm.TabIndex = 12
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        Label6.ForeColor = SystemColors.Control
        Label6.Location = New Point(395, 305)
        Label6.Name = "Label6"
        Label6.Size = New Size(98, 23)
        Label6.TabIndex = 11
        Label6.Text = "ForthTerm:"
        ' 
        ' txtBalance
        ' 
        txtBalance.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        txtBalance.Location = New Point(734, 34)
        txtBalance.Name = "txtBalance"
        txtBalance.Size = New Size(180, 27)
        txtBalance.TabIndex = 14
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        Label7.ForeColor = SystemColors.Control
        Label7.Location = New Point(647, 35)
        Label7.Name = "Label7"
        Label7.Size = New Size(76, 23)
        Label7.TabIndex = 13
        Label7.Text = "Balance:"
        ' 
        ' txtTotalFee
        ' 
        txtTotalFee.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        txtTotalFee.Location = New Point(734, 83)
        txtTotalFee.Name = "txtTotalFee"
        txtTotalFee.Size = New Size(180, 27)
        txtTotalFee.TabIndex = 16
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.Transparent
        Label8.Font = New Font("Segoe UI", 10.2F, FontStyle.Bold)
        Label8.ForeColor = SystemColors.Control
        Label8.Location = New Point(647, 84)
        Label8.Name = "Label8"
        Label8.Size = New Size(81, 23)
        Label8.TabIndex = 15
        Label8.Text = "TotalFee:"
        Label8.TextAlign = ContentAlignment.TopCenter
        ' 
        ' btnProceed
        ' 
        btnProceed.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btnProceed.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnProceed.Location = New Point(209, 52)
        btnProceed.Name = "btnProceed"
        btnProceed.Size = New Size(119, 50)
        btnProceed.TabIndex = 17
        btnProceed.Text = "Proceed"
        btnProceed.UseVisualStyleBackColor = False
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btnBack.Font = New Font("Segoe UI", 9F, FontStyle.Bold)
        btnBack.Location = New Point(43, 52)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(119, 50)
        btnBack.TabIndex = 18
        btnBack.Text = "Back"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.Transparent
        Label9.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = SystemColors.Control
        Label9.Location = New Point(138, 49)
        Label9.Name = "Label9"
        Label9.Size = New Size(558, 38)
        Label9.TabIndex = 19
        Label9.Text = "Blessing School Fee Management System"
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = Color.Black
        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {MenuToolStripMenuItem, HelpToolStripMenuItem, ExitToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(935, 28)
        MenuStrip1.TabIndex = 20
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' MenuToolStripMenuItem
        ' 
        MenuToolStripMenuItem.DropDownItems.AddRange(New ToolStripItem() {AddStudentToolStripMenuItem, UpdateFeeToolStripMenuItem, DueFeesToolStripMenuItem, LogOutToolStripMenuItem, GetBillToolStripMenuItem})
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
        ' GetBillToolStripMenuItem
        ' 
        GetBillToolStripMenuItem.Name = "GetBillToolStripMenuItem"
        GetBillToolStripMenuItem.Size = New Size(175, 26)
        GetBillToolStripMenuItem.Text = "Get Bill"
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
        ' Panel1
        ' 
        Panel1.BackColor = Color.Black
        Panel1.Controls.Add(btnBack)
        Panel1.Controls.Add(btnProceed)
        Panel1.Controls.Add(txtTotalFee)
        Panel1.Controls.Add(Label8)
        Panel1.Controls.Add(txtBalance)
        Panel1.Controls.Add(Label7)
        Panel1.Location = New Point(0, 371)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(945, 174)
        Panel1.TabIndex = 21
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.AppWorkspace
        BackgroundImage = My.Resources.Resources.PaymentDone_6
        ClientSize = New Size(935, 507)
        Controls.Add(Panel1)
        Controls.Add(Label9)
        Controls.Add(txtForthTerm)
        Controls.Add(Label6)
        Controls.Add(txtThirdTerm)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(txtSecondTerm)
        Controls.Add(txtFirstTerm)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(txtName)
        Controls.Add(btnSearch)
        Controls.Add(Label1)
        Controls.Add(txtGrNo)
        Controls.Add(MenuStrip1)
        FormBorderStyle = FormBorderStyle.FixedToolWindow
        MainMenuStrip = MenuStrip1
        Name = "Form2"
        Text = "Fee Update"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents txtGrNo As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnSearch As Button
    Friend WithEvents txtName As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents txtFirstTerm As TextBox
    Friend WithEvents txtSecondTerm As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents txtThirdTerm As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents txtForthTerm As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtBalance As TextBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtTotalFee As TextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents btnProceed As Button
    Friend WithEvents btnBack As Button
    Friend WithEvents Label9 As Label
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents MenuToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AddStudentToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UpdateFeeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogOutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HelpToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ContactDevloperToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents Panel1 As Panel
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DueFeesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents GetBillToolStripMenuItem As ToolStripMenuItem
End Class

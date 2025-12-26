<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form5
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
        txtGrNo = New TextBox()
        btnSearch = New Button()
        btnOpen = New Button()
        MenuStrip1 = New MenuStrip()
        MenuToolStripMenuItem = New ToolStripMenuItem()
        AddStudentToolStripMenuItem = New ToolStripMenuItem()
        UpdateFeeToolStripMenuItem = New ToolStripMenuItem()
        DueFeesToolStripMenuItem = New ToolStripMenuItem()
        LogOutToolStripMenuItem = New ToolStripMenuItem()
        HelpToolStripMenuItem = New ToolStripMenuItem()
        ContactDevloperToolStripMenuItem = New ToolStripMenuItem()
        ExitToolStripMenuItem = New ToolStripMenuItem()
        CType(DataGridView1, ComponentModel.ISupportInitialize).BeginInit()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' DataGridView1
        ' 
        DataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize
        DataGridView1.Location = New Point(83, 122)
        DataGridView1.Name = "DataGridView1"
        DataGridView1.RowHeadersWidth = 51
        DataGridView1.Size = New Size(648, 266)
        DataGridView1.TabIndex = 0
        ' 
        ' txtGrNo
        ' 
        txtGrNo.Location = New Point(188, 61)
        txtGrNo.Name = "txtGrNo"
        txtGrNo.Size = New Size(295, 27)
        txtGrNo.TabIndex = 1
        ' 
        ' btnSearch
        ' 
        btnSearch.Location = New Point(508, 59)
        btnSearch.Name = "btnSearch"
        btnSearch.Size = New Size(94, 29)
        btnSearch.TabIndex = 2
        btnSearch.Text = "Search"
        btnSearch.UseVisualStyleBackColor = True
        ' 
        ' btnOpen
        ' 
        btnOpen.Location = New Point(637, 409)
        btnOpen.Name = "btnOpen"
        btnOpen.Size = New Size(94, 29)
        btnOpen.TabIndex = 3
        btnOpen.Text = "Open"
        btnOpen.UseVisualStyleBackColor = True
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.BackColor = Color.Black
        MenuStrip1.ImageScalingSize = New Size(20, 20)
        MenuStrip1.Items.AddRange(New ToolStripItem() {MenuToolStripMenuItem, HelpToolStripMenuItem, ExitToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(800, 28)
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
        ' Form5
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(800, 450)
        Controls.Add(MenuStrip1)
        Controls.Add(btnOpen)
        Controls.Add(btnSearch)
        Controls.Add(txtGrNo)
        Controls.Add(DataGridView1)
        FormBorderStyle = FormBorderStyle.FixedToolWindow
        Name = "Form5"
        Text = "Bill Tracker"
        CType(DataGridView1, ComponentModel.ISupportInitialize).EndInit()
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents txtGrNo As TextBox
    Friend WithEvents btnSearch As Button
    Friend WithEvents btnOpen As Button
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents MenuToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents AddStudentToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents UpdateFeeToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents DueFeesToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents LogOutToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents HelpToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ContactDevloperToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ExitToolStripMenuItem As ToolStripMenuItem
End Class

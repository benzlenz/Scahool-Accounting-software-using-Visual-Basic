<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form4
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form4))
        lblPassword = New Label()
        Label1 = New Label()
        txtPassword = New TextBox()
        txtUserId = New TextBox()
        btnLogin = New Button()
        Label9 = New Label()
        SuspendLayout()
        ' 
        ' lblPassword
        ' 
        lblPassword.AutoSize = True
        lblPassword.BackColor = Color.Transparent
        lblPassword.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblPassword.ForeColor = Color.Transparent
        lblPassword.Location = New Point(189, 239)
        lblPassword.Name = "lblPassword"
        lblPassword.Size = New Size(106, 28)
        lblPassword.TabIndex = 2
        lblPassword.Text = "Password:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label1.ForeColor = Color.Transparent
        Label1.Location = New Point(189, 171)
        Label1.Name = "Label1"
        Label1.Size = New Size(77, 28)
        Label1.TabIndex = 3
        Label1.Text = "UserId:"
        ' 
        ' txtPassword
        ' 
        txtPassword.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        txtPassword.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        txtPassword.Location = New Point(292, 233)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(297, 34)
        txtPassword.TabIndex = 6
        ' 
        ' txtUserId
        ' 
        txtUserId.BackColor = Color.FromArgb(CByte(255), CByte(192), CByte(128))
        txtUserId.Font = New Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        txtUserId.Location = New Point(272, 165)
        txtUserId.Name = "txtUserId"
        txtUserId.Size = New Size(317, 34)
        txtUserId.TabIndex = 7
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.FromArgb(CByte(255), CByte(128), CByte(0))
        btnLogin.Font = New Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        btnLogin.Location = New Point(469, 331)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(120, 44)
        btnLogin.TabIndex = 8
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.Transparent
        Label9.Font = New Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        Label9.ForeColor = SystemColors.Control
        Label9.Location = New Point(132, 75)
        Label9.Name = "Label9"
        Label9.Size = New Size(558, 38)
        Label9.TabIndex = 20
        Label9.Text = "Blessing School Fee Management System"
        ' 
        ' Form4
        ' 
        AutoScaleDimensions = New SizeF(8F, 20F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = CType(resources.GetObject("$this.BackgroundImage"), Image)
        ClientSize = New Size(800, 450)
        Controls.Add(Label9)
        Controls.Add(btnLogin)
        Controls.Add(txtUserId)
        Controls.Add(txtPassword)
        Controls.Add(Label1)
        Controls.Add(lblPassword)
        FormBorderStyle = FormBorderStyle.FixedToolWindow
        Name = "Form4"
        Text = "LogIn"
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents lblPassword As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtUserId As TextBox
    Friend WithEvents btnLogin As Button
    Friend WithEvents Label9 As Label
End Class

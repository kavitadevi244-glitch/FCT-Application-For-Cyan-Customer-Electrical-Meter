<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.grpbox_login = New System.Windows.Forms.GroupBox()
        Me.lbl_filldetails = New System.Windows.Forms.Label()
        Me.lbl_forgot_pass = New System.Windows.Forms.Label()
        Me.lbl_change_pass = New System.Windows.Forms.Label()
        Me.btn_exit = New System.Windows.Forms.Button()
        Me.btn_login = New System.Windows.Forms.Button()
        Me.lbl_hdr_password = New System.Windows.Forms.Label()
        Me.lbl_hdr_emp_id = New System.Windows.Forms.Label()
        Me.txtbox_password = New System.Windows.Forms.TextBox()
        Me.txtbox_emp_id = New System.Windows.Forms.TextBox()
        Me.grpbox_login.SuspendLayout()
        Me.SuspendLayout()
        '
        'grpbox_login
        '
        Me.grpbox_login.BackColor = System.Drawing.Color.SeaGreen
        Me.grpbox_login.Controls.Add(Me.lbl_filldetails)
        Me.grpbox_login.Controls.Add(Me.lbl_forgot_pass)
        Me.grpbox_login.Controls.Add(Me.lbl_change_pass)
        Me.grpbox_login.Controls.Add(Me.btn_exit)
        Me.grpbox_login.Controls.Add(Me.btn_login)
        Me.grpbox_login.Controls.Add(Me.lbl_hdr_password)
        Me.grpbox_login.Controls.Add(Me.lbl_hdr_emp_id)
        Me.grpbox_login.Controls.Add(Me.txtbox_password)
        Me.grpbox_login.Controls.Add(Me.txtbox_emp_id)
        Me.grpbox_login.Font = New System.Drawing.Font("Times New Roman", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.grpbox_login.ForeColor = System.Drawing.Color.SandyBrown
        Me.grpbox_login.Location = New System.Drawing.Point(11, 14)
        Me.grpbox_login.Name = "grpbox_login"
        Me.grpbox_login.Size = New System.Drawing.Size(407, 255)
        Me.grpbox_login.TabIndex = 99
        Me.grpbox_login.TabStop = False
        Me.grpbox_login.Text = "Login"
        '
        'lbl_filldetails
        '
        Me.lbl_filldetails.AutoSize = True
        Me.lbl_filldetails.Font = New System.Drawing.Font("Times New Roman", 11.25!, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_filldetails.ForeColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.lbl_filldetails.Location = New System.Drawing.Point(96, 28)
        Me.lbl_filldetails.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbl_filldetails.Name = "lbl_filldetails"
        Me.lbl_filldetails.Size = New System.Drawing.Size(239, 17)
        Me.lbl_filldetails.TabIndex = 20
        Me.lbl_filldetails.Text = "Fill all details to proceed to next step"
        '
        'lbl_forgot_pass
        '
        Me.lbl_forgot_pass.AutoSize = True
        Me.lbl_forgot_pass.Font = New System.Drawing.Font("Times New Roman", 9.75!, CType((System.Drawing.FontStyle.Italic Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_forgot_pass.ForeColor = System.Drawing.Color.DodgerBlue
        Me.lbl_forgot_pass.Location = New System.Drawing.Point(250, 208)
        Me.lbl_forgot_pass.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbl_forgot_pass.Name = "lbl_forgot_pass"
        Me.lbl_forgot_pass.Size = New System.Drawing.Size(108, 15)
        Me.lbl_forgot_pass.TabIndex = 17
        Me.lbl_forgot_pass.Text = "Forgot Password?"
        '
        'lbl_change_pass
        '
        Me.lbl_change_pass.AutoSize = True
        Me.lbl_change_pass.Font = New System.Drawing.Font("Times New Roman", 9.75!, CType((System.Drawing.FontStyle.Italic Or System.Drawing.FontStyle.Underline), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_change_pass.ForeColor = System.Drawing.Color.DodgerBlue
        Me.lbl_change_pass.Location = New System.Drawing.Point(96, 207)
        Me.lbl_change_pass.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbl_change_pass.Name = "lbl_change_pass"
        Me.lbl_change_pass.Size = New System.Drawing.Size(106, 15)
        Me.lbl_change_pass.TabIndex = 16
        Me.lbl_change_pass.Text = "Change Password"
        '
        'btn_exit
        '
        Me.btn_exit.BackColor = System.Drawing.Color.Snow
        Me.btn_exit.Font = New System.Drawing.Font("Times New Roman", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_exit.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.btn_exit.Location = New System.Drawing.Point(254, 158)
        Me.btn_exit.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btn_exit.Name = "btn_exit"
        Me.btn_exit.Size = New System.Drawing.Size(93, 32)
        Me.btn_exit.TabIndex = 15
        Me.btn_exit.Text = "Exit"
        Me.btn_exit.UseVisualStyleBackColor = False
        '
        'btn_login
        '
        Me.btn_login.BackColor = System.Drawing.Color.Snow
        Me.btn_login.Font = New System.Drawing.Font("Times New Roman", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btn_login.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.btn_login.Location = New System.Drawing.Point(90, 159)
        Me.btn_login.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.btn_login.Name = "btn_login"
        Me.btn_login.Size = New System.Drawing.Size(89, 32)
        Me.btn_login.TabIndex = 14
        Me.btn_login.Text = "Login"
        Me.btn_login.UseVisualStyleBackColor = False
        '
        'lbl_hdr_password
        '
        Me.lbl_hdr_password.AutoSize = True
        Me.lbl_hdr_password.Font = New System.Drawing.Font("Times New Roman", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_hdr_password.ForeColor = System.Drawing.Color.SandyBrown
        Me.lbl_hdr_password.Location = New System.Drawing.Point(78, 104)
        Me.lbl_hdr_password.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbl_hdr_password.Name = "lbl_hdr_password"
        Me.lbl_hdr_password.Size = New System.Drawing.Size(70, 24)
        Me.lbl_hdr_password.TabIndex = 12
        Me.lbl_hdr_password.Text = "Name:"
        '
        'lbl_hdr_emp_id
        '
        Me.lbl_hdr_emp_id.AutoSize = True
        Me.lbl_hdr_emp_id.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbl_hdr_emp_id.ForeColor = System.Drawing.Color.SandyBrown
        Me.lbl_hdr_emp_id.Location = New System.Drawing.Point(71, 65)
        Me.lbl_hdr_emp_id.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.lbl_hdr_emp_id.Name = "lbl_hdr_emp_id"
        Me.lbl_hdr_emp_id.Size = New System.Drawing.Size(98, 19)
        Me.lbl_hdr_emp_id.TabIndex = 11
        Me.lbl_hdr_emp_id.Text = "Employee Id:"
        '
        'txtbox_password
        '
        Me.txtbox_password.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtbox_password.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.txtbox_password.Location = New System.Drawing.Point(185, 105)
        Me.txtbox_password.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtbox_password.Name = "txtbox_password"
        Me.txtbox_password.PasswordChar = Global.Microsoft.VisualBasic.ChrW(42)
        Me.txtbox_password.Size = New System.Drawing.Size(164, 26)
        Me.txtbox_password.TabIndex = 10
        Me.txtbox_password.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'txtbox_emp_id
        '
        Me.txtbox_emp_id.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.txtbox_emp_id.ForeColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.txtbox_emp_id.Location = New System.Drawing.Point(184, 64)
        Me.txtbox_emp_id.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.txtbox_emp_id.Name = "txtbox_emp_id"
        Me.txtbox_emp_id.Size = New System.Drawing.Size(164, 26)
        Me.txtbox_emp_id.TabIndex = 9
        Me.txtbox_emp_id.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.ClientSize = New System.Drawing.Size(429, 283)
        Me.Controls.Add(Me.grpbox_login)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Form1"
        Me.grpbox_login.ResumeLayout(False)
        Me.grpbox_login.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents grpbox_login As GroupBox
    Friend WithEvents lbl_filldetails As Label
    Friend WithEvents lbl_forgot_pass As Label
    Friend WithEvents lbl_change_pass As Label
    Friend WithEvents btn_exit As Button
    Friend WithEvents btn_login As Button
    Friend WithEvents lbl_hdr_password As Label
    Friend WithEvents lbl_hdr_emp_id As Label
    Friend WithEvents txtbox_password As TextBox
    Friend WithEvents txtbox_emp_id As TextBox
End Class

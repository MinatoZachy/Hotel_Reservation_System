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
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(Form2))
        Label2 = New Label()
        Label1 = New Label()
        txtPassword = New TextBox()
        txtUsername = New TextBox()
        Label3 = New Label()
        txtConfirmPassword = New TextBox()
        Label4 = New Label()
        Label5 = New Label()
        Label6 = New Label()
        TxtName = New TextBox()
        TxtAddress = New TextBox()
        Button2 = New Button()
        PictureBox1 = New PictureBox()
        Label7 = New Label()
        txtContactInfo = New MaskedTextBox()
        Label8 = New Label()
        Label9 = New Label()
        chkShowPassword = New CheckBox()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label2.Location = New Point(95, 494)
        Label2.Name = "Label2"
        Label2.Size = New Size(96, 19)
        Label2.TabIndex = 6
        Label2.Text = "PASSWORD:"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label1.Location = New Point(96, 440)
        Label1.Name = "Label1"
        Label1.Size = New Size(95, 19)
        Label1.TabIndex = 7
        Label1.Text = "USERNAME:"
        ' 
        ' txtPassword
        ' 
        txtPassword.Location = New Point(202, 490)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.Size = New Size(209, 23)
        txtPassword.TabIndex = 5
        ' 
        ' txtUsername
        ' 
        txtUsername.Location = New Point(202, 436)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(209, 23)
        txtUsername.TabIndex = 4
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label3.Location = New Point(29, 544)
        Label3.Name = "Label3"
        Label3.Size = New Size(167, 19)
        Label3.TabIndex = 6
        Label3.Text = "CONFIRM PASSWORD:"
        ' 
        ' txtConfirmPassword
        ' 
        txtConfirmPassword.Location = New Point(202, 540)
        txtConfirmPassword.Name = "txtConfirmPassword"
        txtConfirmPassword.PasswordChar = "*"c
        txtConfirmPassword.Size = New Size(209, 23)
        txtConfirmPassword.TabIndex = 9
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label4.Location = New Point(110, 237)
        Label4.Name = "Label4"
        Label4.Size = New Size(81, 19)
        Label4.TabIndex = 10
        Label4.Text = "Full Name:"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label5.Location = New Point(55, 291)
        Label5.Name = "Label5"
        Label5.Size = New Size(141, 19)
        Label5.TabIndex = 11
        Label5.Text = "Contact Information:"
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label6.Location = New Point(125, 341)
        Label6.Name = "Label6"
        Label6.Size = New Size(66, 19)
        Label6.TabIndex = 12
        Label6.Text = "Address:"
        ' 
        ' TxtName
        ' 
        TxtName.Location = New Point(202, 237)
        TxtName.Name = "TxtName"
        TxtName.Size = New Size(209, 23)
        TxtName.TabIndex = 13
        ' 
        ' TxtAddress
        ' 
        TxtAddress.Location = New Point(202, 337)
        TxtAddress.Name = "TxtAddress"
        TxtAddress.Size = New Size(209, 23)
        TxtAddress.TabIndex = 15
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.FromArgb(CByte(251), CByte(150), CByte(32))
        Button2.Cursor = Cursors.Hand
        Button2.Font = New Font("UniSansRegular", 18F, FontStyle.Regular, GraphicsUnit.Point)
        Button2.Location = New Point(125, 608)
        Button2.Name = "Button2"
        Button2.Size = New Size(240, 60)
        Button2.TabIndex = 8
        Button2.Text = "SIGN UP"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Anchor = AnchorStyles.None
        PictureBox1.BackColor = Color.Transparent
        PictureBox1.Image = My.Resources.Resources.Cyclotel
        PictureBox1.Location = New Point(173, 2)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(143, 139)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 16
        PictureBox1.TabStop = False
        ' 
        ' Label7
        ' 
        Label7.Anchor = AnchorStyles.None
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("UniSansRegular", 24F, FontStyle.Regular, GraphicsUnit.Point)
        Label7.ForeColor = Color.Black
        Label7.Location = New Point(101, 167)
        Label7.Margin = New Padding(4, 0, 4, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(310, 38)
        Label7.TabIndex = 17
        Label7.Text = "BASIC INFORMATION"
        Label7.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' txtContactInfo
        ' 
        txtContactInfo.Location = New Point(202, 287)
        txtContactInfo.Name = "txtContactInfo"
        txtContactInfo.Size = New Size(209, 23)
        txtContactInfo.TabIndex = 18
        ' 
        ' Label8
        ' 
        Label8.Anchor = AnchorStyles.None
        Label8.AutoSize = True
        Label8.BackColor = Color.Transparent
        Label8.Font = New Font("UniSansRegular", 24F, FontStyle.Regular, GraphicsUnit.Point)
        Label8.ForeColor = Color.Black
        Label8.Location = New Point(182, 376)
        Label8.Margin = New Padding(4, 0, 4, 0)
        Label8.Name = "Label8"
        Label8.Size = New Size(134, 38)
        Label8.TabIndex = 17
        Label8.Text = "SIGN UP"
        Label8.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.Cursor = Cursors.Hand
        Label9.Font = New Font("UniSansRegular", 11.9999981F, FontStyle.Underline, GraphicsUnit.Point)
        Label9.Location = New Point(134, 678)
        Label9.Name = "Label9"
        Label9.Size = New Size(211, 19)
        Label9.TabIndex = 19
        Label9.Text = "Already a member? Login Here"
        ' 
        ' chkShowPassword
        ' 
        chkShowPassword.AutoSize = True
        chkShowPassword.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        chkShowPassword.Location = New Point(202, 579)
        chkShowPassword.Name = "chkShowPassword"
        chkShowPassword.Size = New Size(131, 23)
        chkShowPassword.TabIndex = 20
        chkShowPassword.Text = "Show Password"
        chkShowPassword.UseVisualStyleBackColor = True
        ' 
        ' Form2
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = SystemColors.Control
        ClientSize = New Size(484, 711)
        Controls.Add(chkShowPassword)
        Controls.Add(Label9)
        Controls.Add(txtContactInfo)
        Controls.Add(Label8)
        Controls.Add(Label7)
        Controls.Add(PictureBox1)
        Controls.Add(TxtAddress)
        Controls.Add(TxtName)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(txtConfirmPassword)
        Controls.Add(Button2)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtPassword)
        Controls.Add(txtUsername)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        Name = "Form2"
        StartPosition = FormStartPosition.CenterParent
        Text = "Cyclotel Sign Up"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents txtConfirmPassword As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents TxtName As TextBox
    Friend WithEvents TxtAddress As TextBox
    Friend WithEvents Button2 As Button
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label7 As Label
    Friend WithEvents txtContactInfo As MaskedTextBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents chkShowPassword As CheckBox
End Class

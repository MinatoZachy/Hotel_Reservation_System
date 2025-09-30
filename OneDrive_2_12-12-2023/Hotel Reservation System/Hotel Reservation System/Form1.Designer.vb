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
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(Form1))
        txtUsername = New TextBox()
        txtPassword = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Button2 = New Button()
        Label3 = New Label()
        Cyclotel = New PictureBox()
        Label4 = New Label()
        Label5 = New Label()
        PictureBox1 = New PictureBox()
        PictureBox2 = New PictureBox()
        chkShowPassword = New CheckBox()
        Label6 = New Label()
        Label7 = New Label()
        CType(Cyclotel, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' txtUsername
        ' 
        txtUsername.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtUsername.Location = New Point(274, 183)
        txtUsername.Margin = New Padding(4, 3, 4, 3)
        txtUsername.Name = "txtUsername"
        txtUsername.PlaceholderText = "Enter Username..."
        txtUsername.Size = New Size(294, 27)
        txtUsername.TabIndex = 1
        ' 
        ' txtPassword
        ' 
        txtPassword.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtPassword.Location = New Point(273, 252)
        txtPassword.Margin = New Padding(4, 3, 4, 3)
        txtPassword.Name = "txtPassword"
        txtPassword.PasswordChar = "*"c
        txtPassword.PlaceholderText = "Enter Password..."
        txtPassword.Size = New Size(295, 27)
        txtPassword.TabIndex = 2
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label1.Location = New Point(312, 150)
        Label1.Margin = New Padding(4, 0, 4, 0)
        Label1.Name = "Label1"
        Label1.Size = New Size(95, 19)
        Label1.TabIndex = 3
        Label1.Text = "USERNAME:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label2.Location = New Point(312, 220)
        Label2.Margin = New Padding(4, 0, 4, 0)
        Label2.Name = "Label2"
        Label2.Size = New Size(96, 19)
        Label2.TabIndex = 3
        Label2.Text = "PASSWORD:"
        ' 
        ' Button2
        ' 
        Button2.BackColor = Color.FromArgb(CByte(251), CByte(150), CByte(32))
        Button2.Cursor = Cursors.Hand
        Button2.Font = New Font("UniSansRegular", 18F, FontStyle.Regular, GraphicsUnit.Point)
        Button2.ForeColor = Color.White
        Button2.Location = New Point(273, 332)
        Button2.Margin = New Padding(4, 3, 4, 3)
        Button2.Name = "Button2"
        Button2.Size = New Size(295, 65)
        Button2.TabIndex = 0
        Button2.Text = "LOGIN"
        Button2.UseVisualStyleBackColor = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.Cursor = Cursors.Hand
        Label3.Font = New Font("Segoe UI", 9F, FontStyle.Underline, GraphicsUnit.Point)
        Label3.Location = New Point(397, 115)
        Label3.Margin = New Padding(4, 0, 4, 0)
        Label3.Name = "Label3"
        Label3.Size = New Size(174, 15)
        Label3.TabIndex = 4
        Label3.Text = "Don't have an account? Sign up"
        ' 
        ' Cyclotel
        ' 
        Cyclotel.BackColor = Color.Transparent
        Cyclotel.Image = My.Resources.Resources.Cyclotel
        Cyclotel.Location = New Point(51, 33)
        Cyclotel.Margin = New Padding(4, 3, 4, 3)
        Cyclotel.Name = "Cyclotel"
        Cyclotel.Size = New Size(154, 151)
        Cyclotel.SizeMode = PictureBoxSizeMode.Zoom
        Cyclotel.TabIndex = 5
        Cyclotel.TabStop = False
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("UniSansRegular", 20F, FontStyle.Regular, GraphicsUnit.Point)
        Label4.ForeColor = Color.White
        Label4.Location = New Point(5, 212)
        Label4.Margin = New Padding(4, 0, 4, 0)
        Label4.Name = "Label4"
        Label4.Size = New Size(240, 96)
        Label4.TabIndex = 6
        Label4.Text = "Welcome to the" & vbCrLf & "Cyclotel Reservation" & vbCrLf & "System!"
        Label4.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("UniSansRegular", 10F, FontStyle.Regular, GraphicsUnit.Point)
        Label5.ForeColor = Color.White
        Label5.Location = New Point(129, 347)
        Label5.Margin = New Padding(4, 0, 4, 0)
        Label5.Name = "Label5"
        Label5.Size = New Size(116, 85)
        Label5.TabIndex = 6
        Label5.Text = "DEVELOPED BY:" & vbCrLf & "Ildefonso Santos IV" & vbCrLf & "Zachary Guinto" & vbCrLf & "Luis Barucyclops" & vbCrLf & "Aldriann Lim"
        Label5.TextAlign = ContentAlignment.MiddleRight
        ' 
        ' PictureBox1
        ' 
        PictureBox1.Image = My.Resources.Resources.user_fill
        PictureBox1.Location = New Point(286, 148)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(19, 21)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 7
        PictureBox1.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.Image = My.Resources.Resources.lock_fill
        PictureBox2.Location = New Point(286, 220)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(19, 21)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 8
        PictureBox2.TabStop = False
        ' 
        ' chkShowPassword
        ' 
        chkShowPassword.AutoSize = True
        chkShowPassword.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        chkShowPassword.Location = New Point(286, 288)
        chkShowPassword.Name = "chkShowPassword"
        chkShowPassword.Size = New Size(131, 23)
        chkShowPassword.TabIndex = 9
        chkShowPassword.Text = "Show Password"
        chkShowPassword.UseVisualStyleBackColor = True
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("UniSansRegular", 10F, FontStyle.Regular, GraphicsUnit.Point)
        Label6.ForeColor = Color.White
        Label6.Location = New Point(5, 398)
        Label6.Margin = New Padding(4, 0, 4, 0)
        Label6.Name = "Label6"
        Label6.Size = New Size(108, 34)
        Label6.TabIndex = 6
        Label6.Text = "BSIT 2-3" & vbCrLf & "S.Y. 2023 - 2024"
        Label6.TextAlign = ContentAlignment.MiddleLeft
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("UniSansRegular", 24F, FontStyle.Regular, GraphicsUnit.Point)
        Label7.ForeColor = Color.Black
        Label7.Location = New Point(295, 19)
        Label7.Margin = New Padding(4, 0, 4, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(237, 76)
        Label7.TabIndex = 6
        Label7.Text = "LOGIN TO YOUR" & vbCrLf & "ACCOUNT"
        Label7.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Form1
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(584, 441)
        Controls.Add(chkShowPassword)
        Controls.Add(PictureBox2)
        Controls.Add(PictureBox1)
        Controls.Add(Label6)
        Controls.Add(Label5)
        Controls.Add(Label7)
        Controls.Add(Label4)
        Controls.Add(Cyclotel)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtPassword)
        Controls.Add(txtUsername)
        Controls.Add(Button2)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Margin = New Padding(4, 3, 4, 3)
        MaximizeBox = False
        Name = "Form1"
        StartPosition = FormStartPosition.CenterParent
        Text = "Cyclotel Login"
        CType(Cyclotel, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Button2 As Button
    Friend WithEvents Label3 As Label
    Friend WithEvents Cyclotel As PictureBox
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents chkShowPassword As CheckBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
End Class

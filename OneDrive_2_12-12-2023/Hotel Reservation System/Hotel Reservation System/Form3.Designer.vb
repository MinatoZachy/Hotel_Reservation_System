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
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(Form3))
        OneEyedRetreat = New PictureBox()
        PictureBox2 = New PictureBox()
        Label7 = New Label()
        VisionaryVistaSuite = New PictureBox()
        TitanTranquilityRoom = New PictureBox()
        LogOut = New Label()
        CType(OneEyedRetreat, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(VisionaryVistaSuite, ComponentModel.ISupportInitialize).BeginInit()
        CType(TitanTranquilityRoom, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' OneEyedRetreat
        ' 
        OneEyedRetreat.BackColor = Color.Transparent
        OneEyedRetreat.Cursor = Cursors.Hand
        OneEyedRetreat.Image = My.Resources.Resources.One_Eyed_Retreat
        OneEyedRetreat.Location = New Point(2, 118)
        OneEyedRetreat.Name = "OneEyedRetreat"
        OneEyedRetreat.Size = New Size(789, 251)
        OneEyedRetreat.SizeMode = PictureBoxSizeMode.Zoom
        OneEyedRetreat.TabIndex = 0
        OneEyedRetreat.TabStop = False
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.Transparent
        PictureBox2.Image = My.Resources.Resources.Cyclotel
        PictureBox2.Location = New Point(2, -2)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(118, 119)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 1
        PictureBox2.TabStop = False
        ' 
        ' Label7
        ' 
        Label7.Anchor = AnchorStyles.None
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("UniSansRegular", 48F, FontStyle.Regular, GraphicsUnit.Point)
        Label7.ForeColor = Color.Black
        Label7.Location = New Point(108, 35)
        Label7.Margin = New Padding(4, 0, 4, 0)
        Label7.Name = "Label7"
        Label7.Size = New Size(663, 77)
        Label7.TabIndex = 18
        Label7.Text = "Choose Your Room Type"
        Label7.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' VisionaryVistaSuite
        ' 
        VisionaryVistaSuite.Cursor = Cursors.Hand
        VisionaryVistaSuite.Image = My.Resources.Resources.Visionary_Vista_Suite
        VisionaryVistaSuite.Location = New Point(2, 373)
        VisionaryVistaSuite.Name = "VisionaryVistaSuite"
        VisionaryVistaSuite.Size = New Size(789, 251)
        VisionaryVistaSuite.SizeMode = PictureBoxSizeMode.Zoom
        VisionaryVistaSuite.TabIndex = 19
        VisionaryVistaSuite.TabStop = False
        ' 
        ' TitanTranquilityRoom
        ' 
        TitanTranquilityRoom.Cursor = Cursors.Hand
        TitanTranquilityRoom.Image = My.Resources.Resources.Titan_s_Tranquility_Room
        TitanTranquilityRoom.Location = New Point(2, 629)
        TitanTranquilityRoom.Name = "TitanTranquilityRoom"
        TitanTranquilityRoom.Size = New Size(789, 251)
        TitanTranquilityRoom.SizeMode = PictureBoxSizeMode.Zoom
        TitanTranquilityRoom.TabIndex = 20
        TitanTranquilityRoom.TabStop = False
        ' 
        ' LogOut
        ' 
        LogOut.AutoSize = True
        LogOut.Cursor = Cursors.Hand
        LogOut.Font = New Font("UniSansRegular", 20F, FontStyle.Underline, GraphicsUnit.Point)
        LogOut.Location = New Point(334, 895)
        LogOut.Name = "LogOut"
        LogOut.Size = New Size(120, 32)
        LogOut.TabIndex = 21
        LogOut.Text = "LOG OUT"
        ' 
        ' Form3
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(789, 936)
        Controls.Add(LogOut)
        Controls.Add(TitanTranquilityRoom)
        Controls.Add(VisionaryVistaSuite)
        Controls.Add(PictureBox2)
        Controls.Add(OneEyedRetreat)
        Controls.Add(Label7)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        Name = "Form3"
        StartPosition = FormStartPosition.CenterParent
        Text = "Choose your Cyclotel Room"
        CType(OneEyedRetreat, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(VisionaryVistaSuite, ComponentModel.ISupportInitialize).EndInit()
        CType(TitanTranquilityRoom, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents OneEyedRetreat As PictureBox
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents Label7 As Label
    Friend WithEvents VisionaryVistaSuite As PictureBox
    Friend WithEvents TitanTranquilityRoom As PictureBox
    Friend WithEvents LogOut As Label
End Class

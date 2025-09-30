<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form6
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
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(Form6))
        Status = New Label()
        Price = New Label()
        Reserve = New Button()
        EndDate = New DateTimePicker()
        StartDate = New DateTimePicker()
        PictureBox1 = New PictureBox()
        Label1 = New Label()
        Label2 = New Label()
        PictureBox2 = New PictureBox()
        PictureBox3 = New PictureBox()
        Label3 = New Label()
        Label4 = New Label()
        Label5 = New Label()
        Gallery = New PictureBox()
        LeftArrow = New PictureBox()
        RightArrow = New PictureBox()
        Label6 = New Label()
        Label7 = New Label()
        PictureBox5 = New PictureBox()
        PictureBox6 = New PictureBox()
        PictureBox7 = New PictureBox()
        PictureBox8 = New PictureBox()
        PictureBox9 = New PictureBox()
        PictureBox10 = New PictureBox()
        PictureBox11 = New PictureBox()
        Label8 = New Label()
        Label9 = New Label()
        Label10 = New Label()
        Label11 = New Label()
        Label12 = New Label()
        Label13 = New Label()
        Label14 = New Label()
        Label15 = New Label()
        Label16 = New Label()
        ChooseAnotherRoom = New Label()
        CType(PictureBox1, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).BeginInit()
        CType(Gallery, ComponentModel.ISupportInitialize).BeginInit()
        CType(LeftArrow, ComponentModel.ISupportInitialize).BeginInit()
        CType(RightArrow, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox7, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox8, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox9, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox10, ComponentModel.ISupportInitialize).BeginInit()
        CType(PictureBox11, ComponentModel.ISupportInitialize).BeginInit()
        SuspendLayout()
        ' 
        ' Status
        ' 
        Status.AutoSize = True
        Status.BackColor = Color.Transparent
        Status.Font = New Font("UniSansRegular", 11.9999981F, FontStyle.Underline, GraphicsUnit.Point)
        Status.ForeColor = Color.White
        Status.Location = New Point(538, 203)
        Status.Name = "Status"
        Status.Size = New Size(71, 19)
        Status.TabIndex = 9
        Status.Text = "STATUS: "
        ' 
        ' Price
        ' 
        Price.AutoSize = True
        Price.BackColor = Color.Transparent
        Price.Font = New Font("UniSansRegular", 32F, FontStyle.Bold, GraphicsUnit.Point)
        Price.ForeColor = Color.White
        Price.Location = New Point(533, 133)
        Price.Name = "Price"
        Price.Size = New Size(0, 52)
        Price.TabIndex = 8
        ' 
        ' Reserve
        ' 
        Reserve.BackColor = Color.FromArgb(CByte(18), CByte(32), CByte(41))
        Reserve.Cursor = Cursors.Hand
        Reserve.Font = New Font("UniSansRegular", 16F, FontStyle.Regular, GraphicsUnit.Point)
        Reserve.ForeColor = SystemColors.Control
        Reserve.Location = New Point(538, 230)
        Reserve.Name = "Reserve"
        Reserve.Size = New Size(223, 64)
        Reserve.TabIndex = 7
        Reserve.Text = "RESERVE"
        Reserve.UseVisualStyleBackColor = False
        ' 
        ' EndDate
        ' 
        EndDate.CalendarFont = New Font("UniSansRegular", 9F, FontStyle.Regular, GraphicsUnit.Point)
        EndDate.CalendarMonthBackground = Color.Transparent
        EndDate.CalendarTitleBackColor = Color.DarkOrange
        EndDate.Font = New Font("UniSansRegular", 9F, FontStyle.Regular, GraphicsUnit.Point)
        EndDate.Location = New Point(357, 35)
        EndDate.Name = "EndDate"
        EndDate.Size = New Size(200, 22)
        EndDate.TabIndex = 6
        ' 
        ' StartDate
        ' 
        StartDate.CalendarFont = New Font("UniSansRegular", 9F, FontStyle.Regular, GraphicsUnit.Point)
        StartDate.CalendarMonthBackground = Color.Transparent
        StartDate.CalendarTitleBackColor = Color.DarkOrange
        StartDate.Font = New Font("UniSansRegular", 9F, FontStyle.Regular, GraphicsUnit.Point)
        StartDate.Location = New Point(106, 35)
        StartDate.Name = "StartDate"
        StartDate.Size = New Size(200, 22)
        StartDate.TabIndex = 5
        ' 
        ' PictureBox1
        ' 
        PictureBox1.BackColor = Color.Transparent
        PictureBox1.Image = My.Resources.Resources.Cyclotel
        PictureBox1.Location = New Point(0, -1)
        PictureBox1.Name = "PictureBox1"
        PictureBox1.Size = New Size(78, 62)
        PictureBox1.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox1.TabIndex = 10
        PictureBox1.TabStop = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label1.ForeColor = Color.White
        Label1.Location = New Point(153, 11)
        Label1.Name = "Label1"
        Label1.Size = New Size(99, 19)
        Label1.TabIndex = 11
        Label1.Text = "START DATE:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(422, 11)
        Label2.Name = "Label2"
        Label2.Size = New Size(83, 19)
        Label2.TabIndex = 11
        Label2.Text = "END DATE:"
        ' 
        ' PictureBox2
        ' 
        PictureBox2.BackColor = Color.Transparent
        PictureBox2.Image = My.Resources.Resources.calendar_check_fill
        PictureBox2.Location = New Point(117, 5)
        PictureBox2.Name = "PictureBox2"
        PictureBox2.Size = New Size(37, 27)
        PictureBox2.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox2.TabIndex = 12
        PictureBox2.TabStop = False
        ' 
        ' PictureBox3
        ' 
        PictureBox3.BackColor = Color.Transparent
        PictureBox3.Image = My.Resources.Resources.calendar_close_fill
        PictureBox3.Location = New Point(379, 5)
        PictureBox3.Name = "PictureBox3"
        PictureBox3.Size = New Size(37, 27)
        PictureBox3.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox3.TabIndex = 12
        PictureBox3.TabStop = False
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("UniSansRegular", 11.9999981F, FontStyle.Bold, GraphicsUnit.Point)
        Label3.Location = New Point(589, 13)
        Label3.Name = "Label3"
        Label3.Size = New Size(183, 19)
        Label3.TabIndex = 13
        Label3.Text = "Questions? Need Help?"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("UniSansRegular", 11.9999981F, FontStyle.Regular, GraphicsUnit.Point)
        Label4.Location = New Point(594, 33)
        Label4.Name = "Label4"
        Label4.Size = New Size(167, 19)
        Label4.TabIndex = 13
        Label4.Text = "Call us on (+63) 8-7000"
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        Label5.ForeColor = Color.White
        Label5.Location = New Point(538, 184)
        Label5.Name = "Label5"
        Label5.Size = New Size(158, 19)
        Label5.TabIndex = 14
        Label5.Text = "Php 1,599.99 per night"
        ' 
        ' Gallery
        ' 
        Gallery.Image = My.Resources.Resources.OG_Titan_s_Tranquility_Room
        Gallery.Location = New Point(70, 127)
        Gallery.Name = "Gallery"
        Gallery.Size = New Size(382, 245)
        Gallery.SizeMode = PictureBoxSizeMode.Zoom
        Gallery.TabIndex = 15
        Gallery.TabStop = False
        ' 
        ' LeftArrow
        ' 
        LeftArrow.BackColor = Color.Transparent
        LeftArrow.Cursor = Cursors.Hand
        LeftArrow.Image = My.Resources.Resources.arrow_left_s_line
        LeftArrow.Location = New Point(6, 220)
        LeftArrow.Name = "LeftArrow"
        LeftArrow.Size = New Size(64, 64)
        LeftArrow.SizeMode = PictureBoxSizeMode.AutoSize
        LeftArrow.TabIndex = 16
        LeftArrow.TabStop = False
        ' 
        ' RightArrow
        ' 
        RightArrow.BackColor = Color.Transparent
        RightArrow.Cursor = Cursors.Hand
        RightArrow.Image = My.Resources.Resources.arrow_right_s_line
        RightArrow.Location = New Point(452, 220)
        RightArrow.Name = "RightArrow"
        RightArrow.Size = New Size(64, 64)
        RightArrow.SizeMode = PictureBoxSizeMode.AutoSize
        RightArrow.TabIndex = 17
        RightArrow.TabStop = False
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("UniSansRegular", 26F, FontStyle.Bold, GraphicsUnit.Point)
        Label6.Location = New Point(6, 79)
        Label6.Name = "Label6"
        Label6.Size = New Size(481, 42)
        Label6.TabIndex = 13
        Label6.Text = "TITAN'S TRANQUILITY ROOM"
        ' 
        ' Label7
        ' 
        Label7.AutoSize = True
        Label7.BackColor = Color.Transparent
        Label7.Font = New Font("UniSansRegular", 16F, FontStyle.Bold, GraphicsUnit.Point)
        Label7.Location = New Point(533, 326)
        Label7.Name = "Label7"
        Label7.Size = New Size(248, 26)
        Label7.TabIndex = 13
        Label7.Text = "PACKAGE INCLUSIONS"
        ' 
        ' PictureBox5
        ' 
        PictureBox5.Image = My.Resources.Resources.wifi
        PictureBox5.Location = New Point(539, 360)
        PictureBox5.Name = "PictureBox5"
        PictureBox5.Size = New Size(24, 24)
        PictureBox5.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox5.TabIndex = 18
        PictureBox5.TabStop = False
        ' 
        ' PictureBox6
        ' 
        PictureBox6.Image = My.Resources.Resources.gym
        PictureBox6.Location = New Point(539, 411)
        PictureBox6.Name = "PictureBox6"
        PictureBox6.Size = New Size(24, 24)
        PictureBox6.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox6.TabIndex = 18
        PictureBox6.TabStop = False
        ' 
        ' PictureBox7
        ' 
        PictureBox7.Image = My.Resources.Resources.gamepad
        PictureBox7.Location = New Point(538, 462)
        PictureBox7.Name = "PictureBox7"
        PictureBox7.Size = New Size(24, 24)
        PictureBox7.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox7.TabIndex = 18
        PictureBox7.TabStop = False
        ' 
        ' PictureBox8
        ' 
        PictureBox8.Image = My.Resources.Resources.restaurant
        PictureBox8.Location = New Point(651, 360)
        PictureBox8.Name = "PictureBox8"
        PictureBox8.Size = New Size(24, 24)
        PictureBox8.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox8.TabIndex = 18
        PictureBox8.TabStop = False
        ' 
        ' PictureBox9
        ' 
        PictureBox9.Image = My.Resources.Resources.dryer
        PictureBox9.Location = New Point(651, 411)
        PictureBox9.Name = "PictureBox9"
        PictureBox9.Size = New Size(24, 24)
        PictureBox9.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox9.TabIndex = 18
        PictureBox9.TabStop = False
        ' 
        ' PictureBox10
        ' 
        PictureBox10.Image = My.Resources.Resources.spa
        PictureBox10.Location = New Point(651, 462)
        PictureBox10.Name = "PictureBox10"
        PictureBox10.Size = New Size(24, 24)
        PictureBox10.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox10.TabIndex = 18
        PictureBox10.TabStop = False
        ' 
        ' PictureBox11
        ' 
        PictureBox11.Image = My.Resources.Resources.swimmer
        PictureBox11.Location = New Point(585, 510)
        PictureBox11.Name = "PictureBox11"
        PictureBox11.Size = New Size(24, 24)
        PictureBox11.SizeMode = PictureBoxSizeMode.Zoom
        PictureBox11.TabIndex = 18
        PictureBox11.TabStop = False
        ' 
        ' Label8
        ' 
        Label8.AutoSize = True
        Label8.BackColor = Color.Transparent
        Label8.Font = New Font("UniSansRegular", 8F, FontStyle.Bold, GraphicsUnit.Point)
        Label8.ImageAlign = ContentAlignment.MiddleLeft
        Label8.Location = New Point(565, 367)
        Label8.Name = "Label8"
        Label8.Size = New Size(62, 14)
        Label8.TabIndex = 13
        Label8.Text = "Free Wi-Fi"
        Label8.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label9
        ' 
        Label9.AutoSize = True
        Label9.BackColor = Color.Transparent
        Label9.Font = New Font("UniSansRegular", 8F, FontStyle.Bold, GraphicsUnit.Point)
        Label9.Location = New Point(565, 418)
        Label9.Name = "Label9"
        Label9.Size = New Size(84, 14)
        Label9.TabIndex = 13
        Label9.Text = "Fitness Center"
        ' 
        ' Label10
        ' 
        Label10.AutoSize = True
        Label10.BackColor = Color.Transparent
        Label10.Font = New Font("UniSansRegular", 8F, FontStyle.Bold, GraphicsUnit.Point)
        Label10.Location = New Point(565, 468)
        Label10.Name = "Label10"
        Label10.Size = New Size(82, 14)
        Label10.TabIndex = 13
        Label10.Text = "Entertainment"
        ' 
        ' Label11
        ' 
        Label11.AutoSize = True
        Label11.BackColor = Color.Transparent
        Label11.Font = New Font("UniSansRegular", 8F, FontStyle.Bold, GraphicsUnit.Point)
        Label11.ImageAlign = ContentAlignment.MiddleLeft
        Label11.Location = New Point(677, 367)
        Label11.Name = "Label11"
        Label11.Size = New Size(75, 14)
        Label11.TabIndex = 13
        Label11.Text = "Food Service"
        Label11.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label12
        ' 
        Label12.AutoSize = True
        Label12.BackColor = Color.Transparent
        Label12.Font = New Font("UniSansRegular", 8F, FontStyle.Bold, GraphicsUnit.Point)
        Label12.ImageAlign = ContentAlignment.MiddleLeft
        Label12.Location = New Point(677, 414)
        Label12.Name = "Label12"
        Label12.Size = New Size(94, 14)
        Label12.TabIndex = 13
        Label12.Text = "Laundry Service"
        Label12.TextAlign = ContentAlignment.MiddleCenter
        ' 
        ' Label13
        ' 
        Label13.AutoSize = True
        Label13.BackColor = Color.Transparent
        Label13.Font = New Font("UniSansRegular", 8F, FontStyle.Bold, GraphicsUnit.Point)
        Label13.Location = New Point(677, 468)
        Label13.Name = "Label13"
        Label13.RightToLeft = RightToLeft.No
        Label13.Size = New Size(74, 14)
        Label13.TabIndex = 13
        Label13.Text = "Spa / Sauna"
        ' 
        ' Label14
        ' 
        Label14.AutoSize = True
        Label14.BackColor = Color.Transparent
        Label14.Font = New Font("UniSansRegular", 8F, FontStyle.Bold, GraphicsUnit.Point)
        Label14.Location = New Point(611, 516)
        Label14.Name = "Label14"
        Label14.RightToLeft = RightToLeft.No
        Label14.Size = New Size(91, 14)
        Label14.TabIndex = 13
        Label14.Text = "Swimming Pool"
        ' 
        ' Label15
        ' 
        Label15.AutoSize = True
        Label15.BackColor = Color.Transparent
        Label15.Font = New Font("UniSansRegular", 16F, FontStyle.Bold, GraphicsUnit.Point)
        Label15.Location = New Point(12, 390)
        Label15.Name = "Label15"
        Label15.Size = New Size(155, 26)
        Label15.TabIndex = 13
        Label15.Text = "DESCRIPTION"
        ' 
        ' Label16
        ' 
        Label16.AutoSize = True
        Label16.BackColor = Color.Transparent
        Label16.Font = New Font("UniSansRegular", 9.5F, FontStyle.Bold, GraphicsUnit.Point)
        Label16.Location = New Point(9, 416)
        Label16.Name = "Label16"
        Label16.Size = New Size(572, 128)
        Label16.TabIndex = 13
        Label16.Text = resources.GetString("Label16.Text")
        ' 
        ' ChooseAnotherRoom
        ' 
        ChooseAnotherRoom.AutoSize = True
        ChooseAnotherRoom.BackColor = Color.Transparent
        ChooseAnotherRoom.Cursor = Cursors.Hand
        ChooseAnotherRoom.Font = New Font("UniSansRegular", 11.9999981F, FontStyle.Underline, GraphicsUnit.Point)
        ChooseAnotherRoom.Location = New Point(538, 108)
        ChooseAnotherRoom.Name = "ChooseAnotherRoom"
        ChooseAnotherRoom.Size = New Size(223, 19)
        ChooseAnotherRoom.TabIndex = 36
        ChooseAnotherRoom.Text = "Choose another room? Click here"
        ' 
        ' Form6
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        ClientSize = New Size(784, 561)
        Controls.Add(ChooseAnotherRoom)
        Controls.Add(PictureBox11)
        Controls.Add(PictureBox10)
        Controls.Add(PictureBox9)
        Controls.Add(PictureBox8)
        Controls.Add(PictureBox7)
        Controls.Add(PictureBox6)
        Controls.Add(PictureBox5)
        Controls.Add(RightArrow)
        Controls.Add(LeftArrow)
        Controls.Add(Gallery)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label14)
        Controls.Add(Label13)
        Controls.Add(Label10)
        Controls.Add(Label9)
        Controls.Add(Label12)
        Controls.Add(Label11)
        Controls.Add(Label8)
        Controls.Add(Label16)
        Controls.Add(Label15)
        Controls.Add(Label7)
        Controls.Add(Label6)
        Controls.Add(Label3)
        Controls.Add(PictureBox3)
        Controls.Add(PictureBox2)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(PictureBox1)
        Controls.Add(Status)
        Controls.Add(Price)
        Controls.Add(Reserve)
        Controls.Add(EndDate)
        Controls.Add(StartDate)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        Name = "Form6"
        Text = "Titan's Tranquility Room Reservation"
        CType(PictureBox1, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox2, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox3, ComponentModel.ISupportInitialize).EndInit()
        CType(Gallery, ComponentModel.ISupportInitialize).EndInit()
        CType(LeftArrow, ComponentModel.ISupportInitialize).EndInit()
        CType(RightArrow, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox5, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox6, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox7, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox8, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox9, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox10, ComponentModel.ISupportInitialize).EndInit()
        CType(PictureBox11, ComponentModel.ISupportInitialize).EndInit()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents Status As Label
    Friend WithEvents Price As Label
    Friend WithEvents Reserve As Button
    Friend WithEvents EndDate As DateTimePicker
    Friend WithEvents StartDate As DateTimePicker
    Friend WithEvents PictureBox1 As PictureBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents PictureBox2 As PictureBox
    Friend WithEvents PictureBox3 As PictureBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Gallery As PictureBox
    Friend WithEvents LeftArrow As PictureBox
    Friend WithEvents RightArrow As PictureBox
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents PictureBox5 As PictureBox
    Friend WithEvents PictureBox6 As PictureBox
    Friend WithEvents PictureBox7 As PictureBox
    Friend WithEvents PictureBox8 As PictureBox
    Friend WithEvents PictureBox9 As PictureBox
    Friend WithEvents PictureBox10 As PictureBox
    Friend WithEvents PictureBox11 As PictureBox
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents Label15 As Label
    Friend WithEvents Label16 As Label
    Friend WithEvents ChooseAnotherRoom As Label
End Class

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form13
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
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(Form13))
        MenuStrip1 = New MenuStrip()
        AccountsToolStripMenuItem = New ToolStripMenuItem()
        CustomerToolStripMenuItem = New ToolStripMenuItem()
        RoomToolStripMenuItem = New ToolStripMenuItem()
        ReservationToolStripMenuItem = New ToolStripMenuItem()
        txtSearch = New TextBox()
        Label5 = New Label()
        Label4 = New Label()
        Label3 = New Label()
        Label2 = New Label()
        Label1 = New Label()
        txtCustomerID = New TextBox()
        txtRoomID = New TextBox()
        Update = New Button()
        Search = New Button()
        Delete = New Button()
        Add = New Button()
        Retrieve = New Button()
        ListView1 = New ListView()
        txtTotalPayment = New TextBox()
        Label6 = New Label()
        txtStartDate = New MaskedTextBox()
        txtEndDate = New MaskedTextBox()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.Font = New Font("UniSansRegular", 9F, FontStyle.Regular, GraphicsUnit.Point)
        MenuStrip1.Items.AddRange(New ToolStripItem() {AccountsToolStripMenuItem, CustomerToolStripMenuItem, RoomToolStripMenuItem, ReservationToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1264, 24)
        MenuStrip1.TabIndex = 20
        MenuStrip1.Text = "MenuStrip1"
        ' 
        ' AccountsToolStripMenuItem
        ' 
        AccountsToolStripMenuItem.Name = "AccountsToolStripMenuItem"
        AccountsToolStripMenuItem.Size = New Size(64, 20)
        AccountsToolStripMenuItem.Text = "Accounts"
        ' 
        ' CustomerToolStripMenuItem
        ' 
        CustomerToolStripMenuItem.Name = "CustomerToolStripMenuItem"
        CustomerToolStripMenuItem.Size = New Size(66, 20)
        CustomerToolStripMenuItem.Text = "Customer"
        ' 
        ' RoomToolStripMenuItem
        ' 
        RoomToolStripMenuItem.Name = "RoomToolStripMenuItem"
        RoomToolStripMenuItem.Size = New Size(48, 20)
        RoomToolStripMenuItem.Text = "Room"
        ' 
        ' ReservationToolStripMenuItem
        ' 
        ReservationToolStripMenuItem.Name = "ReservationToolStripMenuItem"
        ReservationToolStripMenuItem.Size = New Size(76, 20)
        ReservationToolStripMenuItem.Text = "Reservation"
        ' 
        ' txtSearch
        ' 
        txtSearch.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtSearch.Location = New Point(1082, 628)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(163, 27)
        txtSearch.TabIndex = 40
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("UniSansRegular", 14F, FontStyle.Regular, GraphicsUnit.Point)
        Label5.ForeColor = Color.White
        Label5.Location = New Point(1126, 591)
        Label5.Name = "Label5"
        Label5.Size = New Size(84, 22)
        Label5.TabIndex = 35
        Label5.Text = "SEARCH:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("UniSansRegular", 14F, FontStyle.Regular, GraphicsUnit.Point)
        Label4.ForeColor = Color.White
        Label4.Location = New Point(690, 591)
        Label4.Name = "Label4"
        Label4.Size = New Size(99, 22)
        Label4.TabIndex = 36
        Label4.Text = "END DATE:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("UniSansRegular", 14F, FontStyle.Regular, GraphicsUnit.Point)
        Label3.ForeColor = Color.White
        Label3.Location = New Point(472, 591)
        Label3.Name = "Label3"
        Label3.Size = New Size(119, 22)
        Label3.TabIndex = 37
        Label3.Text = "START DATE:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("UniSansRegular", 14F, FontStyle.Regular, GraphicsUnit.Point)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(273, 591)
        Label2.Name = "Label2"
        Label2.Size = New Size(83, 22)
        Label2.TabIndex = 38
        Label2.Text = "ROOM ID"
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("UniSansRegular", 14F, FontStyle.Regular, GraphicsUnit.Point)
        Label1.ForeColor = Color.White
        Label1.Location = New Point(36, 591)
        Label1.Name = "Label1"
        Label1.Size = New Size(131, 22)
        Label1.TabIndex = 39
        Label1.Text = "CUSTOMER ID:"
        ' 
        ' txtCustomerID
        ' 
        txtCustomerID.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtCustomerID.Location = New Point(20, 628)
        txtCustomerID.Name = "txtCustomerID"
        txtCustomerID.Size = New Size(163, 27)
        txtCustomerID.TabIndex = 34
        ' 
        ' txtRoomID
        ' 
        txtRoomID.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtRoomID.Location = New Point(230, 628)
        txtRoomID.Name = "txtRoomID"
        txtRoomID.Size = New Size(163, 27)
        txtRoomID.TabIndex = 31
        ' 
        ' Update
        ' 
        Update.BackColor = Color.FromArgb(CByte(251), CByte(150), CByte(32))
        Update.Cursor = Cursors.Hand
        Update.Font = New Font("Bebas Neue", 28F, FontStyle.Regular, GraphicsUnit.Point)
        Update.Image = My.Resources.Resources.loop_left_line
        Update.ImageAlign = ContentAlignment.MiddleLeft
        Update.Location = New Point(1050, 265)
        Update.Name = "Update"
        Update.Size = New Size(195, 88)
        Update.TabIndex = 30
        Update.Text = "        UPDATE"
        Update.UseVisualStyleBackColor = False
        ' 
        ' Search
        ' 
        Search.BackColor = Color.FromArgb(CByte(251), CByte(150), CByte(32))
        Search.Cursor = Cursors.Hand
        Search.Font = New Font("Bebas Neue", 28F, FontStyle.Regular, GraphicsUnit.Point)
        Search.Image = My.Resources.Resources.menu_search_line
        Search.ImageAlign = ContentAlignment.MiddleLeft
        Search.Location = New Point(1050, 493)
        Search.Name = "Search"
        Search.Size = New Size(195, 88)
        Search.TabIndex = 29
        Search.Text = "        SEARCH"
        Search.UseVisualStyleBackColor = False
        ' 
        ' Delete
        ' 
        Delete.BackColor = Color.IndianRed
        Delete.Cursor = Cursors.Hand
        Delete.Font = New Font("Bebas Neue", 28F, FontStyle.Regular, GraphicsUnit.Point)
        Delete.Image = My.Resources.Resources.delete_bin_5_fill
        Delete.ImageAlign = ContentAlignment.MiddleLeft
        Delete.Location = New Point(1050, 380)
        Delete.Name = "Delete"
        Delete.Size = New Size(195, 88)
        Delete.TabIndex = 28
        Delete.Text = "        DELETE"
        Delete.UseVisualStyleBackColor = False
        ' 
        ' Add
        ' 
        Add.BackColor = Color.FromArgb(CByte(251), CByte(150), CByte(32))
        Add.Cursor = Cursors.Hand
        Add.Font = New Font("Bebas Neue", 28F, FontStyle.Regular, GraphicsUnit.Point)
        Add.Image = My.Resources.Resources.user_add_fill
        Add.ImageAlign = ContentAlignment.MiddleLeft
        Add.Location = New Point(1050, 153)
        Add.Name = "Add"
        Add.Size = New Size(195, 88)
        Add.TabIndex = 27
        Add.Text = "ADD NEW"
        Add.TextAlign = ContentAlignment.MiddleRight
        Add.UseVisualStyleBackColor = False
        ' 
        ' Retrieve
        ' 
        Retrieve.BackColor = Color.FromArgb(CByte(251), CByte(150), CByte(32))
        Retrieve.Cursor = Cursors.Hand
        Retrieve.Font = New Font("Bebas Neue", 28F, FontStyle.Regular, GraphicsUnit.Point)
        Retrieve.Image = My.Resources.Resources.download_2_fill
        Retrieve.ImageAlign = ContentAlignment.MiddleLeft
        Retrieve.Location = New Point(1050, 41)
        Retrieve.Name = "Retrieve"
        Retrieve.Size = New Size(195, 88)
        Retrieve.TabIndex = 26
        Retrieve.Text = "RETRIEVE"
        Retrieve.TextAlign = ContentAlignment.MiddleRight
        Retrieve.UseVisualStyleBackColor = False
        ' 
        ' ListView1
        ' 
        ListView1.BackColor = Color.White
        ListView1.Font = New Font("UniSansRegular", 16F, FontStyle.Regular, GraphicsUnit.Point)
        ListView1.Location = New Point(20, 41)
        ListView1.Name = "ListView1"
        ListView1.Size = New Size(1000, 540)
        ListView1.TabIndex = 25
        ListView1.UseCompatibleStateImageBehavior = False
        ' 
        ' txtTotalPayment
        ' 
        txtTotalPayment.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtTotalPayment.Location = New Point(869, 628)
        txtTotalPayment.Name = "txtTotalPayment"
        txtTotalPayment.Size = New Size(163, 27)
        txtTotalPayment.TabIndex = 41
        ' 
        ' Label6
        ' 
        Label6.AutoSize = True
        Label6.BackColor = Color.Transparent
        Label6.Font = New Font("UniSansRegular", 14F, FontStyle.Regular, GraphicsUnit.Point)
        Label6.ForeColor = Color.White
        Label6.Location = New Point(873, 591)
        Label6.Name = "Label6"
        Label6.Size = New Size(155, 22)
        Label6.TabIndex = 36
        Label6.Text = "TOTAL PAYMENT:"
        ' 
        ' txtStartDate
        ' 
        txtStartDate.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtStartDate.Location = New Point(447, 628)
        txtStartDate.Name = "txtStartDate"
        txtStartDate.Size = New Size(163, 27)
        txtStartDate.TabIndex = 42
        ' 
        ' txtEndDate
        ' 
        txtEndDate.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtEndDate.Location = New Point(661, 628)
        txtEndDate.Name = "txtEndDate"
        txtEndDate.Size = New Size(163, 27)
        txtEndDate.TabIndex = 43
        ' 
        ' Form13
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(18), CByte(32), CByte(41))
        ClientSize = New Size(1264, 681)
        Controls.Add(txtEndDate)
        Controls.Add(txtStartDate)
        Controls.Add(txtTotalPayment)
        Controls.Add(txtSearch)
        Controls.Add(Label5)
        Controls.Add(Label6)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtCustomerID)
        Controls.Add(txtRoomID)
        Controls.Add(Update)
        Controls.Add(Search)
        Controls.Add(Delete)
        Controls.Add(Add)
        Controls.Add(Retrieve)
        Controls.Add(ListView1)
        Controls.Add(MenuStrip1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MaximizeBox = False
        Name = "Form13"
        Text = "Cyclotel Admin (Reservation)"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents AccountsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CustomerToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RoomToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReservationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents txtCustomerID As TextBox
    Friend WithEvents txtRoomID As TextBox
    Friend WithEvents Update As Button
    Friend WithEvents Search As Button
    Friend WithEvents Delete As Button
    Friend WithEvents Add As Button
    Friend WithEvents Retrieve As Button
    Friend WithEvents ListView1 As ListView
    Friend WithEvents txtTotalPayment As TextBox
    Friend WithEvents Label6 As Label
    Friend WithEvents txtStartDate As MaskedTextBox
    Friend WithEvents txtEndDate As MaskedTextBox
End Class

<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form11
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
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(Form11))
        Search = New Button()
        Delete = New Button()
        Add = New Button()
        Retrieve = New Button()
        ListView1 = New ListView()
        Update = New Button()
        MenuStrip1 = New MenuStrip()
        AccountsToolStripMenuItem = New ToolStripMenuItem()
        CustomerToolStripMenuItem = New ToolStripMenuItem()
        RoomToolStripMenuItem = New ToolStripMenuItem()
        ReservationToolStripMenuItem = New ToolStripMenuItem()
        txtFullName = New TextBox()
        txtAddress = New TextBox()
        txtContactInfo = New MaskedTextBox()
        txtAccountID = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        TxtSearch = New TextBox()
        Label5 = New Label()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Search
        ' 
        Search.BackColor = Color.FromArgb(CByte(251), CByte(150), CByte(32))
        Search.Cursor = Cursors.Hand
        Search.Font = New Font("Bebas Neue", 28F, FontStyle.Regular, GraphicsUnit.Point)
        Search.Image = My.Resources.Resources.menu_search_line
        Search.ImageAlign = ContentAlignment.MiddleLeft
        Search.Location = New Point(1042, 489)
        Search.Name = "Search"
        Search.Size = New Size(195, 88)
        Search.TabIndex = 12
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
        Delete.Location = New Point(1042, 376)
        Delete.Name = "Delete"
        Delete.Size = New Size(195, 88)
        Delete.TabIndex = 11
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
        Add.Location = New Point(1042, 149)
        Add.Name = "Add"
        Add.Size = New Size(195, 88)
        Add.TabIndex = 10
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
        Retrieve.Location = New Point(1042, 37)
        Retrieve.Name = "Retrieve"
        Retrieve.Size = New Size(195, 88)
        Retrieve.TabIndex = 9
        Retrieve.Text = "RETRIEVE"
        Retrieve.TextAlign = ContentAlignment.MiddleRight
        Retrieve.UseVisualStyleBackColor = False
        ' 
        ' ListView1
        ' 
        ListView1.BackColor = Color.White
        ListView1.Font = New Font("UniSansRegular", 16F, FontStyle.Regular, GraphicsUnit.Point)
        ListView1.Location = New Point(12, 37)
        ListView1.Name = "ListView1"
        ListView1.Size = New Size(1000, 540)
        ListView1.TabIndex = 8
        ListView1.UseCompatibleStateImageBehavior = False
        ' 
        ' Update
        ' 
        Update.BackColor = Color.FromArgb(CByte(251), CByte(150), CByte(32))
        Update.Cursor = Cursors.Hand
        Update.Font = New Font("Bebas Neue", 28F, FontStyle.Regular, GraphicsUnit.Point)
        Update.Image = My.Resources.Resources.loop_left_line
        Update.ImageAlign = ContentAlignment.MiddleLeft
        Update.Location = New Point(1042, 261)
        Update.Name = "Update"
        Update.Size = New Size(195, 88)
        Update.TabIndex = 16
        Update.Text = "        UPDATE"
        Update.UseVisualStyleBackColor = False
        ' 
        ' MenuStrip1
        ' 
        MenuStrip1.Font = New Font("UniSansRegular", 9F, FontStyle.Regular, GraphicsUnit.Point)
        MenuStrip1.Items.AddRange(New ToolStripItem() {AccountsToolStripMenuItem, CustomerToolStripMenuItem, RoomToolStripMenuItem, ReservationToolStripMenuItem})
        MenuStrip1.Location = New Point(0, 0)
        MenuStrip1.Name = "MenuStrip1"
        MenuStrip1.Size = New Size(1264, 24)
        MenuStrip1.TabIndex = 18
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
        ReservationToolStripMenuItem.Font = New Font("UniSansRegular", 9F, FontStyle.Regular, GraphicsUnit.Point)
        ReservationToolStripMenuItem.Name = "ReservationToolStripMenuItem"
        ReservationToolStripMenuItem.Size = New Size(76, 20)
        ReservationToolStripMenuItem.Text = "Reservation"
        ' 
        ' txtFullName
        ' 
        txtFullName.Cursor = Cursors.IBeam
        txtFullName.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtFullName.Location = New Point(261, 640)
        txtFullName.Name = "txtFullName"
        txtFullName.Size = New Size(206, 27)
        txtFullName.TabIndex = 19
        ' 
        ' txtAddress
        ' 
        txtAddress.Cursor = Cursors.IBeam
        txtAddress.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtAddress.Location = New Point(772, 640)
        txtAddress.Name = "txtAddress"
        txtAddress.Size = New Size(206, 27)
        txtAddress.TabIndex = 20
        ' 
        ' txtContactInfo
        ' 
        txtContactInfo.Cursor = Cursors.IBeam
        txtContactInfo.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtContactInfo.Location = New Point(516, 640)
        txtContactInfo.Name = "txtContactInfo"
        txtContactInfo.Size = New Size(206, 27)
        txtContactInfo.TabIndex = 21
        ' 
        ' txtAccountID
        ' 
        txtAccountID.Cursor = Cursors.IBeam
        txtAccountID.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtAccountID.Location = New Point(12, 640)
        txtAccountID.Name = "txtAccountID"
        txtAccountID.Size = New Size(206, 27)
        txtAccountID.TabIndex = 22
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("UniSansRegular", 20F, FontStyle.Regular, GraphicsUnit.Point)
        Label1.ForeColor = Color.White
        Label1.Location = New Point(31, 592)
        Label1.Name = "Label1"
        Label1.Size = New Size(167, 32)
        Label1.TabIndex = 23
        Label1.Text = "ACCOUNT ID:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("UniSansRegular", 20F, FontStyle.Regular, GraphicsUnit.Point)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(294, 592)
        Label2.Name = "Label2"
        Label2.Size = New Size(158, 32)
        Label2.TabIndex = 23
        Label2.Text = "FULL NAME:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("UniSansRegular", 20F, FontStyle.Regular, GraphicsUnit.Point)
        Label3.ForeColor = Color.White
        Label3.Location = New Point(525, 592)
        Label3.Name = "Label3"
        Label3.Size = New Size(197, 32)
        Label3.TabIndex = 23
        Label3.Text = "CONTACT INFO:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("UniSansRegular", 20F, FontStyle.Regular, GraphicsUnit.Point)
        Label4.ForeColor = Color.White
        Label4.Location = New Point(810, 592)
        Label4.Name = "Label4"
        Label4.Size = New Size(135, 32)
        Label4.TabIndex = 23
        Label4.Text = "ADDRESS:"
        ' 
        ' TxtSearch
        ' 
        TxtSearch.Cursor = Cursors.IBeam
        TxtSearch.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        TxtSearch.Location = New Point(1031, 640)
        TxtSearch.Name = "TxtSearch"
        TxtSearch.Size = New Size(206, 27)
        TxtSearch.TabIndex = 24
        ' 
        ' Label5
        ' 
        Label5.AutoSize = True
        Label5.BackColor = Color.Transparent
        Label5.Font = New Font("UniSansRegular", 20F, FontStyle.Regular, GraphicsUnit.Point)
        Label5.ForeColor = Color.White
        Label5.Location = New Point(1079, 592)
        Label5.Name = "Label5"
        Label5.Size = New Size(120, 32)
        Label5.TabIndex = 23
        Label5.Text = "SEARCH:"
        ' 
        ' Form11
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(18), CByte(32), CByte(41))
        ClientSize = New Size(1264, 681)
        Controls.Add(TxtSearch)
        Controls.Add(Label5)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtAccountID)
        Controls.Add(txtContactInfo)
        Controls.Add(txtAddress)
        Controls.Add(txtFullName)
        Controls.Add(Update)
        Controls.Add(Search)
        Controls.Add(Delete)
        Controls.Add(Add)
        Controls.Add(Retrieve)
        Controls.Add(ListView1)
        Controls.Add(MenuStrip1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        MainMenuStrip = MenuStrip1
        MaximizeBox = False
        Name = "Form11"
        Text = "Cyclotel Admin (Customers)"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub
    Friend WithEvents Search As Button
    Friend WithEvents Delete As Button
    Friend WithEvents Add As Button
    Friend WithEvents Retrieve As Button
    Friend WithEvents ListView1 As ListView
    Friend WithEvents Update As Button
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents AccountsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CustomerToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RoomToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReservationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents txtFullName As TextBox
    Friend WithEvents txtAddress As TextBox
    Friend WithEvents txtContactInfo As MaskedTextBox
    Friend WithEvents txtAccountID As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents TxtSearch As TextBox
    Friend WithEvents Label5 As Label
End Class

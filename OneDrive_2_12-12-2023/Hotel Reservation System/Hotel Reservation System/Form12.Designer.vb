<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form12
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
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(Form12))
        MenuStrip1 = New MenuStrip()
        AccountsToolStripMenuItem = New ToolStripMenuItem()
        CustomerToolStripMenuItem = New ToolStripMenuItem()
        RoomToolStripMenuItem = New ToolStripMenuItem()
        ReservationToolStripMenuItem = New ToolStripMenuItem()
        txtSearch = New TextBox()
        txtRoomName = New TextBox()
        ListView1 = New ListView()
        txtPrice = New TextBox()
        txtStatus = New TextBox()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Label4 = New Label()
        Update = New Button()
        Search = New Button()
        Add = New Button()
        Retrieve = New Button()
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
        MenuStrip1.TabIndex = 19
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
        txtSearch.Cursor = Cursors.IBeam
        txtSearch.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtSearch.Location = New Point(979, 633)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(270, 27)
        txtSearch.TabIndex = 25
        ' 
        ' txtRoomName
        ' 
        txtRoomName.Cursor = Cursors.IBeam
        txtRoomName.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtRoomName.Location = New Point(19, 633)
        txtRoomName.Name = "txtRoomName"
        txtRoomName.Size = New Size(270, 27)
        txtRoomName.TabIndex = 26
        ' 
        ' ListView1
        ' 
        ListView1.Font = New Font("UniSansRegular", 30F, FontStyle.Regular, GraphicsUnit.Point)
        ListView1.Location = New Point(19, 44)
        ListView1.Name = "ListView1"
        ListView1.Size = New Size(1000, 540)
        ListView1.TabIndex = 20
        ListView1.UseCompatibleStateImageBehavior = False
        ' 
        ' txtPrice
        ' 
        txtPrice.Cursor = Cursors.IBeam
        txtPrice.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtPrice.Location = New Point(343, 633)
        txtPrice.Name = "txtPrice"
        txtPrice.Size = New Size(270, 27)
        txtPrice.TabIndex = 29
        ' 
        ' txtStatus
        ' 
        txtStatus.Cursor = Cursors.IBeam
        txtStatus.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtStatus.Location = New Point(657, 633)
        txtStatus.Name = "txtStatus"
        txtStatus.PlaceholderText = "True / False ONLY"
        txtStatus.Size = New Size(270, 27)
        txtStatus.TabIndex = 30
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("UniSansRegular", 18F, FontStyle.Regular, GraphicsUnit.Point)
        Label1.ForeColor = Color.White
        Label1.Location = New Point(77, 601)
        Label1.Name = "Label1"
        Label1.Size = New Size(154, 29)
        Label1.TabIndex = 40
        Label1.Text = "ROOM NAME:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("UniSansRegular", 18F, FontStyle.Regular, GraphicsUnit.Point)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(445, 601)
        Label2.Name = "Label2"
        Label2.Size = New Size(83, 29)
        Label2.TabIndex = 40
        Label2.Text = "PRICE:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("UniSansRegular", 18F, FontStyle.Regular, GraphicsUnit.Point)
        Label3.ForeColor = Color.White
        Label3.Location = New Point(743, 601)
        Label3.Name = "Label3"
        Label3.Size = New Size(102, 29)
        Label3.TabIndex = 40
        Label3.Text = "STATUS:"
        ' 
        ' Label4
        ' 
        Label4.AutoSize = True
        Label4.BackColor = Color.Transparent
        Label4.Font = New Font("UniSansRegular", 18F, FontStyle.Regular, GraphicsUnit.Point)
        Label4.ForeColor = Color.White
        Label4.Location = New Point(1066, 601)
        Label4.Name = "Label4"
        Label4.Size = New Size(107, 29)
        Label4.TabIndex = 40
        Label4.Text = "SEARCH:"
        ' 
        ' Update
        ' 
        Update.BackColor = Color.FromArgb(CByte(251), CByte(150), CByte(32))
        Update.Cursor = Cursors.Hand
        Update.Font = New Font("Bebas Neue", 28F, FontStyle.Regular, GraphicsUnit.Point)
        Update.ForeColor = Color.Black
        Update.Image = My.Resources.Resources.loop_left_line
        Update.ImageAlign = ContentAlignment.MiddleLeft
        Update.Location = New Point(1039, 329)
        Update.Name = "Update"
        Update.Size = New Size(195, 110)
        Update.TabIndex = 45
        Update.Text = "        UPDATE"
        Update.UseVisualStyleBackColor = False
        ' 
        ' Search
        ' 
        Search.BackColor = Color.FromArgb(CByte(251), CByte(150), CByte(32))
        Search.Cursor = Cursors.Hand
        Search.Font = New Font("Bebas Neue", 28F, FontStyle.Regular, GraphicsUnit.Point)
        Search.ForeColor = Color.Black
        Search.Image = My.Resources.Resources.menu_search_line
        Search.ImageAlign = ContentAlignment.MiddleLeft
        Search.Location = New Point(1039, 474)
        Search.Name = "Search"
        Search.Size = New Size(195, 110)
        Search.TabIndex = 44
        Search.Text = "        SEARCH"
        Search.UseVisualStyleBackColor = False
        ' 
        ' Add
        ' 
        Add.BackColor = Color.FromArgb(CByte(251), CByte(150), CByte(32))
        Add.Cursor = Cursors.Hand
        Add.Font = New Font("Bebas Neue", 28F, FontStyle.Regular, GraphicsUnit.Point)
        Add.ForeColor = Color.Black
        Add.Image = My.Resources.Resources.user_add_fill
        Add.ImageAlign = ContentAlignment.MiddleLeft
        Add.Location = New Point(1039, 191)
        Add.Name = "Add"
        Add.Size = New Size(195, 110)
        Add.TabIndex = 42
        Add.Text = "ADD NEW"
        Add.TextAlign = ContentAlignment.MiddleRight
        Add.UseVisualStyleBackColor = False
        ' 
        ' Retrieve
        ' 
        Retrieve.BackColor = Color.FromArgb(CByte(251), CByte(150), CByte(32))
        Retrieve.Cursor = Cursors.Hand
        Retrieve.Font = New Font("Bebas Neue", 28F, FontStyle.Regular, GraphicsUnit.Point)
        Retrieve.ForeColor = Color.Black
        Retrieve.Image = My.Resources.Resources.download_2_fill
        Retrieve.ImageAlign = ContentAlignment.MiddleLeft
        Retrieve.Location = New Point(1039, 44)
        Retrieve.Name = "Retrieve"
        Retrieve.Size = New Size(195, 110)
        Retrieve.TabIndex = 41
        Retrieve.Text = "RETRIEVE"
        Retrieve.TextAlign = ContentAlignment.MiddleRight
        Retrieve.UseVisualStyleBackColor = False
        ' 
        ' Form12
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(18), CByte(32), CByte(41))
        ClientSize = New Size(1264, 681)
        Controls.Add(Update)
        Controls.Add(Search)
        Controls.Add(Add)
        Controls.Add(Retrieve)
        Controls.Add(Label4)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(txtStatus)
        Controls.Add(txtPrice)
        Controls.Add(txtSearch)
        Controls.Add(txtRoomName)
        Controls.Add(ListView1)
        Controls.Add(MenuStrip1)
        ForeColor = Color.White
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form12"
        Text = "Cyclotel Admin (Room)"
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
    Friend WithEvents txtRoomName As TextBox
    Friend WithEvents ListView1 As ListView
    Friend WithEvents txtPrice As TextBox
    Friend WithEvents txtStatus As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Update As Button
    Friend WithEvents Search As Button
    Friend WithEvents Add As Button
    Friend WithEvents Retrieve As Button
End Class

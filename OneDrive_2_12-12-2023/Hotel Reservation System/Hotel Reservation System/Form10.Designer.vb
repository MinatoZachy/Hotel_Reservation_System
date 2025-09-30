<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form10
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
        Dim resources As ComponentModel.ComponentResourceManager = New ComponentModel.ComponentResourceManager(GetType(Form10))
        ListView1 = New ListView()
        txtUsername = New TextBox()
        txtSearch = New TextBox()
        txtPassword = New TextBox()
        MenuStrip1 = New MenuStrip()
        AccountsToolStripMenuItem = New ToolStripMenuItem()
        CustomerToolStripMenuItem = New ToolStripMenuItem()
        RoomToolStripMenuItem = New ToolStripMenuItem()
        ReservationToolStripMenuItem = New ToolStripMenuItem()
        ListView2 = New ListView()
        Label1 = New Label()
        Label2 = New Label()
        Label3 = New Label()
        Search = New Button()
        Delete = New Button()
        Add = New Button()
        Retrieve = New Button()
        MenuStrip1.SuspendLayout()
        SuspendLayout()
        ' 
        ' ListView1
        ' 
        ListView1.Location = New Point(12, 37)
        ListView1.Name = "ListView1"
        ListView1.Size = New Size(0, 0)
        ListView1.TabIndex = 0
        ListView1.UseCompatibleStateImageBehavior = False
        ' 
        ' txtUsername
        ' 
        txtUsername.BackColor = SystemColors.Control
        txtUsername.Cursor = Cursors.IBeam
        txtUsername.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtUsername.ForeColor = Color.Black
        txtUsername.Location = New Point(23, 636)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(377, 27)
        txtUsername.TabIndex = 6
        ' 
        ' txtSearch
        ' 
        txtSearch.BackColor = SystemColors.Control
        txtSearch.Cursor = Cursors.IBeam
        txtSearch.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtSearch.ForeColor = Color.Black
        txtSearch.Location = New Point(863, 636)
        txtSearch.Name = "txtSearch"
        txtSearch.Size = New Size(377, 27)
        txtSearch.TabIndex = 6
        ' 
        ' txtPassword
        ' 
        txtPassword.BackColor = SystemColors.Control
        txtPassword.Cursor = Cursors.IBeam
        txtPassword.Font = New Font("UniSansRegular", 12F, FontStyle.Regular, GraphicsUnit.Point)
        txtPassword.ForeColor = Color.Black
        txtPassword.Location = New Point(447, 636)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(377, 27)
        txtPassword.TabIndex = 7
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
        ' ListView2
        ' 
        ListView2.BackColor = Color.White
        ListView2.Font = New Font("UniSansRegular", 14F, FontStyle.Regular, GraphicsUnit.Point)
        ListView2.ForeColor = Color.Black
        ListView2.Location = New Point(23, 47)
        ListView2.Name = "ListView2"
        ListView2.Size = New Size(1000, 540)
        ListView2.TabIndex = 20
        ListView2.UseCompatibleStateImageBehavior = False
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("UniSansRegular", 20F, FontStyle.Regular, GraphicsUnit.Point)
        Label1.ForeColor = Color.White
        Label1.Location = New Point(121, 598)
        Label1.Name = "Label1"
        Label1.Size = New Size(158, 32)
        Label1.TabIndex = 21
        Label1.Text = "USERNAME:"
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.Font = New Font("UniSansRegular", 20F, FontStyle.Regular, GraphicsUnit.Point)
        Label2.ForeColor = Color.White
        Label2.Location = New Point(558, 598)
        Label2.Name = "Label2"
        Label2.Size = New Size(160, 32)
        Label2.TabIndex = 21
        Label2.Text = "PASSWORD:"
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("UniSansRegular", 20F, FontStyle.Regular, GraphicsUnit.Point)
        Label3.ForeColor = Color.White
        Label3.Location = New Point(1003, 598)
        Label3.Name = "Label3"
        Label3.Size = New Size(120, 32)
        Label3.TabIndex = 21
        Label3.Text = "SEARCH:"
        ' 
        ' Search
        ' 
        Search.BackColor = Color.FromArgb(CByte(251), CByte(150), CByte(32))
        Search.Cursor = Cursors.Hand
        Search.Font = New Font("Bebas Neue", 28F, FontStyle.Regular, GraphicsUnit.Point)
        Search.Image = My.Resources.Resources.menu_search_line
        Search.ImageAlign = ContentAlignment.MiddleLeft
        Search.Location = New Point(1045, 477)
        Search.Name = "Search"
        Search.Size = New Size(195, 110)
        Search.TabIndex = 5
        Search.Text = "           SEARCH"
        Search.TextAlign = ContentAlignment.MiddleLeft
        Search.UseVisualStyleBackColor = False
        ' 
        ' Delete
        ' 
        Delete.BackColor = Color.IndianRed
        Delete.Cursor = Cursors.Hand
        Delete.Font = New Font("Bebas Neue", 28F, FontStyle.Regular, GraphicsUnit.Point)
        Delete.Image = My.Resources.Resources.delete_bin_5_fill
        Delete.ImageAlign = ContentAlignment.MiddleLeft
        Delete.Location = New Point(1045, 329)
        Delete.Name = "Delete"
        Delete.Size = New Size(195, 110)
        Delete.TabIndex = 4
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
        Add.Location = New Point(1045, 185)
        Add.Name = "Add"
        Add.Size = New Size(195, 110)
        Add.TabIndex = 2
        Add.Text = "ADD NEW"
        Add.TextAlign = ContentAlignment.MiddleRight
        Add.UseVisualStyleBackColor = False
        ' 
        ' Retrieve
        ' 
        Retrieve.BackColor = Color.FromArgb(CByte(251), CByte(150), CByte(32))
        Retrieve.BackgroundImageLayout = ImageLayout.None
        Retrieve.Cursor = Cursors.Hand
        Retrieve.Font = New Font("Bebas Neue", 28F, FontStyle.Regular, GraphicsUnit.Point)
        Retrieve.ForeColor = Color.Black
        Retrieve.Image = My.Resources.Resources.download_2_fill
        Retrieve.ImageAlign = ContentAlignment.MiddleLeft
        Retrieve.Location = New Point(1045, 47)
        Retrieve.Name = "Retrieve"
        Retrieve.Size = New Size(195, 110)
        Retrieve.TabIndex = 1
        Retrieve.Text = "RETRIEVE"
        Retrieve.TextAlign = ContentAlignment.MiddleRight
        Retrieve.UseVisualStyleBackColor = False
        ' 
        ' Form10
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.FromArgb(CByte(18), CByte(32), CByte(41))
        ClientSize = New Size(1264, 681)
        Controls.Add(Label3)
        Controls.Add(Label2)
        Controls.Add(Label1)
        Controls.Add(ListView2)
        Controls.Add(MenuStrip1)
        Controls.Add(txtPassword)
        Controls.Add(txtSearch)
        Controls.Add(txtUsername)
        Controls.Add(Search)
        Controls.Add(Delete)
        Controls.Add(Add)
        Controls.Add(Retrieve)
        Controls.Add(ListView1)
        FormBorderStyle = FormBorderStyle.FixedSingle
        Icon = CType(resources.GetObject("$this.Icon"), Icon)
        Name = "Form10"
        Text = "Cyclotel Admin (Accounts)"
        MenuStrip1.ResumeLayout(False)
        MenuStrip1.PerformLayout()
        ResumeLayout(False)
        PerformLayout()
    End Sub

    Friend WithEvents ListView1 As ListView
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents txtSearch As TextBox
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents AccountsToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents CustomerToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents RoomToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ReservationToolStripMenuItem As ToolStripMenuItem
    Friend WithEvents ListView2 As ListView
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Search As Button
    Friend WithEvents Delete As Button
    Friend WithEvents Add As Button
    Friend WithEvents Retrieve As Button
End Class

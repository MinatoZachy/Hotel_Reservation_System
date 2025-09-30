Imports System.Data.OleDb
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions

Public Class Form10
    Dim connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source= C:\Users\HansZ\Downloads\OneDrive_2_12-12-2023\HotelDatabase.accdb"
    Dim conn As New OleDbConnection(connStr)

    Public Sub OpenConnection()
        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If
    End Sub

    Public Sub ClosedConnection()
        If conn.State = ConnectionState.Open Then
            conn.Close()
        End If
    End Sub

    Function GenerateSalt() As String
        ' Generate a random salt using RNGCryptoServiceProvider
        Dim rng As New RNGCryptoServiceProvider()
        Dim saltBytes(16) As Byte
        rng.GetBytes(saltBytes)
        Return Convert.ToBase64String(saltBytes)
    End Function

    Function HashPassword(ByVal password As String, ByVal salt As String) As String
        ' Combine password and salt, and then hash them using SHA-256
        Dim combinedBytes As Byte() = Encoding.UTF8.GetBytes(password & salt)
        Dim sha256 As New SHA256Managed()
        Dim hashedBytes As Byte() = sha256.ComputeHash(combinedBytes)
        Return Convert.ToBase64String(hashedBytes)
    End Function

    Public Sub LoadDataListView()
        Try
            Dim query As String = "SELECT * FROM Accounts WHERE Deleted = 0"
            Dim cmd As New OleDbCommand(query, conn)
            OpenConnection()

            Dim dataReader As OleDbDataReader = cmd.ExecuteReader()

            ListView2.Clear()
            ListView2.View = View.Details

            ListView2.Columns.Add("AccountID")
            ListView2.Columns.Add("Username")
            ListView2.Columns.Add("Salt")
            ListView2.Columns.Add("HashedPassword")

            While dataReader.Read()
                Dim row As New ListViewItem
                For i As Integer = 0 To dataReader.FieldCount - 1
                    If i = 0 Then
                        row.Text = dataReader(i).ToString()
                    Else
                        row.SubItems.Add(dataReader(i).ToString())
                    End If
                Next
                ListView2.Items.Add(row)
            End While

            For Each column As ColumnHeader In ListView2.Columns
                column.Width = -2
            Next
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        Finally
            ClosedConnection()
        End Try
    End Sub

    Public Sub AddDataToTable(username As String, salt As String, hashedPassword As String)
        ' Check if the username already exists
        If Not IsUsernameExists(username) Then
            Dim query As String = "INSERT INTO Accounts ([Username], [Salt], [HashedPassword]) VALUES (@Username, @Salt, @HashedPassword)"

            Try
                Using cmd As New OleDbCommand(query, conn)
                    cmd.Parameters.AddWithValue("@Username", username)
                    cmd.Parameters.AddWithValue("@Salt", salt)
                    cmd.Parameters.AddWithValue("@HashedPassword", hashedPassword)

                    OpenConnection()

                    ' Execute the query
                    If cmd.ExecuteNonQuery() > 0 Then
                        MessageBox.Show("Account Creation Successful!", "Welcome to Cyclotel")

                        ' Clear textboxes after successful account creation
                        txtUsername.Clear()
                        txtPassword.Clear()
                    Else
                        MessageBox.Show("Failed to Create Account.", "Error")
                    End If
                End Using
            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
            Finally
                ClosedConnection()
            End Try
        Else
            MessageBox.Show("Username Already Exists, Please Choose Another One.", "Another User")
        End If
    End Sub

    Private Sub Add_Click(sender As Object, e As EventArgs) Handles Add.Click
        Try
            ' Check if any of the required fields are empty
            If String.IsNullOrWhiteSpace(txtUsername.Text) OrElse
               String.IsNullOrWhiteSpace(txtPassword.Text) Then
                Throw New Exception("Please fill in all the required fields!")
            End If

            ' Generate a random salt
            Dim salt As String = GenerateSalt()
            If Not IsStrongPassword(txtPassword.Text) Then
                Throw New Exception("Password is not strong enough. Please use a password with at least 8 characters, including uppercase and lowercase letters, a digit, and a special character.")
            End If
            ' Check if the username already exists
            If Not IsUsernameExists(txtUsername.Text) Then
                ' Display a confirmation message box
                Dim hashedPassword As String = HashPassword(txtPassword.Text, salt)
                AddDataToTable(txtUsername.Text, salt, hashedPassword)
                ' Optionally, you can update the ListView here if needed
                LoadDataListView()
            Else
                MessageBox.Show("Username already exists. Please choose a different username.", "Choose Another")
            End If
        Catch ex As Exception
            MsgBox("An error occurred: " & ex.Message)
        End Try
    End Sub

    Private Function IsStrongPassword(password As String) As Boolean
        ' Define your criteria for a strong password
        ' For example, at least 8 characters, at least one uppercase letter, one lowercase letter, one digit, and one special character
        Dim regexPattern As String = "^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$"
        Dim regex As New Regex(regexPattern)
        Return regex.IsMatch(password)
    End Function

    Private Sub ListView2SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListView2.SelectedIndexChanged
        If ListView2.SelectedItems.Count > 0 Then
            Dim selectedItems As ListViewItem = ListView2.SelectedItems(0)
            txtUsername.Text = selectedItems.SubItems(1).Text
            txtPassword.Text = selectedItems.SubItems(2).Text
        End If
    End Sub

    Public Sub SoftDeletionFromTable(recordID As Integer)
        Dim query As String = "UPDATE Accounts SET Deleted = 1 WHERE AccountID = @RecordID"
        Dim cmd As New OleDbCommand(query, conn)

        cmd.Parameters.AddWithValue("@RecordID", recordID)

        OpenConnection()

        Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
        If rowsAffected > 0 Then
            MsgBox("Successfully Deleted")
            ListView2.SelectedItems.Clear()
        Else
            MsgBox("Deletion Failed")
        End If

        ClosedConnection()
    End Sub

    Private Sub Delete_Click(sender As Object, e As EventArgs) Handles Delete.Click
        If ListView2.SelectedItems.Count > 0 Then
            Dim selectedItem As ListViewItem = ListView2.SelectedItems(0)
            Dim accountID As Integer = Convert.ToInt32(selectedItem.Text)

            SoftDeletionFromTable(accountID)
            LoadDataListView()
        Else
            MsgBox("Please select an item to delete")
        End If
    End Sub



    Private Sub Form10_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        AccountsToolStripMenuItem.Enabled = False
        CenterToParent()
    End Sub

    Public Function IsUsernameExists(username As String) As Boolean
        Dim query As String = "SELECT COUNT(*) FROM Accounts WHERE Username = @Username"
        Using cmd As New OleDbCommand(query, conn)
            cmd.Parameters.AddWithValue("@Username", username)
            Try
                OpenConnection()
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
                Return False
            Finally
                ClosedConnection()
            End Try
        End Using
    End Function

    ' Menu Strip Navigation
    Private form10Instance As Form10
    Private form11Instance As Form11
    Private form12Instance As Form12
    Private form13Instance As Form13

    Private Sub ShowForm(ByRef formInstance As Form, ByVal formToShow As Form)
        'Check if form is already open
        If formInstance Is Nothing OrElse formInstance.IsDisposed Then
            'If not open, create a new instance
            formInstance = formToShow
        End If

        formInstance.Show()
        Me.Hide()
    End Sub

    Private Sub AccountsToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles AccountsToolStripMenuItem.Click
        ShowForm(form10Instance, New Form10())
    End Sub

    Private Sub CustomerToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles CustomerToolStripMenuItem.Click
        ShowForm(form11Instance, New Form11())
    End Sub

    Private Sub RoomToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles RoomToolStripMenuItem.Click
        ShowForm(form12Instance, New Form12())
    End Sub

    Private Sub ReservationToolStripMenuItem_Click(sender As Object, e As EventArgs) Handles ReservationToolStripMenuItem.Click
        ShowForm(form13Instance, New Form13())
    End Sub

    Private Sub Retrieve_Click(sender As Object, e As EventArgs) Handles Retrieve.Click
        LoadDataListView()
    End Sub
    Private Sub Search_Click(sender As Object, e As EventArgs) Handles Search.Click
        PerformSearch()
    End Sub

    Private Sub PerformSearch()
        Dim searchText As String = txtSearch.Text.Trim()

        If Not String.IsNullOrEmpty(searchText) Then
            Try
                Dim query As String = "SELECT * FROM Accounts WHERE Deleted = 0 AND (Username LIKE @SearchTerm OR HashedPassword LIKE @SearchTerm OR Salt LIKE @SearchTerm)"
                Dim cmd As New OleDbCommand(query, conn)
                cmd.Parameters.AddWithValue("@SearchTerm", "%" & searchText & "%")

                OpenConnection()

                Dim dataReader As OleDbDataReader = cmd.ExecuteReader()

                ListView2.Clear()
                ListView2.View = View.Details

                ListView2.Columns.Add("AccountID")
                ListView2.Columns.Add("Username")
                ListView2.Columns.Add("Salt")
                ListView2.Columns.Add("HashedPassword")

                While dataReader.Read()
                    Dim row As New ListViewItem
                    For i As Integer = 0 To dataReader.FieldCount - 1
                        If i = 0 Then
                            row.Text = dataReader(i).ToString()
                        Else
                            row.SubItems.Add(dataReader(i).ToString())
                        End If
                    Next
                    ListView2.Items.Add(row)
                End While

                For Each column As ColumnHeader In ListView2.Columns
                    column.Width = -2
                Next
            Catch ex As Exception
                MsgBox("Error: " & ex.Message)
            Finally
                ClosedConnection()
            End Try
        Else
            MsgBox("Please enter search text")
        End If
    End Sub
End Class

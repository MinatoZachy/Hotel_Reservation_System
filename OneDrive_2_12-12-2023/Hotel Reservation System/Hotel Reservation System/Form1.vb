Imports System.Security.Cryptography
Imports System.Text
Imports System.Data.OleDb
Imports System.Drawing
Public Class Form1
    'For Zach: C:\Users\HansZ\Downloads\OneDrive_1_12-6-2023\HotelDatabase.accdb"
    'For Fonzee: C:\Users\Fonzee\OneDrive - Far Eastern University\2nd Year BSIT-3\IT261_Information Management\System Proposal\HotelDatabase.accdb"
    Dim connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source = C:\Users\HansZ\Downloads\OneDrive_2_12-12-2023\HotelDatabase.accdb"
    Dim conn As New OleDbConnection(connStr)

    Public Sub OpenConnection()
        If conn.State = ConnectionState.Closed Then
            conn.Open()
        End If
    End Sub

    Public Sub CloseConnection()
        If conn.State = ConnectionState.Open Then
            conn.Close()
        End If
    End Sub

    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        ' Toggle the visibility of the password based on the state of the CheckBox
        If chkShowPassword.Checked Then
            txtPassword.PasswordChar = ControlChars.NullChar ' Show the actual text
        Else
            txtPassword.PasswordChar = "*" ' Mask the password with asterisks
        End If
    End Sub
    Private Function IsUsernameExists(username As String) As Boolean
        Dim query As String = "SELECT COUNT(*) FROM Accounts WHERE Username = @Username"

        Try
            OpenConnection()
            Using cmd As New OleDbCommand(query, conn)
                cmd.Parameters.AddWithValue("@Username", username)
                Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())
                Return count > 0
            End Using
        Catch ex As Exception
            ' Log the error instead of displaying a message box
            Console.WriteLine("Error in IsUsernameExists: " & ex.Message)
            Return False
        Finally
            CloseConnection()
        End Try
    End Function

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim username As String = txtUsername.Text
        Dim password As String = txtPassword.Text

        If String.IsNullOrEmpty(username) Or String.IsNullOrEmpty(password) Then
            MsgBox("Please Enter Both Username and/or Password.")
            Exit Sub
        End If

        ' Check if the username exists in the Accounts table
        If Not IsUsernameExists(username) Then
            MessageBox.Show("Username does not exist. Please enter a valid username.", "Invalid Username")
            Exit Sub
        End If

        Dim isAdmin As Boolean = CompareInputWithDatabase(username, password)

        If isAdmin Then
            ' For admin, set CustomerID to 0 (or any appropriate value)
            Form1.CurrentCustomerID = 0
            MessageBox.Show("Login Successful - Admin", "Welcome To Cyclotel")
            Me.Hide()
            ' Open Form 10
            Form10.Show()
        Else
            ' For user, set CustomerID using the database lookup
            Dim customerID As Integer = GetCustomerIDForLoggedInUser(username)
            Form1.CurrentCustomerID = customerID

            ' Show Form3 only once
            Dim form3Instance As New Form3()
            form3Instance.Username = txtUsername.Text ' Pass the username
            form3Instance.Show()

            txtPassword.Clear()
            txtUsername.Clear()

            MessageBox.Show("Login Successful - User", "Welcome To Cyclotel")
            Me.Hide()

            ' Update IsLoggedIn status for the logged-in user
            UpdateIsLoggedInStatus(username, True)
        End If
    End Sub


    'Checks if inputted already exists on database or not
    Private Function CompareInputWithDatabase(username As String, password As String) As Boolean
        Dim query As String = "SELECT IsAdmin, LoggedIn FROM Accounts WHERE Username = @Username AND Password = @Password"
        Dim isAdmin As Boolean = False

        Try
            OpenConnection()

            Using cmd As New OleDbCommand(query, conn)
                cmd.Parameters.AddWithValue("@Username", username)
                cmd.Parameters.AddWithValue("@Password", password)

                Using dataReader As OleDbDataReader = cmd.ExecuteReader()
                    If dataReader IsNot Nothing AndAlso dataReader.Read() Then
                        ' Check the value of the IsAdmin field
                        isAdmin = If(dataReader("IsAdmin") IsNot DBNull.Value, CBool(dataReader("IsAdmin")), False)

                        ' Update the IsLoggedIn field to True for the logged-in user
                        UpdateIsLoggedInStatus(username, True)

                        ' Retrieve the CustomerID for the logged-in user
                        Dim customerID As Integer = GetCustomerIDForLoggedInUser(username)

                        ' Store the CustomerID in the Form1 property
                        Form1.CurrentCustomerID = customerID
                    Else
                        MessageBox.Show("Invalid username or password. Please try again.")
                    End If
                End Using
            End Using
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        Finally
            CloseConnection()
        End Try

        Return isAdmin
    End Function


    'Don't have an account? Sign up clickable label
    Private Sub Label3_Click(sender As Object, e As EventArgs) Handles Label3.Click
        Me.Hide()
        Form2.Show()
    End Sub

    Private Sub Form1_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
        ' Create a Graphics object from the form's handle
        Dim g As Graphics = e.Graphics

        ' Define the color for the rectangle (#FB9620)
        Dim rectangleColor As Color = ColorTranslator.FromHtml("#FB9620")

        ' Create a SolidBrush with the specified color
        Dim brush As New SolidBrush(rectangleColor)

        ' Specify the rectangle's position and size
        Dim rectangleBounds As New Rectangle(0, 0, 250, 480)

        ' Draw the filled rectangle on the form
        g.FillRectangle(brush, rectangleBounds)

        ' Dispose of the brush to free up resources
        brush.Dispose()
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Trigger the Paint event to draw the rectangle
        Me.Invalidate()
        ' Centers window
        CenterToParent()

        txtPassword.PasswordChar = "*"


    End Sub
    Private Sub UpdateIsLoggedInStatus(username As String, LoggedIn As Boolean)
        Dim updateQuery As String = "UPDATE Accounts SET LoggedIn = @LoggedIn WHERE Username = @Username"

        Try
            OpenConnection()
            Using cmd As New OleDbCommand(updateQuery, conn)
                cmd.Parameters.AddWithValue("@LoggedIn", LoggedIn)
                cmd.Parameters.AddWithValue("@Username", username)

                ' Execute the update query
                cmd.ExecuteNonQuery()
            End Using
        Catch ex As Exception
            MsgBox("Error updating LoggedIn status: " & ex.Message)
        Finally
            CloseConnection()
        End Try
    End Sub

    Private Sub Form1_FormClosed(sender As Object, e As FormClosedEventArgs) Handles MyBase.FormClosed
        ' Update IsLoggedIn status to False for the current user
        UpdateIsLoggedInStatus(txtUsername.Text, False)
    End Sub

    Public Shared Property CurrentCustomerID As Integer = 0

    Private Function GetCustomerIDForLoggedInUser(username As String) As Integer
        Dim query As String = "SELECT CustomerID FROM Customers WHERE AccountID = (SELECT AccountID FROM Accounts WHERE Username = @Username)"

        Try
            OpenConnection()
            Using cmd As New OleDbCommand(query, conn)
                cmd.Parameters.AddWithValue("@Username", username)

                Dim result As Object = cmd.ExecuteScalar()

                If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                    Return Convert.ToInt32(result)
                Else
                    Return 0
                End If
            End Using
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
            Return 0
        Finally
            CloseConnection()
        End Try
    End Function

End Class

Imports System.Security.Cryptography
Imports System.Text
Imports System.Data.OleDb
Imports System.Text.RegularExpressions

Public Class Form2
    ' For Zach: C:\Users\HansZ\Downloads\OneDrive_1_12-6-2023\HotelDatabase.accdb"
    ' For Fonzee: C:\Users\Fonzee\OneDrive - Far Eastern University\2nd Year BSIT-3\IT261_Information Management\System Proposal\HotelDatabase.accdb"
    Dim connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source = C:\Users\HansZ\Downloads\OneDrive_2_12-12-2023\HotelDatabase.accdb"
    Dim conn As New OleDbConnection(connStr)

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Trigger the Paint event to draw the rectangle
        Me.Invalidate()
        ' Centers window
        CenterToParent()

        txtPassword.PasswordChar = "*"
        txtConfirmPassword.PasswordChar = "*"

        ' Set the mask for the contact info textbox
        txtContactInfo.Mask = "(+63) 0000 000 0000"
    End Sub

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

    ' HASHING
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

    Public Sub AddDataToTable(username As String, salt As String, hashedPassword As String)
        ' Check if passwords match
        If txtPassword.Text = txtConfirmPassword.Text AndAlso Not String.IsNullOrEmpty(txtPassword.Text) Then
            ' Check if the username already exists
            If Not IsUsernameExists(username) Then
                ' Insert data into the Accounts table
                Dim accountId As Integer = InsertIntoAccounts(username, salt, hashedPassword)

                ' Insert data into the Customers table using the retrieved AccountID
                If accountId > 0 Then
                    ' CustomerDataTable method remains unchanged
                    CustomerDataTable(accountId, TxtName.Text, txtContactInfo.Text, TxtAddress.Text)

                    MessageBox.Show("Account Creation Successful!", "Welcome to Cyclotel")

                    ' Clear textboxes after successful account creation
                    txtUsername.Clear()
                    txtPassword.Clear()
                    txtConfirmPassword.Clear()
                    TxtName.Clear()
                    txtContactInfo.Clear()
                    TxtAddress.Clear()
                Else
                    MessageBox.Show("Failed to Create Account.", "Error")
                End If
            Else
                MessageBox.Show("Username Already Exists, Please Choose Another One.", "Another User")
            End If
        Else
            MessageBox.Show("Passwords do not Match, Please re-type your password.", "Password Error")
        End If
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
                CloseConnection()
            End Try
        End Using
    End Function

    Public Sub CustomerDataTable(accountId As Integer, name As String, contact As String, address As String)
        Dim query As String = "INSERT INTO Customers (AccountID, [FullName], [ContactInfo], [Address]) VALUES (@AccountID, @Name, @Contact, @Address)"

        Dim cmd As New OleDbCommand(query, conn)
        cmd.Parameters.AddWithValue("@AccountID", accountId)
        cmd.Parameters.AddWithValue("@Name", name)
        cmd.Parameters.AddWithValue("@Contact", contact)
        cmd.Parameters.AddWithValue("@Address", address)

        Try
            OpenConnection()

            If cmd.ExecuteNonQuery > 0 Then
                ' ... (your existing code)
            Else
                MessageBox.Show("Failed", "Error")
            End If
        Catch ex As Exception
            MsgBox("Error: " & ex.Message)
        Finally
            CloseConnection()
        End Try
    End Sub

    Private Function IsStrongPassword(password As String) As Boolean
        ' Define your criteria for a strong password
        ' For example, at least 8 characters, at least one uppercase letter, one lowercase letter, one digit, and one special character
        Dim regexPattern As String = "^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[\W_]).{8,}$"
        Dim regex As New Regex(regexPattern)
        Return regex.IsMatch(password)
    End Function

    Private Function IsPhoneNumberComplete(phoneNumber As String) As Boolean
        ' Check if the phone number has the required format based on your mask
        ' Adjust this condition based on the actual format of the MaskedTextBox
        Dim isValidFormat As Boolean = Regex.IsMatch(phoneNumber, "\(\+63\) \d{4} \d{3} \d{4}")

        ' Output the actual value of phoneNumber and the result of the format check
        Console.WriteLine($"Phone Number: {phoneNumber}, Valid Format: {isValidFormat}")

        Return isValidFormat
    End Function

    Private Sub Form1_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
        ' Create a Graphics object from the form's handle
        Dim g As Graphics = e.Graphics

        ' Define the color for the rectangle (#FB9620)
        Dim rectangleColor As Color = ColorTranslator.FromHtml("#FB9620")

        ' Create a SolidBrush with the specified color
        Dim brush As New SolidBrush(rectangleColor)

        ' Specify the rectangle's position and size
        Dim rectangleBounds As New Rectangle(0, 0, 600, 150)

        ' Draw the filled rectangle on the form
        g.FillRectangle(brush, rectangleBounds)

        ' Dispose of the brush to free up resources
        brush.Dispose()
    End Sub

    ' Already a member? Log in
    Private Sub Label9_Click(sender As Object, e As EventArgs) Handles Label9.Click
        Me.Hide()
        Form1.Show()

        txtUsername.Clear()
        txtPassword.Clear()
        txtConfirmPassword.Clear()
        TxtName.Clear()
        txtContactInfo.Clear()
        TxtAddress.Clear()
    End Sub

    Private Sub chkShowPassword_CheckedChanged(sender As Object, e As EventArgs) Handles chkShowPassword.CheckedChanged
        ' Toggle the visibility of the password based on the state of the CheckBox
        If chkShowPassword.Checked Then
            txtPassword.PasswordChar = ControlChars.NullChar ' Show the actual text
            txtConfirmPassword.PasswordChar = ControlChars.NullChar
        Else
            txtPassword.PasswordChar = "*" ' Mask the password with asterisks
            txtConfirmPassword.PasswordChar = "*"
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            Dim username As String = txtUsername.Text
            Dim password As String = txtPassword.Text
            Dim confirmPassword As String = txtConfirmPassword.Text
            Dim name As String = TxtName.Text
            Dim contact As String = txtContactInfo.Text
            Dim address As String = TxtAddress.Text

            ' Check if any of the required fields are empty
            If String.IsNullOrWhiteSpace(username) OrElse
               String.IsNullOrWhiteSpace(password) OrElse
               String.IsNullOrWhiteSpace(confirmPassword) OrElse
               String.IsNullOrWhiteSpace(name) OrElse
               String.IsNullOrWhiteSpace(address) OrElse
               String.IsNullOrWhiteSpace(contact) Then
                Throw New Exception("Please fill in all the required fields!")
            End If

            ' Generate a random salt
            Dim salt As String = GenerateSalt()

            If Not IsStrongPassword(password) Then
                Throw New Exception("Password is not strong enough. Please use a password with at least 8 characters, including uppercase and lowercase letters, a digit, and a special character.")
            End If

            If Not IsPhoneNumberComplete(contact) Then
                Throw New Exception("Please enter a complete phone number.")
            End If

            ' Check if the username already exists
            If Not IsUsernameExists(username) Then
                ' If username is unique and password is strong, proceed with adding data to both tables
                Dim hashedPassword As String = HashPassword(password, salt)
                AddDataToTable(username, salt, hashedPassword)

                Me.Hide()
                Form1.Show()
            Else
                MessageBox.Show("Username already exists. Please choose a different username.", "Choose Another")
            End If
        Catch ex As Exception
            MsgBox("An error occurred: " & ex.Message)
        End Try
    End Sub

    Private Function InsertIntoAccounts(username As String, salt As String, hashedPassword As String) As Integer
        Dim query As String = "INSERT INTO Accounts (Username, Salt, HashedPassword) VALUES (@Username, @Salt, @HashedPassword)"

        Using cmd As New OleDbCommand(query, conn)
            cmd.Parameters.AddWithValue("@Username", username)
            cmd.Parameters.AddWithValue("@Salt", salt)
            cmd.Parameters.AddWithValue("@HashedPassword", hashedPassword)

            Try
                OpenConnection()

                ' Execute the insert query
                cmd.ExecuteNonQuery()

                ' Retrieve the last auto-generated ID using a separate query
                Dim getIdQuery As String = "SELECT MAX(AccountID) FROM Accounts"
                cmd.CommandText = getIdQuery

                Dim result As Object = cmd.ExecuteScalar()

                If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                    Return Convert.ToInt32(result)
                Else
                    Return 0
                End If
            Catch ex As Exception
                MsgBox("Error inserting into Accounts: " & ex.Message)
                Return 0
            Finally
                CloseConnection()
            End Try
        End Using
    End Function

    ' ... (existing code)

    ' TODO: Make a warning that this sign up is irreversible
    ' TODO: Put icons in the shit form 1 and 2 and everything gin between
    '  Xdddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddddd
End Class

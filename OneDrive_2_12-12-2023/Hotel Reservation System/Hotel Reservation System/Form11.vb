Imports System.Data.OleDb
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.VisualStyles.VisualStyleElement

Public Class Form11
    Dim connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source = C:\Users\HansZ\Downloads\OneDrive_2_12-12-2023\HotelDatabase.accdb"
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

    Public Sub LoadDataListView()
        Dim query As String = "SELECT * FROM Customers WHERE Deleted = 0"
        Dim cmd As New OleDbCommand(query, conn)
        OpenConnection()

        Dim DataReader As OleDbDataReader = cmd.ExecuteReader()

        ListView1.Clear()
        ListView1.View = View.Details

        ListView1.Columns.Add("CustomerID")
        ListView1.Columns.Add("AccountID")
        ListView1.Columns.Add("FullName")
        ListView1.Columns.Add("ContactInfo")
        ListView1.Columns.Add("Address")

        While DataReader.Read()
            Dim row As New ListViewItem
            For i As Integer = 0 To DataReader.FieldCount - 1
                If i = 0 Then
                    row.Text = DataReader(i).ToString()
                Else
                    row.SubItems.Add(DataReader(i).ToString())
                End If
            Next
            ListView1.Items.Add(row)
        End While

        For Each column As ColumnHeader In ListView1.Columns
            column.Width = -2
        Next
        ClosedConnection()
    End Sub

    Public Sub AddDataToTable(dataForColumn1 As String, dataForColumn2 As String, dataForColumn3 As String)
        Dim query As String = "INSERT INTO Customers (FullName, ContactInfo, Address) VALUES(@DataForColumn1, @DataForColumn2, @DataForColumn3)"

        Dim cmd As New OleDbCommand(query, conn)
        cmd.Parameters.AddWithValue("@DataForColumn1", dataForColumn1)
        cmd.Parameters.AddWithValue("@DataForColumn2", dataForColumn2)
        cmd.Parameters.AddWithValue("@DataForColumn3", dataForColumn3)

        OpenConnection()

        If cmd.ExecuteNonQuery() > 0 Then
            txtFullName.Text = ("")
            txtContactInfo.Mask = ("")
            txtAddress.Text = ("")
            MsgBox("Sucessfully Added")
        Else
            MsgBox("Failed to Add new Record")
        End If
        ClosedConnection()
    End Sub

    Private Sub Add_Click(sender As Object, e As EventArgs) Handles Add.Click
        Dim dataColumn1 As String = txtFullName.Text
        Dim dataColumn2 As String = txtContactInfo.Mask
        Dim dataColumn3 As String = txtAddress.Text

        If dataColumn1 = "" And dataColumn2 = "" And dataColumn3 = "" Then
            MsgBox("Field cannot be empty")
        Else
            AddDataToTable(dataColumn1, dataColumn2, dataColumn3)
            LoadDataListView()
        End If
    End Sub

    Private Sub UpdateToTable(primaryKeyValue As Integer, dataForColumn1 As String, dataForColumn2 As String, dataForColumn3 As String, dataForColumn4 As String)
        Dim query As String = "UPDATE Customers SET AccountID = @DataForColumn1, FullName = @DataForColumn2, ContactInfo = @DataForColumn3, Address = @DataForColumn4 WHERE CustomerID = @PrimaryKeyValue"
        Dim cmd As New OleDbCommand(query, conn)
        cmd.Parameters.AddWithValue("@DataForColumn1", dataForColumn1)
        cmd.Parameters.AddWithValue("@DataForColumn2", dataForColumn2)
        cmd.Parameters.AddWithValue("@DataForColumn3", dataForColumn3)
        cmd.Parameters.AddWithValue("@DataForColumn4", dataForColumn4)
        cmd.Parameters.AddWithValue("@PrimaryKeyValue", primaryKeyValue)

        OpenConnection()

        Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
        If rowsAffected > 0 Then
            MsgBox("Successfully Updated")
            txtFullName.Clear()
            txtContactInfo.Clear()
            txtAddress.Clear()
            ListView1.SelectedItems.Clear()
        End If

        ClosedConnection()
    End Sub


    Private Function IsPhoneNumberComplete(phoneNumber As String) As Boolean
        ' Check if the phone number has the required format based on your mask
        ' Adjust this condition based on the actual format of the MaskedTextBox
        Dim isValidFormat As Boolean = Regex.IsMatch(phoneNumber, "\(\+63\) \d{4} \d{3} \d{4}")

        ' Output the actual value of phoneNumber and the result of the format check
        Console.WriteLine($"Phone Number: {phoneNumber}, Valid Format: {isValidFormat}")

        Return isValidFormat
    End Function

    Private Sub Form2_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Trigger the Paint event to draw the rectangle
        Me.Invalidate()

        ' Centers window
        CenterToParent()

        ' Set the mask for the contact info textbox
        txtContactInfo.Mask = "(+63) 0000 000 0000"

        ' Disables Customer menu strip
        CustomerToolStripMenuItem.Enabled = False
    End Sub

    Private Sub ListView1SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListView1.SelectedIndexChanged
        If ListView1.SelectedItems.Count > 0 Then
            Dim selectedItems As ListViewItem = ListView1.SelectedItems(0)

            txtAccountID.Text = selectedItems.SubItems(1).Text
            txtFullName.Text = selectedItems.SubItems(2).Text
            txtContactInfo.Mask = selectedItems.SubItems(3).Text
            txtAddress.Text = selectedItems.SubItems(4).Text
        End If
    End Sub

    Private Sub Update_Click(sender As Object, e As EventArgs) Handles Update.Click
        Dim aid As String = txtAccountID.Text
        Dim fn As String = txtFullName.Text
        Dim ci As String = txtContactInfo.Text
        Dim add As String = txtAddress.Text

        If ListView1.SelectedItems.Count > 0 Then
            Dim selectedItem As ListViewItem = ListView1.SelectedItems(0)
            Dim customerID As Integer = Convert.ToInt32(selectedItem.Text)

            UpdateToTable(customerID, aid, fn, ci, add)
            LoadDataListView()
        Else
            MsgBox("Please Select An Item to update")
        End If
    End Sub

    Private Sub Search_Click(sender As Object, e As EventArgs) Handles Search.Click
        ' Call the SearchData method when the Search button is clicked
        SearchData(txtSearch.Text)
    End Sub

    ' New method to perform search in the database
    Private Sub SearchData(searchText As String)
        Dim query As String = "SELECT * FROM Customers WHERE Deleted = 0 AND (FullName LIKE @SearchText OR ContactInfo LIKE @SearchText OR Address LIKE @SearchText)"
        Dim cmd As New OleDbCommand(query, conn)
        cmd.Parameters.AddWithValue("@SearchText", "%" & searchText & "%")

        OpenConnection()

        Try
            Dim DataReader As OleDbDataReader = cmd.ExecuteReader()

            ' Clear existing items in the ListView
            ListView1.Items.Clear()

            While DataReader.Read()
                Dim row As New ListViewItem
                For i As Integer = 0 To DataReader.FieldCount - 1
                    If i = 0 Then
                        row.Text = DataReader(i).ToString()
                    Else
                        row.SubItems.Add(DataReader(i).ToString())
                    End If
                Next
                ListView1.Items.Add(row)
            End While

            For Each column As ColumnHeader In ListView1.Columns
                column.Width = -2
            Next
        Catch ex As Exception
            MsgBox("Error searching data: " & ex.Message)
        Finally
            ClosedConnection()
        End Try
    End Sub

    Public Sub SoftDeletionFromTable(recordID As Integer)
        Dim query As String = "UPDATE Customers SET Deleted = 1 WHERE CustomerID = @RecordID"
        Dim cmd As New OleDbCommand(query, conn)
        cmd.Parameters.AddWithValue("@RecordID", recordID)

        OpenConnection()

        Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
        If rowsAffected > 0 Then
            MsgBox("Sucessfully Deleted")
            ListView1.SelectedItems.Clear()
        Else
            MsgBox("Deletion Failed")
        End If

        ClosedConnection()
    End Sub

    Private Sub Delete_Click(sender As Object, e As EventArgs) Handles Delete.Click
        If ListView1.SelectedItems.Count > 0 Then
            Dim result As DialogResult = MessageBox.Show("Are you sure you want to delete this row?", "Verification", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If result = DialogResult.Yes Then
                Dim selectedItem As ListViewItem = ListView1.SelectedItems(0)
                Dim RoomID As Integer = Convert.ToInt32(selectedItem.Text)

                SoftDeletionFromTable(RoomID)
                LoadDataListView()
            End If
        Else
            MsgBox("Please Select first an item to Delete")
        End If
    End Sub

    Private Sub Retrieve_Click(sender As Object, e As EventArgs) Handles Retrieve.Click
        LoadDataListView()
    End Sub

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

End Class

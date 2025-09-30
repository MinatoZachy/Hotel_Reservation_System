Imports System.Data.OleDb
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Public Class Form13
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

    Private Sub Form13_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CenterToParent()

        ReservationToolStripMenuItem.Enabled = False
    End Sub

    Public Sub LoadDataListView()
        Dim query As String = "SELECT * FROM Reservation WHERE Deleted = 0"
        Dim cmd As New OleDbCommand(query, conn)

        OpenConnection()

        Try
            Dim DataReader As OleDbDataReader = cmd.ExecuteReader()

            ListView1.Clear()
            ListView1.View = View.Details

            ListView1.Columns.Add("ReservationID")
            ListView1.Columns.Add("CustomerID")
            ListView1.Columns.Add("RoomID")
            ListView1.Columns.Add("StartDate")
            ListView1.Columns.Add("EndDate")
            ListView1.Columns.Add("TotalPayment")
            ' Add other columns as needed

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

            txtStartDate.Mask = "00/00/0000"
            txtEndDate.Mask = "00/00/0000"

            For Each column As ColumnHeader In ListView1.Columns
                column.Width = -2
            Next
        Catch ex As Exception
            MsgBox("Error loading data: " & ex.Message)
        Finally
            ClosedConnection()
        End Try
    End Sub

    Private Sub ListView1SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListView1.SelectedIndexChanged
        If ListView1.SelectedItems.Count > 0 Then
            Dim selectedItems As ListViewItem = ListView1.SelectedItems(0)

            ' Temporarily remove the mask to allow editing
            txtStartDate.Mask = ""
            txtEndDate.Mask = ""

            ' Set the text
            txtCustomerID.Text = selectedItems.SubItems(1).Text
            txtRoomID.Text = selectedItems.SubItems(2).Text
            txtStartDate.Text = selectedItems.SubItems(3).Text
            txtEndDate.Text = selectedItems.SubItems(4).Text
            txtTotalPayment.Text = selectedItems.SubItems(5).Text

            ' Reapply the mask after setting the text
            txtStartDate.Mask = "99/99/0000 00:00"
            txtEndDate.Mask = "99/99/0000 00:00"
        End If
    End Sub
    Public Sub AddDataToTable(dataForColumn1 As String, dataForColumn2 As String, dataForColumn3 As String, dataForColumn4 As String, dataForColumn5 As String)
        ' Specify the date format without time component
        Dim dateFormat As String = "MM/dd/yyyy"

        ' Check and convert StartDate
        If Date.TryParseExact(dataForColumn3, dateFormat, Nothing, Globalization.DateTimeStyles.None, Nothing) Then
            ' Check and convert EndDate
            If Date.TryParseExact(dataForColumn4, dateFormat, Nothing, Globalization.DateTimeStyles.None, Nothing) Then
                Dim query As String = "INSERT INTO Reservation (CustomerID, RoomID, StartDate, EndDate, TotalPayment) VALUES (@DataForColumn1, @DataForColumn2, @DataForColumn3, @DataForColumn4, @DataForColumn5)"

                Dim cmd As New OleDbCommand(query, conn)
                cmd.Parameters.AddWithValue("@DataForColumn1", dataForColumn1)
                cmd.Parameters.AddWithValue("@DataForColumn2", dataForColumn2)
                cmd.Parameters.AddWithValue("@DataForColumn3", Date.ParseExact(dataForColumn3, dateFormat, Nothing)) ' Convert to Date without time
                cmd.Parameters.AddWithValue("@DataForColumn4", Date.ParseExact(dataForColumn4, dateFormat, Nothing)) ' Convert to Date without time
                cmd.Parameters.AddWithValue("@DataForColumn5", dataForColumn5)

                OpenConnection()

                If cmd.ExecuteNonQuery() > 0 Then
                    MsgBox("Successfully Added")

                    ' After successful insertion, update the ListView
                    LoadDataListView()
                Else
                    MsgBox("Failed to Add new Record")
                End If
            Else
                MsgBox("Invalid End Date format. Please enter a valid date.")
            End If
        Else
            MsgBox("Invalid Start Date format. Please enter a valid date.")
        End If

        ClosedConnection()
    End Sub

    Private Sub Add_Click(sender As Object, e As EventArgs) Handles Add.Click
        Dim dataColumn1 As String = txtCustomerID.Text
        Dim dataColumn2 As String = txtRoomID.Text
        Dim dataColumn3 As String = txtStartDate.Text
        Dim dataColumn4 As String = txtEndDate.Text
        Dim dataColumn5 As String = txtTotalPayment.Text

        ' Check and convert StartDate
        If DateTime.TryParse(dataColumn3, Nothing) Then
            ' Check and convert EndDate
            If DateTime.TryParse(dataColumn4, Nothing) Then
                ' Add data to the database
                AddDataToTable(dataColumn1, dataColumn2, dataColumn3, dataColumn4, dataColumn5)

                ' Update the ListView with the new data
                LoadDataListView()

                ' Clear the textboxes after adding data
                txtCustomerID.Clear()
                txtRoomID.Clear()
                txtStartDate.Clear()
                txtEndDate.Clear()
                txtTotalPayment.Clear()
            Else
                MsgBox("Invalid End Date format. Please enter a valid date.")
            End If
        Else
            MsgBox("Invalid Start Date format. Please enter a valid date.")
        End If
    End Sub
    Public Sub UpdateDataInTable(recordID As Integer, newDataForColumn1 As String, newDataForColumn2 As String, newDataForColumn3 As String, newDataForColumn4 As String, newDataForColumn5 As String)
        Dim query As String = "UPDATE Reservation SET CustomerID = @NewDataForColumn1, RoomID = @NewDataForColumn2, StartDate = @NewDataForColumn3, EndDate = @NewDataForColumn4, TotalPayment = @NewDataForColumn5 WHERE ReservationID = @RecordID"

        Dim cmd As New OleDbCommand(query, conn)
        cmd.Parameters.AddWithValue("@NewDataForColumn1", newDataForColumn1)
        cmd.Parameters.AddWithValue("@NewDataForColumn2", newDataForColumn2)
        cmd.Parameters.AddWithValue("@NewDataForColumn3", Date.ParseExact(newDataForColumn3, "MM/dd/yyyy HH:mm", Nothing)) ' Convert to Date with time
        cmd.Parameters.AddWithValue("@NewDataForColumn4", Date.ParseExact(newDataForColumn4, "MM/dd/yyyy HH:mm", Nothing)) ' Convert to Date with time
        cmd.Parameters.AddWithValue("@NewDataForColumn5", newDataForColumn5)
        cmd.Parameters.AddWithValue("@RecordID", recordID)

        OpenConnection()

        If cmd.ExecuteNonQuery() > 0 Then
            MsgBox("Successfully Updated")

            ' After successful update, refresh the ListView
            LoadDataListView()
        Else
            MsgBox("Failed to Update Record")
        End If

        ClosedConnection()
    End Sub

    Private Sub Update_Click(sender As Object, e As EventArgs) Handles Update.Click
        If ListView1.SelectedItems.Count > 0 Then
            Dim selectedItems As ListViewItem = ListView1.SelectedItems(0)

            ' Get the record ID from the first subitem (assuming ReservationID is in the first subitem)
            Dim recordID As Integer = CInt(selectedItems.SubItems(0).Text)

            Dim newDataColumn1 As String = txtCustomerID.Text
            Dim newDataColumn2 As String = txtRoomID.Text
            Dim newDataColumn3 As String = txtStartDate.Text ' Use .Text to get entered value
            Dim newDataColumn4 As String = txtEndDate.Text ' Use .Text to get entered value
            Dim newDataColumn5 As String = txtTotalPayment.Text

            If recordID > 0 And newDataColumn1 <> "" And newDataColumn2 <> "" And newDataColumn3 <> "" And newDataColumn4 <> "" And newDataColumn5 <> "" Then
                UpdateDataInTable(recordID, newDataColumn1, newDataColumn2, newDataColumn3, newDataColumn4, newDataColumn5)

                ' After successful update, refresh the ListView
                LoadDataListView()

                ' Clear the textboxes after updating data
                txtCustomerID.Clear()
                txtRoomID.Clear()
                txtStartDate.Clear()
                txtEndDate.Clear()
                txtTotalPayment.Clear()
            Else
                MsgBox("Please provide valid data and select a record to update.")
            End If
        Else
            MsgBox("Please select a record to update.")
        End If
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

    Public Sub SoftDeletionFromTable(ReservationID As Integer)
        Dim query As String = "UPDATE Reservation SET Deleted = 1 WHERE ReservationID = @ReservationID"
        Dim cmd As New OleDbCommand(query, conn)
        cmd.Parameters.AddWithValue("@ReservationID", ReservationID)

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
                Dim ReservationID As Integer = Convert.ToInt32(selectedItem.Text)
                txtCustomerID.Clear()
                txtRoomID.Clear()
                txtStartDate.Clear()
                txtEndDate.Clear()
                txtTotalPayment.Clear()
                SoftDeletionFromTable(ReservationID)
                LoadDataListView()
            End If
        Else
            MsgBox("Please Select first an item to Delete")
        End If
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

    Private Sub txtCustomerID_TextChanged(sender As Object, e As EventArgs) Handles txtCustomerID.TextChanged

    End Sub

    Private Sub txtTotalPayment_TextChanged(sender As Object, e As EventArgs) Handles txtTotalPayment.TextChanged
    End Sub

    Private Sub txtRoomID_TextChanged(sender As Object, e As EventArgs) Handles txtRoomID.TextChanged
    End Sub

    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged
    End Sub
    Private Sub PerformSearch()
        Dim searchText As String = txtSearch.Text.Trim()

        If Not String.IsNullOrEmpty(searchText) Then
            Dim query As String = "SELECT * FROM Reservation WHERE Deleted = 0 AND (CustomerID LIKE @SearchText OR RoomID LIKE @SearchText OR StartDate LIKE @SearchText OR EndDate LIKE @SearchText OR TotalPayment LIKE @SearchText)"
            Dim cmd As New OleDbCommand(query, conn)
            cmd.Parameters.AddWithValue("@SearchText", "%" & searchText & "%")

            OpenConnection()

            Try
                Dim dataReader As OleDbDataReader = cmd.ExecuteReader()

                ListView1.Items.Clear()

                While dataReader.Read()
                    Dim row As New ListViewItem

                    For i As Integer = 0 To dataReader.FieldCount - 1
                        If i = 0 Then
                            row.Text = dataReader(i).ToString()
                        Else
                            row.SubItems.Add(dataReader(i).ToString())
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
        Else
            MsgBox("Please enter search text")
        End If
    End Sub
End Class
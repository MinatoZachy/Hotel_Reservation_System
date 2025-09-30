Imports System.Data.OleDb
Imports System.Security.Cryptography
Imports System.Text
Imports System.Text.RegularExpressions
Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Public Class Form12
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
        Dim query As String = "SELECT * FROM Room"
        Dim cmd As New OleDbCommand(query, conn)
        OpenConnection()

        Dim DataReader As OleDbDataReader = cmd.ExecuteReader()

        ListView1.Clear()
        ListView1.View = View.Details

        'txtRoomName, txtPrice
        ListView1.Columns.Add("RoomID")
        ListView1.Columns.Add("RoomName")
        ListView1.Columns.Add("Price")
        ListView1.Columns.Add("Status")

        While DataReader.Read()
            Dim row As New ListViewItem
            For i As Integer = 0 To DataReader.FieldCount - 1
                Dim value As String = DataReader(i).ToString()

                If i = 0 Then
                    row.Text = value
                ElseIf i = 3 Then ' Check if it is the "Status" column
                    If Convert.ToBoolean(value) Then
                        row.SubItems.Add("Available")
                    Else
                        row.SubItems.Add("Not Available")
                    End If
                Else
                    row.SubItems.Add(value)
                End If
            Next
            ListView1.Items.Add(row)
        End While

        For Each column As ColumnHeader In ListView1.Columns
            column.Width = -2
        Next
        ClosedConnection()
    End Sub

    Public Sub AddDataToTable(dataForColumn1 As String, price As Double, dataForColumn3 As String)
        Dim query As String = "INSERT INTO Room (RoomName, Price, Status) VALUES(@DataForColumn1, @DataForColumn2, @DataForColumn3)"

        Dim cmd As New OleDbCommand(query, conn)
        cmd.Parameters.AddWithValue("@DataForColumn1", dataForColumn1)
        cmd.Parameters.AddWithValue("@DataForColumn2", price)
        cmd.Parameters.AddWithValue("@DataForColumn3", Boolean.Parse(dataForColumn3))
        OpenConnection()

        If cmd.ExecuteNonQuery() > 0 Then
            txtRoomName.Text = ("")
            txtPrice.Text = ("")
            txtStatus.Text = ("")

            MsgBox("Sucessfully Added")
        Else
            MsgBox("Failed to Add new Record")
        End If
        ClosedConnection()

    End Sub

    Private Sub Retrieve_Click(sender As Object, e As EventArgs) Handles Retrieve.Click
        LoadDataListView()
    End Sub

    Private Sub Add_Click(sender As Object, e As EventArgs)
        Dim dataColumn1 As String = txtRoomName.Text
        Dim dataColumn2 As String = txtPrice.Text
        Dim dataColumn3 As String = txtStatus.Text

        If dataColumn1 = "" Or dataColumn2 = "" Then
            MsgBox("Room Name and Price cannot be empty")
        Else
            Dim price As Double

            If Double.TryParse(dataColumn2, price) Then
                ' Conversion successful
                AddDataToTable(dataColumn1, price, dataColumn3)
                LoadDataListView()
            Else
                ' Conversion failed
                MsgBox("Invalid input for Price. Please enter a valid number.")
            End If
        End If
    End Sub

    Private Sub Search_Click(sender As Object, e As EventArgs) Handles Search.Click
        PerformSearch()
    End Sub

    Private Sub Update_Click(sender As Object, e As EventArgs) Handles Update.Click
        Dim Rn As String = txtRoomName.Text
        Dim Pr As String = txtPrice.Text
        Dim Stat As String = txtStatus.Text


        If ListView1.SelectedItems.Count > 0 Then
            Dim selectedItem As ListViewItem = ListView1.SelectedItems(0)
            Dim RoomID As Integer = Convert.ToInt32(selectedItem.Text)

            Dim price As Double

            If Double.TryParse(Pr, price) Then
                UpdateToTable(RoomID, Rn, price, Stat)
                LoadDataListView()
            Else
                MsgBox("Invalid input for Price. Please enter a valid number")
            End If
        Else
            MsgBox("Please Select An Item to update")
        End If
    End Sub

    Private Function connectionString() As Object
        Throw New NotImplementedException()
    End Function

    Public Sub UpdateToTable(primaryKeyValue As Integer, dataForColumn1 As String, dataForColumn2 As Double, dataForColumn3 As String)
        Dim query As String = "UPDATE Room SET RoomName = @DataForColumn1, Price = @DataForColumn2, Status = @DataForColumn3 WHERE RoomID = @PrimaryKeyValue"
        Dim cmd As New OleDbCommand(query, conn)
        cmd.Parameters.AddWithValue("@DataForColumn1", dataForColumn1)
        cmd.Parameters.AddWithValue("@DataForColumn2", dataForColumn2)
        cmd.Parameters.AddWithValue("@DataForColumn3", Boolean.Parse(dataForColumn3))
        cmd.Parameters.AddWithValue("@PrimaryKeyValue", primaryKeyValue)

        OpenConnection()

        Dim rowsAffected As Integer = cmd.ExecuteNonQuery()
        If rowsAffected > 0 Then
            MsgBox("Successfully Updated")
            txtRoomName.Clear()
            txtPrice.Clear()
            txtStatus.Clear()
            LoadDataListView() ' Reload the data after update
            ListView1.SelectedItems.Clear()
        Else
            MsgBox("Failed to update")
        End If

        ClosedConnection()
    End Sub

    Private Sub ListView1SelectedIndexChanged(sender As Object, e As EventArgs) Handles ListView1.SelectedIndexChanged
        If ListView1.SelectedItems.Count > 0 Then
            Dim selectedItems As ListViewItem = ListView1.SelectedItems(0)

            ' Check if subitems exist before accessing their properties
            If selectedItems.SubItems.Count >= 2 Then
                txtRoomName.Text = selectedItems.SubItems(1).Text ' Assuming "RoomName" is the second column (index 1)
            End If

            If selectedItems.SubItems.Count >= 3 Then
                txtPrice.Text = selectedItems.SubItems(2).Text ' Assuming "Price" is the third column (index 2)
            End If

            If selectedItems.SubItems.Count >= 4 Then
                txtStatus.Text = selectedItems.SubItems(3).Text ' Assuming "Status" is the fourth column (index 3)
            End If
        End If
    End Sub

    Private Sub Form12_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CenterToParent()

        RoomToolStripMenuItem.Enabled = False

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
    Private Sub txtSearch_TextChanged(sender As Object, e As EventArgs) Handles txtSearch.TextChanged

    End Sub
    Private Sub PerformSearch()
        Dim searchText As String = txtSearch.Text.Trim()

        If Not String.IsNullOrEmpty(searchText) Then
            Dim query As String = "SELECT * FROM Room WHERE RoomName LIKE @SearchText OR Price LIKE @SearchText OR Status LIKE @SearchText"
            Dim cmd As New OleDbCommand(query, conn)
            cmd.Parameters.AddWithValue("@SearchText", "%" & searchText & "%")

            OpenConnection()

            Try
                Dim dataReader As OleDbDataReader = cmd.ExecuteReader()

                ListView1.Items.Clear()

                While dataReader.Read()
                    Dim row As New ListViewItem

                    For i As Integer = 0 To dataReader.FieldCount - 1
                        Dim value As String = dataReader(i).ToString()

                        If i = 0 Then
                            row.Text = value
                        ElseIf i = 2 Then ' Check if it is the "Price" column
                            row.SubItems.Add(Double.Parse(value).ToString("C2"))
                        ElseIf i = 3 Then ' Check if it is the "Status" column
                            If Convert.ToBoolean(value) Then
                                row.SubItems.Add("Available")
                            Else
                                row.SubItems.Add("Not Available")
                            End If
                        Else
                            row.SubItems.Add(value)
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
Imports System.Text
Imports System.Data.OleDb
Imports System.Drawing
Imports System.Text.RegularExpressions

Public Class Form6
    Dim connStr As String = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source = C:\Users\HansZ\Downloads\OneDrive_2_12-12-2023\HotelDatabase.accdb"
    Dim conn As New OleDbConnection(connStr)
    Dim Timer As New System.Windows.Forms.Timer()

    'For arrow navigation
    Private imageList As New List(Of String)()
    Private currentIndex As Integer = 0

    Public Sub New()
        InitializeComponent()
        GlobalRefresh()
    End Sub
    Public Sub GlobalRefresh()
        Timer.Interval = 1000

        AddHandler Timer.Tick, AddressOf Timer_Tick

        Timer.Start()
    End Sub
    Private Sub Timer_Tick(sender As Object, e As EventArgs)
        PullDatabaseData()
    End Sub

    Private Sub Form6_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CenterToParent()

        PullDatabaseData()
        RoomPrice()

        'For the gallery
        imageList.Add("C:\Users\HansZ\Downloads\OneDrive_2_12-12-2023\Hotel Reservation System\Hotel Reservation System\Resources\OG Titan's Tranquility Room.jpg")
        imageList.Add("C:\Users\HansZ\Downloads\OneDrive_2_12-12-2023\Hotel Reservation System\Hotel Reservation System\Resources\2_Titan's Tranquility Room.jpg")
        imageList.Add("C:\Users\HansZ\Downloads\OneDrive_2_12-12-2023\Hotel Reservation System\Hotel Reservation System\Resources\3_Titan's Tranquility Room.jpg")
        imageList.Add("C:\Users\HansZ\Downloads\OneDrive_2_12-12-2023\Hotel Reservation System\Hotel Reservation System\Resources\4_Titan's Tranquility Room.jpg")
        Me.ControlBox = False
        DisplayImage()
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

    Private Sub StartDate_ValueChanged(sender As Object, e As EventArgs) Handles StartDate.ValueChanged
        RoomPrice()
    End Sub

    Private Sub EndDate_ValueChanged(sender As Object, e As EventArgs) Handles EndDate.ValueChanged
        RoomPrice()
    End Sub

    Private Sub Reserve_Click(sender As Object, e As EventArgs) Handles Reserve.Click
        ' Calculate the room price
        Dim roomPrice As Double = CalculatePrice()

        Dim result As DialogResult = MessageBox.Show("This is a warning message. Do you want to proceed?", "Warning", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning)

        If result = DialogResult.OK Then
            ' User clicked OK, perform the desired action
            ' For example, continue with the operation
            MessageBox.Show("Thank you for choosing our Hotel")
            UpdateRoomReserve()
            UpdateDatabaseWithDates(StartDate.Value, EndDate.Value)
        Else
            ' User clicked Cancel or closed the message box, handle accordingly
            ' For example, cancel the operation
            MessageBox.Show("Have a nice day!")
        End If
    End Sub

    Private Sub PullDatabaseData()
        ' Pull data from the database based on some criteria
        Dim query As String = "SELECT Status FROM Room WHERE Price = 1599.99"

        Using cmd As New OleDbCommand(query, conn)
            Try
                OpenConnection()

                ' Use ExecuteScalar to get a single value from the database
                Dim result As Object = cmd.ExecuteScalar()

                If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                    ' Check if the value is True (checked) or False (unchecked)
                    Dim isAvailable As Boolean = DirectCast(result, Boolean)

                    ' Set the label text based on the Yes/No value
                    If isAvailable Then
                        Status.Text = "Room is Available"
                    Else
                        Status.Text = "Room is Unavailable"
                    End If
                Else
                    ' Handle the case when the field is NULL
                    Status.Text = "Room status is unknown"
                End If

            Catch ex As Exception
                ' Handle any exceptions
                MessageBox.Show($"Error:  {ex.Message}")
            Finally
                CloseConnection()
            End Try
        End Using
    End Sub

    Private Sub RoomPrice()
        Dim selectedStartDate As DateTime = StartDate.Value
        Dim selectedEndDate As DateTime = EndDate.Value

        ' Calculate the number of days between the selected dates
        Dim numberOfDays As Integer = CInt((selectedEndDate - selectedStartDate).TotalDays)

        ' Retrieve the fixed price per day from the database
        Dim fixedPricePerDay As Double = GetFixedPricePerDayFromDatabase()

        ' Calculate the total price based on the number of days and the fixed price per day
        Dim totalPrice As Double = numberOfDays * fixedPricePerDay

        ' Display the total price in the Price label
        Price.Text = $"₱{totalPrice:N2}"
    End Sub

    Private Function CalculatePrice() As Double
        Dim selectedStartDate As DateTime = StartDate.Value
        Dim selectedEndDate As DateTime = EndDate.Value

        ' Calculate the number of days between the selected dates
        Dim numberOfDays As Integer = CInt((selectedEndDate - selectedStartDate).TotalDays)

        ' Retrieve the fixed price per day from the database
        Dim fixedPricePerDay As Double = GetFixedPricePerDayFromDatabase()

        ' Calculate the total price based on the number of days and the fixed price per day
        Dim totalPrice As Double = numberOfDays * fixedPricePerDay

        Return totalPrice
    End Function

    Private Function GetFixedPricePerDayFromDatabase() As Double
        ' Adjust the SQL query based on your database structure
        Dim query As String = "SELECT Price FROM Room WHERE RoomID = 3"

        Using cmd As New OleDbCommand(query, conn)
            Try
                OpenConnection()

                ' Use ExecuteScalar to get the fixed price per day from the database
                Dim result As Object = cmd.ExecuteScalar()

                If result IsNot Nothing AndAlso result IsNot DBNull.Value Then
                    Return Convert.ToDouble(result)
                Else
                    ' Handle the case when the field is NULL
                    MessageBox.Show("Fixed price per day not found in the database.")
                    Return 0.0
                End If

            Catch ex As Exception
                ' Handle any exceptions
                MessageBox.Show($"Error: {ex.Message}")
                Return 0.0
            Finally
                CloseConnection()
            End Try
        End Using
    End Function

    Private Sub Form1_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
        ' Create a Graphics object from the form's handle
        Dim g As Graphics = e.Graphics

        ' Define the color for the rectangle (#FB9620)
        Dim rectangleColor As Color = ColorTranslator.FromHtml("#FB9620")
        Dim darkRectangleColor As Color = ColorTranslator.FromHtml("#122029")

        ' Create a SolidBrush with the specified color
        Dim brush As New SolidBrush(rectangleColor)
        Dim pen As New Pen(darkRectangleColor, 2) '2 is width of stroke

        ' Specify the rectangle's position and size
        Dim topRectangle As New Rectangle(0, 0, 800, 60)
        Dim topStrokeRectangle As New Rectangle(0, 0, 800, 61)
        Dim priceStrokeRectangle As New Rectangle(521, 127, 255, 172)
        Dim priceRectangle As New Rectangle(521, 127, 255, 172)
        Dim strokeRectangle As New Rectangle(521, 320, 255, 220)
        Dim descriptionRectangle As New Rectangle(6, 380, 493, 160)

        ' Draw the filled rectangle on the form
        g.FillRectangle(brush, topRectangle)
        g.DrawRectangle(pen, topStrokeRectangle)
        g.FillRectangle(brush, priceRectangle)
        g.DrawRectangle(pen, strokeRectangle)
        g.DrawRectangle(pen, descriptionRectangle)

        ' Dispose of the brush to free up resources
        brush.Dispose()
    End Sub

    'For navigating more pictures in the room pictures
    Private Sub RightArrow_Click(sender As Object, e As EventArgs) Handles RightArrow.Click
        'Move to the next image
        currentIndex += 1

        If currentIndex >= imageList.Count Then
            currentIndex = 0
        End If

        DisplayImage()
    End Sub

    Private Sub LeftArrow_Click(sender As Object, e As EventArgs) Handles LeftArrow.Click
        'Move to the previous image
        currentIndex -= 1

        If currentIndex < 0 Then
            currentIndex = imageList.Count - 1
        End If

        DisplayImage()
    End Sub

    'For the picture gallery
    Private Sub DisplayImage()
        If currentIndex >= 0 AndAlso currentIndex < imageList.Count Then
            Gallery.Image = Image.FromFile(imageList(currentIndex))
        End If
    End Sub

    Private Sub ChooseAnotherRoom_Click(sender As Object, e As EventArgs) Handles ChooseAnotherRoom.Click
        Me.Hide()
        Form3.Show()
    End Sub
    Private Sub UpdateDatabaseWithDates(startDate As DateTime, endDate As DateTime)
        ' Adjust the SQL query based on your database structure
        Dim query As String = "INSERT INTO Reservation (RoomID, CustomerID, StartDate, EndDate, TotalPayment) VALUES (3, @CustomerID, @StartDate, @EndDate, @TotalPayment)"

        Using cmd As New OleDbCommand(query, conn)
            Try
                ' Open connection
                OpenConnection()

                ' Get the customerID from the Form1 property
                Dim customerID As Integer = Form1.CurrentCustomerID

                ' Add parameters to the query with formatted date strings, customerID, and total payment
                cmd.Parameters.AddWithValue("@CustomerID", customerID)
                cmd.Parameters.AddWithValue("@StartDate", startDate.ToString("MM/dd/yyyy HH:mm:ss"))
                cmd.Parameters.AddWithValue("@EndDate", endDate.ToString("MM/dd/yyyy HH:mm:ss"))

                ' Assuming Price.Text is a label displaying the total payment
                cmd.Parameters.AddWithValue("@TotalPayment", Decimal.Parse(Price.Text.Replace("₱", "")))

                ' Specify the parameter data types explicitly (OleDbType.VarWChar for date/time, OleDbType.Decimal for total payment)
                cmd.Parameters("@CustomerID").OleDbType = OleDbType.Integer
                cmd.Parameters("@StartDate").OleDbType = OleDbType.VarWChar
                cmd.Parameters("@EndDate").OleDbType = OleDbType.VarWChar
                cmd.Parameters("@TotalPayment").OleDbType = OleDbType.Decimal

                ' Execute the insert query
                cmd.ExecuteNonQuery()

                ' Inform the user that the insert was successful
                MessageBox.Show("Check-out successful. Database updated.")

            Catch ex As Exception
                ' Handle any exceptions
                MessageBox.Show($"Error: {ex.Message}")

            Finally
                ' Close connection
                CloseConnection()
            End Try
        End Using
    End Sub
    Public Sub UpdateRoomReserve()
        Try
            Using conn As New OleDbConnection(connStr)
                Using cmd As New OleDbCommand("UPDATE Room SET Status = 0 WHERE RoomID = 3 ", conn)
                    conn.Open()
                    cmd.ExecuteNonQuery()
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show($"Error updating room reservation: {ex.Message}")
        End Try
    End Sub

End Class

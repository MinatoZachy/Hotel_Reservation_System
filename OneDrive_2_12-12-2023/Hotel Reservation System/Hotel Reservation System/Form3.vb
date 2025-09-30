Imports System.Drawing
Imports System.Text
Imports System.Data.OleDb

Public Class Form3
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
    Private Sub OneEyedRetreat_MouseHover(sender As Object, e As EventArgs) Handles OneEyedRetreat.MouseHover
        OneEyedRetreat.Image = My.Resources.One_Eyed_Retreat_Hover
    End Sub
    Private Sub OneEyedRetreat_MouseLeave(sender As Object, e As EventArgs) Handles OneEyedRetreat.MouseLeave
        OneEyedRetreat.Image = My.Resources.One_Eyed_Retreat
    End Sub

    Private Sub VisionaryVistaSuite_MouseHover(sender As Object, e As EventArgs) Handles VisionaryVistaSuite.MouseHover
        VisionaryVistaSuite.Image = My.Resources.Visionary_Vista_Suite_Hover
    End Sub
    Private Sub VisionaryVistaSuite_MouseLeave(sender As Object, e As EventArgs) Handles VisionaryVistaSuite.MouseLeave
        VisionaryVistaSuite.Image = My.Resources.Visionary_Vista_Suite
    End Sub

    Private Sub TitanTranquilityRoom_MouseHover(sender As Object, e As EventArgs) Handles TitanTranquilityRoom.MouseHover
        TitanTranquilityRoom.Image = My.Resources.Titan_s_Tranquility_Room_Hover
    End Sub
    Private Sub TitanTranquilityRoom_MouseLeave(sender As Object, e As EventArgs) Handles TitanTranquilityRoom.MouseLeave
        TitanTranquilityRoom.Image = My.Resources.Titan_s_Tranquility_Room
    End Sub
    Private Sub OneEyedRetreat_MouseClick(sender As Object, e As MouseEventArgs) Handles OneEyedRetreat.MouseClick
        Me.Hide()
        Form4.Show()
    End Sub
    Private Sub VisionaryVistaSuite_MouseClick(sender As Object, e As MouseEventArgs) Handles VisionaryVistaSuite.MouseClick
        Me.Hide()
        Form5.Show()
    End Sub
    Private Sub TitanTranquilityRoom_MouseClick(sender As Object, e As MouseEventArgs) Handles TitanTranquilityRoom.MouseClick
        Me.Hide()
        Form6.Show()
    End Sub

    Private Sub Form3_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.ControlBox = False
        ' TODO: MAKE A BUTTON TO CLOSE THE PROGRAM XDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDDD
    End Sub

    Private _username As String
    Public Property Username As String
        Get
            Return _username
        End Get
        Set(value As String)
            _username = value
        End Set
    End Property

    Private Sub LogOut_Click(sender As Object, e As EventArgs) Handles LogOut.Click
        UpdateLoggedInStatus(_username, False)


        Me.Hide()
        Form1.Show()
    End Sub
    Private Sub UpdateLoggedInStatus(username As String, loggedIn As Boolean)
        Dim updateQuery As String = "UPDATE Accounts SET LoggedIn = @LoggedIn WHERE Username = @Username"

        Try
            OpenConnection()
            Using cmd As New OleDbCommand(updateQuery, conn)
                cmd.Parameters.AddWithValue("@LoggedIn", loggedIn)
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
End Class
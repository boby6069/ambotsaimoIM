Imports MySql.Data.MySqlClient
Imports System.Drawing

Module ModuleSlotColor

    Public connectionString As String = "server=localhost;user id=root;password=;database=parking"

    ' ✅ Shared function to color labels inside any UC or Form
    Public Sub UpdateSlotColorsInControl(target As Control)
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()

                Dim query As String = "SELECT spot_number FROM parking_records WHERE time_out IS NULL"
                Using cmd As New MySqlCommand(query, con)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        Dim occupiedSlots As New List(Of String)
                        While reader.Read()
                            occupiedSlots.Add(reader("spot_number").ToString().ToUpper())
                        End While

                        ' Recursive coloring
                        ColorLabelsRecursive(target, occupiedSlots)
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error updating slot colors: " & ex.Message)
        End Try
    End Sub

    ' 🌀 Recursively find labels inside containers
    Private Sub ColorLabelsRecursive(parent As Control, occupiedSlots As List(Of String))
        For Each ctrl As Control In parent.Controls
            If TypeOf ctrl Is Label Then
                Dim lbl As Label = CType(ctrl, Label)
                If occupiedSlots.Contains(lbl.Text.ToUpper()) Then
                    lbl.BackColor = Color.Firebrick   ' 🔴 Occupied
                    lbl.ForeColor = Color.White
                Else
                    lbl.BackColor = Color.LimeGreen    ' 🟢 Available
                    lbl.ForeColor = Color.Black
                End If
            ElseIf ctrl.HasChildren Then
                ColorLabelsRecursive(ctrl, occupiedSlots)
            End If
        Next
    End Sub
    ' ✅ Updates both Available and Occupied labels in the Dashboard
    Public Sub UpdateSlotCount(lblAvailable As Label, lblOccupied As Label)
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()

                ' Count occupied slots
                Dim queryOccupied As String = "SELECT COUNT(*) FROM parking_records WHERE time_out IS NULL"
                Using cmdOccupied As New MySqlCommand(queryOccupied, con)
                    Dim occupiedCount As Integer = Convert.ToInt32(cmdOccupied.ExecuteScalar())

                    ' Example: total slots (update if your zones change)
                    Dim totalSlots As Integer = 36  ' A1–A12, B1–B12, C1–C12

                    ' Calculate available
                    Dim availableCount As Integer = totalSlots - occupiedCount

                    ' Update label texts
                    lblAvailable.Text = availableCount.ToString()
                    lblOccupied.Text = occupiedCount.ToString()

                    ' Optional styling
                    If availableCount <= 3 Then
                        lblAvailable.ForeColor = Color.Red
                    Else
                        lblAvailable.ForeColor = Color.LimeGreen
                    End If

                    lblOccupied.ForeColor = Color.Goldenrod
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error counting slots: " & ex.Message)
        End Try
    End Sub

End Module


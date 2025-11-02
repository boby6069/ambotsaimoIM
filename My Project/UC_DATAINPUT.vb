Imports MySql.Data.MySqlClient
Imports System.Text.RegularExpressions

Public Class UC_DATAINPUT
    Public Shared CurrentInstance As UC_DATAINPUT
    Private connectionString As String = "server=localhost;user id=root;password=;database=parking"
    Private sectionName As String

    ' Clear fields
    Public Sub ClearAllFields()
        If Me.InvokeRequired Then
            Me.Invoke(Sub() ClearAllFields())
            Return
        End If
        Try
            VehicleIDtxt.Clear()
            VehicleTypeCmb.SelectedIndex = -1
            VehicleTypeCmb.Text = "Select Vehicle Type"
            LabelTimeIn.Text = "Time In: —"
        Catch ex As Exception
            MessageBox.Show("Error clearing DataInput fields: " & ex.Message)
        End Try
    End Sub

    Public Sub New(section As String)
        InitializeComponent()
        sectionName = section
    End Sub

    Private Sub UC_DATAINPUT_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CurrentInstance = Me
        LabelSection.Text = "Currently Viewing: " & sectionName

        ' Force uppercase for plate number
        VehicleIDtxt.CharacterCasing = CharacterCasing.Upper

        ' Populate vehicle types
        VehicleTypeCmb.Items.Clear()
        VehicleTypeCmb.Items.AddRange(New Object() {
            "CAR",
            "MOTORCYCLE",
            "TRUCK",
            "SUV",
            "VAN"
        })
        VehicleTypeCmb.Text = "Select Vehicle Type"

        LoadCurrentSlotData()
    End Sub

    ' ✅ Restrict what user types in the plate box
    Private Sub VehicleIDtxt_KeyPress(sender As Object, e As KeyPressEventArgs) Handles VehicleIDtxt.KeyPress
        ' Allow control keys (like Backspace)
        If Char.IsControl(e.KeyChar) Then Return

        ' Only allow letters and numbers
        If Not Char.IsLetterOrDigit(e.KeyChar) Then
            e.Handled = True
            MessageBox.Show("Only letters and numbers are allowed in a plate number.", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        ' Limit to 6 characters exactly
        If VehicleIDtxt.TextLength >= 6 Then
            e.Handled = True
            MessageBox.Show("Plate number must be exactly 6 characters (e.g., ABC123).", "Too Long", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        End If
    End Sub

    ' ✅ When user presses Enter
    Private Sub VehicleIDtxt_KeyDown(sender As Object, e As KeyEventArgs) Handles VehicleIDtxt.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            ' Move focus or submit
            If VehicleTypeCmb.Text = "Select Vehicle Type" OrElse VehicleTypeCmb.SelectedIndex = -1 Then
                VehicleTypeCmb.Focus()
            Else
                SaveBtn_Click(Savebtn, EventArgs.Empty)
            End If
        End If
    End Sub

    ' ✅ Load slot data
    Public Sub LoadCurrentSlotData()
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()
                Dim query As String = "SELECT vehicle_plate_number, vehicle_type, time_in FROM parking_records WHERE spot_number=@spot AND time_out IS NULL"
                Using cmd As New MySqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@spot", sectionName)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            VehicleIDtxt.Text = reader("vehicle_plate_number").ToString()
                            VehicleTypeCmb.Text = reader("vehicle_type").ToString().ToUpper()
                            LabelTimeIn.Text = "Time In: " & Convert.ToDateTime(reader("time_in")).ToString("yyyy-MM-dd HH:mm:ss")
                        Else
                            VehicleIDtxt.Clear()
                            VehicleTypeCmb.Text = "Select Vehicle Type"
                            LabelTimeIn.Text = "Time In: —"
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading slot data: " & ex.Message)
        End Try
    End Sub

    ' ✅ SAVE BUTTON
    Private Sub SaveBtn_Click(sender As Object, e As EventArgs) Handles Savebtn.Click
        Try
            Dim plate As String = VehicleIDtxt.Text.Trim().ToUpper()
            Dim vehicleType As String = VehicleTypeCmb.Text.Trim()

            ' --- Basic field check ---
            If String.IsNullOrWhiteSpace(plate) OrElse vehicleType = "Select Vehicle Type" Then
                MessageBox.Show("Please enter all required fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Return
            End If

            ' --- Strict plate format check: 3 letters + 3 digits ---
            Dim platePattern As String = "^[A-Z]{3}[0-9]{3}$"
            If Not Regex.IsMatch(plate, platePattern) Then
                MessageBox.Show("Invalid plate number format." & vbCrLf &
                                "It must be exactly 6 characters, with 3 letters followed by 3 numbers (e.g., ABC123).",
                                "Invalid Plate Number", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Return
            End If

            ' --- Save to database ---
            Using con As New MySqlConnection(connectionString)
                con.Open()
                Dim query As String = "
                    INSERT INTO parking_records (time_in, vehicle_plate_number, vehicle_type, zone, spot_number)
                    VALUES (@time_in, @plate, @type, @zone, @spot)"
                Using cmd As New MySqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@time_in", DateTime.Now)
                    cmd.Parameters.AddWithValue("@plate", plate)
                    cmd.Parameters.AddWithValue("@type", vehicleType)
                    cmd.Parameters.AddWithValue("@zone", sectionName.Substring(0, 1))
                    cmd.Parameters.AddWithValue("@spot", sectionName)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Vehicle successfully added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            LoadCurrentSlotData()
            If ParkingManagement.CurrentInstance IsNot Nothing Then
                ParkingManagement.CurrentInstance.UpdateSlotColors()
                ' Refresh the available/occupied counters as well
                Try
                    ParkingManagement.CurrentInstance.RefreshCounts()
                Catch ex As Exception
                    ' swallow - don't break UI on failure
                End Try
            End If

        Catch ex As Exception
            MessageBox.Show("Error saving data: " & ex.Message)
        End Try
    End Sub

    ' ✅ CHECKOUT BUTTON
    Private Sub CheckoutBtn_Click(sender As Object, e As EventArgs) Handles CheckoutBtn.Click
        Try
            If String.IsNullOrWhiteSpace(VehicleIDtxt.Text) OrElse VehicleTypeCmb.Text = "Select Vehicle Type" Then
                MessageBox.Show("No active vehicle in this slot to check out.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information)
                Return
            End If

            Dim billingForm As New BillingForm(sectionName)
            billingForm.ShowDialog()

            LoadCurrentSlotData()
            If ParkingManagement.CurrentInstance IsNot Nothing Then
                ParkingManagement.CurrentInstance.UpdateSlotColors()
            End If

        Catch ex As Exception
            MessageBox.Show("Error opening billing form: " & ex.Message)
        End Try
    End Sub
End Class

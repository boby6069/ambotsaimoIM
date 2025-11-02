Imports MySql.Data.MySqlClient

Public Class BillingForm
    Private connectionString As String = "server=localhost;user id=root;password=;database=parking"
    Private spotName As String
    Private ratePerHour As Decimal = 20 ' 💲 Change this if your rate is different

    Public Property transactionID As String
    Public Property SpotID As String
    Public Property VehicleID As String
    Public Property VehicleType As String
    Public Property totalDue As Decimal
    Public Property durationMinutes As Integer
    Public Property amountPaid As Decimal
    Public Property changeDue As Decimal
    Public Property paymentMethod As String
    Public Property TimeIn As DateTime

    Public Sub New(spot As String)
        InitializeComponent()
        spotName = spot
    End Sub

    ' 🔹 On load
    Private Sub BillingForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        RateTxt.Text = ratePerHour.ToString("F2")
        SpotIDtxt.Text = spotName
        TextBoxTimeOut.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        LoadVehicleData()

        ' 🔒 Make ticket info read-only
        LockTicketFields()

        ' 🔹 Setup payment combo box
        SetupPaymentComboBox()
    End Sub

    ' 🔒 Make all displayed ticket info non-editable
    Private Sub LockTicketFields()
        SpotIDtxt.ReadOnly = True
        VehicleIDtxt.ReadOnly = True
        VehicleTypeTxt.ReadOnly = True
        TimeInTxt.ReadOnly = True
        DurationTxt.ReadOnly = True
        RateTxt.ReadOnly = True
        TotalDueTxt.ReadOnly = True
        ChangeDueTxt.ReadOnly = True
        TextBoxTimeOut.ReadOnly = True

        ' ✅ Only allow editing of AmountPaid
        AmountPaidTxt.ReadOnly = False
    End Sub

    ' 🔹 Setup payment combo box to be dropdown-only
    Private Sub SetupPaymentComboBox()
        paymentcmb.DropDownStyle = ComboBoxStyle.DropDownList  ' prevents typing
        paymentcmb.Items.Clear()
        paymentcmb.Items.Add("Cash")
        paymentcmb.SelectedIndex = -1
    End Sub

    ' 🔹 Load vehicle details from DB
    Private Sub LoadVehicleData()
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()
                Dim query As String =
                    "SELECT vehicle_plate_number, vehicle_type, time_in 
                     FROM parking_records 
                     WHERE spot_number=@spot AND time_out IS NULL"

                Using cmd As New MySqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@spot", spotName)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        If reader.Read() Then
                            VehicleIDtxt.Text = reader("vehicle_plate_number").ToString()
                            VehicleTypeTxt.Text = reader("vehicle_type").ToString()

                            If Not IsDBNull(reader("time_in")) Then
                                TimeIn = Convert.ToDateTime(reader("time_in"))
                                TimeInTxt.Text = TimeIn.ToString("yyyy-MM-dd HH:mm:ss")
                            Else
                                MessageBox.Show("Missing Time In for this vehicle.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                                Exit Sub
                            End If

                            CalculateFee()
                        Else
                            MessageBox.Show("No active record found for this spot.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Exit Sub
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message)
        End Try
    End Sub

    ' 🔹 Compute duration and total due
    Private Sub CalculateFee()
        Try
            If TimeIn = DateTime.MinValue Then
                MessageBox.Show("Time In is not available. Please check the record.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            Dim timeOut As DateTime = DateTime.Now
            TextBoxTimeOut.Text = timeOut.ToString("yyyy-MM-dd HH:mm:ss")

            Dim duration As TimeSpan = timeOut - TimeIn
            Dim totalHours As Double = Math.Ceiling(duration.TotalHours)
            durationMinutes = CInt(duration.TotalMinutes)
            DurationTxt.Text = totalHours.ToString() & " hr(s)"

            Dim totalDue As Decimal = totalHours * ratePerHour
            TotalDueTxt.Text = totalDue.ToString("F2")

        Catch ex As Exception
            MessageBox.Show("Error calculating fee: " & ex.Message)
        End Try
    End Sub

    ' 💰 Update change in real time
    Private Sub AmountPaidTxt_TextChanged(sender As Object, e As EventArgs) Handles AmountPaidTxt.TextChanged
        Dim received As Decimal
        Dim due As Decimal

        If Decimal.TryParse(AmountPaidTxt.Text, received) AndAlso
       Decimal.TryParse(TotalDueTxt.Text, due) Then

            ChangeDueTxt.Text = (received - due).ToString("F2")
        Else
            ChangeDueTxt.Text = "0.00"
        End If
    End Sub

    ' ✅ Confirm checkout button with validation
    Private Sub BtnDone_Click(sender As Object, e As EventArgs) Handles BtnDone.Click
        Try
            ' 🔹 Validate payment fields first
            If paymentcmb.SelectedIndex = -1 Then
                MessageBox.Show("Please select a payment method before checkout.", "Missing Payment Method", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            ' 🔹 Only allow "Cash" as valid method
            If paymentcmb.Text <> "Cash" Then
                MessageBox.Show("Only 'Cash' payment is accepted at this time.", "Invalid Payment Method", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            If String.IsNullOrWhiteSpace(AmountPaidTxt.Text) OrElse Not IsNumeric(AmountPaidTxt.Text) Then
                MessageBox.Show("Please enter a valid payment amount.", "Invalid Payment", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                Exit Sub
            End If

            If Val(AmountPaidTxt.Text) < Val(TotalDueTxt.Text) Then
                MessageBox.Show("Amount paid is less than the total due.", "Payment Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                Exit Sub
            End If

            ' --- Safely parse/collect values from BillingForm controls ---
            Dim parsedAmountPaid As Decimal = 0D
            Decimal.TryParse(AmountPaidTxt.Text, parsedAmountPaid)

            Dim parsedChangeDue As Decimal = 0D
            Decimal.TryParse(ChangeDueTxt.Text, parsedChangeDue)

            Dim parsedTotalDue As Decimal = 0D
            Decimal.TryParse(TotalDueTxt.Text, parsedTotalDue)

            Dim parsedRate As Decimal = 0D
            Decimal.TryParse(RateTxt.Text, parsedRate)

            Dim parsedTimeIn As DateTime = DateTime.MinValue
            DateTime.TryParse(TimeInTxt.Text, parsedTimeIn)

            Dim parsedDurationMinutes As Integer = Me.durationMinutes
            Dim paymentMethodValue As String = paymentcmb.Text

            ' Generate transaction ID
            Dim transactionIDLocal As String = "TXN-" & DateTime.Now.ToString("yyyyMMddHHmmss")

            ' --- Create ReceiptForm and pass properties ---
            Dim receipt As New ReceiptForm()
            With receipt
                .SpotID = SpotIDtxt.Text
                .VehicleID = VehicleIDtxt.Text
                .VehicleType = VehicleTypeTxt.Text
                .TimeIn = parsedTimeIn
                .RatePerHour = parsedRate
                .AmountPaid = parsedAmountPaid
                .DurationMinutes = parsedDurationMinutes
                .ChangeDue = parsedChangeDue
                .PaymentMethod = paymentMethodValue
            End With

            Me.Hide()
            Dim result As DialogResult = receipt.ShowDialog()
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Error during checkout: " & ex.Message)
        End Try
    End Sub

End Class

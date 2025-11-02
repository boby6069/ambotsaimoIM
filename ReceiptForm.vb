Imports MySql.Data.MySqlClient
Imports QRCoder
Imports System.Drawing

Public Class ReceiptForm

    ' 🔹 Connection string
    Private connectionString As String = "server=localhost;user id=root;password=;database=parking"

    ' 🔹 Data passed from BillingForm
    Public Property SpotID As String
    Public Property VehicleID As String
    Public Property VehicleType As String
    Public Property TimeIn As DateTime
    Public Property RatePerHour As Decimal
    Public Property AmountPaid As Decimal
    Public Property DurationMinutes As Integer
    Public Property ChangeDue As Decimal
    Public Property PaymentMethod As String

    ' 🔹 Internal fields
    Private totalDue As Decimal
    Private transactionID As String
    Private qrImage As Bitmap

    Private Sub ReceiptForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' 🧱 Generate Transaction ID
        transactionID = "TXN-" & DateTime.Now.ToString("yyyyMMddHHmmss")

        ' 🧱 Fill Summary Labels
        lblTransID.Text = transactionID
        lblDate.Text = DateTime.Now.ToString("yyyy-MM-dd")
        lblTime.Text = DateTime.Now.ToString("hh:mm:ss tt")

        lblVehicle.Text = VehicleID
        lblSpot.Text = SpotID
        lblType.Text = VehicleType
        lblTimeIn.Text = TimeIn.ToString("yyyy-MM-dd HH:mm:ss")
        lblTimeOut.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")

        ' 🧮 Duration & Total Calculation
        Dim timeOut As DateTime = DateTime.Now
        Dim duration As TimeSpan = timeOut - TimeIn
        Dim totalHours As Decimal = Math.Ceiling(duration.TotalHours)
        totalDue = totalHours * RatePerHour

        lblDuration.Text = $"{Math.Floor(duration.TotalHours)} hr {duration.Minutes} min"
        lblRate.Text = $"₱{RatePerHour:N2}"
        lblTotal.Text = $"₱{totalDue:N2}"

        ' 🧾 Payment Details
        lblAmountPaid.Text = $"₱{AmountPaid:N2}"
        ChangeDue = AmountPaid - totalDue
        lblChange.Text = $"₱{ChangeDue:N2}"

        ' 🌐 Generate QR code (can use your localhost PHP link or text)
        Dim qrDataString As String = $"Transaction ID: {transactionID}" & vbCrLf &
                                     $"Spot: {SpotID}" & vbCrLf &
                                     $"Vehicle: {VehicleID}" & vbCrLf &
                                     $"Total: ₱{totalDue:N2}"

        GenerateQRCode(qrDataString)
    End Sub

    ' 🧩 Generate QR Function
    Private Sub GenerateQRCode(data As String)
        Try
            Dim qrGen As New QRCodeGenerator()
            Dim qrData As QRCodeData = qrGen.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q)
            Dim qrCode As New QRCode(qrData)
            qrImage = qrCode.GetGraphic(6)
            PictureBoxQR.Image = qrImage
        Catch ex As Exception
            MessageBox.Show("Error generating QR code: " & ex.Message, "QR Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    ' ✅ Finalize checkout
    Private Sub BtnConfirm_Click(sender As Object, e As EventArgs) Handles BtnConfirm.Click
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()

                ' 1) Update the parking record
                Dim updateSql As String =
                    "UPDATE parking_records
                     SET time_out = @timeOut
                     WHERE spot_number = @spot AND time_out IS NULL"
                Using updCmd As New MySqlCommand(updateSql, con)
                    updCmd.Parameters.AddWithValue("@timeOut", DateTime.Now)
                    updCmd.Parameters.AddWithValue("@spot", SpotID)
                    updCmd.ExecuteNonQuery()
                End Using

                ' 2) Insert transaction log
                Dim insertSql As String =
                    "INSERT INTO transaction_logs
                     (transaction_id, spot_number, vehicle_id, vehicle_type, duration_minutes, total_due, time_in, time_out, payment_method, amount_paid, change_due)
                     VALUES (@tid, @spot, @vid, @vtype, @duration, @total, @timein, @timeout, @method, @paid, @change)"
                Using insCmd As New MySqlCommand(insertSql, con)
                    insCmd.Parameters.AddWithValue("@tid", transactionID)
                    insCmd.Parameters.AddWithValue("@spot", SpotID)
                    insCmd.Parameters.AddWithValue("@vid", VehicleID)
                    insCmd.Parameters.AddWithValue("@vtype", VehicleType)
                    insCmd.Parameters.AddWithValue("@duration", DurationMinutes)
                    insCmd.Parameters.AddWithValue("@total", totalDue)
                    insCmd.Parameters.AddWithValue("@timein", TimeIn)
                    insCmd.Parameters.AddWithValue("@timeout", DateTime.Now)
                    insCmd.Parameters.AddWithValue("@method", If(String.IsNullOrWhiteSpace(PaymentMethod), DBNull.Value, PaymentMethod))
                    insCmd.Parameters.AddWithValue("@paid", AmountPaid)
                    insCmd.Parameters.AddWithValue("@change", ChangeDue)
                    insCmd.ExecuteNonQuery()
                End Using
            End Using

            ' ✅ Show success message
            MessageBox.Show("Checkout completed successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            ' 🔁 Refresh UI parts
            If Transactionscontrol.CurrentInstance IsNot Nothing Then
                Transactionscontrol.CurrentInstance.LoadTransactions()
            End If

            If ParkingManagement.CurrentInstance IsNot Nothing Then
                ' call the new encapsulated method
                ParkingManagement.CurrentInstance.RefreshCounts()
            End If

            If UC_DATAINPUT.CurrentInstance IsNot Nothing Then
                Try
                    UC_DATAINPUT.CurrentInstance.ClearAllFields()
                    UC_DATAINPUT.CurrentInstance.LoadCurrentSlotData()
                Catch ex As Exception
                End Try
            End If

            ' 🔄 Refresh revenue info (optional)
            Try
                For Each f As Form In Application.OpenForms
                    For Each ctrl As Control In f.Controls
                        If TypeOf ctrl Is dashboardcontrol Then
                            DirectCast(ctrl, dashboardcontrol).LoadTodayRevenue()
                        ElseIf TypeOf ctrl Is Transactionscontrol Then
                            DirectCast(ctrl, Transactionscontrol).LoadWeeklyRevenue()
                        End If
                    Next
                Next
            Catch
            End Try

            ' ✅ Close form
            Me.DialogResult = DialogResult.OK
            Me.Close()

        Catch ex As Exception
            MessageBox.Show("Error finalizing checkout: " & ex.Message)
        End Try
    End Sub

End Class
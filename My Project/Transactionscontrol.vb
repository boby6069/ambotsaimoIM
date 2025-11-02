Imports System.Windows.Forms.VisualStyles.VisualStyleElement
Imports MySql.Data.MySqlClient

Public Class Transactionscontrol
    Public Shared CurrentInstance As Transactionscontrol
    Private connectionString As String = "server=localhost;user id=root;password=;database=parking"

    Private Sub Transactionscontrol_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CurrentInstance = Me
        LoadTransactions()
        LoadTransactions("") ' Load all on start
        LoadWeeklyRevenue()
        cmbsort.DropDownStyle = ComboBoxStyle.DropDownList
        With DGV_Transactions
            .EnableHeadersVisualStyles = False
            .ColumnHeadersDefaultCellStyle.BackColor = Color.Gold
            .ColumnHeadersDefaultCellStyle.ForeColor = Color.Black
            .ColumnHeadersDefaultCellStyle.Font = New Font("Segoe UI", 10, FontStyle.Bold)

            .DefaultCellStyle.Font = New Font("Segoe UI", 10)
            .DefaultCellStyle.BackColor = Color.White
            .DefaultCellStyle.ForeColor = Color.Black
            .AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 240, 240)

            .GridColor = Color.LightGray
            .RowHeadersVisible = False
            .SelectionMode = DataGridViewSelectionMode.FullRowSelect
            .DefaultCellStyle.SelectionBackColor = Color.Orange
            .DefaultCellStyle.SelectionForeColor = Color.Black
            .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            .BorderStyle = BorderStyle.None
            .ReadOnly = True
        End With
    End Sub

    ' ✅ Load all transactions
    Public Sub LoadTransactions()
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()

                Dim query As String = "
                    SELECT 
                        transaction_id AS 'Transaction ID',
                        spot_number AS 'Spot',
                        vehicle_id AS 'Vehicle ID',
                        vehicle_type AS 'Type',
                        TIME_FORMAT(time_in, '%h:%i %p') AS 'time_in',
                       TIME_FORMAT(time_out, '%h:%i %p') AS 'time_out',
                        duration_minutes AS 'Duration',
                        total_due AS 'Total Due',
                        amount_paid AS 'Amount Paid',
                        change_due AS 'Change',
                        date_logged AS 'Date Logged'
                    FROM transaction_logs
                    ORDER BY id DESC"

                Using da As New MySqlDataAdapter(query, con)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    DGV_Transactions.DataSource = dt
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading transactions: " & ex.Message)
        End Try
        With DGV_Transactions
            If .Columns.Contains("account_id") Then .Columns("account_id").Visible = False
            If .Columns.Contains("fullname") Then .Columns("fullname").HeaderText = "Full Name"
            If .Columns.Contains("username") Then .Columns("username").HeaderText = "Username"
            If .Columns.Contains("role") Then .Columns("role").HeaderText = "Role"
        End With
    End Sub

    Private Sub DGV_Transactions_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_Transactions.CellContentClick
    End Sub

    ' ✅ Search button click
    Private Sub btnSearch_Click(sender As Object, e As EventArgs) Handles btnSearch.Click
        PerformSearch()
    End Sub

    ' ✅ NEW: Allow pressing Enter key to search
    Private Sub txtSearchPlate_KeyDown(sender As Object, e As KeyEventArgs) Handles txtSearchPlate.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True ' prevent beep sound
            PerformSearch()
        End If
    End Sub

    ' ✅ Search logic separated for reuse
    Private Sub PerformSearch()
        Dim searchText As String = txtSearchPlate.Text.Trim()

        If searchText = "" Then
            LoadTransactions()
            Return
        End If

        Try
            Dim query As String =
                "SELECT transaction_id AS 'Transaction ID',
                        spot_number AS 'Spot',
                        vehicle_id AS 'Vehicle ID',
                        vehicle_type AS 'Type',
                        TIME_FORMAT(time_in, '%h:%i %p') AS 'time_in',
                       TIME_FORMAT(time_out, '%h:%i %p') AS 'time_out',
                        duration_minutes AS 'Duration',
                        total_due AS 'Total Due',
                        amount_paid AS 'Amount Paid',
                        change_due AS 'Change',
                        date_logged AS 'Date Logged'
                 FROM transaction_logs
                 WHERE vehicle_id LIKE @plate
                    OR spot_number LIKE @plate
                    OR vehicle_type LIKE @plate
                 ORDER BY id DESC"

            Using con As New MySqlConnection(connectionString)
                Using cmd As New MySqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@plate", "%" & searchText & "%")

                    Dim da As New MySqlDataAdapter(cmd)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    DGV_Transactions.DataSource = dt
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Search error: " & ex.Message)
        End Try
    End Sub

    ' ✅ Auto reload all when search cleared
    Private Sub txtSearchPlate_TextChanged(sender As Object, e As EventArgs) Handles txtSearchPlate.TextChanged
        If txtSearchPlate.Text.Trim() = "" Then
            LoadTransactions()
        End If
    End Sub

    Public Sub LoadTransactions(filter As String)
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()

                Dim query As String =
                "SELECT transaction_id, spot_number, vehicle_id, vehicle_type,
                        duration_minutes, total_due,  TIME_FORMAT(time_in, '%h:%i %p') AS 'time_in',
                       TIME_FORMAT(time_out, '%h:%i %p') AS 'time_out',
                        payment_method, amount_paid, change_due, date_logged
                 FROM transaction_logs
                 WHERE spot_number LIKE @filter
                    OR vehicle_id LIKE @filter
                    OR vehicle_type LIKE @filter
                    OR time_in LIKE @filter
                    OR time_out LIKE @filter
                 ORDER BY date_logged DESC"

                Using cmd As New MySqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@filter", "%" & filter & "%")

                    Dim adapter As New MySqlDataAdapter(cmd)
                    Dim table As New DataTable()
                    adapter.Fill(table)
                    DGV_Transactions.DataSource = table
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading transactions: " & ex.Message)
        End Try
    End Sub

    ' ✅ Load weekly revenue
    Public Sub LoadWeeklyRevenue()
        Try
            Using con As MySqlConnection = GetConnection()
                con.Open()

                Dim query As String =
                "SELECT IFNULL(SUM(total_due), 0) AS WeeklyRevenue 
                 FROM transaction_logs 
                 WHERE time_out >= DATE_SUB(CURDATE(), INTERVAL WEEKDAY(CURDATE()) DAY)
                   AND time_out < DATE_ADD(DATE_SUB(CURDATE(), INTERVAL WEEKDAY(CURDATE()) DAY), INTERVAL 7 DAY)"

                Using cmd As New MySqlCommand(query, con)
                    Dim result As Object = cmd.ExecuteScalar()
                    Dim weeklyRevenue As Decimal = If(IsDBNull(result), 0D, Convert.ToDecimal(result))
                    lblWeeklyRevenue.Text = "₱" & weeklyRevenue.ToString("N2")
                End Using
            End Using
        Catch ex As Exception
            lblWeeklyRevenue.Text = "Error"
        End Try
    End Sub

    Private Function GetConnection() As MySqlConnection
        Return New MySqlConnection(connectionString)
    End Function

    Private Sub cmbSort_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cmbsort.SelectedIndexChanged
        Dim sortOption As String = cmbsort.SelectedItem.ToString()
        Dim orderBy As String = ""

        Select Case sortOption
            Case "Spot Number (A–Z)"
                orderBy = "ORDER BY spot_number ASC"
            Case "Vehicle Type (A–Z)"
                orderBy = "ORDER BY vehicle_type ASC"
            Case "Time In (Newest First)"
                orderBy = "ORDER BY time_in DESC"
            Case "Time In (Oldest First)"
                orderBy = "ORDER BY time_in ASC"
            Case "Time Out (Newest First)"
                orderBy = "ORDER BY time_out DESC"
            Case "Time Out (Oldest First)"
                orderBy = "ORDER BY time_out ASC"
            Case "Total Due (Highest First)"
                orderBy = "ORDER BY total_due DESC"
            Case "Total Due (Lowest First)"
                orderBy = "ORDER BY total_due ASC"
        End Select

        LoadTransactionsSorted(orderBy)
    End Sub


    Private Sub LoadTransactionsSorted(orderBy As String)
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()

                Dim query As String =
                "SELECT transaction_id AS 'Transaction ID',
                        spot_number AS 'Spot',
                        vehicle_id AS 'Vehicle ID',
                        vehicle_type AS 'Type',
                        TIME_FORMAT(time_in, '%h:%i %p') AS 'Time In',
                        TIME_FORMAT(time_out, '%h:%i %p') AS 'Time Out',
                        duration_minutes AS 'Duration',
                        total_due AS 'Total Due',
                        amount_paid AS 'Amount Paid',
                        change_due AS 'Change',
                        date_logged AS 'Date Logged'
                 FROM transaction_logs " & orderBy

                Using da As New MySqlDataAdapter(query, con)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    DGV_Transactions.DataSource = dt
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error sorting transactions: " & ex.Message)
        End Try
    End Sub

End Class

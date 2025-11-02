Imports System.Runtime
Imports MySql.Data.MySqlClient

Public Class dashboardcontrol
    ' ✅ MySQL connection string
    Dim connection As New MySqlConnection("server=localhost;user id=root;password=;database=parking")

    Private Sub dashboardcontrol_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadParkingData()
        DataGridView1.ClearSelection()
        DataGridView1.CurrentCell = Nothing
        DataGridView1.DefaultCellStyle.SelectionBackColor = DataGridView1.DefaultCellStyle.BackColor
        DataGridView1.DefaultCellStyle.SelectionForeColor = DataGridView1.DefaultCellStyle.ForeColor
        UpdateSlotCount(lblAvailableValue, lblOccupiedValue)
        LoadTodayRevenue()
        ComboBox1.Items.AddRange(New String() {"Zone A1", "Zone B1", "Zone C1"})
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList

        With DataGridView1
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

    ' ✅ Function to load MySQL data into DataGridView (read-only)
    Private Sub LoadParkingData()
        Try
            connection.Open()
            Dim query As String = "SELECT TIME_FORMAT(time_in, '%h:%i %p') AS time_in, vehicle_plate_number, vehicle_type, zone, spot_number, TIME_FORMAT(time_out, '%h:%i %p') AS time_out FROM parking_records ORDER BY id DESC"
            Dim cmd As New MySqlCommand(query, connection)
            Dim adapter As New MySqlDataAdapter(cmd)
            Dim table As New DataTable()
            adapter.Fill(table)
            DataGridView1.DataSource = table

            ' ✅ View-only settings
            With DataGridView1
                .Columns(0).HeaderText = "Time In"
                .Columns(1).HeaderText = "Vehicle Plate Number"
                .Columns(2).HeaderText = "Vehicle Type"
                .Columns(3).HeaderText = "Zone"
                .Columns(4).HeaderText = "Spot Number"
                .AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill

                ' ✨ Make it display-only (no clicks or edits)
                .ReadOnly = True
                .Enabled = False
                .AllowUserToAddRows = False
                .AllowUserToDeleteRows = False
                .AllowUserToResizeColumns = False
                .AllowUserToResizeRows = False
                .SelectionMode = DataGridViewSelectionMode.FullRowSelect
                .RowHeadersVisible = False
            End With

            With DataGridView1
                If .Columns.Contains("account_id") Then .Columns("account_id").Visible = False
                If .Columns.Contains("fullname") Then .Columns("fullname").HeaderText = "Full Name"
                If .Columns.Contains("username") Then .Columns("username").HeaderText = "Username"
                If .Columns.Contains("role") Then .Columns("role").HeaderText = "Role"
            End With
        Catch ex As Exception
            MessageBox.Show("Error loading data: " & ex.Message)
        Finally
            connection.Close()
        End Try
    End Sub

    Private Sub LoadUserControl(uc As UserControl)
        panelpanel.Controls.Clear()
        uc.Dock = DockStyle.Fill
        panelpanel.Controls.Add(uc)
    End Sub


    Public Sub LoadTodayRevenue()
        Try
            Using conn As MySqlConnection = GetConnection()
                conn.Open()
                ' Sum total_due where time_out is today
                Dim query As String = "SELECT IFNULL(SUM(total_due), 0) FROM transaction_logs WHERE DATE(time_out) = CURDATE()"
                Using cmd As New MySqlCommand(query, conn)
                    Dim result As Object = cmd.ExecuteScalar()
                    Dim todayRevenue As Decimal = 0

                    If result IsNot DBNull.Value Then
                        todayRevenue = Convert.ToDecimal(result)
                    End If

                    lblTodayRevenue.Text = "₱" & todayRevenue.ToString("N2")
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading today's revenue: " & ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub panelpanel_Paint(sender As Object, e As PaintEventArgs) Handles panelpanel.Paint

    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        ' Ignore event if user hasn't actually selected a valid zone
        If ComboBox1.Text = "Select a zone" Then Exit Sub

        ' Load the corresponding user control
        Select Case ComboBox1.SelectedItem.ToString()
            Case "Zone A1"
                LoadUserControl(New panela1())

            Case "Zone B1"
                LoadUserControl(New panelb1())

            Case "Zone C1"
                LoadUserControl(New panelc1())
        End Select
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub
End Class



Imports MySql.Data.MySqlClient

Public Class AccountManagement
    Private connectionString As String = "server=localhost;user id=root;password=;database=parking"


    Private Sub AccountManagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadAccounts()
        With DGV_Accounts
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

    ' Load all accounts to DataGridView
    Public Sub LoadAccounts()
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()
                Dim query As String = "SELECT account_id, firstname, lastname, username, role, status FROM accounts"
                Using da As New MySqlDataAdapter(query, con)
                    Dim dt As New DataTable()
                    da.Fill(dt)
                    DGV_Accounts.DataSource = dt
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading accounts: " & ex.Message)
        End Try

        With DGV_Accounts
            If .Columns.Contains("account_id") Then .Columns("account_id").Visible = False
            If .Columns.Contains("fullname") Then .Columns("fullname").HeaderText = "Full Name"
            If .Columns.Contains("username") Then .Columns("username").HeaderText = "Username"
            If .Columns.Contains("role") Then .Columns("role").HeaderText = "Role"
        End With

    End Sub

    ' When clicking "Add Account"
    Private Sub btnAddAccount_Click(sender As Object, e As EventArgs) Handles btnAddAccount.Click
        Dim addForm As New CreateAdminAccountForm()
        If addForm.ShowDialog() = DialogResult.OK Then
            LoadAccounts() ' Refresh list after adding
        End If
    End Sub

    ' When clicking "Edit Account"
    Private Sub btnEdit_Click(sender As Object, e As EventArgs) Handles btnEdit.Click
        If DGV_Accounts.CurrentRow Is Nothing Then
            MessageBox.Show("Please select an account to edit.")
            Return
        End If

        Dim accountID As Integer = Convert.ToInt32(DGV_Accounts.CurrentRow.Cells("account_id").Value)
        Dim editForm As New CreateAdminAccountForm(accountID) ' Pass ID to edit mode
        If editForm.ShowDialog() = DialogResult.OK Then
            LoadAccounts() ' Refresh list after editing
        End If
    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub


    Private Sub DGV_Accounts_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DGV_Accounts.CellContentClick

    End Sub

    Private Sub btnDelete_Click(sender As Object, e As EventArgs) Handles btnDelete.Click
        If DGV_Accounts.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select an account to deactivate.")
            Return
        End If

        Dim accountID = Convert.ToInt32(DGV_Accounts.SelectedRows(0).Cells("account_id").Value)

        If MessageBox.Show("Are you sure you want to deactivate this account?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Try
                Using con As New MySqlConnection(connectionString)
                    con.Open()
                    Dim query = "UPDATE accounts SET status = 'Deactivated' WHERE account_id = @id"
                    Using cmd As New MySqlCommand(query, con)
                        cmd.Parameters.AddWithValue("@id", accountID)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
                MessageBox.Show("Account has been deactivated.")
                LoadAccounts() ' refresh your grid
            Catch ex As Exception
                MessageBox.Show("Error deactivating: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub Panel2_Paint(sender As Object, e As PaintEventArgs) Handles Panel2.Paint

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        If DGV_Accounts.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select an account to activate.")
            Return
        End If

        Dim accountID As Integer = Convert.ToInt32(DGV_Accounts.SelectedRows(0).Cells("account_id").Value)

        If MessageBox.Show("Are you sure you want to activate this account?", "Confirm", MessageBoxButtons.YesNo) = DialogResult.Yes Then
            Try
                Using con As New MySqlConnection(connectionString)
                    con.Open()
                    Dim query As String = "UPDATE accounts SET status = 'Active' WHERE account_id = @id"
                    Using cmd As New MySqlCommand(query, con)
                        cmd.Parameters.AddWithValue("@id", accountID)
                        cmd.ExecuteNonQuery()
                    End Using
                End Using
                MessageBox.Show("Account has been activated.")
                LoadAccounts() ' refresh your grid
            Catch ex As Exception
                MessageBox.Show("Error activating account: " & ex.Message)
            End Try
        End If
    End Sub

    Private Sub PictureBox2_Click(sender As Object, e As EventArgs) Handles PictureBox2.Click

    End Sub
End Class

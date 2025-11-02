Imports MySql.Data.MySqlClient

Public Class LoginForm

    ' --- Database connection ---
    Dim connectionString As String = "server=localhost;user id=root;password=;database=parking"

    ' --- When form loads ---
    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtName.Focus()
        txtpass.UseSystemPasswordChar = True
        pictoggle.Image = My.Resources.closed_removebg_preview
    End Sub


    ' --- Move to password when pressing Enter on username ---
    Private Sub txtName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtName.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            txtpass.Focus()
        End If
    End Sub

    ' --- Submit login when pressing Enter on password ---
    Private Sub txtpass_KeyDown(sender As Object, e As KeyEventArgs) Handles txtpass.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            PerformLogin()
        End If
    End Sub

    ' --- Handle login button click ---
    Private Sub loginbtn_Click(sender As Object, e As EventArgs) Handles loginbtn.Click
        PerformLogin()
    End Sub

    ' --- Handle cancel button click ---
    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Me.Hide()
        Form2.Show()
    End Sub

    ' --- Main login logic ---
    Private Sub PerformLogin()
        ' --- Input validation ---
        If txtName.Text.Trim() = "" Then
            MessageBox.Show("Please enter your username.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtName.Focus()
            Exit Sub
        End If

        If txtpass.Text.Trim() = "" Then
            MessageBox.Show("Please enter your password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtpass.Focus()
            Exit Sub
        End If

        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()

                ' Remove status check from SQL
                Dim query As String = "SELECT * FROM accounts WHERE username=@username AND password=@password"
                Using cmd As New MySqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@username", txtName.Text.Trim())
                    cmd.Parameters.AddWithValue("@password", txtpass.Text.Trim())

                    Using rd As MySqlDataReader = cmd.ExecuteReader()
                        If rd.Read() Then
                            Dim status As String = rd("status").ToString()
                            Dim role As String = rd("role").ToString()

                            If status <> "Active" Then
                                MessageBox.Show("Your account has been deactivated. Please contact the administrator.", "Access Denied", MessageBoxButtons.OK, MessageBoxIcon.Warning)
                                txtpass.Clear()
                                txtName.Focus()
                                Exit Sub
                            End If

                            MessageBox.Show("Login Success! Welcome " & role, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
                            Me.Hide()

                            ' Navigate depending on role
                            If role = "Cashier" Then
                                Form11.Show() ' Admin dashboard
                            Else
                                Form1.Show()
                            End If
                        Else
                            MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
                            txtpass.Clear()
                            txtpass.Focus()
                        End If
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Login Error: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try
    End Sub

    Private Sub pictoggle_Click_1(sender As Object, e As EventArgs) Handles pictoggle.Click
        ' If the textbox is not found or empty, exit
        If txtpass Is Nothing Then Return
        If String.IsNullOrEmpty(txtpass.Text) Then Return

        ' Toggle password visibility
        txtpass.UseSystemPasswordChar = Not txtpass.UseSystemPasswordChar

        ' Change the icon based on visibility state
        Try
            If txtpass.UseSystemPasswordChar Then
                pictoggle.Image = My.Resources.closed_removebg_preview  ' Hidden
            Else
                pictoggle.Image = My.Resources.open_removebg_preview     ' Visible
            End If
        Catch
            ' Avoid crash if image resources are missing
        End Try
    End Sub
End Class

Imports MySql.Data.MySqlClient

Public Class CreateAdminAccountForm
    Private connectionString As String = "server=localhost;user id=root;password=;database=parking"
    Private accountID As Integer = -1

    Public Sub New()
        InitializeComponent()
        lblTitle.Text = "Create Admin Account"
        btnSave.Text = "Create Account"
    End Sub

    Public Sub New(id As Integer)
        InitializeComponent()
        accountID = id
        lblTitle.Text = "Edit Admin Account"
        btnSave.Text = "Save Changes"
    End Sub


    Private Sub CreateAdminAccountForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Ensure password masked by default
        txtPassword.UseSystemPasswordChar = True

        ' Set eye icon - if you don't have resources, comment these lines
        Try
            pictoggle.Image = My.Resources.closed_removebg_preview
        Catch
        End Try

        If accountID <> -1 Then
            LoadAccountDetails()
        End If
    End Sub

    Private Sub LoadAccountDetails()
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()
                Dim query As String = "SELECT firstname, lastname, username, password FROM accounts WHERE account_id = @id"
                Using cmd As New MySqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@id", accountID)
                    Using dr As MySqlDataReader = cmd.ExecuteReader()
                        If dr.Read() Then
                            txtfirstname.Text = dr("firstname").ToString()
                            txtlastname.Text = dr("lastname").ToString()
                            txtUsername.Text = dr("username").ToString()
                            txtPassword.Text = dr("password").ToString()
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error loading account: " & ex.Message)
        End Try
    End Sub

    Private Sub pictoggle_Click(sender As Object, e As EventArgs) Handles pictoggle.Click
        If txtPassword Is Nothing Then Return
        If String.IsNullOrEmpty(txtPassword.Text) Then Return

        ' Toggle password visibility
        txtPassword.UseSystemPasswordChar = Not txtPassword.UseSystemPasswordChar

        ' Refresh and change the icon
        txtPassword.Refresh()
        Try
            If txtPassword.UseSystemPasswordChar Then
                pictoggle.Image = My.Resources.closed_removebg_preview  ' Hidden
            Else
                pictoggle.Image = My.Resources.open_removebg_preview     ' Visible
            End If
        Catch
        End Try
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        ' simple validation
        If String.IsNullOrWhiteSpace(txtfirstname.Text) OrElse
           String.IsNullOrWhiteSpace(txtlastname.Text) OrElse
           String.IsNullOrWhiteSpace(txtUsername.Text) OrElse
           String.IsNullOrWhiteSpace(txtPassword.Text) Then
            MessageBox.Show("Please fill in all fields.")
            Return
        End If

        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()
                Dim query As String
                If accountID = -1 Then
                    query = "INSERT INTO accounts (firstname, lastname, username, password, role, status) VALUES (@firstname, @lastname, @username, @password, 'Admin', 'Active')"
                Else
                    query = "UPDATE accounts SET firstname=@firstname, lastname=@lastname, username=@username, password=@password WHERE account_id=@id"
                End If

                Using cmd As New MySqlCommand(query, con)
                    cmd.Parameters.AddWithValue("@firstname", txtfirstname.Text)
                    cmd.Parameters.AddWithValue("@lastname", txtlastname.Text)
                    cmd.Parameters.AddWithValue("@username", txtUsername.Text)
                    cmd.Parameters.AddWithValue("@password", txtPassword.Text)
                    If accountID <> -1 Then cmd.Parameters.AddWithValue("@id", accountID)
                    cmd.ExecuteNonQuery()
                End Using
            End Using

            MessageBox.Show("Account saved successfully!")
            DialogResult = DialogResult.OK
            Close()
        Catch ex As MySqlException
            If ex.Number = 1062 Then
                MessageBox.Show("Username already exists!")
            Else
                MessageBox.Show("Error saving account: " & ex.Message)
            End If
        End Try
    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs) Handles btnCancel.Click
        Close()
    End Sub
End Class

Public Class Form3

    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        txtName.Focus()
        txtpass.UseSystemPasswordChar = True
        pictoggle.Image = My.Resources.closed_removebg_preview
    End Sub

    ' --- Move focus from username to password when Enter is pressed ---
    Private Sub txtName_KeyDown(sender As Object, e As KeyEventArgs) Handles txtName.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            txtpass.Focus()
        End If
    End Sub

    ' --- Submit login when Enter is pressed in password textbox ---
    Private Sub txtpass_KeyDown(sender As Object, e As KeyEventArgs) Handles txtpass.KeyDown
        If e.KeyCode = Keys.Enter Then
            e.SuppressKeyPress = True
            PerformLogin()
        End If
    End Sub

    ' --- Login button click ---
    Private Sub loginbtn_Click(sender As Object, e As EventArgs) Handles loginbtn.Click
        PerformLogin()
    End Sub

    ' --- Cancel button (Button1) ---
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Me.Hide()
        Form2.Show()
    End Sub

    ' --- Main login logic with validation ---
    Private Sub PerformLogin()
        Dim username As String = txtName.Text.Trim()
        Dim password As String = txtpass.Text.Trim()

        ' --- Validation ---
        If username = "" Then
            MessageBox.Show("Please enter your username.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtName.Focus()
            Exit Sub
        End If

        If password = "" Then
            MessageBox.Show("Please enter your password.", "Login", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            txtpass.Focus()
            Exit Sub
        End If

        ' --- Hardcoded login check (you can replace later with database check) ---
        If username = "admin" AndAlso password = "1234" Then
            MessageBox.Show("Login successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

            Dim mainForm As New Form1()
            mainForm.Show()
            Me.Hide()
        Else
            MessageBox.Show("Invalid username or password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)
            txtpass.Clear()
            txtpass.Focus()
        End If
    End Sub

    Private Sub txtpass_TextChanged(sender As Object, e As EventArgs) Handles txtpass.TextChanged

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

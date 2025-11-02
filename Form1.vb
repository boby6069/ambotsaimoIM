Public Class Form1

    Public Shared CurrentInstance As Form1
    Private Sub ShowControl(ctrl As UserControl)
        pnlMain.Controls.Clear()
        ctrl.Dock = DockStyle.Fill
        pnlMain.Controls.Add(ctrl)
    End Sub

    ' Example menu button events
    Private Sub dashbtn_Click(sender As Object, e As EventArgs) Handles dashbtn.Click
        ShowControl(New dashboardcontrol())
    End Sub

    Private Sub parkingbtn_Click(sender As Object, e As EventArgs) Handles parkbtn.Click
        ShowControl(New ParkingManagement())
    End Sub

    Private Sub transbtn_Click(sender As Object, e As EventArgs) Handles transbtn.Click
        ShowControl(New Transactionscontrol)
    End Sub

    Private ActiveButton As Button = Nothing

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        For Each btn As Button In Panel1.Controls.OfType(Of Button)()
            AddHandler btn.Click, AddressOf Button_Clicked
            AddHandler btn.Enter, AddressOf Button_Focus
            AddHandler btn.Leave, AddressOf Button_Unfocus
            AddHandler btn.MouseEnter, AddressOf Button_Hover
            AddHandler btn.MouseLeave, AddressOf Button_Normal
            StoreOriginalSizes(Me)
            Me.WindowState = FormWindowState.Maximized
            Me.StartPosition = FormStartPosition.CenterScreen
        Next

        ' Create an instance of your UserControl
        Dim uc As New dashboardcontrol()

        ' Make it fill the panel
        uc.Dock = DockStyle.Fill

        ' Add it to the panel
        pnlMain.Controls.Add(uc)

        ' Bring it to front (so it shows up)
        uc.BringToFront()




    End Sub
    ' When button is clicked → make it the active one
    Private Sub Button_Clicked(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)

        ' Reset old active button
        If ActiveButton IsNot Nothing Then
            ActiveButton.BackColor = Color.FromArgb(30, 30, 30) ' normal gray
        End If

        ' Set new active button
        ActiveButton = btn
        btn.BackColor = Color.DarkOrange
    End Sub

    ' Focused (via Tab key)
    Private Sub Button_Focus(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        If ActiveButton Is Nothing OrElse btn IsNot ActiveButton Then
            btn.BackColor = Color.DarkOrange
        End If
    End Sub

    ' Unfocused
    Private Sub Button_Unfocus(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        If ActiveButton Is Nothing OrElse btn IsNot ActiveButton Then
            btn.BackColor = Color.FromArgb(30, 30, 30)
        End If
    End Sub

    ' Mouse hover
    Private Sub Button_Hover(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        If ActiveButton Is Nothing OrElse btn IsNot ActiveButton Then
            btn.BackColor = Color.Orange
        End If
    End Sub

    ' Mouse leave
    Private Sub Button_Normal(sender As Object, e As EventArgs)
        Dim btn As Button = CType(sender, Button)
        If ActiveButton Is Nothing OrElse btn IsNot ActiveButton Then
            btn.BackColor = Color.FromArgb(30, 30, 30)
        End If
    End Sub

    Private Sub pnlMain_Paint(sender As Object, e As PaintEventArgs) Handles pnlMain.Paint

    End Sub


    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint

    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles accbtn.Click
        ShowControl(New AccountManagement)
    End Sub

    Private Sub Form1_Resize(sender As Object, e As EventArgs) Handles MyBase.Resize
        ResizeAllControls(Me)
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ' Confirm logout
        Dim result = MessageBox.Show("Are you sure you want to log out?", "Confirm Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If result = DialogResult.Yes Then
            Me.Hide()
            Form2.Show()
        End If
    End Sub
End Class

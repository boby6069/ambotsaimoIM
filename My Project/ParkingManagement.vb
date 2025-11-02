Imports MySql.Data.MySqlClient

Public Class ParkingManagement

    ' 🔹 Shared instance so UC_DATAINPUT can call UpdateSlotColors
    Public Shared CurrentInstance As ParkingManagement

    Private connectionString As String = "server=localhost;user id=root;password=;database=parking"

    Private Sub ParkingManagement_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        CurrentInstance = Me
        UpdateSlotColors()
        UpdateSlotCount(lblAvailableValue, lblOccupiedValue)
        Me.DoubleBuffered = True
        ComboBox1.Items.AddRange(New String() {"Zone A1", "Zone B1", "Zone C1"})
        ComboBox1.DropDownStyle = ComboBoxStyle.DropDownList
    End Sub

    ' ✅ Function to color the slot labels based on database
    Public Sub UpdateSlotColors()
        Try
            Using con As New MySqlConnection(connectionString)
                con.Open()

                ' Get occupied slots (no time_out yet)
                Dim query As String = "SELECT spot_number FROM parking_records WHERE time_out IS NULL"
                Using cmd As New MySqlCommand(query, con)
                    Using reader As MySqlDataReader = cmd.ExecuteReader()
                        Dim occupiedSlots As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)

                        While reader.Read()
                            occupiedSlots.Add(reader("spot_number").ToString())
                        End While

                        ' Loop through all controls, including inside panels
                        UpdateLabelsRecursive(Me.Controls, occupiedSlots)
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error updating slot colors: " & ex.Message,
                            "Database Error",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)
        End Try
    End Sub

    ' 🔹 Recursive helper to handle nested panels and group boxes
    Private Sub UpdateLabelsRecursive(ctrls As Control.ControlCollection, occupiedSlots As HashSet(Of String))
        For Each ctrl As Control In ctrls
            If TypeOf ctrl Is Label Then
                Dim lbl As Label = CType(ctrl, Label)

                ' Match slot labels only (e.g. A1, B5, C3)
                If lbl.Name Like "[A-Z]#" OrElse lbl.Name Like "[A-Z]##" Then
                    ' Always use the Name (not Text) as the slot identifier
                    Dim slotName As String = lbl.Name.ToUpper()

                    ' Determine if this slot is occupied
                    If occupiedSlots.Contains(slotName) Then
                        ' 🔴 Occupied
                        lbl.BackColor = Color.Firebrick
                        lbl.ForeColor = Color.White
                        lbl.Text = $"{slotName} - OCCUPIED"
                    Else
                        ' 🟢 Available
                        lbl.BackColor = Color.LimeGreen
                        lbl.ForeColor = Color.Black
                        lbl.Text = $"{slotName} - AVAILABLE"
                    End If
                End If

            ElseIf ctrl.HasChildren Then
                ' Recurse for nested panels, groupboxes, etc.
                UpdateLabelsRecursive(ctrl.Controls, occupiedSlots)
            End If
        Next
    End Sub



    ' Public helper to refresh both colors and counters from other parts of the app
    Public Sub RefreshCounts()
        Try
            UpdateSlotColors()
            UpdateSlotCount(lblAvailableValue, lblOccupiedValue)
        Catch ex As Exception
            ' Keep safe if called from other threads/forms
        End Try
    End Sub

    ' ✅ Show UC_DATAINPUT when clicking label
    Private Sub Label_Click(sender As Object, e As EventArgs)

        Dim clickedLabel = CType(sender, Label)
        Dim dataInput As New UC_DATAINPUT(clickedLabel.Name) ' ✅ Use Name, not Text
        ShowControl(dataInput)
    End Sub


    Public Sub ShowControl(ctrl As UserControl)
        panelin.Controls.Clear()
        ctrl.Dock = DockStyle.Fill
        panelin.Controls.Add(ctrl)
    End Sub
    Public Sub New()
        InitializeComponent()
        Me.DoubleBuffered = True
    End Sub
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        ' Ignore event if user hasn't actually selected a valid zone
        If ComboBox1.Text = "Select a zone" Then Exit Sub

        ' Load the corresponding user control
        Select Case ComboBox1.SelectedItem.ToString()
            Case "Zone A1"
                LoadUserControl(New panela11())

            Case "Zone B1"
                LoadUserControl(New panelb11())

            Case "Zone C1"
                LoadUserControl(New panelc11())
        End Select
    End Sub

    Private Sub LoadUserControl(uc As UserControl)
        zonepanel.Controls.Clear()
        uc.Dock = DockStyle.Fill
        zonepanel.Controls.Add(uc)
    End Sub
End Class

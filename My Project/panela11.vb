Public Class panela11
    Private Sub panela11_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ParkingManagement.CurrentInstance.UpdateSlotColors()
    End Sub

    Private Sub Label_Click(sender As Object, e As EventArgs) _
        Handles A1.Click, A2.Click, A3.Click, A4.Click, A5.Click, A6.Click, A7.Click, A8.Click,
                A9.Click, A10.Click, A11.Click, A12.Click

        Dim clickedLabel = CType(sender, Label)
        Dim dataInput As New UC_DATAINPUT(clickedLabel.Name)

        ' ✅ Call ShowControl from ParkingManagement instance
        ParkingManagement.CurrentInstance.ShowControl(dataInput)
    End Sub
End Class


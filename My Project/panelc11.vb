Public Class panelc11
    Private Sub panelc11_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ParkingManagement.CurrentInstance.UpdateSlotColors()
    End Sub
    Private Sub Label_Click(sender As Object, e As EventArgs) _
    Handles C1.Click, C2.Click, C3.Click, C4.Click, C5.Click, C6.Click,
    C7.Click, C8.Click, C9.Click, C10.Click, C11.Click, C12.Click

        Dim clickedLabel = CType(sender, Label)
        Dim dataInput As New UC_DATAINPUT(clickedLabel.Name)
        ParkingManagement.CurrentInstance.ShowControl(dataInput)
    End Sub

End Class

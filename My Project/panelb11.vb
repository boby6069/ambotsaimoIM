Public Class panelb11
    Private Sub panelb11_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ParkingManagement.CurrentInstance.UpdateSlotColors()
    End Sub
    Private Sub Label_Click(sender As Object, e As EventArgs) _
    Handles B1.Click, B2.Click, B3.Click, B4.Click, B5.Click, B6.Click, 
    B7.Click, B8.Click, B9.Click, B10.Click, B11.Click, B12.Click

        Dim clickedLabel = CType(sender, Label)
        Dim dataInput As New UC_DATAINPUT(clickedLabel.Name)
        ParkingManagement.CurrentInstance.ShowControl(dataInput)
    End Sub

End Class

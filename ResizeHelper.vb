Module ResizeHelper

    Private originalSizes As New Dictionary(Of Control, (Size As Size, Location As Point, FontSize As Single))
    Private baseFormSize As Size

    Public Sub StoreOriginalSizes(frm As Control)
        baseFormSize = frm.Size
        originalSizes.Clear()
        SaveControlSizes(frm)
    End Sub

    Private Sub SaveControlSizes(parent As Control)
        For Each ctrl As Control In parent.Controls
            originalSizes(ctrl) = (ctrl.Size, ctrl.Location, ctrl.Font.Size)
            If ctrl.HasChildren Then
                SaveControlSizes(ctrl)
            End If
        Next
    End Sub

    Public Sub ResizeAllControls(frm As Control)
        Dim xRatio As Double = frm.Width / baseFormSize.Width
        Dim yRatio As Double = frm.Height / baseFormSize.Height
        ResizeControls(frm, xRatio, yRatio)
    End Sub

    Private Sub ResizeControls(parent As Control, xRatio As Double, yRatio As Double)
        For Each ctrl As Control In parent.Controls
            If originalSizes.ContainsKey(ctrl) Then
                Dim info = originalSizes(ctrl)
                ctrl.Width = CInt(info.Size.Width * xRatio)
                ctrl.Height = CInt(info.Size.Height * yRatio)
                ctrl.Left = CInt(info.Location.X * xRatio)
                ctrl.Top = CInt(info.Location.Y * yRatio)
                ctrl.Font = New Font(ctrl.Font.FontFamily, info.FontSize * Math.Min(xRatio, yRatio))
            End If
            If ctrl.HasChildren Then
                ResizeControls(ctrl, xRatio, yRatio)
            End If
        Next
    End Sub

End Module

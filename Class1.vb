Imports System.Drawing.Drawing2D

Public Class ShadowRoundedPanel
    Inherits Panel

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        MyBase.OnPaint(e)

        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias

        Dim cornerRadius As Integer = 20
        Dim borderThickness As Integer = 4  ' thicker for shadow effect
        Dim glowSize As Integer = 12        ' how far shadow spreads
        Dim borderColor As Color = Color.Goldenrod

        ' --- Create rounded rectangle path ---
        Using path As New GraphicsPath()
            path.AddArc(0, 0, cornerRadius, cornerRadius, 180, 90)
            path.AddArc(Me.Width - cornerRadius - 1, 0, cornerRadius, cornerRadius, 270, 90)
            path.AddArc(Me.Width - cornerRadius - 1, Me.Height - cornerRadius - 1, cornerRadius, cornerRadius, 0, 90)
            path.AddArc(0, Me.Height - cornerRadius - 1, cornerRadius, cornerRadius, 90, 90)
            path.CloseAllFigures()

            ' --- Fill background ---
            Using brush As New SolidBrush(Me.BackColor)
                e.Graphics.FillPath(brush, path)
            End Using

            ' --- Shadow Glow around border ---
            For i As Integer = glowSize To 1 Step -1
                Using pen As New Pen(Color.FromArgb(20, borderColor), borderThickness + i * 2)
                    pen.LineJoin = LineJoin.Round
                    e.Graphics.DrawPath(pen, path)
                End Using
            Next

            ' --- Solid Border on top ---
            Using pen As New Pen(borderColor, borderThickness)
                pen.LineJoin = LineJoin.Round
                e.Graphics.DrawPath(pen, path)
            End Using
        End Using
    End Sub
End Class

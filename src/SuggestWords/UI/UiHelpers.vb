Option Strict On
Option Explicit On

Imports System
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

''' <summary>کمک‌تابع‌های ظاهری (گوشه‌های گرد، رنگ‌ها و فونت‌ها).</summary>
Friend NotInheritable Class UiHelpers

    Friend Shared ReadOnly BackColorDark As Color = Color.FromArgb(17, 24, 39)
    Friend Shared ReadOnly PanelColor As Color = Color.FromArgb(24, 33, 47)
    Friend Shared ReadOnly PhoneColor As Color = Color.FromArgb(12, 18, 32)
    Friend Shared ReadOnly AccentColor As Color = Color.FromArgb(99, 102, 241)
    Friend Shared ReadOnly KeyColor As Color = Color.FromArgb(30, 41, 59)
    Friend Shared ReadOnly KeyBorderColor As Color = Color.FromArgb(51, 65, 85)
    Friend Shared ReadOnly ChipColor As Color = Color.FromArgb(30, 41, 59)
    Friend Shared ReadOnly TextColor As Color = Color.FromArgb(241, 245, 249)
    Friend Shared ReadOnly MutedTextColor As Color = Color.FromArgb(148, 163, 184)
    Friend Shared ReadOnly NextWordColor As Color = Color.FromArgb(103, 232, 249)
    Friend Shared ReadOnly CorrectionColor As Color = Color.FromArgb(251, 191, 36)
    Friend Shared ReadOnly CompletionColor As Color = Color.FromArgb(226, 232, 240)

    Private Sub New()
    End Sub

    ''' <summary>مسیر یک مستطیل با گوشه‌های گرد.</summary>
    Friend Shared Function RoundedPath(bounds As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        If radius <= 0 OrElse bounds.Width <= 0 OrElse bounds.Height <= 0 Then
            path.AddRectangle(bounds)
            Return path
        End If
        Dim diameter As Integer = radius * 2
        If diameter > bounds.Width Then diameter = bounds.Width
        If diameter > bounds.Height Then diameter = bounds.Height
        path.AddArc(bounds.X, bounds.Y, diameter, diameter, 180.0F, 90.0F)
        path.AddArc(bounds.Right - diameter, bounds.Y, diameter, diameter, 270.0F, 90.0F)
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0.0F, 90.0F)
        path.AddArc(bounds.X, bounds.Bottom - diameter, diameter, diameter, 90.0F, 90.0F)
        path.CloseFigure()
        Return path
    End Function

    ''' <summary>گرد کردن گوشه‌های یک کنترل با تنظیم Region.</summary>
    Friend Shared Sub ApplyRoundedRegion(control As Control, radius As Integer)
        If control Is Nothing Then Return
        If control.Width <= 0 OrElse control.Height <= 0 Then Return
        Dim bounds As New Rectangle(0, 0, control.Width, control.Height)
        Dim previous As Region = control.Region
        control.Region = New Region(RoundedPath(bounds, radius))
        If previous IsNot Nothing Then previous.Dispose()
    End Sub

    ''' <summary>فونت مناسب برای متن فارسی (Tahoma گلیف‌های فارسی کامل دارد).</summary>
    Friend Shared Function PersianFont(size As Single, style As FontStyle) As Font
        Return New Font("Tahoma", size, style, GraphicsUnit.Point)
    End Function

    ''' <summary>فونت مناسب برای متن لاتین.</summary>
    Friend Shared Function LatinFont(size As Single, style As FontStyle) As Font
        Return New Font("Segoe UI", size, style, GraphicsUnit.Point)
    End Function

End Class

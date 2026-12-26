Option Strict On
Option Explicit On

Imports System

''' <summary>نوع پیشنهاد / Why a word was suggested.</summary>
Public Enum SuggestionKind
    ''' <summary>تکمیل کلمهٔ در حال تایپ.</summary>
    Completion = 0
    ''' <summary>پیش‌بینی کلمهٔ بعدی بر اساس کلمهٔ قبلی.</summary>
    NextWord = 1
    ''' <summary>اصلاح غلط املایی (فاصلهٔ ویرایشی کم).</summary>
    Correction = 2
End Enum

''' <summary>یک پیشنهاد آمادهٔ نمایش در نوار پیشنهاد.</summary>
Public Class Suggestion

    Public Sub New(text As String, kind As SuggestionKind, score As Double, detail As String)
        Me.Text = text
        Me.Kind = kind
        Me.Score = score
        Me.Detail = detail
    End Sub

    Public Property Text As String
    Public Property Kind As SuggestionKind
    Public Property Score As Double
    Public Property Detail As String

    Public Overrides Function ToString() As String
        Return Me.Text
    End Function

End Class

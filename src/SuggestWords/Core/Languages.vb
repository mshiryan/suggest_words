Option Strict On
Option Explicit On

Imports System

''' <summary>
''' زبان‌های پشتیبانی‌شده / Supported input languages.
''' </summary>
Public NotInheritable Class Lang

    Public Const English As String = "en"
    Public Const Persian As String = "fa"

    Private Sub New()
    End Sub

    Public Shared Function IsPersian(language As String) As Boolean
        Return String.Equals(language, Persian, StringComparison.OrdinalIgnoreCase)
    End Function

    Public Shared Function DisplayName(language As String) As String
        If IsPersian(language) Then
            Return "فارسی"
        End If
        Return "English"
    End Function

End Class

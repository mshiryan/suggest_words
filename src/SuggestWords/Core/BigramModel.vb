Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic

''' <summary>یک کلمهٔ بعدی به‌همراه تعداد تکرار در مدل دوکلمه‌ای.</summary>
Friend Class BigramTarget
    Public Display As String = String.Empty
    Public Key As String = String.Empty
    Public Count As Integer = 0
End Class

''' <summary>
''' مدل دوکلمه‌ای (Bigram) برای پیش‌بینی کلمهٔ بعدی.
''' Bigram model used for next-word prediction.
''' </summary>
Friend Class BigramModel

    Private ReadOnly _map As New Dictionary(Of String, List(Of BigramTarget))(StringComparer.Ordinal)
    Private ReadOnly _language As String

    Public Sub New(language As String)
        _language = language
    End Sub

    Public Sub Add(first As String, second As String, Optional count As Integer = 1)
        If String.IsNullOrEmpty(first) OrElse String.IsNullOrEmpty(second) Then Return
        If count <= 0 Then count = 1
        Dim keyFirst As String = TextTools.MatchKey(first, _language)
        Dim keySecond As String = TextTools.MatchKey(second, _language)
        If keyFirst.Length = 0 OrElse keySecond.Length = 0 Then Return

        Dim targets As List(Of BigramTarget) = Nothing
        If Not _map.TryGetValue(keyFirst, targets) Then
            targets = New List(Of BigramTarget)()
            _map(keyFirst) = targets
        End If
        For Each target As BigramTarget In targets
            If String.Equals(target.Key, keySecond, StringComparison.Ordinal) Then
                target.Count += count
                Return
            End If
        Next
        Dim created As New BigramTarget()
        created.Display = second
        created.Key = keySecond
        created.Count = count
        targets.Add(created)
    End Sub

    ''' <summary>افزودن یک عبارت: «thank you very much» سه زوج می‌سازد.</summary>
    Public Sub AddPhrase(phrase As String)
        If String.IsNullOrEmpty(phrase) Then Return
        Dim tokens As List(Of String) = TextTools.Tokenize(phrase)
        If tokens.Count < 2 Then Return
        For i As Integer = 0 To tokens.Count - 2
            Add(tokens(i), tokens(i + 1))
        Next
    End Sub

    ''' <summary>پرکاربردترین کلمه‌های بعد از یک کلمه.</summary>
    Public Function Predict(firstWord As String, max As Integer) As List(Of BigramTarget)
        Dim result As New List(Of BigramTarget)()
        If String.IsNullOrEmpty(firstWord) OrElse max <= 0 Then Return result
        Dim keyFirst As String = TextTools.MatchKey(firstWord, _language)
        If keyFirst.Length = 0 Then Return result
        Dim targets As List(Of BigramTarget) = Nothing
        If Not _map.TryGetValue(keyFirst, targets) Then Return result
        Dim copy As New List(Of BigramTarget)(targets)
        copy.Sort(AddressOf CompareByCount)
        Dim take As Integer = Math.Min(max, copy.Count)
        For i As Integer = 0 To take - 1
            result.Add(copy(i))
        Next
        Return result
    End Function

    Public ReadOnly Property ContextCount As Integer
        Get
            Return _map.Count
        End Get
    End Property

    Private Shared Function CompareByCount(a As BigramTarget, b As BigramTarget) As Integer
        Return b.Count.CompareTo(a.Count)
    End Function

End Class

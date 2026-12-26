Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic

''' <summary>یک کلمه در فرهنگ لغت (با رتبهٔ فراوانی و آمار یادگیری کاربر).</summary>
Friend Class WordEntry
    Public Display As String = String.Empty
    Public Key As String = String.Empty
    Public Rank As Integer = Integer.MaxValue
    Public BaseScore As Double = 0.1
    Public LearnedCount As Integer = 0
    Public LastUsed As DateTime = DateTime.MinValue
End Class

''' <summary>
''' فرهنگ لغت یک زبان: فهرست کلمات مرتب‌شده بر اساس فراوانی + کلمات یادگرفته‌شدهٔ کاربر.
''' Dictionary of one language: frequency ranked words plus words learned from the user.
''' </summary>
Friend Class Lexicon

    Private ReadOnly _byKey As New Dictionary(Of String, WordEntry)(StringComparer.Ordinal)
    Private ReadOnly _entries As New List(Of WordEntry)()

    ''' <summary>همهٔ کلمات؛ برای پیمایش سریع در جست‌وجوی پیشوند و اصلاح املایی.</summary>
    Public ReadOnly Property Entries As List(Of WordEntry)
        Get
            Return _entries
        End Get
    End Property

    Public ReadOnly Property Count As Integer
        Get
            Return _entries.Count
        End Get
    End Property

    ''' <summary>بارگذاری فهرست کلمات مرتب‌شده بر اساس فراوانی (اولین کلمه پرتکرارترین است).</summary>
    Public Sub LoadRankedWords(text As String, language As String)
        If String.IsNullOrEmpty(text) Then Return
        Dim separators As Char() = New Char() {" "c, Convert.ToChar(9), Convert.ToChar(10), Convert.ToChar(13)}
        Dim tokens As String() = text.Split(separators, StringSplitOptions.RemoveEmptyEntries)
        Dim rank As Integer = 0
        For Each token As String In tokens
            Dim key As String = TextTools.MatchKey(token, language)
            If key.Length = 0 Then Continue For
            Dim existing As WordEntry = Nothing
            If _byKey.TryGetValue(key, existing) Then Continue For
            Dim entry As New WordEntry()
            entry.Display = token
            entry.Key = key
            entry.Rank = rank
            entry.BaseScore = 1.0 / (1.0 + Math.Log(1.0 + rank))
            _byKey(key) = entry
            _entries.Add(entry)
            rank += 1
        Next
    End Sub

    Public Function GetEntry(key As String) As WordEntry
        Dim entry As WordEntry = Nothing
        If _byKey.TryGetValue(key, entry) Then Return entry
        Return Nothing
    End Function

    ''' <summary>افزودن/به‌روزرسانی کلمهٔ یادگرفته‌شده.</summary>
    Public Function AddOrUpdateLearned(display As String, language As String, count As Integer, lastUsed As DateTime) As WordEntry
        Dim key As String = TextTools.MatchKey(display, language)
        If key.Length = 0 Then Return Nothing
        Dim entry As WordEntry = Nothing
        If Not _byKey.TryGetValue(key, entry) Then
            entry = New WordEntry()
            entry.Display = display
            entry.Key = key
            entry.Rank = Integer.MaxValue
            entry.BaseScore = 0.15
            _byKey(key) = entry
            _entries.Add(entry)
        End If
        If count > entry.LearnedCount Then entry.LearnedCount = count
        If lastUsed > entry.LastUsed Then entry.LastUsed = lastUsed
        Return entry
    End Function

    ''' <summary>امتیاز نهایی یک کلمه: فراوانی پایه + پاداش یادگیری + پاداش تازگی.</summary>
    Public Function ScoreOf(entry As WordEntry) As Double
        If entry Is Nothing Then Return 0.0
        Dim score As Double = entry.BaseScore
        If entry.LearnedCount > 0 Then
            score += 1.1 * Math.Log(1.0 + entry.LearnedCount)
        End If
        If entry.LastUsed <> DateTime.MinValue Then
            Dim minutes As Double = (DateTime.UtcNow - entry.LastUsed).TotalMinutes
            If minutes < 0.0 Then minutes = 0.0
            score += 0.7 * Math.Exp(-minutes / 30.0)
        End If
        Return score
    End Function

End Class

Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Globalization
Imports System.IO
Imports System.Text

''' <summary>یک کلمهٔ یادگرفته‌شده از کاربر.</summary>
Public Class LearnedWord
    Public Language As String = Lang.English
    Public Display As String = String.Empty
    Public Count As Integer = 0
    Public LastUsedTicks As Long = 0L
End Class

''' <summary>یک زوج کلمهٔ یادگرفته‌شده از کاربر.</summary>
Public Class LearnedBigram
    Public Language As String = Lang.English
    Public First As String = String.Empty
    Public Second As String = String.Empty
    Public Count As Integer = 0
End Class

''' <summary>
''' ذخیره و بازیابی آنچه برنامه از تایپ کاربر یاد گرفته است
''' (کلمات و زوج‌کلمه‌ها) در یک فایل متنی ساده در پوشهٔ AppData.
''' Stores the user's personal dictionary (words + bigrams) in a small UTF-8 text file.
''' </summary>
Public Class UserDataStore

    Private Const FileHeader As String = "suggestwords-profile/1"
    Private Const MaxWords As Integer = 4000
    Private Const MaxBigrams As Integer = 8000

    Private ReadOnly _path As String
    Private ReadOnly _words As New List(Of LearnedWord)()
    Private ReadOnly _bigrams As New List(Of LearnedBigram)()
    Private ReadOnly _wordIndex As New Dictionary(Of String, LearnedWord)(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly _bigramIndex As New Dictionary(Of String, LearnedBigram)(StringComparer.OrdinalIgnoreCase)
    Private _dirty As Boolean

    Public Sub New(path As String)
        _path = path
    End Sub

    Public ReadOnly Property FilePath As String
        Get
            Return _path
        End Get
    End Property

    Public ReadOnly Property Words As List(Of LearnedWord)
        Get
            Return _words
        End Get
    End Property

    Public ReadOnly Property Bigrams As List(Of LearnedBigram)
        Get
            Return _bigrams
        End Get
    End Property

    Public ReadOnly Property IsDirty As Boolean
        Get
            Return _dirty
        End Get
    End Property

    Public ReadOnly Property LearnedWordCount As Integer
        Get
            Return _words.Count
        End Get
    End Property

    Public ReadOnly Property LearnedBigramCount As Integer
        Get
            Return _bigrams.Count
        End Get
    End Property

    Public Shared Function DefaultPath() As String
        Dim folder As String = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "SuggestWords")
        Return Path.Combine(folder, "profile.txt")
    End Function

    ''' <summary>ثبت یک کلمه و برگرداندن تعداد تکرار آن.</summary>
    Public Function RecordWord(language As String, display As String) As Integer
        Dim safe As String = Sanitize(display)
        If safe.Length = 0 Then Return 0
        Dim key As String = language & "|" & TextTools.MatchKey(safe, language)
        Dim item As LearnedWord = Nothing
        If _wordIndex.TryGetValue(key, item) Then
            item.Count += 1
            item.LastUsedTicks = DateTime.UtcNow.Ticks
            _dirty = True
            Return item.Count
        End If
        If _words.Count >= MaxWords Then PruneWord()
        item = New LearnedWord()
        item.Language = language
        item.Display = safe
        item.Count = 1
        item.LastUsedTicks = DateTime.UtcNow.Ticks
        _words.Add(item)
        _wordIndex(key) = item
        _dirty = True
        Return 1
    End Function

    ''' <summary>ثبت یک زوج کلمه و برگرداندن تعداد تکرار آن.</summary>
    Public Function RecordBigram(language As String, first As String, second As String) As Integer
        Dim safeFirst As String = Sanitize(first)
        Dim safeSecond As String = Sanitize(second)
        If safeFirst.Length = 0 OrElse safeSecond.Length = 0 Then Return 0
        Dim key As String = language & "|" & TextTools.MatchKey(safeFirst, language) & "|" & TextTools.MatchKey(safeSecond, language)
        Dim item As LearnedBigram = Nothing
        If _bigramIndex.TryGetValue(key, item) Then
            item.Count += 1
            _dirty = True
            Return item.Count
        End If
        If _bigrams.Count >= MaxBigrams Then PruneBigram()
        item = New LearnedBigram()
        item.Language = language
        item.First = safeFirst
        item.Second = safeSecond
        item.Count = 1
        _bigrams.Add(item)
        _bigramIndex(key) = item
        _dirty = True
        Return 1
    End Function

    Private Sub PruneWord()
        If _words.Count = 0 Then Return
        Dim weakest As Integer = 0
        For i As Integer = 1 To _words.Count - 1
            If _words(i).Count < _words(weakest).Count Then weakest = i
        Next
        Dim victim As LearnedWord = _words(weakest)
        _words.RemoveAt(weakest)
        _wordIndex.Remove(victim.Language & "|" & TextTools.MatchKey(victim.Display, victim.Language))
    End Sub

    Private Sub PruneBigram()
        If _bigrams.Count = 0 Then Return
        Dim weakest As Integer = 0
        For i As Integer = 1 To _bigrams.Count - 1
            If _bigrams(i).Count < _bigrams(weakest).Count Then weakest = i
        Next
        Dim victim As LearnedBigram = _bigrams(weakest)
        _bigrams.RemoveAt(weakest)
        _bigramIndex.Remove(victim.Language & "|" & TextTools.MatchKey(victim.First, victim.Language) & "|" & TextTools.MatchKey(victim.Second, victim.Language))
    End Sub

    Public Sub Clear()
        _words.Clear()
        _bigrams.Clear()
        _wordIndex.Clear()
        _bigramIndex.Clear()
        _dirty = True
        Save()
    End Sub

    ''' <summary>خواندن پروفایل؛ اگر فایل نبود یا خراب بود، False برمی‌گردد.</summary>
    Public Function Load() As Boolean
        _words.Clear()
        _bigrams.Clear()
        _wordIndex.Clear()
        _bigramIndex.Clear()
        _dirty = False
        If String.IsNullOrEmpty(_path) Then Return False
        If Not File.Exists(_path) Then Return False
        Try
            Dim lines As String() = File.ReadAllLines(_path, Encoding.UTF8)
            For Each line As String In lines
                If String.IsNullOrEmpty(line) Then Continue For
                If line.StartsWith(FileHeader, StringComparison.Ordinal) Then Continue For
                Dim parts As String() = line.Split(New Char() {Convert.ToChar(9)}, StringSplitOptions.None)
                If parts.Length < 5 Then Continue For
                Dim tag As String = parts(0).Trim()
                If String.Equals(tag, "W", StringComparison.Ordinal) Then
                    Dim word As New LearnedWord()
                    word.Language = parts(1)
                    word.Display = parts(2)
                    word.Count = ParseInt(parts(3), 1)
                    word.LastUsedTicks = ParseLong(parts(4))
                    If word.Display.Length > 0 Then
                        _words.Add(word)
                        _wordIndex(word.Language & "|" & TextTools.MatchKey(word.Display, word.Language)) = word
                    End If
                ElseIf String.Equals(tag, "B", StringComparison.Ordinal) Then
                    Dim bigram As New LearnedBigram()
                    bigram.Language = parts(1)
                    bigram.First = parts(2)
                    bigram.Second = parts(3)
                    bigram.Count = ParseInt(parts(4), 1)
                    If bigram.First.Length > 0 AndAlso bigram.Second.Length > 0 Then
                        _bigrams.Add(bigram)
                        _bigramIndex(bigram.Language & "|" & TextTools.MatchKey(bigram.First, bigram.Language) & "|" & TextTools.MatchKey(bigram.Second, bigram.Language)) = bigram
                    End If
                End If
            Next
            _dirty = False
            Return True
        Catch ex As Exception
            _words.Clear()
            _bigrams.Clear()
            _wordIndex.Clear()
            _bigramIndex.Clear()
            _dirty = False
            Return False
        End Try
    End Function

    ''' <summary>نوشتن پروفایل روی دیسک؛ خطا هرگز برنامه را از کار نمی‌اندازد.</summary>
    Public Sub Save()
        If String.IsNullOrEmpty(_path) Then Return
        Try
            Dim folder As String = Path.GetDirectoryName(_path)
            If Not String.IsNullOrEmpty(folder) AndAlso Not Directory.Exists(folder) Then
                Directory.CreateDirectory(folder)
            End If
            Dim sb As New StringBuilder()
            sb.AppendLine(FileHeader)
            For Each word As LearnedWord In _words
                sb.AppendLine(String.Join(Convert.ToChar(9).ToString(), New String() {"W", word.Language, word.Display, word.Count.ToString(CultureInfo.InvariantCulture), word.LastUsedTicks.ToString(CultureInfo.InvariantCulture)}))
            Next
            For Each bigram As LearnedBigram In _bigrams
                sb.AppendLine(String.Join(Convert.ToChar(9).ToString(), New String() {"B", bigram.Language, bigram.First, bigram.Second, bigram.Count.ToString(CultureInfo.InvariantCulture)}))
            Next
            File.WriteAllText(_path, sb.ToString(), New UTF8Encoding(False))
            _dirty = False
        Catch ex As Exception
            ' ذخیره‌سازی نباید هرگز باعث خطای برنامه شود.
        End Try
    End Sub

    Private Shared Function Sanitize(value As String) As String
        If String.IsNullOrEmpty(value) Then Return String.Empty
        Dim sb As New StringBuilder(value.Length)
        For Each ch As Char In value
            Dim code As Integer = Convert.ToInt32(ch)
            If code <> 9 AndAlso code <> 10 AndAlso code <> 13 Then sb.Append(ch)
        Next
        Return sb.ToString().Trim()
    End Function

    Private Shared Function ParseInt(value As String, fallback As Integer) As Integer
        Dim parsed As Integer = 0
        If Integer.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, parsed) Then Return parsed
        Return fallback
    End Function

    Private Shared Function ParseLong(value As String) As Long
        Dim parsed As Long = 0L
        If Long.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, parsed) Then Return parsed
        Return 0L
    End Function

End Class

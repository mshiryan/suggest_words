Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic

''' <summary>داده‌های یک زبان: فرهنگ لغت + مدل دوکلمه‌ای.</summary>
Friend Class LanguagePack
    Public Language As String = Lang.English
    Public Words As Lexicon
    Public Bigrams As BigramModel
End Class

''' <summary>
''' موتور پیشنهاد کلمه (شبیه‌سازی نوار پیشنهاد کیبورد موبایل).
''' سه منبع پیشنهاد دارد:
'''   ۱) تکمیل کلمهٔ در حال تایپ بر اساس فراوانی،
'''   ۲) پیش‌بینی کلمهٔ بعدی بر اساس مدل دوکلمه‌ای،
'''   ۳) اصلاح غلط املایی با فاصلهٔ ویرایشی کم.
''' Word suggestion engine: prefix completion, bigram next-word prediction and fuzzy correction.
''' </summary>
Public Class WordSuggester

    Private ReadOnly _packs As New Dictionary(Of String, LanguagePack)(StringComparer.OrdinalIgnoreCase)
    Private ReadOnly _store As UserDataStore
    Private _language As String = Lang.English
    Private _learnsFromTyping As Boolean = True
    Private _useFuzzyCorrection As Boolean = True

    Public Sub New(store As UserDataStore)
        If store Is Nothing Then Throw New ArgumentNullException("store")
        _store = store
        BuildAll()
    End Sub

    Private Sub BuildAll()
        _packs.Clear()
        BuildPack(Lang.English)
        BuildPack(Lang.Persian)
        ApplyLearnedData()
    End Sub

    Private Sub BuildPack(language As String)
        Dim pack As New LanguagePack()
        pack.Language = language
        pack.Words = New Lexicon()
        pack.Words.LoadRankedWords(LanguageData.RankedWords(language), language)
        pack.Bigrams = New BigramModel(language)
        Dim phrases As String() = LanguageData.Phrases(language)
        If phrases IsNot Nothing Then
            For Each phrase As String In phrases
                pack.Bigrams.AddPhrase(phrase)
            Next
        End If
        _packs(language) = pack
    End Sub

    Private Sub ApplyLearnedData()
        For Each word As LearnedWord In _store.Words
            Dim pack As LanguagePack = GetPack(word.Language)
            If pack IsNot Nothing Then
                pack.Words.AddOrUpdateLearned(word.Display, word.Language, word.Count, TicksToTime(word.LastUsedTicks))
            End If
        Next
        For Each bigram As LearnedBigram In _store.Bigrams
            Dim pack As LanguagePack = GetPack(bigram.Language)
            If pack IsNot Nothing Then
                pack.Bigrams.Add(bigram.First, bigram.Second, bigram.Count)
            End If
        Next
    End Sub

    Private Shared Function TicksToTime(ticks As Long) As DateTime
        If ticks <= 0L Then Return DateTime.MinValue
        Try
            Return New DateTime(ticks, DateTimeKind.Utc)
        Catch ex As Exception
            Return DateTime.MinValue
        End Try
    End Function

    Private Function GetPack(language As String) As LanguagePack
        If language Is Nothing Then Return Nothing
        Dim pack As LanguagePack = Nothing
        If _packs.TryGetValue(language, pack) Then Return pack
        Return Nothing
    End Function

    Private ReadOnly Property CurrentPack As LanguagePack
        Get
            Return GetPack(_language)
        End Get
    End Property

    ''' <summary>زبان فعال (en یا fa).</summary>
    Public Property Language As String
        Get
            Return _language
        End Get
        Set(value As String)
            If String.IsNullOrEmpty(value) Then Return
            Dim normalized As String = value.Trim().ToLowerInvariant()
            If normalized = Lang.Persian Then
                _language = Lang.Persian
            ElseIf normalized = Lang.English Then
                _language = Lang.English
            End If
        End Set
    End Property

    ''' <summary>آیا از تایپ کاربر یاد بگیرد؟</summary>
    Public Property LearnsFromTyping As Boolean
        Get
            Return _learnsFromTyping
        End Get
        Set(value As Boolean)
            _learnsFromTyping = value
        End Set
    End Property

    ''' <summary>آیا پیشنهاد اصلاح غلط املایی بدهد؟</summary>
    Public Property UseFuzzyCorrection As Boolean
        Get
            Return _useFuzzyCorrection
        End Get
        Set(value As Boolean)
            _useFuzzyCorrection = value
        End Set
    End Property

    Public ReadOnly Property VocabularySize As Integer
        Get
            Dim pack As LanguagePack = CurrentPack
            If pack Is Nothing Then Return 0
            Return pack.Words.Count
        End Get
    End Property

    Public ReadOnly Property BigramContextCount As Integer
        Get
            Dim pack As LanguagePack = CurrentPack
            If pack Is Nothing Then Return 0
            Return pack.Bigrams.ContextCount
        End Get
    End Property

    Public ReadOnly Property LearnedWordCount As Integer
        Get
            Return _store.LearnedWordCount
        End Get
    End Property

    Public ReadOnly Property ProfilePath As String
        Get
            Return _store.FilePath
        End Get
    End Property

    ''' <summary>
    ''' پیشنهادها برای وضعیت فعلی تایپ.
    ''' </summary>
    ''' <param name="prefix">کلمهٔ نیمه‌کامل زیر نشانگر (می‌تواند خالی باشد).</param>
    ''' <param name="previousWord">کلمهٔ قبل از کلمهٔ در حال تایپ.</param>
    ''' <param name="maxCount">حداکثر تعداد پیشنهاد.</param>
    Public Function Suggest(prefix As String, previousWord As String, maxCount As Integer) As List(Of Suggestion)
        Dim result As New List(Of Suggestion)()
        If maxCount <= 0 Then Return result
        Dim pack As LanguagePack = CurrentPack
        If pack Is Nothing Then Return result

        Dim prefixKey As String = TextTools.MatchKey(prefix, _language)
        Dim prevKey As String = TextTools.MatchKey(previousWord, _language)
        Dim candidates As New List(Of Suggestion)()

        ' ۱) پیش‌بینی کلمهٔ بعدی از مدل دوکلمه‌ای
        If prevKey.Length > 0 Then
            Dim predictions As List(Of BigramTarget) = pack.Bigrams.Predict(prevKey, 10)
            For Each prediction As BigramTarget In predictions
                If prefixKey.Length > 0 AndAlso Not prediction.Key.StartsWith(prefixKey, StringComparison.Ordinal) Then Continue For
                Dim strength As Double = CDbl(prediction.Count) / (CDbl(prediction.Count) + 2.0)
                Dim baseScore As Double = 0.0
                Dim entry As WordEntry = pack.Words.GetEntry(prediction.Key)
                If entry IsNot Nothing Then baseScore = pack.Words.ScoreOf(entry) * 0.6
                Dim score As Double = 1.5 * strength + baseScore
                Dim detail As String = "کلمهٔ بعدی پس از «" & previousWord & "» — امتیاز " & FormatScore(score)
                candidates.Add(New Suggestion(prediction.Display, SuggestionKind.NextWord, score, detail))
            Next
        End If

        ' ۲) تکمیل کلمهٔ در حال تایپ
        If prefixKey.Length > 0 Then
            For Each entry As WordEntry In pack.Words.Entries
                If entry.Key.Length <= prefixKey.Length Then Continue For
                If Not entry.Key.StartsWith(prefixKey, StringComparison.Ordinal) Then Continue For
                Dim extra As Integer = entry.Key.Length - prefixKey.Length
                Dim score As Double = pack.Words.ScoreOf(entry) + 0.40 / CDbl(1 + extra)
                Dim rankText As String = "کلمهٔ یادگرفته‌شده"
                If entry.Rank <> Integer.MaxValue Then rankText = "رتبهٔ فراوانی " & (entry.Rank + 1).ToString()
                Dim detail As String = "تکمیل «" & prefix & "» — " & rankText & " — امتیاز " & FormatScore(score)
                candidates.Add(New Suggestion(entry.Display, SuggestionKind.Completion, score, detail))
            Next
        End If

        ' ۳) اصلاح غلط املایی
        If _useFuzzyCorrection AndAlso prefixKey.Length >= 3 Then
            Dim limit As Integer = 1
            If prefixKey.Length >= 6 Then limit = 2
            For Each entry As WordEntry In pack.Words.Entries
                If entry.Key.Length < 3 Then Continue For
                If entry.Key = prefixKey Then Continue For
                If Math.Abs(entry.Key.Length - prefixKey.Length) > limit Then Continue For
                If entry.Key.StartsWith(prefixKey, StringComparison.Ordinal) Then Continue For
                Dim distance As Integer = TextTools.EditDistance(prefixKey, entry.Key, limit)
                If distance <= 0 OrElse distance > limit Then Continue For
                Dim score As Double = pack.Words.ScoreOf(entry) * (0.70 / CDbl(distance))
                Dim detail As String = "اصلاح «" & prefix & "» به «" & entry.Display & "» — فاصلهٔ ویرایشی " & distance.ToString() & " — امتیاز " & FormatScore(score)
                candidates.Add(New Suggestion(entry.Display, SuggestionKind.Correction, score, detail))
            Next
        End If

        ' مرتب‌سازی و حذف تکراری‌ها
        candidates.Sort(AddressOf CompareSuggestions)
        Dim seen As New HashSet(Of String)(StringComparer.Ordinal)
        For Each candidate As Suggestion In candidates
            Dim key As String = TextTools.MatchKey(candidate.Text, _language)
            If key.Length = 0 Then Continue For
            If String.Equals(key, prefixKey, StringComparison.Ordinal) Then Continue For
            If seen.Contains(key) Then Continue For
            seen.Add(key)
            result.Add(candidate)
            If result.Count >= maxCount Then Exit For
        Next
        Return result
    End Function

    Private Shared Function FormatScore(score As Double) As String
        Return score.ToString("0.00", Globalization.CultureInfo.InvariantCulture)
    End Function

    Private Shared Function CompareSuggestions(a As Suggestion, b As Suggestion) As Integer
        Return b.Score.CompareTo(a.Score)
    End Function

    ''' <summary>یاد گرفتن یک کلمه (معمولاً بعد از فاصله یا انتخاب پیشنهاد).</summary>
    Public Sub LearnWord(word As String)
        If Not _learnsFromTyping Then Return
        LearnWordCore(word)
    End Sub

    ''' <summary>یاد گرفتن یک زوج کلمه.</summary>
    Public Sub LearnBigram(first As String, second As String)
        If Not _learnsFromTyping Then Return
        LearnBigramCore(first, second)
    End Sub

    Private Sub LearnWordCore(word As String)
        Dim pack As LanguagePack = CurrentPack
        If pack Is Nothing Then Return
        Dim cleaned As String = TextTools.KeepLetters(word)
        If cleaned.Length = 0 Then Return
        If cleaned.Length > 40 Then cleaned = cleaned.Substring(0, 40)
        Dim count As Integer = _store.RecordWord(_language, cleaned)
        If count <= 0 Then Return
        pack.Words.AddOrUpdateLearned(cleaned, _language, count, DateTime.UtcNow)
    End Sub

    Private Sub LearnBigramCore(first As String, second As String)
        Dim pack As LanguagePack = CurrentPack
        If pack Is Nothing Then Return
        Dim firstClean As String = TextTools.KeepLetters(first)
        Dim secondClean As String = TextTools.KeepLetters(second)
        If firstClean.Length = 0 OrElse secondClean.Length = 0 Then Return
        If _store.RecordBigram(_language, firstClean, secondClean) <= 0 Then Return
        pack.Bigrams.Add(firstClean, secondClean, 1)
    End Sub

    ''' <summary>یادگیری از یک متن کامل (تعداد کلمهٔ پردازش‌شده برمی‌گردد).</summary>
    Public Function LearnFromText(text As String) As Integer
        If String.IsNullOrEmpty(text) Then Return 0
        Dim tokens As List(Of String) = TextTools.Tokenize(text)
        Dim pack As LanguagePack = CurrentPack
        If pack Is Nothing Then Return 0
        Dim learned As Integer = 0
        Dim previous As String = String.Empty
        For Each token As String In tokens
            If token.Length = 0 Then Continue For
            LearnWordCore(token)
            If previous.Length > 0 Then LearnBigramCore(previous, token)
            previous = token
            learned += 1
            If learned >= 50000 Then Exit For
        Next
        _store.Save()
        Return learned
    End Function

    ''' <summary>ذخیرهٔ پروفایل روی دیسک.</summary>
    Public Sub SaveProfile()
        _store.Save()
    End Sub

    ''' <summary>پاک کردن همهٔ آموخته‌ها و بازگشت به فرهنگ اولیه.</summary>
    Public Sub ResetLearning()
        _store.Clear()
        BuildAll()
    End Sub

End Class

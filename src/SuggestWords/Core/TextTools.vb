Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Text
Imports System.Text.RegularExpressions

''' <summary>
''' ابزارهای متنی مشترک موتور پیشنهاد و رابط کاربری:
''' نرمال‌سازی حروف فارسی/عربی، ساخت «کلید تطبیق» کلمه، فاصله ویرایشی و برش کلمه.
''' Shared text helpers: Persian/Arabic normalisation, match keys, edit distance.
''' </summary>
Public NotInheritable Class TextTools

    ''' <summary>نیم‌فاصله (ZWNJ) / zero width non joiner.</summary>
    Public Shared ReadOnly Zwnj As Char = Convert.ToChar(8204)
    Public Shared ReadOnly ZwnjText As String = Convert.ToChar(8204).ToString()

    ''' <summary>یک کلمه در انتهای رشته (حروف، نیم‌فاصله و آپاستروف).</summary>
    Public Shared ReadOnly WordPattern As Regex = New Regex("[\p{L}\u200c\u200d'\u2019]+$", RegexOptions.Compiled)

    ''' <summary>همهٔ کلمه‌های یک متن.</summary>
    Public Shared ReadOnly TokenPattern As Regex = New Regex("[\p{L}\u200c\u200d'\u2019]+", RegexOptions.Compiled)

    Private Shared ReadOnly PersianMap As Dictionary(Of Char, Char) = CreatePersianMap()

    Private Sub New()
    End Sub

    ''' <summary>
    ''' حروف عربی که روی صفحه‌کلیدهای فارسی/عربی تولید می‌شوند و باید به شکل استاندارد فارسی تبدیل شوند.
    ''' </summary>
    Private Shared Function CreatePersianMap() As Dictionary(Of Char, Char)
        Dim map As New Dictionary(Of Char, Char)()
        map(Convert.ToChar(&H64A)) = Convert.ToChar(&H6CC)   ' ي  -> ی
        map(Convert.ToChar(&H649)) = Convert.ToChar(&H6CC)   ' ى  -> ی
        map(Convert.ToChar(&H626)) = Convert.ToChar(&H6CC)   ' ئ  -> ی
        map(Convert.ToChar(&H643)) = Convert.ToChar(&H6A9)   ' ك  -> ک
        map(Convert.ToChar(&H629)) = Convert.ToChar(&H647)   ' ة  -> ه
        map(Convert.ToChar(&H6C0)) = Convert.ToChar(&H647)   ' ۀ  -> ه
        map(Convert.ToChar(&H622)) = Convert.ToChar(&H627)   ' آ  -> ا (فقط برای تطبیق)
        map(Convert.ToChar(&H623)) = Convert.ToChar(&H627)   ' أ  -> ا
        map(Convert.ToChar(&H625)) = Convert.ToChar(&H627)   ' إ  -> ا
        map(Convert.ToChar(&H671)) = Convert.ToChar(&H627)   ' ٱ  -> ا
        map(Convert.ToChar(&H624)) = Convert.ToChar(&H648)   ' ؤ  -> و
        Return map
    End Function

    ''' <summary>کاراکترهایی که در تطبیق کلمه نادیده گرفته می‌شوند (نیم‌فاصله، آپاستروف، فاصلهٔ مجازی).</summary>
    Public Shared Function IsIgnorable(ch As Char) As Boolean
        Dim code As Integer = Convert.ToInt32(ch)
        If code = 8204 OrElse code = 8205 OrElse code = 8203 Then Return True
        If code = 39 OrElse code = 8216 OrElse code = 8217 Then Return True
        If code = 173 Then Return True
        Return False
    End Function

    ''' <summary>اعراب و کشیدهٔ عربی که در تطبیق حذف می‌شوند.</summary>
    Private Shared Function IsArabicMark(code As Integer) As Boolean
        If code >= &H64B AndAlso code <= &H652 Then Return True
        If code = &H670 Then Return True
        If code = &H640 Then Return True
        Return False
    End Function

    ''' <summary>
    ''' «کلید تطبیق» کلمه: بدون نیم‌فاصله، با حروف فارسی استاندارد، بدون اعراب،
    ''' با ارقام لاتین و (برای انگلیسی) حروف کوچک. نمایش کلمه تغییر نمی‌کند.
    ''' </summary>
    Public Shared Function MatchKey(word As String, language As String) As String
        If String.IsNullOrEmpty(word) Then Return String.Empty
        Dim persian As Boolean = Lang.IsPersian(language)
        Dim sb As New StringBuilder(word.Length)
        For Each ch As Char In word
            If IsIgnorable(ch) Then Continue For
            Dim code As Integer = Convert.ToInt32(ch)
            Dim outCh As Char = ch
            If persian Then
                If IsArabicMark(code) Then Continue For
                Dim mapped As Char = ch
                If PersianMap.TryGetValue(ch, mapped) Then outCh = mapped
            End If
            code = Convert.ToInt32(outCh)
            If code >= &H6F0 AndAlso code <= &H6F9 Then
                outCh = Convert.ToChar(&H30 + (code - &H6F0))
            ElseIf code >= &H660 AndAlso code <= &H669 Then
                outCh = Convert.ToChar(&H30 + (code - &H660))
            End If
            sb.Append(outCh)
        Next
        Dim result As String = sb.ToString()
        If persian Then Return result
        Return result.ToLowerInvariant()
    End Function

    ''' <summary>آخرین کلمهٔ متن (رشتهٔ خالی اگر کلمه‌ای نباشد).</summary>
    Public Shared Function LastWord(text As String) As String
        If String.IsNullOrEmpty(text) Then Return String.Empty
        Dim m As Match = WordPattern.Match(text)
        If m.Success Then Return m.Value
        Return String.Empty
    End Function

    ''' <summary>همهٔ کلمه‌های متن به‌ترتیب.</summary>
    Public Shared Function Tokenize(text As String) As List(Of String)
        Dim result As New List(Of String)()
        If String.IsNullOrEmpty(text) Then Return result
        For Each m As Match In TokenPattern.Matches(text)
            If m.Success AndAlso m.Length > 0 Then result.Add(m.Value)
        Next
        Return result
    End Function

    ''' <summary>حذف هر چیزی جز حروف (و یک فاصلهٔ تنها) از یک کلمهٔ خام.</summary>
    Public Shared Function KeepLetters(text As String) As String
        If String.IsNullOrEmpty(text) Then Return String.Empty
        Dim sb As New StringBuilder(text.Length)
        For Each ch As Char In text
            If Char.IsLetter(ch) OrElse ch = Zwnj OrElse Convert.ToInt32(ch) = 8217 Then
                sb.Append(ch)
            ElseIf IsSpaceChar(ch) Then
                If sb.Length > 0 Then
                    If sb(sb.Length - 1) <> " "c Then sb.Append(" "c)
                End If
            End If
        Next
        Return sb.ToString().Trim()
    End Function

    Private Shared Function IsSpaceChar(ch As Char) As Boolean
        Dim code As Integer = Convert.ToInt32(ch)
        Return code = 32 OrElse code = 9
    End Function

    ''' <summary>اولین حرف را بزرگ می‌کند (برای انگلیسی).</summary>
    Public Shared Function CapitalizeWord(word As String) As String
        If String.IsNullOrEmpty(word) Then Return word
        If word.Length = 1 Then Return word.ToUpperInvariant()
        Return word.Substring(0, 1).ToUpperInvariant() & word.Substring(1)
    End Function

    ''' <summary>
    ''' فاصلهٔ ویرایشی (Levenshtein) با توقف زودهنگام؛ اگر از limit بیشتر شود limit + 1 برمی‌گردد.
    ''' </summary>
    Public Shared Function EditDistance(a As String, b As String, limit As Integer) As Integer
        If a Is Nothing Then a = String.Empty
        If b Is Nothing Then b = String.Empty
        If String.Equals(a, b, StringComparison.Ordinal) Then Return 0
        If limit < 0 Then limit = 0
        If Math.Abs(a.Length - b.Length) > limit Then Return limit + 1

        Dim n As Integer = a.Length
        Dim m As Integer = b.Length
        Dim prev As Integer() = New Integer(m) {}
        Dim cur As Integer() = New Integer(m) {}
        For j As Integer = 0 To m
            prev(j) = j
        Next
        For i As Integer = 1 To n
            cur(0) = i
            Dim best As Integer = cur(0)
            For j As Integer = 1 To m
                Dim cost As Integer = 1
                If a(i - 1) = b(j - 1) Then cost = 0
                Dim del As Integer = prev(j) + 1
                Dim ins As Integer = cur(j - 1) + 1
                Dim sub1 As Integer = prev(j - 1) + cost
                Dim v As Integer = Math.Min(Math.Min(del, ins), sub1)
                cur(j) = v
                If v < best Then best = v
            Next
            If best > limit Then Return limit + 1
            Dim swap As Integer() = prev
            prev = cur
            cur = swap
        Next
        Return prev(m)
    End Function

End Class

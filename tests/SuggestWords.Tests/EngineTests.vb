Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Text

''' <summary>
''' تست‌های سادهٔ موتور پیشنهاد (بدون نیاز به رابط کاربری یا چارچوب تست).
''' اجرا: dotnet run --project tests/SuggestWords.Tests
''' </summary>
Module EngineTests

    Private _failures As Integer
    Private _checks As Integer

    Private Sub Check(condition As Boolean, name As String)
        _checks += 1
        If condition Then
            Console.WriteLine("PASS  " & name)
        Else
            _failures += 1
            Console.WriteLine("FAIL  " & name)
        End If
    End Sub

    Private Function Names(items As List(Of Suggestion)) As String
        Dim parts As New List(Of String)()
        For Each item As Suggestion In items
            parts.Add(item.Text & "(" & item.Kind.ToString() & ")")
        Next
        Return String.Join(", ", parts.ToArray())
    End Function

    Private Function Contains(items As List(Of Suggestion), text As String, language As String) As Boolean
        Dim key As String = TextTools.MatchKey(text, language)
        For Each item As Suggestion In items
            If TextTools.MatchKey(item.Text, language) = key Then Return True
        Next
        Return False
    End Function

    Sub Main()
        Console.OutputEncoding = Encoding.UTF8

        Dim store As New UserDataStore("")
        store.Load()
        Dim engine As New WordSuggester(store)
        engine.Language = Lang.English

        Console.WriteLine("واژگان انگلیسی: " & engine.VocabularySize.ToString())
        Check(engine.VocabularySize > 2500, "فرهنگ انگلیسی بارگذاری شد")

        Dim completion As List(Of Suggestion) = engine.Suggest("hel", "", 3)
        Console.WriteLine("suggest('hel') -> " & Names(completion))
        Check(completion.Count > 0, "برای 'hel' پیشنهاد داریم")
        Check(completion(0).Text.ToLowerInvariant() = "help" OrElse completion(0).Text.ToLowerInvariant() = "hello", "'hel' -> help/hello")

        Dim nextWord As List(Of Suggestion) = engine.Suggest("", "how", 3)
        Console.WriteLine("suggest('', after 'how') -> " & Names(nextWord))
        Check(nextWord.Count > 0, "کلمهٔ بعدی برای 'how'")
        Check(nextWord(0).Kind = SuggestionKind.NextWord, "نوع پیشنهاد 'کلمهٔ بعدی' است")

        Dim thanks As List(Of Suggestion) = engine.Suggest("thank", "", 3)
        Console.WriteLine("suggest('thank') -> " & Names(thanks))
        Check(Contains(thanks, "thanks", Lang.English), "'thank' -> thanks")

        Dim typo As List(Of Suggestion) = engine.Suggest("helo", "", 3)
        Console.WriteLine("suggest('helo') -> " & Names(typo))
        Check(Contains(typo, "hello", Lang.English), "اصلاح غلط 'helo' -> hello")

        ' ---- فارسی ----
        engine.Language = Lang.Persian
        Console.WriteLine("واژگان فارسی: " & engine.VocabularySize.ToString())
        Check(engine.VocabularySize > 2500, "فرهنگ فارسی بارگذاری شد")

        Dim salam As List(Of Suggestion) = engine.Suggest("سلا", "", 4)
        Console.WriteLine("suggest('سلا') -> " & Names(salam))
        Check(salam.Count > 0 AndAlso salam(0).Text = "سلام", "'سلا' -> سلام")

        Dim mamnoon As List(Of Suggestion) = engine.Suggest("ممنو", "", 4)
        Console.WriteLine("suggest('ممنو') -> " & Names(mamnoon))
        Check(Contains(mamnoon, "ممنون", Lang.Persian), "'ممنو' -> ممنون")

        Dim afterSalam As List(Of Suggestion) = engine.Suggest("", "سلام", 4)
        Console.WriteLine("suggest('', after 'سلام') -> " & Names(afterSalam))
        Check(afterSalam.Count > 0, "کلمهٔ بعدی برای 'سلام'")

        Dim arabicKaf As List(Of Suggestion) = engine.Suggest("كتاب", "", 4)
        Console.WriteLine("suggest('كتاب' با ك عربی) -> " & Names(arabicKaf))
        Check(arabicKaf.Count > 0, "ك عربی به ک تبدیل شد")

        ' ---- یادگیری ----
        Dim novel As String = "زیبانویس" & TextTools.ZwnjText & "دلخواه"
        engine.LearnWord(novel)
        engine.LearnWord(novel)
        engine.LearnWord(novel)
        Dim learned As List(Of Suggestion) = engine.Suggest("زیبانویس", "", 4)
        Console.WriteLine("بعد از یادگیری -> " & Names(learned))
        Check(Contains(learned, novel, Lang.Persian), "کلمهٔ یادگرفته‌شده پیشنهاد می‌شود")
        Check(engine.LearnedWordCount = 1, "تعداد کلمات یادگرفته‌شده")

        engine.LearnWord("زیبا")
        engine.LearnWord("سفر")
        engine.LearnBigram("زیبا", "سفر")
        engine.LearnBigram("زیبا", "سفر")
        Dim pair As List(Of Suggestion) = engine.Suggest("", "زیبا", 3)
        Console.WriteLine("بعد از یادگیری زوج کلمه -> " & Names(pair))
        Check(Contains(pair, "سفر", Lang.Persian), "زوج کلمهٔ یادگرفته‌شده کلمهٔ بعدی را پیش‌بینی می‌کند")

        ' ---- ابزارهای متنی ----
        Check(TextTools.EditDistance("hello", "hello", 1) = 0, "فاصلهٔ ویرایشی: یکسان")
        Check(TextTools.EditDistance("helo", "hello", 2) = 1, "فاصلهٔ ویرایشی: ۱")
        Check(TextTools.EditDistance("hello", "hallo", 2) = 1, "فاصلهٔ ویرایشی: جایگزینی")
        Check(TextTools.EditDistance("abc", "xyz", 1) > 1, "فاصلهٔ ویرایشی: بیش از حد")
        Check(TextTools.MatchKey("ميشود", Lang.Persian) = "میشود", "کلید تطبیق: ي عربی -> ی")
        Check(TextTools.MatchKey("Don't", Lang.English) = "dont", "کلید تطبیق: حذف آپاستروف")
        Check(TextTools.MatchKey("Hello", Lang.English) = "hello", "کلید تطبیق: حروف کوچک")
        Check(TextTools.LastWord("hello how are") = "are", "آخرین کلمه")
        Check(TextTools.LastWord("سلام ") = "", "آخرین کلمهٔ خالی")
        Check(TextTools.LastWord("") = "", "متن خالی")

        ' ---- سرعت ----
        engine.Language = Lang.English
        Dim start As DateTime = DateTime.UtcNow
        Dim total As Integer = 0
        For i As Integer = 1 To 500
            total += engine.Suggest("hel", "how", 9).Count
        Next
        Dim elapsed As Double = (DateTime.UtcNow - start).TotalMilliseconds
        Console.WriteLine("۵۰۰ بار فراخوانی Suggest: " & elapsed.ToString("0") & " میلی‌ثانیه (مجموع پیشنهادها: " & total.ToString() & ")")
        Check(elapsed < 5000.0, "سرعت پیشنهاد برای تایپ کافی است")

        Console.WriteLine()
        Console.WriteLine("تعداد بررسی‌ها: " & _checks.ToString() & " — ناموفق: " & _failures.ToString())
        If _failures > 0 Then
            Console.WriteLine("نتیجه: FAILED")
            Environment.ExitCode = 1
        Else
            Console.WriteLine("نتیجه: OK")
        End If
    End Sub

End Module

Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Globalization
Imports System.IO
Imports System.Text
Imports System.Windows.Forms

''' <summary>
''' پنجرهٔ اصلی: یک «گوشی» شبیه‌سازی‌شده با نوار پیشنهاد کلمه، صفحه‌کلید روی صفحه
''' و پنل تنظیمات/آمار. این فایل منطق برنامه را دارد؛ ساخت کنترل‌ها در
''' MainForm.Designer.vb و صفحه‌کلید در MainForm.Keyboard.vb است.
''' </summary>
Public Partial Class MainForm
    Inherits Form

    Private ReadOnly _store As UserDataStore
    Private ReadOnly _engine As WordSuggester
    Private ReadOnly _tip As New ToolTip()
    Private ReadOnly _chips As New List(Of Button)()
    Private ReadOnly _lastCandidates As New List(Of Suggestion)()

    Private _phone As Panel
    Private _header As Panel
    Private _lblAppName As Label
    Private _lblAppSub As Label
    Private _btnLanguage As Button
    Private _inputCard As Panel
    Private _input As RichTextBox
    Private _strip As TableLayoutPanel
    Private _keyboard As TableLayoutPanel

    Private _side As Panel
    Private _lblTitle As Label
    Private _lblSubtitle As Label
    Private _grpLang As GroupBox
    Private _rbEnglish As RadioButton
    Private _rbPersian As RadioButton
    Private _chkLearn As CheckBox
    Private _chkFuzzy As CheckBox
    Private _btnReset As Button
    Private _btnImport As Button
    Private _btnDemo As Button
    Private _lblStats As Label
    Private _lblCandidatesTitle As Label
    Private _lstCandidates As ListBox
    Private _lblHelp As Label
    Private _lblPath As Label

    Private _saveTimer As Timer
    Private _demoTimer As Timer
    Private _demoText As String = String.Empty
    Private _demoIndex As Integer

    Private _internal As Boolean
    Private _updatingLanguage As Boolean

    Public Sub New()
        _store = New UserDataStore(UserDataStore.DefaultPath())
        _store.Load()
        _engine = New WordSuggester(_store)
        _engine.Language = Lang.English
        InitializeUi()
        ApplyLanguage(Lang.English, False)
    End Sub

    ' ------------------------------------------------------------------
    '  ساختار متن و پیشنهادها
    ' ------------------------------------------------------------------

    ''' <summary>کلمهٔ در حال تایپ (prefix) و کلمهٔ قبل از آن را برمی‌گرداند.</summary>
    Private Sub GetContext(ByRef prefix As String, ByRef previous As String)
        prefix = String.Empty
        previous = String.Empty
        Dim before As String = TextBeforeCaret()
        Dim word As String = TextTools.LastWord(before)
        prefix = word
        Dim rest As String = before.Substring(0, before.Length - word.Length)
        previous = TextTools.LastWord(rest)
    End Sub

    Private Function TextBeforeCaret() As String
        If _input Is Nothing Then Return String.Empty
        Dim text As String = _input.Text
        Dim caret As Integer = _input.SelectionStart
        If caret < 0 Then caret = 0
        If caret > text.Length Then caret = text.Length
        Return text.Substring(0, caret)
    End Function

    ''' <summary>محاسبهٔ مجدد پیشنهادها و به‌روزرسانی نوار پیشنهاد و پنل آمار.</summary>
    Private Sub UpdateSuggestions()
        If _internal Then Return
        If _engine Is Nothing Then Return
        If _chips.Count = 0 Then Return
        If _lstCandidates Is Nothing Then Return

        Dim prefix As String = String.Empty
        Dim previous As String = String.Empty
        GetContext(prefix, previous)
        Dim found As List(Of Suggestion) = _engine.Suggest(prefix, previous, 9)

        _lastCandidates.Clear()
        _lastCandidates.AddRange(found)

        For i As Integer = 0 To _chips.Count - 1
            Dim chip As Button = _chips(i)
            If i < found.Count Then
                Dim suggestion As Suggestion = found(i)
                chip.Tag = suggestion
                chip.Text = suggestion.Text
                chip.ForeColor = ColorForKind(suggestion.Kind)
                chip.Enabled = True
                _tip.SetToolTip(chip, suggestion.Detail)
            Else
                chip.Tag = Nothing
                chip.Text = String.Empty
                chip.Enabled = False
                _tip.SetToolTip(chip, String.Empty)
            End If
        Next

        _lstCandidates.BeginUpdate()
        _lstCandidates.Items.Clear()
        For Each suggestion As Suggestion In found
            _lstCandidates.Items.Add(Describe(suggestion))
        Next
        If _lstCandidates.Items.Count = 0 Then _lstCandidates.Items.Add("—")
        _lstCandidates.EndUpdate()

        UpdateStats()
    End Sub

    Private Shared Function ColorForKind(kind As SuggestionKind) As Color
        If kind = SuggestionKind.NextWord Then Return UiHelpers.NextWordColor
        If kind = SuggestionKind.Correction Then Return UiHelpers.CorrectionColor
        Return UiHelpers.CompletionColor
    End Function

    Private Shared Function KindName(kind As SuggestionKind) As String
        Select Case kind
            Case SuggestionKind.NextWord
                Return "کلمهٔ بعدی"
            Case SuggestionKind.Correction
                Return "اصلاح"
            Case Else
                Return "تکمیل"
        End Select
    End Function

    Private Shared Function Describe(suggestion As Suggestion) As String
        Return suggestion.Text & "   ·   " & KindName(suggestion.Kind) & "   ·   " & suggestion.Score.ToString("0.00", CultureInfo.InvariantCulture)
    End Function

    ' ------------------------------------------------------------------
    '  ویرایش متن (تایپ، فاصله، پاک‌کردن، اعمال پیشنهاد)
    ' ------------------------------------------------------------------

    ''' <summary>جایگزینی یک بازه از متن و قرار دادن نشانگر بعد از متن جدید.</summary>
    Private Sub ReplaceRange(start As Integer, length As Integer, replacement As String, focusInput As Boolean)
        If _input Is Nothing Then Return
        Dim text As String = _input.Text
        If start < 0 Then start = 0
        If start > text.Length Then start = text.Length
        If length < 0 Then length = 0
        If start + length > text.Length Then length = text.Length - start
        Dim updated As String = text.Substring(0, start) & replacement & text.Substring(start + length)
        _internal = True
        _input.Text = updated
        _input.SelectionStart = start + replacement.Length
        _input.SelectionLength = 0
        _internal = False
        If focusInput Then _input.Focus()
        _input.ScrollToCaret()
    End Sub

    ''' <summary>درج متن در محل نشانگر.</summary>
    Private Sub InsertText(value As String)
        If String.IsNullOrEmpty(value) Then Return
        ReplaceRange(_input.SelectionStart, _input.SelectionLength, value, True)
    End Sub

    ''' <summary>حذف کاراکتر قبل از نشانگر (دکمهٔ ⌫).</summary>
    Private Sub DeleteBack()
        Dim text As String = _input.Text
        Dim start As Integer = _input.SelectionStart
        Dim length As Integer = _input.SelectionLength
        If start > text.Length Then start = text.Length
        If start + length > text.Length Then length = text.Length - start
        If length = 0 Then
            If start = 0 Then Return
            start -= 1
            length = 1
        End If
        ReplaceRange(start, length, String.Empty, True)
    End Sub

    ''' <summary>فاصله: کلمهٔ قبل را یاد می‌گیرد و یک فاصله درج می‌کند.</summary>
    Private Sub CommitSpace()
        Dim before As String = TextBeforeCaret()
        Dim word As String = TextTools.LastWord(before)
        Dim rest As String = before.Substring(0, before.Length - word.Length)
        Dim previousWord As String = TextTools.LastWord(rest)
        InsertText(" ")
        If word.Length > 0 Then
            _engine.LearnWord(word)
            If previousWord.Length > 0 Then _engine.LearnBigram(previousWord, word)
        End If
    End Sub

    ''' <summary>انتخاب یک پیشنهاد: کلمهٔ نیمه‌کامل با پیشنهاد جایگزین می‌شود.</summary>
    Private Sub ApplySuggestion(suggestion As Suggestion)
        If suggestion Is Nothing Then Return

        If _input.SelectionLength > 0 Then
            Dim replacement As String = suggestion.Text & " "
            If NeedsCapital(suggestion) Then replacement = TextTools.CapitalizeWord(suggestion.Text) & " "
            ReplaceRange(_input.SelectionStart, _input.SelectionLength, replacement, True)
            LearnApplied(suggestion.Text, String.Empty)
            UpdateSuggestions()
            Return
        End If

        Dim before As String = TextBeforeCaret()
        Dim prefix As String = TextTools.LastWord(before)
        Dim rest As String = before.Substring(0, before.Length - prefix.Length)
        Dim previousWord As String = TextTools.LastWord(rest)
        Dim word As String = suggestion.Text
        If NeedsCapital(suggestion) Then word = TextTools.CapitalizeWord(word)
        Dim insertion As String = word & " "
        Dim start As Integer = _input.SelectionStart - prefix.Length
        If start < 0 Then start = 0
        ReplaceRange(start, prefix.Length, insertion, True)
        LearnApplied(word, previousWord)
        UpdateSuggestions()
    End Sub

    Private Sub LearnApplied(word As String, previousWord As String)
        If word Is Nothing OrElse word.Length = 0 Then Return
        _engine.LearnWord(word)
        If previousWord IsNot Nothing AndAlso previousWord.Length > 0 Then
            _engine.LearnBigram(previousWord, word)
        End If
    End Sub

    ''' <summary>آیا اولین حرف باید بزرگ نوشته شود؟ (ابتدای جمله در انگلیسی)</summary>
    Private Function NeedsCapital(suggestion As Suggestion) As Boolean
        If Lang.IsPersian(_engine.Language) Then Return False
        If suggestion.Kind = SuggestionKind.Correction Then Return False
        Dim before As String = TextBeforeCaret()
        Dim word As String = TextTools.LastWord(before)
        Dim rest As String = before.Substring(0, before.Length - word.Length)
        Dim trimmed As String = rest.TrimEnd()
        If trimmed.Length = 0 Then Return True
        Dim last As Char = trimmed(trimmed.Length - 1)
        Return last = "."c OrElse last = "!"c OrElse last = "?"c
    End Function

    ' ------------------------------------------------------------------
    '  زبان و آمار
    ' ------------------------------------------------------------------

    Private Sub ApplyLanguage(language As String, updateEngine As Boolean)
        _updatingLanguage = True
        If updateEngine Then _engine.Language = language
        Dim persian As Boolean = Lang.IsPersian(language)

        _lblAppName.Text = If(persian, "پیام‌رسان", "Messages")
        _lblAppSub.Text = If(persian, "شبیه‌سازی نوار پیشنهاد کلمه", "Word suggestion bar simulator")
        _btnLanguage.Text = If(persian, "FA | EN", "EN | FA")
        _rbPersian.Checked = persian
        _rbEnglish.Checked = Not persian

        If persian Then
            _input.RightToLeft = RightToLeft.Yes
            _input.Font = UiHelpers.PersianFont(14.0F, FontStyle.Regular)
        Else
            _input.RightToLeft = RightToLeft.No
            _input.Font = UiHelpers.LatinFont(14.0F, FontStyle.Regular)
        End If

        For Each chip As Button In _chips
            If persian Then
                chip.Font = UiHelpers.PersianFont(11.0F, FontStyle.Regular)
                chip.RightToLeft = RightToLeft.Yes
            Else
                chip.Font = UiHelpers.LatinFont(11.0F, FontStyle.Regular)
                chip.RightToLeft = RightToLeft.No
            End If
        Next

        BuildKeyboard()
        _updatingLanguage = False
        UpdateSuggestions()
    End Sub

    Private Sub UpdateStats()
        If _lblStats Is Nothing Then Return
        Dim builder As New StringBuilder()
        builder.Append("زبان فعال: ").Append(Lang.DisplayName(_engine.Language))
        builder.Append(Environment.NewLine)
        builder.Append("واژگان فرهنگ: ").Append(_engine.VocabularySize.ToString("N0", CultureInfo.InvariantCulture)).Append(" کلمه")
        builder.Append(Environment.NewLine)
        builder.Append("کلمات یادگرفته: ").Append(_engine.LearnedWordCount.ToString("N0", CultureInfo.InvariantCulture)).Append(" کلمه")
        builder.Append(Environment.NewLine)
        builder.Append("زمینه‌های دوکلمه‌ای: ").Append(_engine.BigramContextCount.ToString("N0", CultureInfo.InvariantCulture))
        _lblStats.Text = builder.ToString()
    End Sub

    ' ------------------------------------------------------------------
    '  رویدادهای کنترل‌ها
    ' ------------------------------------------------------------------

    Private Sub InputTextChanged(sender As Object, e As EventArgs)
        If _internal Then Return
        UpdateSuggestions()
    End Sub

    Private Sub InputSelectionChanged(sender As Object, e As EventArgs)
        If _internal Then Return
        UpdateSuggestions()
    End Sub

    Private Sub ChipClicked(sender As Object, e As EventArgs)
        Dim chip As Button = TryCast(sender, Button)
        If chip Is Nothing Then Return
        Dim suggestion As Suggestion = TryCast(chip.Tag, Suggestion)
        If suggestion Is Nothing Then Return
        ApplySuggestion(suggestion)
    End Sub

    Private Sub CandidateDoubleClicked(sender As Object, e As EventArgs)
        Dim index As Integer = _lstCandidates.SelectedIndex
        If index < 0 OrElse index >= _lastCandidates.Count Then Return
        ApplySuggestion(_lastCandidates(index))
    End Sub

    Private Sub LanguageButtonClicked(sender As Object, e As EventArgs)
        ToggleLanguage()
    End Sub

    Private Sub ToggleLanguage()
        If Lang.IsPersian(_engine.Language) Then
            ApplyLanguage(Lang.English, True)
        Else
            ApplyLanguage(Lang.Persian, True)
        End If
    End Sub

    Private Sub EnglishCheckedChanged(sender As Object, e As EventArgs)
        If _updatingLanguage Then Return
        If _rbEnglish.Checked Then ApplyLanguage(Lang.English, True)
    End Sub

    Private Sub PersianCheckedChanged(sender As Object, e As EventArgs)
        If _updatingLanguage Then Return
        If _rbPersian.Checked Then ApplyLanguage(Lang.Persian, True)
    End Sub

    Private Sub LearnCheckedChanged(sender As Object, e As EventArgs)
        _engine.LearnsFromTyping = _chkLearn.Checked
    End Sub

    Private Sub FuzzyCheckedChanged(sender As Object, e As EventArgs)
        _engine.UseFuzzyCorrection = _chkFuzzy.Checked
        UpdateSuggestions()
    End Sub

    Private Sub ResetClicked(sender As Object, e As EventArgs)
        Dim answer As DialogResult = MessageBox.Show(Me, _
            "همهٔ کلماتی که برنامه از تایپ شما یاد گرفته است پاک شود؟" & Environment.NewLine & _
            "This clears the learned personal dictionary.", _
            "پاک کردن حافظهٔ یادگیری", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If answer <> DialogResult.Yes Then Return
        _engine.ResetLearning()
        UpdateSuggestions()
    End Sub

    Private Sub ImportClicked(sender As Object, e As EventArgs)
        Using dialog As New OpenFileDialog()
            dialog.Title = "انتخاب فایل متنی برای یادگیری"
            dialog.Filter = "فایل متنی (*.txt)|*.txt|همهٔ فایل‌ها (*.*)|*.*"
            dialog.CheckFileExists = True
            If dialog.ShowDialog(Me) <> DialogResult.OK Then Return
            Try
                Dim text As String = File.ReadAllText(dialog.FileName, Encoding.UTF8)
                Dim count As Integer = _engine.LearnFromText(text)
                UpdateSuggestions()
                MessageBox.Show(Me, "تعداد " & count.ToString("N0", CultureInfo.InvariantCulture) & " کلمه از فایل خوانده و یاد گرفته شد.", _
                    "یادگیری از فایل", MessageBoxButtons.OK, MessageBoxIcon.Information)
            Catch ex As Exception
                MessageBox.Show(Me, "فایل خوانده نشد: " & ex.Message, "خطا", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            End Try
        End Using
    End Sub

    Private Sub DemoClicked(sender As Object, e As EventArgs)
        If _demoTimer Is Nothing Then Return
        If _demoTimer.Enabled Then
            StopDemo()
            Return
        End If
        If Lang.IsPersian(_engine.Language) Then
            _demoText = "سلام حالت چطوره ممنون خوبم"
        Else
            _demoText = "hello how are you thanks i am fine"
        End If
        _demoIndex = 0
        _internal = True
        _input.Clear()
        _internal = False
        _input.Focus()
        _btnDemo.Text = "توقف نمایش"
        _demoTimer.Enabled = True
        UpdateSuggestions()
    End Sub

    Private Sub StopDemo()
        If _demoTimer IsNot Nothing Then _demoTimer.Enabled = False
        If _btnDemo IsNot Nothing Then _btnDemo.Text = "پخش نمایش خودکار"
    End Sub

    Private Sub DemoTimerTick(sender As Object, e As EventArgs)
        If _demoIndex >= _demoText.Length Then
            StopDemo()
            Return
        End If
        Dim ch As String = _demoText.Substring(_demoIndex, 1)
        _demoIndex += 1
        If ch = " " Then
            CommitSpace()
        Else
            InsertText(ch)
        End If
        UpdateSuggestions()
    End Sub

    Private Sub SaveTimerTick(sender As Object, e As EventArgs)
        If _store.IsDirty Then _store.Save()
    End Sub

    Private Sub PhoneResized(sender As Object, e As EventArgs)
        UiHelpers.ApplyRoundedRegion(_phone, 26)
    End Sub

    Private Sub SideResized(sender As Object, e As EventArgs)
        UiHelpers.ApplyRoundedRegion(_side, 20)
    End Sub

    Private Sub FormShown(sender As Object, e As EventArgs)
        _input.Focus()
        UpdateSuggestions()
    End Sub

    Private Sub MainFormClosing(sender As Object, e As FormClosingEventArgs)
        Try
            StopDemo()
            If _saveTimer IsNot Nothing Then _saveTimer.Enabled = False
            _engine.SaveProfile()
        Catch ex As Exception
            ' بستن برنامه هرگز نباید خطا بدهد.
        End Try
    End Sub

End Class

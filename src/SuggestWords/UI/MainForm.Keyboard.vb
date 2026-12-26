Option Strict On
Option Explicit On

Imports System
Imports System.Collections.Generic
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>نوع کلید صفحه‌کلید روی صفحه.</summary>
Friend Enum KeyKind
    Letter = 0
    Space = 1
    Backspace = 2
    Enter = 3
    HalfSpace = 4
    Language = 5
    Punctuation = 6
End Enum

''' <summary>توصیف یک کلید صفحه‌کلید.</summary>
Friend Class KeyDef
    Public Kind As KeyKind = KeyKind.Letter
    Public Display As String = String.Empty

    Public Shared Function Letter(text As String) As KeyDef
        Dim def As New KeyDef()
        def.Kind = KeyKind.Letter
        def.Display = text
        Return def
    End Function

    Public Shared Function Special(kind As KeyKind, caption As String) As KeyDef
        Dim def As New KeyDef()
        def.Kind = kind
        def.Display = caption
        Return def
    End Function
End Class

''' <summary>صفحه‌کلید روی صفحه برای چیدمان انگلیسی (QWERTY) و فارسی.</summary>
Partial Public Class MainForm

    Private Shared ReadOnly EnglishLetterRows As String() = New String() { _
        "q w e r t y u i o p", _
        "a s d f g h j k l", _
        "z x c v b n m"}

    Private Shared ReadOnly PersianLetterRows As String() = New String() { _
        "ض ص ث ق ف غ ع ه خ ح ج چ", _
        "ش س ی ب ل ا ت ن م ک گ", _
        "ظ ط ز ر ذ د پ و ژ"}

    ''' <summary>ساخت دوبارهٔ صفحه‌کلید برای زبان فعال.</summary>
    Private Sub BuildKeyboard()
        If _keyboard Is Nothing Then Return
        If _engine Is Nothing Then Return
        _keyboard.SuspendLayout()

        Dim reusable As New List(Of Control)()
        For Each control As Control In _keyboard.Controls
            reusable.Add(control)
        Next
        _keyboard.Controls.Clear()
        For Each control As Control In reusable
            control.Dispose()
        Next

        Dim persian As Boolean = Lang.IsPersian(_engine.Language)
        Dim rows As String() = EnglishLetterRows
        If persian Then rows = PersianLetterRows

        For index As Integer = 0 To rows.Length - 1
            Dim isLastLetterRow As Boolean = (index = rows.Length - 1)
            AddKeyRow(rows(index), persian, isLastLetterRow, index)
        Next

        AddBottomRow(persian)
        _keyboard.ResumeLayout(True)
    End Sub

    Private Sub AddKeyRow(spec As String, persian As Boolean, includeBackspace As Boolean, rowIndex As Integer)
        Dim letters As String() = spec.Split(New Char() {" "c}, StringSplitOptions.RemoveEmptyEntries)
        If letters.Length = 0 Then Return

        Dim row As New TableLayoutPanel()
        row.Dock = DockStyle.Fill
        row.Margin = New Padding(0)
        row.BackColor = UiHelpers.PhoneColor
        row.RowCount = 1
        row.ColumnCount = letters.Length
        If includeBackspace Then row.ColumnCount = letters.Length + 1

        Dim keyWeight As Single = 1.0F
        Dim backspaceWeight As Single = 1.3F
        Dim totalWeight As Single = CSng(letters.Length) * keyWeight
        If includeBackspace Then totalWeight += backspaceWeight

        row.ColumnStyles.Clear()
        row.RowStyles.Clear()
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        For Each unused As String In letters
            row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, keyWeight / totalWeight * 100.0F))
        Next
        If includeBackspace Then
            row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, backspaceWeight / totalWeight * 100.0F))
        End If

        For index As Integer = 0 To letters.Length - 1
            row.Controls.Add(CreateKey(KeyDef.Letter(letters(index)), persian), index, 0)
        Next
        If includeBackspace Then
            row.Controls.Add(CreateKey(KeyDef.Special(KeyKind.Backspace, "⌫"), persian), letters.Length, 0)
        End If

        _keyboard.Controls.Add(row, 0, rowIndex)
    End Sub

    Private Sub AddBottomRow(persian As Boolean)
        Dim row As New TableLayoutPanel()
        row.Dock = DockStyle.Fill
        row.Margin = New Padding(0)
        row.BackColor = UiHelpers.PhoneColor
        row.RowCount = 1
        row.RowStyles.Clear()
        row.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        row.ColumnStyles.Clear()

        Dim definitions As New List(Of KeyDef)()
        Dim languageCaption As String = "EN | FA"
        Dim spaceCaption As String = "space"
        If persian Then
            languageCaption = "FA | EN"
            spaceCaption = "فاصله"
        End If

        definitions.Add(KeyDef.Special(KeyKind.Language, languageCaption))
        definitions.Add(KeyDef.Special(KeyKind.Space, spaceCaption))
        If persian Then
            definitions.Add(KeyDef.Special(KeyKind.HalfSpace, "نیم‌فاصله"))
        Else
            definitions.Add(KeyDef.Special(KeyKind.Punctuation, "."))
        End If
        definitions.Add(KeyDef.Special(KeyKind.Enter, "⏎"))

        Dim weights As Single() = New Single() {1.6F, 3.9F, 1.5F, 1.0F}
        If persian Then weights = New Single() {1.6F, 3.1F, 1.9F, 1.0F}

        Dim total As Single = 0.0F
        For Each weight As Single In weights
            total += weight
        Next

        row.ColumnCount = definitions.Count
        For index As Integer = 0 To definitions.Count - 1
            row.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, weights(index) / total * 100.0F))
            row.Controls.Add(CreateKey(definitions(index), persian), index, 0)
        Next

        _keyboard.Controls.Add(row, 0, 3)
    End Sub

    Private Function CreateKey(def As KeyDef, persian As Boolean) As Button
        Dim key As New Button()
        key.Tag = def
        key.Text = def.Display
        key.Dock = DockStyle.Fill
        key.Margin = New Padding(2)
        key.FlatStyle = FlatStyle.Flat
        key.FlatAppearance.BorderSize = 1
        key.FlatAppearance.BorderColor = UiHelpers.KeyBorderColor
        key.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85)
        key.FlatAppearance.MouseDownBackColor = Color.FromArgb(67, 56, 202)
        key.BackColor = UiHelpers.KeyColor
        key.ForeColor = UiHelpers.TextColor
        key.TabStop = False
        key.Cursor = Cursors.Hand
        key.UseVisualStyleBackColor = False

        If def.Kind = KeyKind.Letter AndAlso persian Then
            key.Font = UiHelpers.PersianFont(13.0F, FontStyle.Regular)
        ElseIf def.Kind = KeyKind.Letter Then
            key.Font = UiHelpers.LatinFont(12.0F, FontStyle.Regular)
        Else
            key.Font = UiHelpers.PersianFont(8.5F, FontStyle.Regular)
        End If

        AddHandler key.Click, AddressOf KeyClicked
        Return key
    End Function

    Private Sub KeyClicked(sender As Object, e As EventArgs)
        Dim key As Button = TryCast(sender, Button)
        If key Is Nothing Then Return
        Dim def As KeyDef = TryCast(key.Tag, KeyDef)
        If def Is Nothing Then Return
        HandleKey(def)
    End Sub

    Private Sub HandleKey(def As KeyDef)
        If def Is Nothing Then Return
        If _demoTimer IsNot Nothing AndAlso _demoTimer.Enabled Then StopDemo()

        Select Case def.Kind
            Case KeyKind.Letter, KeyKind.Punctuation
                InsertText(def.Display)
            Case KeyKind.Space
                CommitSpace()
            Case KeyKind.Backspace
                DeleteBack()
            Case KeyKind.Enter
                InsertText(Environment.NewLine)
            Case KeyKind.HalfSpace
                InsertText(TextTools.ZwnjText)
            Case KeyKind.Language
                ToggleLanguage()
                Return
        End Select

        UpdateSuggestions()
    End Sub

End Class

Option Strict On
Option Explicit On

Imports System
Imports System.Drawing
Imports System.Windows.Forms

''' <summary>
''' ساخت کنترل‌های پنجرهٔ اصلی با کد (بدون فایل Designer و بدون فایل .resx).
''' Building the UI in code keeps the sample self-contained and easy to read.
''' </summary>
Partial Public Class MainForm

    Private Sub InitializeUi()
        SuspendLayout()

        Me.Text = "شبیه‌ساز پیشنهاد کلمه | Word Suggestion Simulator"
        Me.BackColor = UiHelpers.BackColorDark
        Me.ForeColor = UiHelpers.TextColor
        Me.Font = UiHelpers.PersianFont(9.0F, FontStyle.Regular)
        Me.StartPosition = FormStartPosition.CenterScreen
        Me.ClientSize = New Size(1100, 800)
        Me.AutoScaleMode = AutoScaleMode.Dpi
        Me.AutoScaleDimensions = New SizeF(96.0F, 96.0F)
        Me.MinimumSize = Me.Size
        AddHandler Me.FormClosing, AddressOf MainFormClosing
        AddHandler Me.Shown, AddressOf FormShown

        BuildPhone()
        BuildSidebar()
        BuildTimers()

        ResumeLayout(True)
    End Sub

    ' ------------------------------------------------------------------
    '  گوشی شبیه‌سازی‌شده: سرصفحه، کادر متن، نوار پیشنهاد، صفحه‌کلید
    ' ------------------------------------------------------------------

    Private Sub BuildPhone()
        _phone = New Panel()
        _phone.Location = New Point(24, 24)
        _phone.Size = New Size(432, 744)
        _phone.BackColor = UiHelpers.PhoneColor
        _phone.Anchor = AnchorStyles.Top Or AnchorStyles.Left
        AddHandler _phone.Resize, AddressOf PhoneResized
        Me.Controls.Add(_phone)
        UiHelpers.ApplyRoundedRegion(_phone, 26)

        _header = New Panel()
        _header.Dock = DockStyle.Top
        _header.Height = 86
        _header.BackColor = UiHelpers.AccentColor
        _phone.Controls.Add(_header)

        _lblAppName = New Label()
        _lblAppName.AutoSize = False
        _lblAppName.Location = New Point(16, 14)
        _lblAppName.Size = New Size(300, 28)
        _lblAppName.BackColor = Color.Transparent
        _lblAppName.ForeColor = Color.White
        _lblAppName.Font = UiHelpers.PersianFont(13.5F, FontStyle.Bold)
        _lblAppName.Text = "پیام‌رسان"
        _header.Controls.Add(_lblAppName)

        _lblAppSub = New Label()
        _lblAppSub.AutoSize = False
        _lblAppSub.Location = New Point(16, 44)
        _lblAppSub.Size = New Size(300, 20)
        _lblAppSub.BackColor = Color.Transparent
        _lblAppSub.ForeColor = Color.FromArgb(224, 231, 255)
        _lblAppSub.Font = UiHelpers.PersianFont(8.5F, FontStyle.Regular)
        _lblAppSub.Text = "شبیه‌سازی نوار پیشنهاد کلمه"
        _header.Controls.Add(_lblAppSub)

        _btnLanguage = New Button()
        _btnLanguage.Location = New Point(330, 25)
        _btnLanguage.Size = New Size(86, 36)
        _btnLanguage.Text = "EN | FA"
        _btnLanguage.FlatStyle = FlatStyle.Flat
        _btnLanguage.FlatAppearance.BorderSize = 1
        _btnLanguage.FlatAppearance.BorderColor = Color.FromArgb(165, 180, 252)
        _btnLanguage.FlatAppearance.MouseOverBackColor = Color.FromArgb(79, 70, 229)
        _btnLanguage.BackColor = Color.FromArgb(67, 56, 202)
        _btnLanguage.ForeColor = Color.White
        _btnLanguage.Font = UiHelpers.LatinFont(9.5F, FontStyle.Bold)
        _btnLanguage.Cursor = Cursors.Hand
        _btnLanguage.TabStop = False
        _btnLanguage.UseVisualStyleBackColor = False
        AddHandler _btnLanguage.Click, AddressOf LanguageButtonClicked
        _header.Controls.Add(_btnLanguage)

        _inputCard = New Panel()
        _inputCard.Location = New Point(16, 98)
        _inputCard.Size = New Size(400, 196)
        _inputCard.BackColor = Color.White
        _inputCard.Padding = New Padding(12, 10, 12, 10)
        _phone.Controls.Add(_inputCard)
        UiHelpers.ApplyRoundedRegion(_inputCard, 18)

        _input = New RichTextBox()
        _input.Dock = DockStyle.Fill
        _input.BorderStyle = BorderStyle.None
        _input.BackColor = Color.White
        _input.ForeColor = Color.FromArgb(15, 23, 42)
        _input.Font = UiHelpers.LatinFont(14.0F, FontStyle.Regular)
        _input.ScrollBars = RichTextBoxScrollBars.Vertical
        _input.DetectUrls = False
        _input.AcceptsTab = False
        _input.HideSelection = False
        _input.Text = String.Empty
        AddHandler _input.TextChanged, AddressOf InputTextChanged
        AddHandler _input.SelectionChanged, AddressOf InputSelectionChanged
        _inputCard.Controls.Add(_input)

        _strip = New TableLayoutPanel()
        _strip.Location = New Point(16, 302)
        _strip.Size = New Size(400, 50)
        _strip.BackColor = UiHelpers.PhoneColor
        _strip.ColumnCount = 3
        _strip.RowCount = 1
        _strip.ColumnStyles.Clear()
        For i As Integer = 0 To 2
            _strip.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 33.3333F))
        Next
        _strip.RowStyles.Clear()
        _strip.RowStyles.Add(New RowStyle(SizeType.Percent, 100.0F))
        For i As Integer = 0 To 2
            Dim chip As New Button()
            chip.Dock = DockStyle.Fill
            chip.Margin = New Padding(3)
            chip.FlatStyle = FlatStyle.Flat
            chip.FlatAppearance.BorderSize = 1
            chip.FlatAppearance.BorderColor = UiHelpers.KeyBorderColor
            chip.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85)
            chip.FlatAppearance.MouseDownBackColor = Color.FromArgb(67, 56, 202)
            chip.BackColor = UiHelpers.ChipColor
            chip.ForeColor = UiHelpers.CompletionColor
            chip.Font = UiHelpers.LatinFont(11.0F, FontStyle.Regular)
            chip.AutoEllipsis = True
            chip.Cursor = Cursors.Hand
            chip.TabStop = False
            chip.Enabled = False
            chip.UseVisualStyleBackColor = False
            AddHandler chip.Click, AddressOf ChipClicked
            _strip.Controls.Add(chip, i, 0)
            _chips.Add(chip)
        Next
        _phone.Controls.Add(_strip)

        _keyboard = New TableLayoutPanel()
        _keyboard.Location = New Point(12, 358)
        _keyboard.Size = New Size(408, 372)
        _keyboard.BackColor = UiHelpers.PhoneColor
        _keyboard.ColumnCount = 1
        _keyboard.RowCount = 4
        _keyboard.ColumnStyles.Clear()
        _keyboard.ColumnStyles.Add(New ColumnStyle(SizeType.Percent, 100.0F))
        _keyboard.RowStyles.Clear()
        For i As Integer = 0 To 3
            _keyboard.RowStyles.Add(New RowStyle(SizeType.Percent, 25.0F))
        Next
        _phone.Controls.Add(_keyboard)
        BuildKeyboard()
    End Sub

    ' ------------------------------------------------------------------
    '  پنل کنار: تنظیمات، آمار و فهرست پیشنهادها
    ' ------------------------------------------------------------------

    Private Sub BuildSidebar()
        _side = New Panel()
        _side.Location = New Point(484, 24)
        _side.Size = New Size(588, 744)
        _side.BackColor = UiHelpers.PanelColor
        _side.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left Or AnchorStyles.Right
        AddHandler _side.Resize, AddressOf SideResized
        Me.Controls.Add(_side)
        UiHelpers.ApplyRoundedRegion(_side, 20)

        _lblTitle = CreateLabel("شبیه‌ساز پیشنهاد کلمه", New Point(14, 12), New Size(560, 32), _
                                UiHelpers.PersianFont(15.0F, FontStyle.Bold), UiHelpers.TextColor)
        _lblTitle.TextAlign = ContentAlignment.MiddleRight
        _side.Controls.Add(_lblTitle)

        _lblSubtitle = CreateLabel("Word suggestion simulator · VB.NET / WinForms", New Point(14, 46), New Size(560, 20), _
                                   UiHelpers.LatinFont(9.0F, FontStyle.Regular), UiHelpers.MutedTextColor)
        _lblSubtitle.TextAlign = ContentAlignment.MiddleRight
        _side.Controls.Add(_lblSubtitle)

        _grpLang = New GroupBox()
        _grpLang.Location = New Point(14, 74)
        _grpLang.Size = New Size(560, 60)
        _grpLang.Text = "زبان ورودی / Input language"
        _grpLang.ForeColor = UiHelpers.MutedTextColor
        _grpLang.BackColor = UiHelpers.PanelColor
        _grpLang.Font = UiHelpers.PersianFont(9.0F, FontStyle.Regular)
        _side.Controls.Add(_grpLang)

        _rbEnglish = New RadioButton()
        _rbEnglish.Location = New Point(16, 26)
        _rbEnglish.Size = New Size(150, 22)
        _rbEnglish.Text = "English"
        _rbEnglish.Font = UiHelpers.LatinFont(9.5F, FontStyle.Regular)
        _rbEnglish.ForeColor = UiHelpers.TextColor
        _rbEnglish.BackColor = UiHelpers.PanelColor
        _rbEnglish.TabStop = False
        AddHandler _rbEnglish.CheckedChanged, AddressOf EnglishCheckedChanged
        _grpLang.Controls.Add(_rbEnglish)

        _rbPersian = New RadioButton()
        _rbPersian.Location = New Point(190, 26)
        _rbPersian.Size = New Size(150, 22)
        _rbPersian.Text = "فارسی"
        _rbPersian.Font = UiHelpers.PersianFont(9.5F, FontStyle.Regular)
        _rbPersian.ForeColor = UiHelpers.TextColor
        _rbPersian.BackColor = UiHelpers.PanelColor
        _rbPersian.TabStop = False
        AddHandler _rbPersian.CheckedChanged, AddressOf PersianCheckedChanged
        _grpLang.Controls.Add(_rbPersian)

        _chkLearn = New CheckBox()
        _chkLearn.Location = New Point(14, 142)
        _chkLearn.Size = New Size(560, 22)
        _chkLearn.Text = "یادگیری از تایپ کاربر (کلمات و ترکیب‌ها)"
        _chkLearn.ForeColor = UiHelpers.TextColor
        _chkLearn.BackColor = UiHelpers.PanelColor
        _chkLearn.Font = UiHelpers.PersianFont(9.0F, FontStyle.Regular)
        _chkLearn.TabStop = False
        AddHandler _chkLearn.CheckedChanged, AddressOf LearnCheckedChanged
        _side.Controls.Add(_chkLearn)

        _chkFuzzy = New CheckBox()
        _chkFuzzy.Location = New Point(14, 168)
        _chkFuzzy.Size = New Size(560, 22)
        _chkFuzzy.Text = "پیشنهاد اصلاح غلط املایی (فاصلهٔ ویرایشی)"
        _chkFuzzy.ForeColor = UiHelpers.TextColor
        _chkFuzzy.BackColor = UiHelpers.PanelColor
        _chkFuzzy.Font = UiHelpers.PersianFont(9.0F, FontStyle.Regular)
        _chkFuzzy.TabStop = False
        AddHandler _chkFuzzy.CheckedChanged, AddressOf FuzzyCheckedChanged
        _side.Controls.Add(_chkFuzzy)

        _btnReset = CreateButton("پاک کردن حافظهٔ یادگیری", New Point(14, 200), New Size(196, 34))
        AddHandler _btnReset.Click, AddressOf ResetClicked
        _side.Controls.Add(_btnReset)

        _btnImport = CreateButton("آموزش از فایل متنی…", New Point(218, 200), New Size(180, 34))
        AddHandler _btnImport.Click, AddressOf ImportClicked
        _side.Controls.Add(_btnImport)

        _btnDemo = CreateButton("پخش نمایش خودکار", New Point(406, 200), New Size(168, 34))
        AddHandler _btnDemo.Click, AddressOf DemoClicked
        _side.Controls.Add(_btnDemo)

        _lblStats = CreateLabel(String.Empty, New Point(14, 244), New Size(560, 76), _
                                UiHelpers.PersianFont(9.5F, FontStyle.Regular), UiHelpers.TextColor)
        _side.Controls.Add(_lblStats)

        _lblCandidatesTitle = CreateLabel("پیشنهادهای محاسبه‌شده (مرتب بر اساس امتیاز) · برای انتخاب دوبار کلیک کنید", _
                                          New Point(14, 326), New Size(560, 20), _
                                          UiHelpers.PersianFont(8.5F, FontStyle.Regular), UiHelpers.MutedTextColor)
        _lblCandidatesTitle.TextAlign = ContentAlignment.MiddleRight
        _side.Controls.Add(_lblCandidatesTitle)

        _lstCandidates = New ListBox()
        _lstCandidates.Location = New Point(14, 350)
        _lstCandidates.Size = New Size(560, 210)
        _lstCandidates.BackColor = Color.FromArgb(15, 23, 42)
        _lstCandidates.ForeColor = UiHelpers.TextColor
        _lstCandidates.BorderStyle = BorderStyle.FixedSingle
        _lstCandidates.Font = UiHelpers.PersianFont(9.5F, FontStyle.Regular)
        _lstCandidates.IntegralHeight = False
        _lstCandidates.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        AddHandler _lstCandidates.DoubleClick, AddressOf CandidateDoubleClicked
        _side.Controls.Add(_lstCandidates)

        Dim help As String = "راهنمای سریع:" & Environment.NewLine &
            "• با صفحه‌کلید روی صفحه یا صفحه‌کلید واقعی تایپ کنید." & Environment.NewLine &
            "• نوار بالای صفحه‌کلید سه پیشنهاد می‌دهد؛ روی هر کدام بزنید تا جایگزین شود." & Environment.NewLine &
            "• فیروزه‌ای = کلمهٔ بعدی، سفید = تکمیل کلمه، کهربایی = اصلاح املایی." & Environment.NewLine &
            "• دکمهٔ EN/FA زبان را عوض می‌کند؛ چیدمان صفحه‌کلید هم عوض می‌شود." & Environment.NewLine &
            "• آخرین کلمه بعد از فاصله یا انتخاب پیشنهاد، در حافظهٔ یادگیری ذخیره می‌شود."
        _lblHelp = CreateLabel(help, New Point(14, 574), New Size(560, 140), _
                               UiHelpers.PersianFont(8.5F, FontStyle.Regular), Color.FromArgb(203, 213, 225))
        _lblHelp.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        _side.Controls.Add(_lblHelp)

        _lblPath = CreateLabel("پروفایل: " & _engine.ProfilePath, New Point(14, 720), New Size(560, 18), _
                               UiHelpers.PersianFont(7.5F, FontStyle.Regular), Color.FromArgb(100, 116, 139))
        _lblPath.Anchor = AnchorStyles.Top Or AnchorStyles.Left Or AnchorStyles.Right
        _lblPath.AutoEllipsis = True
        _lblPath.TextAlign = ContentAlignment.MiddleRight
        _side.Controls.Add(_lblPath)

        ' مقدار اولیهٔ گزینه‌ها (بعد از ساخت همهٔ کنترل‌ها تا رویدادها بی‌خطر باشند)
        _chkLearn.Checked = True
        _chkFuzzy.Checked = True
        _rbEnglish.Checked = True
    End Sub

    Private Function CreateLabel(text As String, location As Point, size As Size, font As Font, color As Color) As Label
        Dim label As New Label()
        label.AutoSize = False
        label.Location = location
        label.Size = size
        label.Font = font
        label.ForeColor = color
        label.BackColor = Color.Transparent
        label.Text = text
        Return label
    End Function

    Private Function CreateButton(text As String, location As Point, size As Size) As Button
        Dim button As New Button()
        button.Text = text
        button.Location = location
        button.Size = size
        button.FlatStyle = FlatStyle.Flat
        button.FlatAppearance.BorderSize = 1
        button.FlatAppearance.BorderColor = UiHelpers.KeyBorderColor
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(51, 65, 85)
        button.BackColor = UiHelpers.KeyColor
        button.ForeColor = UiHelpers.TextColor
        button.Font = UiHelpers.PersianFont(9.0F, FontStyle.Regular)
        button.Cursor = Cursors.Hand
        button.TabStop = False
        button.UseVisualStyleBackColor = False
        Return button
    End Function

    Private Sub BuildTimers()
        _saveTimer = New Timer()
        _saveTimer.Interval = 15000
        AddHandler _saveTimer.Tick, AddressOf SaveTimerTick
        _saveTimer.Enabled = True

        _demoTimer = New Timer()
        _demoTimer.Interval = 120
        AddHandler _demoTimer.Tick, AddressOf DemoTimerTick
    End Sub

End Class

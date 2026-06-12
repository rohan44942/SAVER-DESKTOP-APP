using MorningSavers.Models;
using MorningSavers.Services;
using MorningSavers.Utilities;

namespace MorningSavers.Forms;

public sealed class MainForm : Form
{
    private readonly DataService _data;
    private readonly System.Windows.Forms.Timer _dayTimer = new();
    private readonly System.Windows.Forms.Timer _reminderTimer = new();
    private readonly System.Windows.Forms.Timer _journalAutosaveTimer = new();
    private readonly NavigationSidebar _sidebar = new();
    private readonly Panel _content = new();
    private readonly Dictionary<string, string> _habitDescriptions = new()
    {
        ["Silence"] = "Meditation and breathing",
        ["Affirmations"] = "Identity, confidence, and belief",
        ["Visualization"] = "See the day before it happens",
        ["Exercise"] = "Move, stretch, and wake the body",
        ["Reading"] = "Learn one useful idea",
        ["Scribing"] = "Capture thoughts and gratitude"
    };

    private string _currentPage = "Dashboard";
    private bool _darkMode;
    private ModernTextBox? _journalEditor;
    private Label? _journalCounts;
    private TextBox? _historySearch;
    private ComboBox? _historyFilter;

    public MainForm(DataService data)
    {
        StartupLogger.Log("MainForm constructor entered");
        _data = data;
        _darkMode = data.Settings.DarkMode;

        Text = "Morning SAVERS";
        MinimumSize = new Size(1024, 680);
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = true;
        WindowState = FormWindowState.Normal;
        Font = ModernTheme.BodyFont;
        AutoScaleMode = AutoScaleMode.Dpi;

        BuildUi();
        RefreshAll();
        ConfigureTimers();
        Visible = true;
        StartupLogger.Log("MainForm constructor completed");
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        StartupLogger.Log("MainForm successfully displayed");
#if DEBUG
        ValidateLayout("OnShown");
#endif
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
#if DEBUG
        if (WindowState != FormWindowState.Minimized)
        {
            ValidateLayout("OnResize");
        }
#endif
    }

    public void NavigateForTest(string page)
    {
        _currentPage = page;
        _sidebar.SetActive(page);
        RenderCurrentPage();
        ValidateLayout($"Navigate:{page}");
    }

    public void CaptureForTest(string path)
    {
        PerformLayout();
        Refresh();
        var width = Math.Max(1, ClientSize.Width);
        var height = Math.Max(1, ClientSize.Height);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        using var bitmap = new Bitmap(width, height);
        DrawToBitmap(bitmap, new Rectangle(0, 0, width, height));
        bitmap.Save(path, System.Drawing.Imaging.ImageFormat.Png);
    }

    private void BuildUi()
    {
        StartupLogger.Log("BuildUi started");
        BackColor = ModernTheme.PageBack(_darkMode);

        _sidebar.PageSelected += (_, page) =>
        {
            _currentPage = page;
            _sidebar.SetActive(page);
            RenderCurrentPage();
        };

        _content.Dock = DockStyle.Fill;
        _content.Padding = new Padding(24);
        _content.BackColor = ModernTheme.PageBack(_darkMode);

        Controls.Add(_content);
        Controls.Add(_sidebar);
        StartupLogger.Log("BuildUi completed");
    }

    private void RefreshAll()
    {
        StartupLogger.Log("RefreshAll started");
        _data.EnsureToday();
        _darkMode = _data.Settings.DarkMode;
        BackColor = ModernTheme.PageBack(_darkMode);
        _content.BackColor = ModernTheme.PageBack(_darkMode);
        _sidebar.Apply(_darkMode);
        _sidebar.SetActive(_currentPage);
        RenderCurrentPage();
        StartupLogger.Log("RefreshAll completed");
    }

    private void RenderCurrentPage()
    {
        _content.SuspendLayout();
        _content.Controls.Clear();

        Control page = _currentPage switch
        {
            "Habits" => BuildHabitsPage(),
            "Journal" => BuildJournalPage(),
            "History" => BuildHistoryPage(),
            "Statistics" => BuildStatisticsPage(),
            "Settings" => BuildSettingsPage(),
            _ => BuildDashboardPage()
        };

        page.Dock = DockStyle.Fill;
        _content.Controls.Add(page);
        _content.ResumeLayout(true);
    }

    private Control BuildDashboardPage()
    {
        var page = LayoutHelpers.CreatePageShell("Good Morning, Rohan", DateTime.Today.ToString("dddd, MMMM d, yyyy"), _darkMode, out var body);
        var stats = _data.GetStats();
        var today = _data.Today;

        var statGrid = new ResponsiveStatGrid();
        statGrid.SetCards(
        [
            CreateDashboardCard("Today's Progress", $"{today.CompletedCount}/{today.TotalCount}", $"{today.Percentage}% complete"),
            CreateDashboardCard("Current Streak", $"{stats.CurrentStreak}", "days in a row"),
            CreateDashboardCard("Completion Rate", $"{stats.CompletionRate}%", $"{stats.TotalCompletedDays} completed days"),
            CreateDashboardCard("Longest Streak", $"{stats.LongestStreak}", "personal best")
        ]);

        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 1,
            BackColor = Color.Transparent,
            Margin = new Padding(0, LayoutHelpers.CardMargin, 0, 0)
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62));

        var progressCard = LayoutHelpers.CreateCard(_darkMode);
        var progressLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, BackColor = Color.Transparent };
        progressLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        progressLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var progressTitle = LayoutHelpers.SafeLabel("Today", ModernTheme.H2Font, ModernTheme.Fore(_darkMode));
        var circle = new CircularProgressControl { Completed = today.CompletedCount, Total = today.TotalCount, DarkMode = _darkMode };
        var circleHost = LayoutHelpers.CenterControl(circle, CircularProgressControl.MinDiameter, CircularProgressControl.MaxDiameter);
        progressLayout.Controls.Add(progressTitle, 0, 0);
        progressLayout.Controls.Add(circleHost, 0, 1);
        progressCard.Controls.Add(progressLayout);

        var focusCard = LayoutHelpers.CreateCard(_darkMode);
        var focusLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, BackColor = Color.Transparent };
        focusLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        focusLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        focusLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var focusTitle = LayoutHelpers.SafeLabel("Today's SAVERS", ModernTheme.H2Font, ModernTheme.Fore(_darkMode));
        var listHost = LayoutHelpers.CreateScrollPanel(ModernTheme.PageBack(_darkMode));
        var list = LayoutHelpers.CreateVerticalList(listHost);
        foreach (var habit in Enum.GetNames(typeof(SaverHabit)))
        {
            var completion = today.Habits[habit];
            var row = LayoutHelpers.SafeLabel(
                $"{(completion.Completed ? "[x]" : "[ ]")}  {habit}     {(completion.CompletedAt is null ? "Pending" : completion.CompletedAt.Value.ToString("h:mm tt"))}",
                ModernTheme.BodyFont,
                completion.Completed ? ModernTheme.Success : ModernTheme.Muted(_darkMode));
            row.MinimumSize = new Size(0, 36);
            row.Dock = DockStyle.Fill;
            LayoutHelpers.AddVerticalListItem(list, row);
        }
        var quote = LayoutHelpers.SafeLabel($"\"{_data.RandomQuote()}\"", new Font(ModernTheme.BodyFont.FontFamily, 13F, FontStyle.Italic), ModernTheme.Muted(_darkMode), wrap: true);
        focusLayout.Controls.Add(focusTitle, 0, 0);
        focusLayout.Controls.Add(listHost, 0, 1);
        focusLayout.Controls.Add(quote, 0, 2);
        focusCard.Controls.Add(focusLayout);

        grid.Controls.Add(progressCard, 0, 0);
        grid.Controls.Add(focusCard, 1, 0);

        var bodyLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        bodyLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));
        statGrid.Dock = DockStyle.Fill;
        statGrid.Margin = new Padding(0, 0, 0, LayoutHelpers.CardMargin);
        grid.Dock = DockStyle.Fill;
        bodyLayout.Controls.Add(statGrid, 0, 0);
        bodyLayout.Controls.Add(grid, 0, 1);
        body.Controls.Add(bodyLayout);
        return page;
    }

    private Control BuildHabitsPage()
    {
        var page = LayoutHelpers.CreatePageShell("Habits", "Make the six SAVERS visible, tactile, and easy to finish.", _darkMode, out var body);
        var today = _data.Today;

        var bodyLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        bodyLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        bodyLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));

        var hero = LayoutHelpers.CreateCard(_darkMode);
        hero.AutoSize = true;
        hero.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        hero.Margin = new Padding(0, 0, 0, LayoutHelpers.CardMargin);
        var heroLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            BackColor = Color.Transparent
        };
        heroLayout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        heroLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));

        var circle = new CircularProgressControl { Completed = today.CompletedCount, Total = today.TotalCount, DarkMode = _darkMode };
        var circleHost = LayoutHelpers.CenterControl(circle, 160, 220);
        circleHost.AutoSize = true;
        circleHost.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        circleHost.MinimumSize = new Size(180, 180);
        circleHost.MaximumSize = new Size(240, 240);

        var textPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        textPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        textPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var status = LayoutHelpers.SafeLabel(
            today.IsCompleted ? "Today's SAVERS Completed" : $"{_data.RemainingToday()} habits remaining",
            ModernTheme.TitleFont,
            ModernTheme.Fore(_darkMode),
            wrap: true);
        var subtitle = LayoutHelpers.SafeLabel("Each completion is saved instantly with a timestamp.", ModernTheme.BodyFont, ModernTheme.Muted(_darkMode), wrap: true);
        textPanel.Controls.Add(status, 0, 0);
        textPanel.Controls.Add(subtitle, 0, 1);

        heroLayout.Controls.Add(circleHost, 0, 0);
        heroLayout.Controls.Add(textPanel, 1, 0);
        hero.Controls.Add(heroLayout);

        var scroll = LayoutHelpers.CreateScrollPanel(ModernTheme.PageBack(_darkMode));
        var habits = LayoutHelpers.CreateVerticalList(scroll);

        foreach (var habit in Enum.GetNames(typeof(SaverHabit)))
        {
            var completion = today.Habits[habit];
            var card = new HabitCard();
            card.Bind(
                habit,
                _habitDescriptions[habit],
                completion.Completed,
                completion.CompletedAt is null ? "Not completed yet" : $"Completed at {completion.CompletedAt.Value:h:mm tt}",
                _darkMode);
            card.Toggled += (_, completed) =>
            {
                _data.SetHabit(habit, completed);
                RefreshAll();
            };
            LayoutHelpers.AddVerticalListItem(habits, card);
        }

        bodyLayout.Controls.Add(hero, 0, 0);
        bodyLayout.Controls.Add(scroll, 0, 1);
        body.Controls.Add(bodyLayout);
        return page;
    }

    private Control BuildJournalPage()
    {
        var page = LayoutHelpers.CreatePageShell("Journal", "A quiet place for today's scribing.", _darkMode, out var body);

        var split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            Orientation = Orientation.Vertical,
            SplitterWidth = 8,
            BackColor = ModernTheme.PageBack(_darkMode)
        };
        ConfigureJournalSplit(split);

        var listCard = LayoutHelpers.CreateCard(_darkMode);
        var listLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 2, ColumnCount = 1, BackColor = Color.Transparent };
        listLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        listLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        var previousTitle = LayoutHelpers.SafeLabel("Previous Entries", ModernTheme.H2Font, ModernTheme.Fore(_darkMode));
        var entriesHost = LayoutHelpers.CreateScrollPanel(ModernTheme.CardBack(_darkMode));
        var entries = LayoutHelpers.CreateVerticalList(entriesHost);
        foreach (var entry in _data.Journal.OrderByDescending(j => j.Date).Where(j => j.Date != _data.Today.Date).Take(30))
        {
            LayoutHelpers.AddVerticalListItem(entries, JournalPreview(entry));
        }
        listLayout.Controls.Add(previousTitle, 0, 0);
        listLayout.Controls.Add(entriesHost, 0, 1);
        listCard.Controls.Add(listLayout);

        var editorCard = LayoutHelpers.CreateCard(_darkMode);
        var editorLayout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 3, ColumnCount = 1, BackColor = Color.Transparent };
        editorLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var editorTitle = LayoutHelpers.SafeLabel("Today's Entry", ModernTheme.H2Font, ModernTheme.Fore(_darkMode));
        _journalCounts = LayoutHelpers.SafeLabel(string.Empty, ModernTheme.SmallFont, ModernTheme.Muted(_darkMode));
        _journalEditor = new ModernTextBox { Text = _data.GetJournalNote(_data.Today.Date) };
        _journalEditor.Apply(_darkMode);
        _journalEditor.TextChanged += (_, _) =>
        {
            UpdateJournalCounts();
            _journalAutosaveTimer.Stop();
            _journalAutosaveTimer.Start();
        };
        editorLayout.Controls.Add(editorTitle, 0, 0);
        editorLayout.Controls.Add(_journalEditor, 0, 1);
        editorLayout.Controls.Add(_journalCounts, 0, 2);
        editorCard.Controls.Add(editorLayout);
        UpdateJournalCounts();

        split.Panel1.Controls.Add(listCard);
        split.Panel2.Controls.Add(editorCard);
        body.Controls.Add(split);
        return page;
    }

    private Control BuildHistoryPage()
    {
        var page = LayoutHelpers.CreatePageShell("History", "Review daily completion, notes, and streak contribution.", _darkMode, out var body);

        var filters = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            BackColor = Color.Transparent,
            Margin = new Padding(0, 0, 0, LayoutHelpers.CardMargin)
        };
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35));

        _historySearch = new TextBox
        {
            Dock = DockStyle.Fill,
            MinimumSize = new Size(120, 38),
            Font = ModernTheme.BodyFont,
            PlaceholderText = "Search by date or note",
            BackColor = ModernTheme.CardBack(_darkMode),
            ForeColor = ModernTheme.Fore(_darkMode),
            BorderStyle = BorderStyle.FixedSingle,
            Margin = new Padding(0, 0, 8, 0)
        };
        _historyFilter = new ComboBox
        {
            Dock = DockStyle.Fill,
            MinimumSize = new Size(120, 38),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = ModernTheme.BodyFont,
            BackColor = ModernTheme.CardBack(_darkMode),
            ForeColor = ModernTheme.Fore(_darkMode)
        };
        _historyFilter.Items.AddRange(["All days", "Completed", "Incomplete", "With journal"]);
        _historyFilter.SelectedIndex = 0;
        _historySearch.TextChanged += (_, _) => PopulateHistoryCards(BodyHistoryList(body));
        _historyFilter.SelectedIndexChanged += (_, _) => PopulateHistoryCards(BodyHistoryList(body));
        filters.Controls.Add(_historySearch, 0, 0);
        filters.Controls.Add(_historyFilter, 1, 0);
        body.Controls.Add(filters);

        var scroll = LayoutHelpers.CreateScrollPanel(ModernTheme.PageBack(_darkMode));
        var list = LayoutHelpers.CreateVerticalList(scroll);
        list.Name = "HistoryList";
        body.Controls.Add(scroll);
        PopulateHistoryCards(list);
        return page;
    }

    private Control BuildStatisticsPage()
    {
        var page = LayoutHelpers.CreatePageShell("Statistics", "Modern analytics for consistency and rhythm.", _darkMode, out var body);
        var grid = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        grid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        grid.RowStyles.Add(new RowStyle(SizeType.Percent, 50));

        grid.Controls.Add(ChartCard("Weekly completion", LastDays(7), ModernTheme.Primary), 0, 0);
        grid.Controls.Add(ChartCard("Monthly completion", MonthCompletion(), ModernTheme.Success), 1, 0);
        grid.Controls.Add(ChartCard("Streak trend", StreakTrend(), ModernTheme.Warning), 0, 1);
        grid.Controls.Add(ChartCard("Habit frequency", HabitFrequency(), Color.FromArgb(168, 85, 247)), 1, 1);
        body.Controls.Add(grid);
        return page;
    }

    private Control BuildSettingsPage()
    {
        var page = LayoutHelpers.CreatePageShell("Settings", "Preferences, startup, reminders, and local data.", _darkMode, out var body);
        var scroll = LayoutHelpers.CreateScrollPanel(ModernTheme.PageBack(_darkMode));
        var list = LayoutHelpers.CreateVerticalList(scroll);

        var themeToggle = new ToggleSwitch { Checked = _data.Settings.DarkMode };
        themeToggle.CheckedChanged += (_, _) =>
        {
            _data.Settings.DarkMode = themeToggle.Checked;
            _data.SaveSettings();
            RefreshAll();
        };
        LayoutHelpers.AddVerticalListItem(list, CreateSettingsCard("Theme", "Dark mode first, with a clean light mode available.", themeToggle));

        var startupToggle = new ToggleSwitch { Checked = _data.Settings.StartWithWindows };
        startupToggle.CheckedChanged += (_, _) =>
        {
            _data.Settings.StartWithWindows = startupToggle.Checked;
            StartupService.SetStartWithWindows(startupToggle.Checked);
            _data.SaveSettings();
        };
        LayoutHelpers.AddVerticalListItem(list, CreateSettingsCard("Start with Windows", "Open Morning SAVERS automatically after login.", startupToggle));

        var reminder = new NumericUpDown
        {
            Minimum = 5,
            Maximum = 240,
            Increment = 5,
            Value = Math.Clamp(_data.Settings.ReminderFrequencyMinutes, 5, 240),
            BackColor = ModernTheme.CardBack(_darkMode),
            ForeColor = ModernTheme.Fore(_darkMode),
            Font = ModernTheme.BodyFont,
            Anchor = AnchorStyles.None
        };
        reminder.ValueChanged += (_, _) =>
        {
            _data.Settings.ReminderFrequencyMinutes = (int)reminder.Value;
            _data.SaveSettings();
            UpdateReminderInterval();
        };
        LayoutHelpers.AddVerticalListItem(list, CreateSettingsCard("Reminder frequency", "Gentle incomplete-day reminders, in minutes.", reminder));

        var location = LayoutHelpers.SafeLabel(AppPaths.Root, ModernTheme.SmallFont, ModernTheme.Muted(_darkMode), wrap: true);
        LayoutHelpers.AddVerticalListItem(list, CreateSettingsCard("Data location", "All files stay local as JSON.", location));

        var export = new ModernButton { Text = "Export data" };
        export.Click += (_, _) => ExportData();
        LayoutHelpers.AddVerticalListItem(list, CreateSettingsCard("Export data", "Copy settings, history, and journal JSON to a folder.", export));

        var import = new ModernButton { Text = "Import data", NormalColor = Color.FromArgb(71, 85, 105), HoverColor = Color.FromArgb(100, 116, 139) };
        import.Click += (_, _) => ImportData();
        LayoutHelpers.AddVerticalListItem(list, CreateSettingsCard("Import data", "Restore JSON files from a previous export folder.", import));

        body.Controls.Add(scroll);
        return page;
    }

    private void ConfigureTimers()
    {
        StartupLogger.Log("ConfigureTimers started");
        _dayTimer.Interval = 60_000;
        _dayTimer.Tick += (_, _) =>
        {
            var before = _data.Today.Date;
            _data.EnsureToday();
            if (_data.Today.Date != before) RefreshAll();
        };
        _dayTimer.Start();

        UpdateReminderInterval();
        _reminderTimer.Tick += (_, _) => ShowReminderIfNeeded();
        _reminderTimer.Start();
        Shown += (_, _) => BeginInvoke((Action)ShowReminderIfNeeded);

        _journalAutosaveTimer.Interval = 900;
        _journalAutosaveTimer.Tick += (_, _) =>
        {
            _journalAutosaveTimer.Stop();
            if (_journalEditor is not null)
            {
                _data.SaveJournal(_journalEditor.Text);
                UpdateJournalCounts();
            }
        };
        StartupLogger.Log("ConfigureTimers completed");
    }

    private static Panel BodyOf(Control page) => page.Controls.Find("Body", false).OfType<Panel>().First();

    private DashboardCard CreateDashboardCard(string title, string value, string caption)
    {
        var card = new DashboardCard();
        card.SetContent(title, value, caption, _darkMode);
        return card;
    }

    private SettingsCard CreateSettingsCard(string title, string description, Control action)
    {
        var card = new SettingsCard();
        card.Bind(title, description, _darkMode);
        card.SetAction(action);
        return card;
    }

    private Control JournalPreview(JournalEntry entry)
    {
        var card = LayoutHelpers.CreateCard(_darkMode, DockStyle.Top);
        card.Margin = new Padding(0, 0, 0, LayoutHelpers.CardMargin / 2);
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        var dateLabel = LayoutHelpers.SafeLabel(entry.Date.ToString("MMM d, yyyy"), ModernTheme.H2Font, ModernTheme.Fore(_darkMode));
        var noteText = entry.Note.Length > 220 ? entry.Note[..220] + "..." : entry.Note;
        var noteLabel = LayoutHelpers.SafeLabel(noteText, ModernTheme.SmallFont, ModernTheme.Muted(_darkMode), wrap: true);
        layout.Controls.Add(dateLabel, 0, 0);
        layout.Controls.Add(noteLabel, 0, 1);
        card.Controls.Add(layout);
        return card;
    }

    private static TableLayoutPanel BodyHistoryList(Panel body)
    {
        var scroll = body.Controls.OfType<Panel>().FirstOrDefault(p => p.AutoScroll);
        return scroll?.Controls.Find("HistoryList", false).OfType<TableLayoutPanel>().First()
            ?? body.Controls.Find("HistoryList", false).OfType<TableLayoutPanel>().First();
    }

    private void PopulateHistoryCards(TableLayoutPanel list)
    {
        list.SuspendLayout();
        list.Controls.Clear();
        list.RowStyles.Clear();
        list.RowCount = 0;

        var search = _historySearch?.Text?.Trim() ?? string.Empty;
        var filter = _historyFilter?.SelectedItem?.ToString() ?? "All days";
        var rows = _data.History.OrderByDescending(h => h.Date).Where(record =>
        {
            var note = _data.GetJournalNote(record.Date);
            var matchesSearch = string.IsNullOrWhiteSpace(search)
                || record.Date.ToString("yyyy-MM-dd").Contains(search, StringComparison.OrdinalIgnoreCase)
                || note.Contains(search, StringComparison.OrdinalIgnoreCase);
            var matchesFilter = filter switch
            {
                "Completed" => record.IsCompleted,
                "Incomplete" => !record.IsCompleted,
                "With journal" => !string.IsNullOrWhiteSpace(note),
                _ => true
            };
            return matchesSearch && matchesFilter;
        }).GroupBy(r => r.Date.ToString("MMMM yyyy"));

        foreach (var group in rows)
        {
            var month = LayoutHelpers.SafeLabel(group.Key, ModernTheme.H2Font, ModernTheme.Fore(_darkMode));
            month.Margin = new Padding(0, 8, 0, 4);
            LayoutHelpers.AddVerticalListItem(list, month);
            foreach (var record in group)
            {
                LayoutHelpers.AddVerticalListItem(list, HistoryCard(record));
            }
        }

        list.ResumeLayout(true);
    }

    private Control HistoryCard(DailyRecord record)
    {
        var card = LayoutHelpers.CreateCard(_darkMode, DockStyle.Top);
        card.Margin = new Padding(0, 0, 0, LayoutHelpers.CardMargin / 2);
        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 2,
            BackColor = Color.Transparent
        };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

        var textPanel = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            ColumnCount = 1,
            RowCount = 2,
            BackColor = Color.Transparent
        };
        textPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        textPanel.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        var note = _data.GetJournalNote(record.Date);
        var title = LayoutHelpers.SafeLabel(record.Date.ToString("dddd, MMM d, yyyy"), ModernTheme.H2Font, ModernTheme.Fore(_darkMode));
        var meta = LayoutHelpers.SafeLabel(
            $"{record.Percentage}% complete   |   {record.CompletedCount}/{record.TotalCount} habits   |   Journal {(string.IsNullOrWhiteSpace(note) ? "not added" : "available")}   |   {(record.IsCompleted ? "Streak day" : "No streak contribution")}",
            ModernTheme.BodyFont,
            ModernTheme.Muted(_darkMode),
            wrap: true);
        textPanel.Controls.Add(title, 0, 0);
        textPanel.Controls.Add(meta, 0, 1);

        var badge = LayoutHelpers.SafeLabel(
            record.IsCompleted ? "Completed" : "Incomplete",
            ModernTheme.SmallFont,
            record.IsCompleted ? ModernTheme.Success : ModernTheme.Warning);
        badge.TextAlign = ContentAlignment.MiddleCenter;
        badge.AutoSize = false;
        badge.Dock = DockStyle.Fill;
        badge.MinimumSize = new Size(96, 32);

        layout.Controls.Add(textPanel, 0, 0);
        layout.Controls.Add(badge, 1, 0);
        layout.SetRowSpan(badge, 2);
        card.Controls.Add(layout);
        return card;
    }

    private ModernCard ChartCard(string title, List<(string Label, int Value)> data, Color accent)
    {
        var card = LayoutHelpers.CreateCard(_darkMode);
        card.Margin = new Padding(LayoutHelpers.CardMargin / 2);
        var chart = new MiniChart { ChartTitle = title, Data = data, DarkMode = _darkMode, Accent = accent };
        card.Controls.Add(chart);
        return card;
    }

    private List<(string Label, int Value)> LastDays(int days)
    {
        return _data.History.OrderBy(h => h.Date).TakeLast(days).Select(h => (h.Date.ToString("MM-dd"), h.Percentage)).ToList();
    }

    private List<(string Label, int Value)> MonthCompletion()
    {
        return _data.History
            .GroupBy(h => h.Date.ToString("MMM"))
            .TakeLast(6)
            .Select(g => (g.Key, (int)Math.Round(g.Average(x => x.Percentage))))
            .ToList();
    }

    private List<(string Label, int Value)> StreakTrend()
    {
        var streak = 0;
        var result = new List<(string Label, int Value)>();
        foreach (var record in _data.History.OrderBy(h => h.Date).TakeLast(14))
        {
            streak = record.IsCompleted ? streak + 1 : 0;
            result.Add((record.Date.ToString("MM-dd"), Math.Min(100, streak * 10)));
        }
        return result;
    }

    private List<(string Label, int Value)> HabitFrequency()
    {
        return Enum.GetNames(typeof(SaverHabit)).Select(habit =>
        {
            var total = Math.Max(1, _data.History.Count);
            var completed = _data.History.Count(r => r.Habits.TryGetValue(habit, out var h) && h.Completed);
            return (habit[..Math.Min(4, habit.Length)], (int)Math.Round(completed / (double)total * 100));
        }).ToList();
    }

    private void UpdateJournalCounts()
    {
        if (_journalEditor is null || _journalCounts is null) return;
        var text = _journalEditor.Text;
        var words = text.Split([' ', '\r', '\n', '\t'], StringSplitOptions.RemoveEmptyEntries).Length;
        _journalCounts.Text = $"{words} words   |   {text.Length} characters   |   Autosaved locally";
    }

    private void UpdateReminderInterval()
    {
        var minutes = Math.Clamp(_data.Settings.ReminderFrequencyMinutes, 5, 240);
        _reminderTimer.Interval = minutes * 60 * 1000;
    }

    private void ShowReminderIfNeeded()
    {
        _data.EnsureToday();
        if (_data.Today.IsCompleted ||
            _data.Settings.RemindersDisabledDate == DateOnly.FromDateTime(DateTime.Today))
        {
            return;
        }

        MessageBox.Show(
            $"You still have {_data.RemainingToday()} SAVERS remaining today.",
            "Gentle Reminder",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void ExportData()
    {
        using var dialog = new FolderBrowserDialog { Description = "Choose a folder for Morning SAVERS export" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        File.Copy(AppPaths.SettingsFile, Path.Combine(dialog.SelectedPath, "settings.json"), true);
        File.Copy(AppPaths.HistoryFile, Path.Combine(dialog.SelectedPath, "history.json"), true);
        File.Copy(AppPaths.JournalFile, Path.Combine(dialog.SelectedPath, "journal.json"), true);
        MessageBox.Show("Data exported.", "Morning SAVERS", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private void ImportData()
    {
        using var dialog = new FolderBrowserDialog { Description = "Choose a Morning SAVERS export folder" };
        if (dialog.ShowDialog(this) != DialogResult.OK) return;
        File.Copy(Path.Combine(dialog.SelectedPath, "settings.json"), AppPaths.SettingsFile, true);
        File.Copy(Path.Combine(dialog.SelectedPath, "history.json"), AppPaths.HistoryFile, true);
        File.Copy(Path.Combine(dialog.SelectedPath, "journal.json"), AppPaths.JournalFile, true);
        _data.Initialize();
        RefreshAll();
        MessageBox.Show("Data imported.", "Morning SAVERS", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    private static void ConfigureJournalSplit(SplitContainer split)
    {
        const int panel1Min = 220;
        const int panel2Min = 320;

        EventHandler? apply = null;
        apply = (_, _) =>
        {
            if (split.Width < panel1Min + panel2Min + split.SplitterWidth + 8)
            {
                return;
            }

            split.Panel1MinSize = panel1Min;
            split.Panel2MinSize = panel2Min;
            var maxDistance = split.Width - panel2Min - split.SplitterWidth;
            split.SplitterDistance = Math.Clamp((int)(split.Width * 0.34), panel1Min, maxDistance);
            split.Resize -= apply!;
        };

        split.Resize += apply;
        split.HandleCreated += (_, _) => apply!(split, EventArgs.Empty);
    }

    private void ValidateLayout(string context)
    {
        var violations = LayoutValidator.Validate(this);
        if (violations.Count == 0)
        {
            return;
        }

        StartupLogger.Log($"Layout validation ({context}): {violations.Count} issue(s)");
        foreach (var violation in violations.Take(6))
        {
            StartupLogger.Log($"  {violation.Message} [{violation.Control.GetType().Name}]");
        }
    }
}

namespace PowerOw;

internal sealed class DesktopSession : ApplicationContext
{
    private readonly MainForm window;
    private readonly StartupEngine engine;
    private readonly UpdateSession update;
    private readonly TrayIcon? tray;
    private readonly System.Windows.Forms.Timer? timer;
    private readonly RegisteredWaitHandle activation;
    private readonly RegisteredWaitHandle updateCompletion;
    private readonly SynchronizationContext dispatcher;
    private Preferences preferences;
    private TextCatalog text;
    private StartupDiscovery? discovery;
    private int nextScan;
    private int pauseChanges;
    private bool? paused;
    private bool allowClose;
    private bool ticking;
    private bool showingUpdate;

    internal DesktopSession(StartupEngine engine, Preferences preferences, bool startInTray, EventWaitHandle showEvent,
        EventWaitHandle updatedEvent)
    {
        this.engine = engine;
        this.preferences = preferences;
        text = new TextCatalog(preferences.Language);
        window = new MainForm(engine, preferences);
        update = new UpdateSession(window, preferences, Updates.Public, (title, message) => tray?.Notify(title, message));
        window.CheckUpdateRequested += update.CheckNow;
        _ = Task.Run(UpdateInstall.ClearExpired);
        dispatcher = SynchronizationContext.Current ?? new WindowsFormsSynchronizationContext();
        activation = ThreadPool.RegisterWaitForSingleObject(showEvent, (_, _) =>
            dispatcher.Post(_ => ShowWindow(refresh: true), null), null, Timeout.Infinite, executeOnlyOnce: false);
        updateCompletion = ThreadPool.RegisterWaitForSingleObject(updatedEvent, (_, _) =>
            dispatcher.Post(_ => ShowUpdateResult(), null), null, Timeout.Infinite, executeOnlyOnce: false);
        window.ExitRequested += ExitThread;
        window.FormClosing += (_, e) =>
        {
            if (!allowClose && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                window.Hide();
            }
        };
        window.FormClosed += (_, _) => ExitThread();
        tray = new TrayIcon { Open = () => ShowWindow(refresh: true), ToggleWindow = ToggleWindow, Menu = TrayMenu };
        RefreshTrayText();
        window.WindowShortcutRequested += tray.SetWindowShortcut;
        if (preferences.ToggleWindowShortcut && !tray.SetWindowShortcut(true))
            tray.Notify("PowerOw", text["WindowShortcutUnavailable"]);
        window.PreferencesChanged += chosen =>
        {
            this.preferences = chosen;
            text = new TextCatalog(chosen.Language);
            update.Configure(chosen);
            RefreshTrayText();
        };
        window.PauseChanged += () =>
        {
            pauseChanges++;
            SetProtectionState(window.KnownPauseState);
        };
        timer = new System.Windows.Forms.Timer { Interval = 5000 };
        timer.Tick += async (_, _) => await Tick();
        timer.Start();
        if (!startInTray)
            ShowWindow();
        dispatcher.Post(async _ => await Tick(), null);
    }

    private void ShowUpdateResult()
    {
        if (allowClose || showingUpdate)
            return;
        showingUpdate = true;
        try
        {
            if (Dialogs.UpdateResult(window.Visible ? window : null, text, window.Theme))
                ShowWindow(refresh: true);
        }
        finally { showingUpdate = false; }
    }

    private IReadOnlyList<(string Label, Action Run)> TrayMenu() =>
    [
        (text["TrayOpen"], () => ShowWindow(refresh: true)),
        (text["Refresh"], () => ShowWindow(refresh: true)),
        (text["Settings"], () => _ = window.Settings()),
        (text["TrayUpdate"], () =>
        {
            if (window.ReadyForUpdate)
                _ = update.CheckNow(window.Visible ? window : null);
        }),
        (text[paused == true ? "Resume" : "Pause"], () => { ShowWindow(); _ = window.TogglePause(); }),
        (text["BackgroundStatus"], ShowBackgroundStatus),
        (text["Exit"], ExitThread)
    ];

    private void SetProtectionState(bool? value)
    {
        paused = value;
        update.ProtectionChanged(paused == false);
        RefreshTrayText();
    }

    private void RefreshTrayText() =>
        tray?.SetText(BackgroundSummary(text, paused, preferences.AutomaticUpdates), text["TrayMenu"]);

    internal static string BackgroundSummary(TextCatalog text, bool? paused, bool automaticUpdates)
    {
        if (paused is null)
            return $"PowerOw — {text["BackgroundUnknown"]}";
        if (paused.Value)
            return $"PowerOw — {text.Format("BackgroundCount", 0)}";
        string protection = text["BackgroundProtection"];
        return automaticUpdates
            ? $"PowerOw — {text.Format("BackgroundCount", 2)}. {protection}, {text["BackgroundUpdateCheck"]}"
            : $"PowerOw — {text.Format("BackgroundCount", 1)}. {protection}";
    }

    private void ShowBackgroundStatus()
    {
        var lines = new List<string>
        {
            BackgroundSummary(text, paused, preferences.AutomaticUpdates),
            ""
        };
        if (paused is bool protectionPaused)
            lines.Add(text[protectionPaused ? "ProtectionPaused" : "ProtectionOn"]);
        if (engine.Scope == StartupScope.Machine)
            lines.Add(text[Maintenance.GuardRunning() ? "ServiceRunning" : "ServiceStopped"]);
        if (!preferences.AutomaticUpdates)
            lines.Add(text["BackgroundUpdatesOff"]);
        else if (paused is bool checkOnOpen)
            lines.Add(checkOnOpen ? text["BackgroundUpdatesOnOpen"] :
                text.Format("BackgroundUpdatesActive", preferences.UpdateIntervalMinutes));
        Dialogs.ShowText(window.Visible ? window : null, text, window.Theme, text["BackgroundStatus"],
            string.Join(Environment.NewLine, lines));
    }

    private void ShowWindow(bool refresh = false)
    {
        if (allowClose || window.IsDisposed)
            return;
        bool firstShow = !window.IsHandleCreated;
        if (!window.Visible)
        {
            update.WindowOpened();
            window.Show();
        }
        if (window.WindowState == FormWindowState.Minimized)
            window.WindowState = FormWindowState.Normal;
        window.Activate();
        window.BringToFront();
        if (refresh && !firstShow)
            _ = window.RefreshAsync(announce: false);
    }

    private void ToggleWindow()
    {
        if (allowClose || window.IsDisposed || showingUpdate || !window.ReadyForUpdate)
            return;
        if (window.Visible && window.WindowState != FormWindowState.Minimized)
            window.Hide();
        else
        {
            ShowWindow();
            _ = window.RefreshInBackground();
        }
    }

    private async Task Tick()
    {
        if (ticking || allowClose)
            return;
        ticking = true;
        bool scan = nextScan++ % 4 == 0;
        int observedPauseChanges = pauseChanges;
        try
        {
            tray?.EnsureAdded();
            var result = await Task.Run(() =>
            {
                int blocked = 0;
                bool? guardPaused = null;
                Problem? problem = null;
                try
                {
                    blocked = engine.GuardAccount();
                    guardPaused = engine.ReadPaused();
                }
                catch (Exception error) when (Faults.Expected(error)) { problem = Faults.From(error); }

                IReadOnlyList<StartupEntry> added = [];
                if (guardPaused == true)
                    discovery = null;
                else if (guardPaused == false && (scan || discovery is null))
                {
                    try
                    {
                        var startup = engine.ScanStartupApplications();
                        discovery ??= new StartupDiscovery();
                        added = discovery.Observe(startup);
                        engine.RecordDiscoveries(added);
                    }
                    catch (Exception error) when (Faults.Expected(error)) { problem ??= Faults.From(error); }
                }
                return (blocked, guardPaused, added, problem);
            });
            if (allowClose)
                return;
            if (observedPauseChanges == pauseChanges)
                SetProtectionState(result.guardPaused);
            if (paused.HasValue)
                _ = update.Tick();
            var notices = new List<string>(2);
            if (result.added.Count == 1)
                notices.Add(text.Format("NewSingleNotice", result.added[0].Name));
            else if (result.added.Count > 1)
                notices.Add(text.Format("NewNotice", result.added.Count, string.Join(", ", result.added.Take(4).Select(entry => entry.Name))));
            if (result.blocked > 0)
                notices.Add(text.Format("BlockedNotice", result.blocked));
            if (notices.Count > 0)
                tray?.Notify("PowerOw", string.Join(Environment.NewLine, notices), sound: result.added.Count > 0);
            else if (scan && window.Visible && result.problem is { } problem)
                tray?.Notify("PowerOw", text["Problem." + problem]);
            if (scan || notices.Count > 0)
                await window.RefreshInBackground();
        }
        catch (Exception error) when (Faults.Expected(error))
        {
            if (!allowClose && scan && window.Visible)
                tray?.Notify("PowerOw", text["Problem." + Faults.From(error)]);
        }
        finally { ticking = false; }
    }

    protected override void ExitThreadCore()
    {
        if (allowClose)
            return;
        allowClose = true;
        update.Dispose();
        activation.Unregister(null);
        updateCompletion.Unregister(null);
        timer?.Stop();
        tray?.Dispose();
        if (!window.IsDisposed)
            window.Close();
        base.ExitThreadCore();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            if (!allowClose)
                tray?.Dispose();
            timer?.Dispose();
            update.Dispose();
            window.Dispose();
        }
        base.Dispose(disposing);
    }
}

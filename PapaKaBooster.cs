using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Effects;
using System.Windows.Shapes;
using System.Windows.Threading;
using WinForms = System.Windows.Forms;
using Drawing = System.Drawing;

[assembly: AssemblyTitle("PAPA ka Booster")]
[assembly: AssemblyDescription("PAPA ka Booster — Precision 3D Memory, Latency & Process Engine")]
[assembly: AssemblyCompany("PAPA Labs")]
[assembly: AssemblyProduct("PAPA ka Booster")]
[assembly: AssemblyCopyright("Copyright © 2026 PAPA Labs. All rights reserved.")]
[assembly: AssemblyVersion("3.2.0.0")]
[assembly: AssemblyFileVersion("3.2.0.0")]

namespace PapaKaBooster {

    public static class Program {
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AttachConsole(int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetStdHandle(int nStdHandle);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        public static extern uint RegisterWindowMessage(string lpString);

        [DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

        public static readonly uint WM_SHOW_PAPA_3D = RegisterWindowMessage("WM_SHOW_PAPABOOSTER_3D_PRO");
        private static Mutex appMutex;

        [STAThread]
        public static void Main(string[] args) {
            if (args != null && Array.Exists(args, delegate(string a) {
                string l = a.ToLower();
                return l == "/clean" || l == "-clean" || l == "/test" || l == "/junk" || l == "/trim";
            })) {
                RunCliMode(args);
                return;
            }

            bool createdNew;
            appMutex = new Mutex(true, @"Local\PAPAkaBooster3D_Singleton_v3", out createdNew);
            if (!createdNew) {
                PostMessage((IntPtr)0xFFFF, WM_SHOW_PAPA_3D, IntPtr.Zero, IntPtr.Zero);
                return;
            }

            try {
                Application app = new Application();
                app.ShutdownMode = ShutdownMode.OnExplicitShutdown;
                MainWindow mainWin = new MainWindow(args);
                bool startInTray = (args != null && Array.Exists(args, delegate(string a) {
                    string l = a.ToLower();
                    return l == "/tray" || l == "-tray";
                }));
                if (!startInTray) {
                    mainWin.ShowWithEntrance();
                }
                app.Run();
            } finally {
                try { appMutex.ReleaseMutex(); } catch {}
            }
        }

        private static void RunCliMode(string[] args) {
            AttachConsole(-1);
            IntPtr stdHandle = GetStdHandle(-11);
            if (stdHandle != IntPtr.Zero) {
                try {
                    StreamWriter writer = new StreamWriter(Console.OpenStandardOutput()) { AutoFlush = true };
                    Console.SetOut(writer);
                } catch {}
            }

            BoosterSettings s = BoosterSettings.Load();
            bool junkOnly = Array.Exists(args, delegate(string a) { return a.ToLower() == "/junk"; });
            bool trimOnly = Array.Exists(args, delegate(string a) { return a.ToLower() == "/trim"; });

            StringWriter report = new StringWriter();
            if (trimOnly) {
                report.WriteLine("[PAPA Booster] Running Process & Service Trimmer...");
                ProcessTrimmer.ProcessTrimResult pRes = ProcessTrimmer.PerformProcessTrim(
                    s.GroupSvcHost, s.StopSysMain, s.StopWSearch, s.KillBloatApps, s.CloseBrowsers);
                foreach (string d in pRes.Details) report.WriteLine("  - " + d);
                report.WriteLine(string.Format("[PAPA Booster] Complete. Processes: {0} -> {1}", pRes.InitialProcessCount, pRes.FinalProcessCount));
            } else if (junkOnly) {
                report.WriteLine("[PAPA Booster] Running Storage, Browser & App Purge...");
                JunkCleaner.JunkCleanResult jRes = JunkCleaner.PerformJunkClean(
                    s.CleanRecycleBin, s.CleanUserTemp, s.CleanSystemTemp, s.CleanPrefetch,
                    s.CleanShaderCache, s.CleanDnsAndCache, s.CleanBrowserCache, s.CleanWindowsAppCache);
                foreach (string d in jRes.Details) report.WriteLine("  - " + d);
                report.WriteLine(string.Format("[PAPA Booster] Complete. Removed {0} files ({1:F2} MB)", jRes.TotalDeletedFiles, jRes.TotalFreedMB));
            } else {
                report.WriteLine("[PAPA Booster] Running Full System Optimization...");
                if (s.UltraTimer05ms) {
                    double tms = HardwareOptimizer.SetUltraLowLatencyTimer(true);
                    report.WriteLine(string.Format("  - Kernel Timer Resolution: {0:F2} ms", tms));
                }
                MemoryManager.CleanResult res = MemoryManager.PerformFullClean(s);
                foreach (string d in res.Details) report.WriteLine("  - " + d);
                report.WriteLine(string.Format("[PAPA Booster] Complete. RAM: {0}% -> {1}% ({2:F2} MB) | Junk: {3} files ({4:F2} MB) | Procs: {5} -> {6}",
                    res.BeforeLoad, res.AfterLoad, res.FreedRAM_MB, res.JunkFilesCount, res.JunkFreedMB, res.BeforeProcs, res.AfterProcs));
            }

            Console.WriteLine(report.ToString());
        }
    }

    public class MainWindow : Window {
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        private const int HOTKEY_ID = 9001;
        private const int WM_HOTKEY = 0x0312;
        private const uint MOD_ALT = 0x0001;
        private const uint MOD_CONTROL = 0x0002;
        private const uint MOD_SHIFT = 0x0004;

        private static readonly string[] HotkeyLabels = new string[] { "Ctrl+Shift+B", "Ctrl+Alt+B", "F9", "F10" };
        private static readonly int[] IntervalMinutesValues = new int[] { 1, 3, 5, 10, 15, 30, 45, 60 };
        private static readonly string[] IntervalLabels = new string[] { "1 MIN", "3 MIN", "5 MIN", "10 MIN", "15 MIN", "30 MIN", "45 MIN", "60 MIN" };
        private static readonly int[] ThresholdValues = new int[] { 65, 70, 75, 80, 85, 90 };
        private static readonly string[] ThresholdLabels = new string[] { "65%", "70%", "75%", "80%", "85%", "90%" };

        private BoosterSettings settings;
        private string exePath;
        private DispatcherTimer telemetryTimer;
        private DispatcherTimer odometerTimer;
        private DispatcherTimer toastHideTimer;
        private WinForms.NotifyIcon trayIcon;
        private WinForms.ContextMenuStrip trayMenu;
        private WinForms.ToolStripMenuItem trayAutoItem;
        private MiniHudWindow miniHud;
        private IntPtr windowHwnd = IntPtr.Zero;

        private int secondsUntilAutoClean;
        private int tickCounter = 0;
        private DateTime lastThresholdCleanTime = DateTime.MinValue;
        private bool isCleaning = false;

        // Window Entrance Transform
        private Border outerChassisFrame;
        private ScaleTransform chassisScale;

        // Odometer Hero Counter State
        private double displayedHeroRam = -1;
        private double targetHeroRam = 50;

        // Left Studio Sidebar Controls
        private Reactor3DControl reactor3D;
        private TextBlock lblHeroPercent;
        private TextBlock lblHeroSub;
        private Button3D btnTurboBoost;
        private Button3D btnTrimProcs;
        private Button3D btnCleanJunk;
        private TextBlock lblSessionSummary;

        // Top 4-Cell Instrument Readout Strip + GPU ScaleX Bars + Live Sparklines
        private TextBlock lblStatAvailVal;
        private TextBlock lblStatAvailSub;
        private ScaleTransform scaleBarRam;
        private Border barStatRam;
        private Polyline sparkRam;
        private readonly List<double> histRam = new List<double>();

        private TextBlock lblStatCpuVal;
        private TextBlock lblStatCpuSub;
        private ScaleTransform scaleBarCpu;
        private Border barStatCpu;
        private Polyline sparkCpu;
        private readonly List<double> histCpu = new List<double>();

        private TextBlock lblStatTimerVal;
        private TextBlock lblStatTimerSub;
        private ScaleTransform scaleBarTimer;
        private Border barStatTimer;

        private TextBlock lblStatProcVal;
        private TextBlock lblStatProcSub;
        private ScaleTransform scaleBarProc;
        private Border barStatProc;

        // Shared-Element Gliding Tab Bar + Spatial Views
        private Grid[] tabClickTargets = new Grid[4];
        private TextBlock[] tabLabels = new TextBlock[4];
        private Border glidingUnderline;
        private TranslateTransform glidingUnderlineX;
        private ScaleTransform glidingUnderlineScaleX;
        private Grid[] tabViews = new Grid[4];
        private int activeTabIndex = -1;

        // Floating In-App Toast Banner (200ms enter / 150ms exit)
        private Border floatingToastPill;
        private TranslateTransform toastTranslateY;
        private TextBlock lblToastMessage;

        // Tab 0: Process Suspension List
        private StackPanel hogsListPanel;

        // Tab 2: Countdown
        private TextBlock lblAutoCountdown;

        // Tab 3: Diagnostic Stream
        private TextBox txtConsole;

        public MainWindow(string[] args) {
            exePath = Process.GetCurrentProcess().MainModule.FileName;
            settings = BoosterSettings.Load();
            secondsUntilAutoClean = settings.AutoCleanIntervalMinutes * 60;

            // Pre-seed subtle baseline history so sparklines render smoothly immediately
            MemoryManager.MEMORYSTATUSEX initMem = MemoryManager.GetMemoryStatus();
            int initCpu = HardwareOptimizer.GetCpuUsagePercent();
            for (int i = 0; i < 24; i++) {
                histRam.Add(initMem.dwMemoryLoad);
                histCpu.Add(Math.Max(6, initCpu));
            }

            BuildIndustrialUI();
            InitSystemTray();
            ApplyInitialHardwareTweaks();

            this.SourceInitialized += OnWindowSourceInitialized;
            this.IsVisibleChanged += delegate {
                if (reactor3D != null) {
                    reactor3D.SetRenderingActive(this.IsVisible && this.WindowState != WindowState.Minimized);
                }
            };
            this.StateChanged += delegate {
                if (reactor3D != null) {
                    reactor3D.SetRenderingActive(this.IsVisible && this.WindowState != WindowState.Minimized);
                }
            };

            WindowInteropHelper helper = new WindowInteropHelper(this);
            windowHwnd = helper.EnsureHandle();

            odometerTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(24) };
            odometerTimer.Tick += OnOdometerTick;

            toastHideTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(2600) };
            toastHideTimer.Tick += delegate {
                toastHideTimer.Stop();
                HideFloatingToast();
            };

            telemetryTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            telemetryTimer.Tick += OnTelemetryTick;
            telemetryTimer.Start();

            UpdateAllTelemetry(true);
            RefreshTopHogsList();
        }

        public void ShowWithEntrance() {
            this.Show();
            PlayChassisEntrance();
        }

        private void PlayChassisEntrance() {
            if (outerChassisFrame == null) return;
            // Physicality law (motion.md): start at scale(0.972) + opacity 0, 220ms EaseOutQuart
            Duration dur = new Duration(TimeSpan.FromMilliseconds(220));
            DoubleAnimation fade = new DoubleAnimation(0.0, 1.0, dur) { EasingFunction = UI3DFactory.EaseOutQuart };
            DoubleAnimation sc = new DoubleAnimation(0.972, 1.0, dur) { EasingFunction = UI3DFactory.EaseOutQuart };
            outerChassisFrame.BeginAnimation(UIElement.OpacityProperty, fade);
            chassisScale.BeginAnimation(ScaleTransform.ScaleXProperty, sc);
            chassisScale.BeginAnimation(ScaleTransform.ScaleYProperty, sc);
        }

        private void OnOdometerTick(object sender, EventArgs e) {
            double diff = targetHeroRam - displayedHeroRam;
            if (Math.Abs(diff) < 0.35) {
                displayedHeroRam = targetHeroRam;
                lblHeroPercent.Text = ((int)Math.Round(displayedHeroRam)).ToString();
                odometerTimer.Stop();
                return;
            }
            displayedHeroRam += diff * 0.24;
            lblHeroPercent.Text = ((int)Math.Round(displayedHeroRam)).ToString();
        }

        private void AnimateHeroRamTo(uint newLoad, bool immediate) {
            targetHeroRam = newLoad;
            if (immediate || displayedHeroRam < 0) {
                displayedHeroRam = newLoad;
                lblHeroPercent.Text = newLoad.ToString();
                return;
            }
            if (Math.Abs(targetHeroRam - displayedHeroRam) >= 1.0 && !odometerTimer.IsEnabled) {
                odometerTimer.Start();
            }
        }

        private void OnWindowSourceInitialized(object sender, EventArgs e) {
            windowHwnd = new WindowInteropHelper(this).Handle;
            HwndSource src = HwndSource.FromHwnd(windowHwnd);
            if (src != null) src.AddHook(WndProc);
            UpdateGlobalHotkeyRegistration();
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled) {
            if (Program.WM_SHOW_PAPA_3D != 0 && (uint)msg == Program.WM_SHOW_PAPA_3D) {
                handled = true;
                RestoreFromTray();
                return IntPtr.Zero;
            }
            if (msg == WM_HOTKEY && wParam.ToInt32() == HOTKEY_ID) {
                handled = true;
                if (!isCleaning) {
                    if (settings.AudioChimeEnabled) HardwareOptimizer.PlayBoostChimeAsync();
                    ExecuteBoostAsync("Shortcut [" + HotkeyLabels[settings.HotkeyPresetIndex] + "]", 0);
                }
            }
            return IntPtr.Zero;
        }

        private void UpdateGlobalHotkeyRegistration() {
            if (windowHwnd == IntPtr.Zero) return;
            try { UnregisterHotKey(windowHwnd, HOTKEY_ID); } catch {}

            if (!settings.GlobalHotkeyEnabled) {
                btnTurboBoost.SetBadgeText("OFF");
                return;
            }

            uint mods = 0;
            uint vk = 0x42;
            if (settings.HotkeyPresetIndex == 0) { mods = MOD_CONTROL | MOD_SHIFT; vk = 0x42; }
            else if (settings.HotkeyPresetIndex == 1) { mods = MOD_CONTROL | MOD_ALT; vk = 0x42; }
            else if (settings.HotkeyPresetIndex == 2) { mods = 0; vk = 0x78; }
            else if (settings.HotkeyPresetIndex == 3) { mods = 0; vk = 0x79; }

            bool ok = RegisterHotKey(windowHwnd, HOTKEY_ID, mods, vk);
            string hkName = HotkeyLabels[settings.HotkeyPresetIndex];
            btnTurboBoost.SetBadgeText(hkName);
            LogConsole(string.Format("Global Shortcut [{0}]: {1}", hkName, ok ? "Registered" : "In use by another process"));
        }

        private void ApplyInitialHardwareTweaks() {
            bool isAdmin = MemoryManager.IsAdministrator();
            LogConsole("PAPA Booster v3.2 initialized.");
            LogConsole("Processor: " + HardwareOptimizer.GetCpuModelName());
            LogConsole("Authority: " + (isAdmin ? "Administrator (Kernel & Registry Unlocked)" : "Standard User (Limited Kernel Access)"));

            if (settings.UltraTimer05ms) {
                double ms = HardwareOptimizer.SetUltraLowLatencyTimer(true);
                LogConsole(string.Format("Kernel Timer Resolution locked at {0:F2} ms", ms));
            }
            if (settings.TurboPowerPlan) {
                string plan = HardwareOptimizer.ApplyGamingPowerPlan(true);
                LogConsole("Power Profile switched to: " + plan);
            }
            if (settings.TcpNoDelayPing && isAdmin) {
                int nics = HardwareOptimizer.ApplyTcpNoDelayOptimization(true);
                if (nics > 0) LogConsole(string.Format("TCP NoDelay & AckFrequency=1 applied on {0} adapter(s)", nics));
            }
        }

        private void BuildIndustrialUI() {
            this.Title = "PAPA ka Booster";
            this.Width = 956;
            this.Height = 606;
            this.WindowStyle = WindowStyle.None;
            this.AllowsTransparency = true;
            this.Background = Brushes.Transparent;
            this.WindowStartupLocation = WindowStartupLocation.CenterScreen;
            this.ResizeMode = ResizeMode.NoResize;
            this.UseLayoutRounding = true;
            this.SnapsToDevicePixels = true;

            try {
                string icoPath = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(exePath), "icon.ico");
                if (File.Exists(icoPath)) {
                    this.Icon = System.Windows.Media.Imaging.BitmapFrame.Create(new Uri(icoPath, UriKind.Absolute));
                }
            } catch {}

            chassisScale = new ScaleTransform(1.0, 1.0);
            outerChassisFrame = new Border {
                Margin = new Thickness(16),
                CornerRadius = new CornerRadius(14),
                BorderThickness = new Thickness(1),
                BorderBrush = UI3DFactory.MakeVerticalGradient(
                    Color.FromArgb(255, 62, 65, 75),
                    Color.FromArgb(255, 24, 25, 30)),
                Background = new SolidColorBrush(UI3DFactory.BgChassis),
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = chassisScale,
                Effect = new DropShadowEffect {
                    Color = Colors.Black,
                    BlurRadius = 28,
                    ShadowDepth = 10,
                    Direction = 270,
                    Opacity = 0.82
                }
            };

            Border clipShell = new Border {
                CornerRadius = new CornerRadius(13),
                ClipToBounds = true
            };

            Grid layeredChassis = new Grid();

            Grid shellGrid = new Grid();
            shellGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(272) });
            shellGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1) });
            shellGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            UIElement sidebar = BuildLeftStudioSidebar();
            Grid.SetColumn(sidebar, 0);
            shellGrid.Children.Add(sidebar);

            Border vDivider = new Border { Background = new SolidColorBrush(Color.FromArgb(255, 29, 30, 36)) };
            Grid.SetColumn(vDivider, 1);
            shellGrid.Children.Add(vDivider);

            UIElement workspace = BuildRightWorkspace();
            Grid.SetColumn(workspace, 2);
            shellGrid.Children.Add(workspace);

            layeredChassis.Children.Add(shellGrid);

            // Subtle 2.6% procedural sandblasted anodized-aluminum micro-grain across entire surface (taste.md §6)
            Border anodizedTextureOverlay = new Border {
                Background = UI3DFactory.GetAnodizedGrainBrush(),
                IsHitTestVisible = false
            };
            layeredChassis.Children.Add(anodizedTextureOverlay);

            // Floating In-App Completion Toast Pill (top-right / top-center over workspace)
            BuildFloatingToastOverlay(layeredChassis);

            clipShell.Child = layeredChassis;
            outerChassisFrame.Child = clipShell;
            this.Content = outerChassisFrame;

            SelectTab(0, false);
        }

        private void BuildFloatingToastOverlay(Grid host) {
            toastTranslateY = new TranslateTransform(0, -18);

            StackPanel row = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            Border checkBadge = new Border {
                Width = 16,
                Height = 16,
                CornerRadius = new CornerRadius(8),
                Background = new SolidColorBrush(Color.FromArgb(40, 52, 211, 153)),
                Margin = new Thickness(0, 0, 8, 0),
                Child = UI3DFactory.MakeVectorIcon(UI3DFactory.IconCheck, UI3DFactory.StatusOptimal, 9.5, false)
            };
            lblToastMessage = new TextBlock {
                Text = "Optimization complete",
                FontFamily = UI3DFactory.FontSans,
                FontSize = 11.0,
                FontWeight = FontWeights.Medium,
                Foreground = new SolidColorBrush(UI3DFactory.InkPrimary),
                VerticalAlignment = VerticalAlignment.Center
            };
            row.Children.Add(checkBadge);
            row.Children.Add(lblToastMessage);

            floatingToastPill = new Border {
                HorizontalAlignment = HorizontalAlignment.Right,
                VerticalAlignment = VerticalAlignment.Bottom,
                Margin = new Thickness(0, 0, 22, 18),
                CornerRadius = new CornerRadius(18),
                Padding = new Thickness(12, 7, 14, 7),
                Background = new SolidColorBrush(Color.FromArgb(245, 22, 23, 28)),
                BorderThickness = new Thickness(1),
                BorderBrush = new SolidColorBrush(UI3DFactory.BorderTopLit),
                Opacity = 0.0,
                IsHitTestVisible = false,
                RenderTransform = toastTranslateY,
                Effect = new DropShadowEffect {
                    Color = Colors.Black,
                    BlurRadius = 16,
                    ShadowDepth = 5,
                    Opacity = 0.72
                },
                Child = row
            };
            host.Children.Add(floatingToastPill);
        }

        private void ShowFloatingToast(string msg) {
            if (floatingToastPill == null) return;
            lblToastMessage.Text = msg;
            toastHideTimer.Stop();

            // 200ms EaseOutQuart enter (motion.md)
            Duration dur = new Duration(TimeSpan.FromMilliseconds(200));
            DoubleAnimation fade = new DoubleAnimation(1.0, dur) { EasingFunction = UI3DFactory.EaseOutQuart };
            DoubleAnimation slide = new DoubleAnimation(10.0, 0.0, dur) { EasingFunction = UI3DFactory.EaseOutQuart };
            floatingToastPill.BeginAnimation(UIElement.OpacityProperty, fade);
            toastTranslateY.BeginAnimation(TranslateTransform.YProperty, slide);

            toastHideTimer.Start();
        }

        private void HideFloatingToast() {
            if (floatingToastPill == null) return;
            // Exit is faster than enter: 150ms EaseOutQuart (motion.md)
            Duration dur = new Duration(TimeSpan.FromMilliseconds(150));
            DoubleAnimation fade = new DoubleAnimation(0.0, dur) { EasingFunction = UI3DFactory.EaseOutQuart };
            DoubleAnimation slide = new DoubleAnimation(8.0, dur) { EasingFunction = UI3DFactory.EaseOutQuart };
            floatingToastPill.BeginAnimation(UIElement.OpacityProperty, fade);
            toastTranslateY.BeginAnimation(TranslateTransform.YProperty, slide);
        }

        private UIElement BuildLeftStudioSidebar() {
            Border sidebarBg = new Border {
                Background = new SolidColorBrush(UI3DFactory.BgSidebar),
                Padding = new Thickness(20, 0, 20, 16)
            };

            Grid col = new Grid();
            col.RowDefinitions.Add(new RowDefinition { Height = new GridLength(52) });
            col.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            col.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            col.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            col.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            Border brandBar = new Border { Background = Brushes.Transparent };
            brandBar.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                if (e.ButtonState == MouseButtonState.Pressed) {
                    try { this.DragMove(); } catch {}
                }
            };

            StackPanel brandRow = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            brandRow.Children.Add(new Border {
                Width = 8,
                Height = 8,
                CornerRadius = new CornerRadius(2),
                Background = new SolidColorBrush(UI3DFactory.AccentOrange),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 9, 0)
            });
            brandRow.Children.Add(new TextBlock {
                Text = "PAPA",
                FontFamily = UI3DFactory.FontSans,
                FontSize = 14.5,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(UI3DFactory.InkPrimary),
                VerticalAlignment = VerticalAlignment.Center
            });
            brandRow.Children.Add(new TextBlock {
                Text = " BOOSTER",
                FontFamily = UI3DFactory.FontSans,
                FontSize = 14.5,
                FontWeight = FontWeights.Light,
                Foreground = new SolidColorBrush(UI3DFactory.InkSecondary),
                VerticalAlignment = VerticalAlignment.Center
            });
            brandRow.Children.Add(new Border {
                CornerRadius = new CornerRadius(3),
                Margin = new Thickness(8, 1, 0, 0),
                Padding = new Thickness(5, 1, 5, 1),
                Background = new SolidColorBrush(Color.FromArgb(255, 24, 25, 30)),
                BorderThickness = new Thickness(1),
                BorderBrush = new SolidColorBrush(UI3DFactory.BorderSubtle),
                VerticalAlignment = VerticalAlignment.Center,
                Child = new TextBlock {
                    Text = "3.2",
                    FontFamily = UI3DFactory.FontMono,
                    FontSize = 9.0,
                    Foreground = new SolidColorBrush(UI3DFactory.InkMuted)
                }
            });
            brandBar.Child = brandRow;
            Grid.SetRow(brandBar, 0);
            col.Children.Add(brandBar);

            reactor3D = new Reactor3DControl { Margin = new Thickness(0, 4, 0, 4) };
            Grid.SetRow(reactor3D, 1);
            col.Children.Add(reactor3D);

            StackPanel heroStats = new StackPanel {
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 2, 0, 16)
            };
            StackPanel pctRow = new StackPanel {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center
            };
            lblHeroPercent = new TextBlock {
                Text = "--",
                FontFamily = UI3DFactory.FontSans,
                FontSize = 40,
                FontWeight = FontWeights.Light,
                Foreground = new SolidColorBrush(UI3DFactory.InkPrimary),
                LineHeight = 42
            };
            pctRow.Children.Add(lblHeroPercent);
            pctRow.Children.Add(new TextBlock {
                Text = "%",
                FontFamily = UI3DFactory.FontMono,
                FontSize = 15,
                Foreground = new SolidColorBrush(UI3DFactory.InkMuted),
                VerticalAlignment = VerticalAlignment.Top,
                Margin = new Thickness(3, 8, 0, 0)
            });

            lblHeroSub = new TextBlock {
                Text = "SYSTEM MEMORY  ·  -- / -- GB",
                FontFamily = UI3DFactory.FontMono,
                FontSize = 9.5,
                Foreground = new SolidColorBrush(UI3DFactory.InkMuted),
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 2, 0, 0)
            };
            heroStats.Children.Add(pctRow);
            heroStats.Children.Add(lblHeroSub);
            Grid.SetRow(heroStats, 2);
            col.Children.Add(heroStats);

            StackPanel triggers = new StackPanel { VerticalAlignment = VerticalAlignment.Top };
            btnTurboBoost = new Button3D("Boost System", "Ctrl+Shift+B", UI3DFactory.IconBolt, true, 48) {
                Margin = new Thickness(0, 0, 0, 8)
            };
            btnTurboBoost.Clicked += delegate {
                if (settings.AudioChimeEnabled) HardwareOptimizer.PlayBoostChimeAsync();
                ExecuteBoostAsync("Manual System Boost", 0);
            };
            triggers.Children.Add(btnTurboBoost);

            Grid subKeys = new Grid();
            subKeys.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            subKeys.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(8) });
            subKeys.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            btnTrimProcs = new Button3D("Trim Procs", null, UI3DFactory.IconSliders, false, 38);
            btnTrimProcs.Clicked += delegate { ExecuteBoostAsync("Process Trim", 1); };
            Grid.SetColumn(btnTrimProcs, 0);
            subKeys.Children.Add(btnTrimProcs);

            btnCleanJunk = new Button3D("Purge Cache", null, UI3DFactory.IconTrash, false, 38);
            btnCleanJunk.Clicked += delegate { ExecuteBoostAsync("Storage & Shader Purge", 2); };
            Grid.SetColumn(btnCleanJunk, 2);
            subKeys.Children.Add(btnCleanJunk);

            triggers.Children.Add(subKeys);
            Grid.SetRow(triggers, 3);
            col.Children.Add(triggers);

            StackPanel footer = new StackPanel();
            footer.Children.Add(new Border {
                Height = 1,
                Background = new SolidColorBrush(UI3DFactory.DividerLine),
                Margin = new Thickness(0, 0, 0, 10)
            });
            footer.Children.Add(new TextBlock {
                Text = "SESSION RECLAIMED",
                FontFamily = UI3DFactory.FontMono,
                FontSize = 9.0,
                Foreground = new SolidColorBrush(UI3DFactory.InkMuted)
            });
            lblSessionSummary = new TextBlock {
                Text = "0.0 MB RAM  ·  0 Files  ·  0 Frozen",
                FontFamily = UI3DFactory.FontMono,
                FontSize = 10.5,
                Foreground = new SolidColorBrush(UI3DFactory.InkSecondary),
                Margin = new Thickness(0, 3, 0, 0)
            };
            footer.Children.Add(lblSessionSummary);
            Grid.SetRow(footer, 4);
            col.Children.Add(footer);

            sidebarBg.Child = col;
            return sidebarBg;
        }

        private UIElement BuildRightWorkspace() {
            Grid right = new Grid();
            right.RowDefinitions.Add(new RowDefinition { Height = new GridLength(52) });
            right.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1) });
            right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            right.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Border topNav = BuildTopNavHeader();
            Grid.SetRow(topNav, 0);
            right.Children.Add(topNav);

            Border hLine = new Border { Background = new SolidColorBrush(Color.FromArgb(255, 29, 30, 36)) };
            Grid.SetRow(hLine, 1);
            right.Children.Add(hLine);

            UIElement instrumentStrip = BuildInstrumentStrip();
            Grid.SetRow(instrumentStrip, 2);
            right.Children.Add(instrumentStrip);

            Grid viewHost = new Grid {
                Margin = new Thickness(20, 12, 20, 18),
                ClipToBounds = false
            };
            tabViews[0] = BuildTab0Performance();
            tabViews[1] = BuildTab1DeepClean();
            tabViews[2] = BuildTab2Automation();
            tabViews[3] = BuildTab3Diagnostics();

            for (int i = 0; i < 4; i++) viewHost.Children.Add(tabViews[i]);
            Grid.SetRow(viewHost, 3);
            right.Children.Add(viewHost);

            return right;
        }

        private static readonly double[] TabApproxWidths = new double[] { 72, 64, 66, 65 };
        private static readonly double[] TabApproxOffsets = new double[] { 0, 94, 180, 268 };

        private Border BuildTopNavHeader() {
            Border bar = new Border {
                Background = Brushes.Transparent,
                Padding = new Thickness(20, 0, 14, 0)
            };
            bar.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                if (e.ButtonState == MouseButtonState.Pressed) {
                    try { this.DragMove(); } catch {}
                }
            };

            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            // Shared-Element Gliding Underline Tab Strip
            Grid navHost = new Grid();
            StackPanel tabsRow = new StackPanel { Orientation = Orientation.Horizontal };
            string[] names = new string[] { "Performance", "Deep Clean", "Automation", "Diagnostics" };

            for (int i = 0; i < 4; i++) {
                int captured = i;
                Grid tabItem = new Grid {
                    Margin = new Thickness(0, 0, 22, 0),
                    Background = Brushes.Transparent,
                    Cursor = Cursors.Hand
                };
                tabClickTargets[i] = tabItem;

                TextBlock tb = new TextBlock {
                    Text = names[i],
                    FontFamily = UI3DFactory.FontSans,
                    FontSize = 12.0,
                    FontWeight = FontWeights.Medium,
                    VerticalAlignment = VerticalAlignment.Center
                };
                tabLabels[i] = tb;
                tabItem.Children.Add(tb);

                tabItem.MouseEnter += delegate {
                    if (activeTabIndex != captured) {
                        tabLabels[captured].Foreground = new SolidColorBrush(UI3DFactory.InkSecondary);
                    }
                };
                tabItem.MouseLeave += delegate {
                    if (activeTabIndex != captured) {
                        tabLabels[captured].Foreground = new SolidColorBrush(UI3DFactory.InkMuted);
                    }
                };
                tabItem.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                    e.Handled = true;
                    SelectTab(captured, true);
                };
                tabsRow.Children.Add(tabItem);
            }
            navHost.Children.Add(tabsRow);

            // Continuous Shared Gliding 2px Action-Orange Bar (190ms EaseInOutQuart)
            glidingUnderlineX = new TranslateTransform(0, 0);
            glidingUnderlineScaleX = new ScaleTransform(TabApproxWidths[0], 1.0);
            TransformGroup ulGroup = new TransformGroup();
            ulGroup.Children.Add(glidingUnderlineScaleX);
            ulGroup.Children.Add(glidingUnderlineX);

            glidingUnderline = new Border {
                Width = 1.0,
                Height = 2.0,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Bottom,
                Background = new SolidColorBrush(UI3DFactory.AccentOrange),
                RenderTransformOrigin = new Point(0, 0.5),
                RenderTransform = ulGroup
            };
            navHost.Children.Add(glidingUnderline);
            navHost.SizeChanged += delegate {
                if (activeTabIndex >= 0) SyncUnderlineGeometry(activeTabIndex, false);
            };

            Grid.SetColumn(navHost, 0);
            g.Children.Add(navHost);

            // Right Status Badge + Vector Window Controls
            StackPanel chrome = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };

            bool isAdmin = MemoryManager.IsAdministrator();
            StackPanel adminBadge = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
            adminBadge.Children.Add(new Ellipse {
                Width = 6,
                Height = 6,
                Fill = new SolidColorBrush(isAdmin ? UI3DFactory.StatusOptimal : UI3DFactory.StatusWarn),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 6, 0)
            });
            adminBadge.Children.Add(new TextBlock {
                Text = isAdmin ? "KERNEL ADMIN" : "ELEVATE",
                FontFamily = UI3DFactory.FontMono,
                FontSize = 9.5,
                Foreground = new SolidColorBrush(isAdmin ? UI3DFactory.InkSecondary : UI3DFactory.StatusWarn),
                VerticalAlignment = VerticalAlignment.Center
            });
            Border adminPill = new Border {
                CornerRadius = new CornerRadius(5),
                Padding = new Thickness(8, 4, 8, 4),
                Margin = new Thickness(0, 0, 8, 0),
                Background = new SolidColorBrush(Color.FromArgb(255, 18, 19, 23)),
                BorderThickness = new Thickness(1),
                BorderBrush = new SolidColorBrush(UI3DFactory.BorderSubtle),
                Child = adminBadge
            };
            if (!isAdmin) {
                adminPill.Cursor = Cursors.Hand;
                adminPill.ToolTip = "Click to relaunch with Administrator authority";
                adminPill.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                    e.Handled = true;
                    RestartAsAdmin();
                };
            }
            chrome.Children.Add(adminPill);

            StackPanel hudContent = new StackPanel { Orientation = Orientation.Horizontal };
            hudContent.Children.Add(UI3DFactory.MakeVectorIcon(UI3DFactory.IconHud, UI3DFactory.InkSecondary, 11, false));
            hudContent.Children.Add(new TextBlock {
                Text = "HUD",
                FontFamily = UI3DFactory.FontMono,
                FontSize = 9.5,
                Foreground = new SolidColorBrush(UI3DFactory.InkSecondary),
                Margin = new Thickness(5, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center
            });
            Border btnHud = MakeChromeButton(hudContent, 54, false);
            btnHud.Margin = new Thickness(0, 0, 4, 0);
            btnHud.ToolTip = "Toggle Floating In-Game Overlay";
            btnHud.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                e.Handled = true;
                ToggleMiniHud();
            };
            chrome.Children.Add(btnHud);

            Border btnMin = MakeChromeButton(UI3DFactory.MakeVectorIcon(UI3DFactory.IconMin, UI3DFactory.InkSecondary, 11, false), 28, false);
            btnMin.Margin = new Thickness(0, 0, 4, 0);
            btnMin.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                e.Handled = true;
                MinimizeOrHideToTray();
            };
            chrome.Children.Add(btnMin);

            Border btnClose = MakeChromeButton(UI3DFactory.MakeVectorIcon(UI3DFactory.IconClose, UI3DFactory.InkSecondary, 11, false), 28, true);
            btnClose.MouseLeftButtonDown += delegate(object s, MouseButtonEventArgs e) {
                e.Handled = true;
                if (settings.MinimizeToTray) MinimizeOrHideToTray();
                else ShutdownCleanly();
            };
            chrome.Children.Add(btnClose);

            Grid.SetColumn(chrome, 2);
            g.Children.Add(chrome);

            bar.Child = g;
            return bar;
        }

        private Border MakeChromeButton(UIElement icon, double w, bool isClose) {
            SolidColorBrush bg = new SolidColorBrush(Color.FromArgb(0, 255, 255, 255));
            Border b = new Border {
                Width = w,
                Height = 26,
                CornerRadius = new CornerRadius(5),
                Background = bg,
                Cursor = Cursors.Hand,
                Child = icon
            };
            b.MouseEnter += delegate {
                Color target = isClose ? Color.FromArgb(210, 185, 38, 38) : Color.FromArgb(255, 28, 30, 36);
                bg.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(target, TimeSpan.FromMilliseconds(120)));
            };
            b.MouseLeave += delegate {
                bg.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(Color.FromArgb(0, 255, 255, 255), TimeSpan.FromMilliseconds(120)));
            };
            return b;
        }

        private UIElement BuildInstrumentStrip() {
            Grid g = new Grid();
            for (int i = 0; i < 4; i++) {
                g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                if (i < 3) g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1) });
            }

            UIElement c0 = MakeInstrumentCell("AVAILABLE MEMORY", true, out lblStatAvailVal, out lblStatAvailSub, out barStatRam, out scaleBarRam, out sparkRam);
            Grid.SetColumn(c0, 0);
            g.Children.Add(c0);

            Border d1 = new Border { Background = new SolidColorBrush(UI3DFactory.DividerLine), Margin = new Thickness(0, 6, 0, 6) };
            Grid.SetColumn(d1, 1);
            g.Children.Add(d1);

            UIElement c1 = MakeInstrumentCell("CPU UTILIZATION", true, out lblStatCpuVal, out lblStatCpuSub, out barStatCpu, out scaleBarCpu, out sparkCpu);
            Grid.SetColumn(c1, 2);
            g.Children.Add(c1);

            Border d2 = new Border { Background = new SolidColorBrush(UI3DFactory.DividerLine), Margin = new Thickness(0, 6, 0, 6) };
            Grid.SetColumn(d2, 3);
            g.Children.Add(d2);

            Polyline dummy1;
            UIElement c2 = MakeInstrumentCell("KERNEL LATENCY", false, out lblStatTimerVal, out lblStatTimerSub, out barStatTimer, out scaleBarTimer, out dummy1);
            Grid.SetColumn(c2, 4);
            g.Children.Add(c2);

            Border d3 = new Border { Background = new SolidColorBrush(UI3DFactory.DividerLine), Margin = new Thickness(0, 6, 0, 6) };
            Grid.SetColumn(d3, 5);
            g.Children.Add(d3);

            Polyline dummy2;
            UIElement c3 = MakeInstrumentCell("ACTIVE PROCESSES", false, out lblStatProcVal, out lblStatProcSub, out barStatProc, out scaleBarProc, out dummy2);
            Grid.SetColumn(c3, 6);
            g.Children.Add(c3);

            Border panel = UI3DFactory.CreateMachinedPanel(g, new Thickness(0, 10, 0, 10), 10);
            panel.Margin = new Thickness(20, 16, 20, 4);
            return panel;
        }

        private UIElement MakeInstrumentCell(string label, bool withSparkline, out TextBlock valTb, out TextBlock subTb, out Border fillBar, out ScaleTransform barScale, out Polyline spark) {
            Grid cellGrid = new Grid { Margin = new Thickness(14, 0, 14, 0) };
            spark = null;

            if (withSparkline) {
                Canvas sparkCanvas = new Canvas {
                    Width = 52,
                    Height = 20,
                    HorizontalAlignment = HorizontalAlignment.Right,
                    VerticalAlignment = VerticalAlignment.Top,
                    Margin = new Thickness(0, 14, 0, 0),
                    IsHitTestVisible = false,
                    ClipToBounds = true
                };
                spark = new Polyline {
                    Stroke = new SolidColorBrush(Color.FromArgb(115, 255, 90, 31)),
                    StrokeThickness = 1.2,
                    StrokeLineJoin = PenLineJoin.Round
                };
                sparkCanvas.Children.Add(spark);
                cellGrid.Children.Add(sparkCanvas);
            }

            StackPanel sp = new StackPanel();
            sp.Children.Add(new TextBlock {
                Text = label,
                FontFamily = UI3DFactory.FontMono,
                FontSize = 9.0,
                Foreground = new SolidColorBrush(UI3DFactory.InkMuted)
            });

            valTb = new TextBlock {
                Text = "--",
                FontFamily = UI3DFactory.FontMono,
                FontSize = 18.0,
                FontWeight = FontWeights.SemiBold,
                Foreground = new SolidColorBrush(UI3DFactory.InkPrimary),
                Margin = new Thickness(0, 3, 0, 2)
            };
            sp.Children.Add(valTb);

            subTb = new TextBlock {
                Text = "--",
                FontFamily = UI3DFactory.FontSans,
                FontSize = 9.5,
                Foreground = new SolidColorBrush(UI3DFactory.InkSecondary),
                Margin = new Thickness(0, 0, 0, 7)
            };
            sp.Children.Add(subTb);

            // GPU-composited ScaleX bar (zero layout thrash!)
            Grid track = new Grid {
                Height = 2.5,
                Background = new SolidColorBrush(Color.FromArgb(255, 10, 10, 13)),
                ClipToBounds = true
            };
            barScale = new ScaleTransform(0.35, 1.0);
            fillBar = new Border {
                HorizontalAlignment = HorizontalAlignment.Stretch,
                Background = new SolidColorBrush(UI3DFactory.AccentOrange),
                RenderTransformOrigin = new Point(0, 0.5),
                RenderTransform = barScale
            };
            track.Children.Add(fillBar);
            sp.Children.Add(track);

            cellGrid.Children.Add(sp);
            return cellGrid;
        }

        private static void UpdateSparklineGeometry(Polyline poly, List<double> values, Color strokeCol) {
            if (poly == null || values.Count < 2) return;
            PointCollection pts = new PointCollection(values.Count);
            double w = 52.0;
            double h = 18.0;
            int n = values.Count;
            for (int i = 0; i < n; i++) {
                double x = (w * i) / (n - 1);
                double clamped = Math.Max(0.0, Math.Min(100.0, values[i]));
                double y = h - ((clamped / 100.0) * (h - 2.0)) - 1.0;
                pts.Add(new Point(x, y));
            }
            poly.Points = pts;
            poly.Stroke = new SolidColorBrush(Color.FromArgb(125, strokeCol.R, strokeCol.G, strokeCol.B));
        }

        private static void AnimateBarScale(ScaleTransform st, double targetRatio, bool immediate) {
            double clamped = Math.Max(0.03, Math.Min(1.0, targetRatio));
            if (immediate) {
                st.BeginAnimation(ScaleTransform.ScaleXProperty, null);
                st.ScaleX = clamped;
                return;
            }
            DoubleAnimation da = new DoubleAnimation(clamped, TimeSpan.FromMilliseconds(260)) {
                EasingFunction = UI3DFactory.EaseOutQuart
            };
            st.BeginAnimation(ScaleTransform.ScaleXProperty, da);
        }

        /// <summary>
        /// Glides the shared active tab bar (190ms EaseInOutQuart) and runs directional spatial transition + 35ms stagger!
        /// </summary>
        private void SyncUnderlineGeometry(int idx, bool animate) {
            double targetX = TabApproxOffsets[idx];
            double targetW = TabApproxWidths[idx];
            if (tabClickTargets[idx] != null && tabClickTargets[idx].ActualWidth > 10 && tabClickTargets[0] != null) {
                try {
                    Point rel = tabClickTargets[idx].TranslatePoint(new Point(0, 0), (UIElement)tabClickTargets[0].Parent);
                    targetX = rel.X;
                    targetW = tabClickTargets[idx].ActualWidth;
                } catch {}
            }

            if (animate) {
                Duration morphDur = new Duration(TimeSpan.FromMilliseconds(190));
                DoubleAnimation glideX = new DoubleAnimation(targetX, morphDur) { EasingFunction = UI3DFactory.EaseInOutQuart };
                DoubleAnimation glideW = new DoubleAnimation(targetW, morphDur) { EasingFunction = UI3DFactory.EaseInOutQuart };
                glidingUnderlineX.BeginAnimation(TranslateTransform.XProperty, glideX);
                glidingUnderlineScaleX.BeginAnimation(ScaleTransform.ScaleXProperty, glideW);
            } else {
                glidingUnderlineX.BeginAnimation(TranslateTransform.XProperty, null);
                glidingUnderlineScaleX.BeginAnimation(ScaleTransform.ScaleXProperty, null);
                glidingUnderlineX.X = targetX;
                glidingUnderlineScaleX.ScaleX = targetW;
            }
        }

        private void SelectTab(int idx, bool animate) {
            if (idx == activeTabIndex) {
                SyncUnderlineGeometry(idx, false);
                return;
            }
            int prevIdx = activeTabIndex;
            activeTabIndex = idx;

            for (int i = 0; i < 4; i++) {
                bool active = (i == idx);
                tabViews[i].Visibility = active ? Visibility.Visible : Visibility.Collapsed;
                tabLabels[i].Foreground = new SolidColorBrush(active ? UI3DFactory.InkPrimary : UI3DFactory.InkMuted);
            }

            SyncUnderlineGeometry(idx, animate && prevIdx >= 0);

            if (animate && prevIdx >= 0) {
                // Directional spatial slide + staggered children entrance (185ms EaseOutQuart)
                double dirOffset = (idx > prevIdx) ? 14.0 : -14.0;
                Grid activeGrid = tabViews[idx];
                int childStaggerIdx = 0;
                foreach (UIElement child in activeGrid.Children) {
                    TranslateTransform tt = new TranslateTransform(dirOffset, 4.0);
                    child.RenderTransform = tt;
                    child.Opacity = 0.0;

                    TimeSpan delay = TimeSpan.FromMilliseconds(childStaggerIdx * 35);
                    Duration enterDur = new Duration(TimeSpan.FromMilliseconds(185));

                    DoubleAnimation ax = new DoubleAnimation(dirOffset, 0.0, enterDur) {
                        BeginTime = delay,
                        EasingFunction = UI3DFactory.EaseOutQuart
                    };
                    DoubleAnimation ay = new DoubleAnimation(4.0, 0.0, enterDur) {
                        BeginTime = delay,
                        EasingFunction = UI3DFactory.EaseOutQuart
                    };
                    DoubleAnimation af = new DoubleAnimation(0.0, 1.0, enterDur) {
                        BeginTime = delay,
                        EasingFunction = UI3DFactory.EaseOutQuart
                    };

                    tt.BeginAnimation(TranslateTransform.XProperty, ax);
                    tt.BeginAnimation(TranslateTransform.YProperty, ay);
                    child.BeginAnimation(UIElement.OpacityProperty, af);
                    childStaggerIdx++;
                }
            }

            if (idx == 0) RefreshTopHogsList();
        }

        // Helper for backwards compatibility with VisualVerifier reflection call SelectTab(int)
        private void SelectTab(int idx) {
            SelectTab(idx, false);
        }

        // ================= TAB 0: PERFORMANCE & PROCESS SUSPENSION =================
        private Grid BuildTab0Performance() {
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.06, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1.0, GridUnitType.Star) });

            StackPanel left = new StackPanel();
            left.Children.Add(UI3DFactory.CreateSectionLabel("System & Latency Tuning"));

            ToggleSwitch3D swTimer = new ToggleSwitch3D("0.5ms Kernel Timer Lock", "Overrides 15.6ms OS tick to reduce input latency", settings.UltraTimer05ms);
            swTimer.Toggled += delegate {
                settings.UltraTimer05ms = swTimer.IsChecked;
                double ms = HardwareOptimizer.SetUltraLowLatencyTimer(settings.UltraTimer05ms);
                settings.Save(exePath);
                LogConsole(string.Format("Kernel Timer Resolution -> {0:F2} ms", ms));
                ShowFloatingToast(string.Format("Kernel Timer set to {0:F2} ms", ms));
                UpdateAllTelemetry(true);
            };
            left.Children.Add(swTimer);
            left.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D swPower = new ToggleSwitch3D("High-Frequency Power Profile", "Activates GameTurbo / Atlas full CPU clock", settings.TurboPowerPlan);
            swPower.Toggled += delegate {
                settings.TurboPowerPlan = swPower.IsChecked;
                string plan = HardwareOptimizer.ApplyGamingPowerPlan(settings.TurboPowerPlan);
                settings.Save(exePath);
                LogConsole("Power Profile -> " + plan);
                ShowFloatingToast("Power Profile: " + plan);
                UpdateAllTelemetry(true);
            };
            left.Children.Add(swPower);
            left.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D swPrio = new ToggleSwitch3D("Foreground Game Priority", "Elevates active games & emulators to High CPU", settings.AutoGamePriority);
            swPrio.Toggled += delegate { settings.AutoGamePriority = swPrio.IsChecked; settings.Save(exePath); };
            left.Children.Add(swPrio);
            left.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D swPing = new ToggleSwitch3D("Disable Nagle Packet Buffering", "Sets TCPNoDelay=1 & TcpAckFrequency=1 on NICs", settings.TcpNoDelayPing);
            swPing.Toggled += delegate {
                settings.TcpNoDelayPing = swPing.IsChecked;
                int cnt = HardwareOptimizer.ApplyTcpNoDelayOptimization(settings.TcpNoDelayPing);
                settings.Save(exePath);
                LogConsole(string.Format("TCP NoDelay -> {0} ({1} NICs)", settings.TcpNoDelayPing ? "Enabled" : "Default", cnt));
            };
            left.Children.Add(swPing);
            left.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D swSvc = new ToggleSwitch3D("64GB SvcHost Consolidation", "Groups split Windows service hosts (~25 fewer procs)", settings.GroupSvcHost);
            swSvc.Toggled += delegate {
                settings.GroupSvcHost = swSvc.IsChecked;
                ProcessTrimmer.ApplySvcHostGrouping(settings.GroupSvcHost);
                settings.Save(exePath);
            };
            left.Children.Add(swSvc);
            left.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D swIdx = new ToggleSwitch3D("Pause SysMain & Search Indexer", "Prevents background disk & page shuffling", settings.StopSysMain && settings.StopWSearch);
            swIdx.Toggled += delegate {
                settings.StopSysMain = swIdx.IsChecked;
                settings.StopWSearch = swIdx.IsChecked;
                settings.Save(exePath);
            };
            left.Children.Add(swIdx);

            Border leftCard = UI3DFactory.CreateMachinedPanel(left, new Thickness(16, 14, 16, 12), 10);
            Grid.SetColumn(leftCard, 0);
            g.Children.Add(leftCard);

            // Right: Clean De-Nested Architectural Process Table (taste.md §5: no nested box-in-box!)
            Grid right = new Grid();
            right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            right.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1) });
            right.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            right.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            Grid headerRow = new Grid { Margin = new Thickness(0, 0, 0, 8) };
            headerRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            headerRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock hLbl = UI3DFactory.CreateSectionLabel("Process Suspension");
            hLbl.Margin = new Thickness(0);
            hLbl.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(hLbl, 0);
            headerRow.Children.Add(hLbl);

            StackPanel hdrActions = new StackPanel { Orientation = Orientation.Horizontal };
            Border btnRef = MakeSmallPillButton(UI3DFactory.MakeVectorIcon(UI3DFactory.IconRefresh, UI3DFactory.InkSecondary, 10, false), "Refresh process list");
            btnRef.Margin = new Thickness(0, 0, 5, 0);
            btnRef.MouseLeftButtonUp += delegate { RefreshTopHogsList(); };
            hdrActions.Children.Add(btnRef);

            Border btnThawAll = MakeTextPillButton("Resume All", false);
            btnThawAll.MouseLeftButtonUp += delegate {
                int c = ProcessTrimmer.ResumeAllFrozenProcesses();
                LogConsole(string.Format("Resumed {0} suspended process(es).", c));
                ShowFloatingToast(string.Format("Resumed {0} suspended process(es)", c));
                RefreshTopHogsList();
                UpdateSessionLedger();
            };
            hdrActions.Children.Add(btnThawAll);
            Grid.SetColumn(hdrActions, 1);
            headerRow.Children.Add(hdrActions);

            Grid.SetRow(headerRow, 0);
            right.Children.Add(headerRow);

            Border topTableRule = new Border { Background = new SolidColorBrush(UI3DFactory.DividerLine), Margin = new Thickness(0, 0, 0, 4) };
            Grid.SetRow(topTableRule, 1);
            right.Children.Add(topTableRule);

            hogsListPanel = new StackPanel { Margin = new Thickness(0, 2, 0, 0) };
            Grid.SetRow(hogsListPanel, 2);
            right.Children.Add(hogsListPanel);

            TextBlock footNote = new TextBlock {
                Text = "Suspends threads to 0% CPU without closing windows.",
                FontFamily = UI3DFactory.FontSans,
                FontSize = 9.5,
                Foreground = new SolidColorBrush(UI3DFactory.InkMuted),
                Margin = new Thickness(0, 8, 0, 0)
            };
            Grid.SetRow(footNote, 3);
            right.Children.Add(footNote);

            Border rightCard = UI3DFactory.CreateMachinedPanel(right, new Thickness(16, 14, 16, 12), 10);
            Grid.SetColumn(rightCard, 2);
            g.Children.Add(rightCard);

            return g;
        }

        private void RefreshTopHogsList() {
            if (hogsListPanel == null) return;
            hogsListPanel.Children.Clear();

            List<ProcessTrimmer.ProcessHogItem> items = ProcessTrimmer.GetTopControllableProcesses(6);
            if (items.Count == 0) {
                hogsListPanel.Children.Add(new TextBlock {
                    Text = "No heavy user background processes detected.",
                    FontSize = 10.5,
                    Foreground = new SolidColorBrush(UI3DFactory.InkMuted),
                    Margin = new Thickness(2, 14, 2, 14)
                });
                return;
            }

            for (int i = 0; i < items.Count; i++) {
                ProcessTrimmer.ProcessHogItem captured = items[i];
                SolidColorBrush hoverBg = new SolidColorBrush(Color.FromArgb(0, 255, 255, 255));
                Border rowWrap = new Border {
                    CornerRadius = new CornerRadius(5),
                    Padding = new Thickness(6, 5, 6, 5),
                    Margin = new Thickness(-6, 0, -6, 0),
                    Background = hoverBg
                };
                rowWrap.MouseEnter += delegate {
                    hoverBg.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(Color.FromArgb(11, 255, 255, 255), TimeSpan.FromMilliseconds(110)));
                };
                rowWrap.MouseLeave += delegate {
                    hoverBg.BeginAnimation(SolidColorBrush.ColorProperty, new ColorAnimation(Color.FromArgb(0, 255, 255, 255), TimeSpan.FromMilliseconds(110)));
                };

                Grid row = new Grid();
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                row.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                string disp = captured.Name.Length > 12 ? captured.Name.Substring(0, 12) : captured.Name;
                StackPanel nameStack = new StackPanel { Orientation = Orientation.Horizontal, VerticalAlignment = VerticalAlignment.Center };
                nameStack.Children.Add(new TextBlock {
                    Text = disp,
                    FontFamily = UI3DFactory.FontSans,
                    FontSize = 11.0,
                    FontWeight = FontWeights.Medium,
                    Foreground = new SolidColorBrush(captured.IsFrozen ? UI3DFactory.AccentOrange : UI3DFactory.InkPrimary)
                });
                nameStack.Children.Add(new TextBlock {
                    Text = "  #" + captured.Pid,
                    FontFamily = UI3DFactory.FontMono,
                    FontSize = 9.5,
                    Foreground = new SolidColorBrush(UI3DFactory.InkMuted),
                    VerticalAlignment = VerticalAlignment.Center
                });
                Grid.SetColumn(nameStack, 0);
                row.Children.Add(nameStack);

                TextBlock lblMb = new TextBlock {
                    Text = string.Format("{0:F0} MB", captured.MemoryMB),
                    FontFamily = UI3DFactory.FontMono,
                    FontSize = 10.0,
                    Foreground = new SolidColorBrush(UI3DFactory.InkSecondary),
                    VerticalAlignment = VerticalAlignment.Center,
                    Margin = new Thickness(6, 0, 10, 0)
                };
                Grid.SetColumn(lblMb, 1);
                row.Children.Add(lblMb);

                Border btnFreeze = MakeTextPillButton(captured.IsFrozen ? "Resume" : "Freeze", captured.IsFrozen);
                btnFreeze.Margin = new Thickness(0, 0, 5, 0);
                btnFreeze.MouseLeftButtonUp += delegate {
                    bool nowFrozen;
                    if (ProcessTrimmer.ToggleFreezeProcess(captured.Pid, captured.Name, out nowFrozen)) {
                        LogConsole(string.Format("Process '{0}' (#{1}): {2}", captured.Name, captured.Pid, nowFrozen ? "Suspended" : "Resumed"));
                        ShowFloatingToast(string.Format("{0} #{1} {2}", captured.Name, captured.Pid, nowFrozen ? "frozen (0% CPU)" : "resumed"));
                        RefreshTopHogsList();
                        UpdateSessionLedger();
                    }
                };
                Grid.SetColumn(btnFreeze, 2);
                row.Children.Add(btnFreeze);

                Border btnKill = MakeSmallPillButton(UI3DFactory.MakeVectorIcon(UI3DFactory.IconClose, UI3DFactory.InkMuted, 8.5, false), "End Process");
                btnKill.MouseLeftButtonUp += delegate {
                    try {
                        Process.GetProcessById(captured.Pid).Kill();
                        LogConsole(string.Format("Terminated '{0}' (#{1})", captured.Name, captured.Pid));
                        ShowFloatingToast(string.Format("Terminated {0} #{1}", captured.Name, captured.Pid));
                        ThreadPool.QueueUserWorkItem(delegate {
                            Thread.Sleep(200);
                            Dispatcher.BeginInvoke(new Action(RefreshTopHogsList));
                        });
                    } catch {}
                };
                Grid.SetColumn(btnKill, 3);
                row.Children.Add(btnKill);

                rowWrap.Child = row;
                hogsListPanel.Children.Add(rowWrap);
                if (i < items.Count - 1) {
                    hogsListPanel.Children.Add(new Border {
                        Height = 1,
                        Background = new SolidColorBrush(UI3DFactory.DividerLine)
                    });
                }
            }
        }

        private Border MakeTextPillButton(string text, bool highlighted) {
            ScaleTransform st = new ScaleTransform(1.0, 1.0);
            Border b = new Border {
                CornerRadius = new CornerRadius(4),
                Padding = new Thickness(8, 2.5, 8, 2.5),
                Background = new SolidColorBrush(highlighted ? UI3DFactory.AccentOrange : UI3DFactory.GunmetalTop),
                BorderThickness = new Thickness(1),
                BorderBrush = new SolidColorBrush(highlighted ? Color.FromArgb(90, 255, 255, 255) : UI3DFactory.BorderTopLit),
                RenderTransformOrigin = new Point(0.5, 0.5),
                RenderTransform = st,
                Cursor = Cursors.Hand,
                Child = new TextBlock {
                    Text = text,
                    FontFamily = UI3DFactory.FontSans,
                    FontSize = 9.5,
                    FontWeight = FontWeights.SemiBold,
                    Foreground = new SolidColorBrush(highlighted ? Colors.White : UI3DFactory.InkPrimary)
                }
            };
            b.MouseLeftButtonDown += delegate {
                DoubleAnimation da = new DoubleAnimation(0.95, TimeSpan.FromMilliseconds(100)) { EasingFunction = UI3DFactory.EaseOutQuart };
                st.BeginAnimation(ScaleTransform.ScaleXProperty, da);
                st.BeginAnimation(ScaleTransform.ScaleYProperty, da);
            };
            b.MouseLeftButtonUp += delegate {
                DoubleAnimation da = new DoubleAnimation(1.0, TimeSpan.FromMilliseconds(120)) { EasingFunction = UI3DFactory.EaseOutQuart };
                st.BeginAnimation(ScaleTransform.ScaleXProperty, da);
                st.BeginAnimation(ScaleTransform.ScaleYProperty, da);
            };
            b.MouseLeave += delegate {
                DoubleAnimation da = new DoubleAnimation(1.0, TimeSpan.FromMilliseconds(120)) { EasingFunction = UI3DFactory.EaseOutQuart };
                st.BeginAnimation(ScaleTransform.ScaleXProperty, da);
                st.BeginAnimation(ScaleTransform.ScaleYProperty, da);
            };
            return b;
        }

        private Border MakeSmallPillButton(UIElement icon, string tooltip) {
            Border b = new Border {
                Width = 22,
                Height = 20,
                CornerRadius = new CornerRadius(4),
                Background = new SolidColorBrush(UI3DFactory.GunmetalTop),
                BorderThickness = new Thickness(1),
                BorderBrush = new SolidColorBrush(UI3DFactory.BorderTopLit),
                Cursor = Cursors.Hand,
                ToolTip = tooltip,
                Child = icon
            };
            b.MouseEnter += delegate { b.BorderBrush = new SolidColorBrush(Color.FromArgb(110, 255, 255, 255)); };
            b.MouseLeave += delegate { b.BorderBrush = new SolidColorBrush(UI3DFactory.BorderTopLit); };
            return b;
        }

        // ================= TAB 1: DEEP CLEAN =================
        private Grid BuildTab1DeepClean() {
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            StackPanel ramCol = new StackPanel();
            ramCol.Children.Add(UI3DFactory.CreateSectionLabel("Kernel Memory Regions"));

            ToggleSwitch3D tWS = new ToggleSwitch3D("Process Working Sets", "Trims idle pages across user & system apps", settings.CleanWorkingSets);
            tWS.Toggled += delegate { settings.CleanWorkingSets = tWS.IsChecked; settings.Save(exePath); };
            ramCol.Children.Add(tWS);
            ramCol.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D tSys = new ToggleSwitch3D("System File Cache", "Releases Windows NT file cache working set", settings.CleanSystemCache);
            tSys.Toggled += delegate { settings.CleanSystemCache = tSys.IsChecked; settings.Save(exePath); };
            ramCol.Children.Add(tSys);
            ramCol.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D tSb = new ToggleSwitch3D("Standby Page List", "Purges cached standby memory blocks via NT API", settings.CleanStandby);
            tSb.Toggled += delegate { settings.CleanStandby = tSb.IsChecked; settings.Save(exePath); };
            ramCol.Children.Add(tSb);
            ramCol.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D tSbLow = new ToggleSwitch3D("Low-Priority Standby", "Reclaims priority-0 background standby pages", settings.CleanStandbyLow);
            tSbLow.Toggled += delegate { settings.CleanStandbyLow = tSbLow.IsChecked; settings.Save(exePath); };
            ramCol.Children.Add(tSbLow);
            ramCol.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D tMod = new ToggleSwitch3D("Modified Page List", "Flushes dirty memory pages to disk", settings.CleanModified);
            tMod.Toggled += delegate { settings.CleanModified = tMod.IsChecked; settings.Save(exePath); };
            ramCol.Children.Add(tMod);
            ramCol.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D tComb = new ToggleSwitch3D("Page Combining", "De-duplicates identical physical RAM blocks", settings.CleanCombine);
            tComb.Toggled += delegate { settings.CleanCombine = tComb.IsChecked; settings.Save(exePath); };
            ramCol.Children.Add(tComb);

            Border leftCard = UI3DFactory.CreateMachinedPanel(ramCol, new Thickness(16, 14, 16, 12), 10);
            Grid.SetColumn(leftCard, 0);
            g.Children.Add(leftCard);

            Grid rightRoot = new Grid();
            rightRoot.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            rightRoot.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            TextBlock junkTitle = UI3DFactory.CreateSectionLabel("Storage, Browser & App Caches");
            Grid.SetRow(junkTitle, 0);
            rightRoot.Children.Add(junkTitle);

            StackPanel junkCol = new StackPanel { Margin = new Thickness(6, 0, 10, 0) };

            ToggleSwitch3D jRec = new ToggleSwitch3D("Windows Recycle Bin", "Silently empties deleted items across drives", settings.CleanRecycleBin);
            jRec.Toggled += delegate { settings.CleanRecycleBin = jRec.IsChecked; settings.Save(exePath); };
            junkCol.Children.Add(jRec);
            junkCol.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D jUser = new ToggleSwitch3D("User Temp (%TEMP%)", "Purges unlocked files in AppData\\Local\\Temp", settings.CleanUserTemp);
            jUser.Toggled += delegate { settings.CleanUserTemp = jUser.IsChecked; settings.Save(exePath); };
            junkCol.Children.Add(jUser);
            junkCol.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D jSys = new ToggleSwitch3D("System Temp (Windows\\Temp)", "Removes OS temporary installer & log artifacts", settings.CleanSystemTemp);
            jSys.Toggled += delegate { settings.CleanSystemTemp = jSys.IsChecked; settings.Save(exePath); };
            junkCol.Children.Add(jSys);
            junkCol.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D jPref = new ToggleSwitch3D("Prefetch Execution Cache", "Clears stale C:\\Windows\\Prefetch traces", settings.CleanPrefetch);
            jPref.Toggled += delegate { settings.CleanPrefetch = jPref.IsChecked; settings.Save(exePath); };
            junkCol.Children.Add(jPref);
            junkCol.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D jShader = new ToggleSwitch3D("DirectX & GPU Shader Cache", "Clears D3DSCache & DXCache to fix shader stutter", settings.CleanShaderCache);
            jShader.Toggled += delegate { settings.CleanShaderCache = jShader.IsChecked; settings.Save(exePath); };
            junkCol.Children.Add(jShader);
            junkCol.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D jBrowser = new ToggleSwitch3D("Browser Cache (Brave/Chrome/Edge/FF)", "Clears web, code & GPU cache; keeps logins safe", settings.CleanBrowserCache);
            jBrowser.Toggled += delegate { settings.CleanBrowserCache = jBrowser.IsChecked; settings.Save(exePath); };
            junkCol.Children.Add(jBrowser);
            junkCol.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D jWinApps = new ToggleSwitch3D("Windows & Desktop App Caches", "Purges Store/UWP, WebView2 & app caches", settings.CleanWindowsAppCache);
            jWinApps.Toggled += delegate { settings.CleanWindowsAppCache = jWinApps.IsChecked; settings.Save(exePath); };
            junkCol.Children.Add(jWinApps);
            junkCol.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D jDns = new ToggleSwitch3D("DNS Resolver, WER & Updates", "Flushes DNS cache, crash dumps & updates", settings.CleanDnsAndCache);
            jDns.Toggled += delegate { settings.CleanDnsAndCache = jDns.IsChecked; settings.Save(exePath); };
            junkCol.Children.Add(jDns);

            ScrollViewer junkScroll = new ScrollViewer {
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
                Margin = new Thickness(-6, 0, -10, 0),
                Content = junkCol
            };
            try {
                string sbXaml =
                    "<Style xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\" " +
                    "xmlns:x=\"http://schemas.microsoft.com/winfx/2006/xaml\" TargetType=\"ScrollBar\">" +
                    "<Setter Property=\"Width\" Value=\"6\"/>" +
                    "<Setter Property=\"MinWidth\" Value=\"6\"/>" +
                    "<Setter Property=\"Background\" Value=\"Transparent\"/>" +
                    "<Setter Property=\"Template\"><Setter.Value>" +
                    "<ControlTemplate TargetType=\"ScrollBar\">" +
                    "<Track x:Name=\"PART_Track\" IsDirectionReversed=\"True\">" +
                    "<Track.Thumb><Thumb><Thumb.Template><ControlTemplate TargetType=\"Thumb\">" +
                    "<Border Background=\"#3A3D48\" CornerRadius=\"3\" Margin=\"1,2,0,2\"/>" +
                    "</ControlTemplate></Thumb.Template></Thumb></Track.Thumb>" +
                    "</Track></ControlTemplate></Setter.Value></Setter></Style>";
                Style darkSbStyle = (Style)System.Windows.Markup.XamlReader.Parse(sbXaml);
                junkScroll.Resources.Add(typeof(System.Windows.Controls.Primitives.ScrollBar), darkSbStyle);
            } catch {}

            Grid.SetRow(junkScroll, 1);
            rightRoot.Children.Add(junkScroll);

            Border rightCard = UI3DFactory.CreateMachinedPanel(rightRoot, new Thickness(16, 14, 16, 12), 10);
            Grid.SetColumn(rightCard, 2);
            g.Children.Add(rightCard);

            return g;
        }

        // ================= TAB 2: AUTOMATION =================
        private Grid BuildTab2Automation() {
            Grid g = new Grid();
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(12) });
            g.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            StackPanel autoCol = new StackPanel();
            autoCol.Children.Add(UI3DFactory.CreateSectionLabel("Autonomous Daemon"));

            ToggleSwitch3D swTimer = new ToggleSwitch3D("Periodic Auto-Clean", "Runs background optimization on fixed interval", settings.AutoCleanTimerEnabled);
            swTimer.Toggled += delegate {
                settings.AutoCleanTimerEnabled = swTimer.IsChecked;
                if (trayAutoItem != null) trayAutoItem.Checked = settings.AutoCleanTimerEnabled;
                settings.Save(exePath);
            };
            autoCol.Children.Add(swTimer);

            int initIntIdx = Array.IndexOf(IntervalMinutesValues, settings.AutoCleanIntervalMinutes);
            if (initIntIdx < 0) initIntIdx = 4;
            OptionStepper3D stepInterval = new OptionStepper3D(IntervalLabels, initIntIdx, 74);
            stepInterval.SelectionChanged += delegate {
                settings.AutoCleanIntervalMinutes = IntervalMinutesValues[stepInterval.SelectedIndex];
                secondsUntilAutoClean = settings.AutoCleanIntervalMinutes * 60;
                settings.Save(exePath);
            };

            lblAutoCountdown = new TextBlock {
                Text = "NEXT  --:--",
                FontFamily = UI3DFactory.FontMono,
                FontSize = 10.5,
                Foreground = new SolidColorBrush(UI3DFactory.AccentOrange),
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(12, 0, 0, 0)
            };

            StackPanel intRow = new StackPanel { Orientation = Orientation.Horizontal, Margin = new Thickness(0, 4, 0, 8) };
            intRow.Children.Add(stepInterval);
            intRow.Children.Add(lblAutoCountdown);
            autoCol.Children.Add(intRow);
            autoCol.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D swThresh = new ToggleSwitch3D("Memory Pressure Trigger", "Auto-purges when RAM load exceeds threshold", settings.AutoCleanThresholdEnabled);
            swThresh.Toggled += delegate { settings.AutoCleanThresholdEnabled = swThresh.IsChecked; settings.Save(exePath); };
            autoCol.Children.Add(swThresh);

            int initThIdx = Array.IndexOf(ThresholdValues, settings.AutoCleanThresholdPercent);
            if (initThIdx < 0) initThIdx = 3;
            OptionStepper3D stepThresh = new OptionStepper3D(ThresholdLabels, initThIdx, 74) { Margin = new Thickness(0, 4, 0, 8) };
            stepThresh.SelectionChanged += delegate {
                settings.AutoCleanThresholdPercent = ThresholdValues[stepThresh.SelectedIndex];
                settings.Save(exePath);
            };
            autoCol.Children.Add(stepThresh);
            autoCol.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D swBrowsers = new ToggleSwitch3D("Include Browsers in Trim", "Terminates Brave / Chrome / Edge during Trim", settings.CloseBrowsers);
            swBrowsers.Toggled += delegate { settings.CloseBrowsers = swBrowsers.IsChecked; settings.Save(exePath); };
            autoCol.Children.Add(swBrowsers);

            Border leftCard = UI3DFactory.CreateMachinedPanel(autoCol, new Thickness(16, 14, 16, 12), 10);
            Grid.SetColumn(leftCard, 0);
            g.Children.Add(leftCard);

            StackPanel hkCol = new StackPanel();
            hkCol.Children.Add(UI3DFactory.CreateSectionLabel("Shortcuts & System Integration"));

            ToggleSwitch3D swHk = new ToggleSwitch3D("In-Game Global Shortcut", "Triggers full boost inside fullscreen games", settings.GlobalHotkeyEnabled);
            swHk.Toggled += delegate {
                settings.GlobalHotkeyEnabled = swHk.IsChecked;
                settings.Save(exePath);
                UpdateGlobalHotkeyRegistration();
            };
            hkCol.Children.Add(swHk);

            OptionStepper3D stepHk = new OptionStepper3D(HotkeyLabels, settings.HotkeyPresetIndex, 108) { Margin = new Thickness(0, 4, 0, 6) };
            stepHk.SelectionChanged += delegate {
                settings.HotkeyPresetIndex = stepHk.SelectedIndex;
                settings.Save(exePath);
                UpdateGlobalHotkeyRegistration();
            };
            hkCol.Children.Add(stepHk);
            hkCol.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D swChime = new ToggleSwitch3D("Acoustic Confirmation Tone", "Plays subtle two-tone chime on boost", settings.AudioChimeEnabled);
            swChime.Toggled += delegate { settings.AudioChimeEnabled = swChime.IsChecked; settings.Save(exePath); };
            hkCol.Children.Add(swChime);
            hkCol.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D swTray = new ToggleSwitch3D("Keep Alive in System Tray", "Minimizes to taskbar tray instead of quitting", settings.MinimizeToTray);
            swTray.Toggled += delegate { settings.MinimizeToTray = swTray.IsChecked; settings.Save(exePath); };
            hkCol.Children.Add(swTray);
            hkCol.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D swBoot = new ToggleSwitch3D("Launch at Windows Sign-In", "Starts silently in background tray on boot", settings.StartWithWindows);
            swBoot.Toggled += delegate { settings.StartWithWindows = swBoot.IsChecked; settings.Save(exePath); };
            hkCol.Children.Add(swBoot);
            hkCol.Children.Add(UI3DFactory.CreateHairline());

            ToggleSwitch3D swToast = new ToggleSwitch3D("Tray Completion Alerts", "Displays reclaimed memory notification", settings.ShowNotifications);
            swToast.Toggled += delegate { settings.ShowNotifications = swToast.IsChecked; settings.Save(exePath); };
            hkCol.Children.Add(swToast);

            Border rightCard = UI3DFactory.CreateMachinedPanel(hkCol, new Thickness(16, 14, 16, 12), 10);
            Grid.SetColumn(rightCard, 2);
            g.Children.Add(rightCard);

            return g;
        }

        // ================= TAB 3: DIAGNOSTICS =================
        private Grid BuildTab3Diagnostics() {
            Grid host = new Grid();
            Grid panel = new Grid();
            panel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            panel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            Grid topRow = new Grid { Margin = new Thickness(0, 0, 0, 6) };
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            topRow.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TextBlock title = UI3DFactory.CreateSectionLabel("Event & Kernel Log");
            title.Margin = new Thickness(0);
            title.VerticalAlignment = VerticalAlignment.Center;
            Grid.SetColumn(title, 0);
            topRow.Children.Add(title);

            StackPanel btns = new StackPanel { Orientation = Orientation.Horizontal };
            Border btnCopy = MakeTextPillButton("Copy", false);
            btnCopy.Margin = new Thickness(0, 0, 6, 0);
            btnCopy.MouseLeftButtonUp += delegate {
                try {
                    Clipboard.SetText(txtConsole.Text);
                    ShowFloatingToast("Diagnostic log copied to clipboard");
                } catch {}
            };
            btns.Children.Add(btnCopy);

            Border btnClear = MakeTextPillButton("Clear", false);
            btnClear.MouseLeftButtonUp += delegate { txtConsole.Clear(); };
            btns.Children.Add(btnClear);
            Grid.SetColumn(btns, 1);
            topRow.Children.Add(btns);

            Grid.SetRow(topRow, 0);
            panel.Children.Add(topRow);

            TextBlock specStrip = new TextBlock {
                Text = HardwareOptimizer.GetCpuModelName(),
                FontFamily = UI3DFactory.FontMono,
                FontSize = 10.0,
                Foreground = new SolidColorBrush(UI3DFactory.InkSecondary),
                Margin = new Thickness(0, 0, 0, 8)
            };
            Grid.SetRow(specStrip, 1);
            panel.Children.Add(specStrip);

            txtConsole = new TextBox {
                IsReadOnly = true,
                TextWrapping = TextWrapping.Wrap,
                VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                FontFamily = UI3DFactory.FontMono,
                FontSize = 10.0,
                Foreground = new SolidColorBrush(UI3DFactory.InkSecondary)
            };

            Border well = UI3DFactory.CreateRecessedWell(txtConsole, new Thickness(10, 8, 10, 8), 8);
            Grid.SetRow(well, 2);
            panel.Children.Add(well);

            host.Children.Add(UI3DFactory.CreateMachinedPanel(panel, new Thickness(16, 14, 16, 14), 10));
            return host;
        }

        private void InitSystemTray() {
            trayMenu = new WinForms.ContextMenuStrip();
            trayMenu.Items.Add("Boost System (Full)", null, delegate {
                Dispatcher.BeginInvoke(new Action(delegate { ExecuteBoostAsync("Tray Boost", 0); }));
            });
            trayMenu.Items.Add("Trim Processes", null, delegate {
                Dispatcher.BeginInvoke(new Action(delegate { ExecuteBoostAsync("Tray Process Trim", 1); }));
            });
            trayMenu.Items.Add("Purge Storage & Shaders", null, delegate {
                Dispatcher.BeginInvoke(new Action(delegate { ExecuteBoostAsync("Tray Cache Purge", 2); }));
            });
            trayMenu.Items.Add(new WinForms.ToolStripSeparator());

            trayMenu.Items.Add("Toggle Floating HUD", null, delegate {
                Dispatcher.BeginInvoke(new Action(ToggleMiniHud));
            });

            trayAutoItem = new WinForms.ToolStripMenuItem("Periodic Auto-Clean") {
                Checked = settings.AutoCleanTimerEnabled
            };
            trayAutoItem.Click += delegate {
                Dispatcher.BeginInvoke(new Action(delegate {
                    settings.AutoCleanTimerEnabled = !settings.AutoCleanTimerEnabled;
                    trayAutoItem.Checked = settings.AutoCleanTimerEnabled;
                    settings.Save(exePath);
                }));
            };
            trayMenu.Items.Add(trayAutoItem);

            trayMenu.Items.Add(new WinForms.ToolStripSeparator());
            trayMenu.Items.Add("Open PAPA ka Booster", null, delegate {
                Dispatcher.BeginInvoke(new Action(RestoreFromTray));
            });
            trayMenu.Items.Add("Exit", null, delegate {
                Dispatcher.BeginInvoke(new Action(ShutdownCleanly));
            });

            trayIcon = new WinForms.NotifyIcon {
                Text = "PAPA ka Booster",
                ContextMenuStrip = trayMenu,
                Visible = true
            };

            try {
                string icoPath = System.IO.Path.Combine(System.IO.Path.GetDirectoryName(exePath), "icon.ico");
                if (File.Exists(icoPath)) trayIcon.Icon = new Drawing.Icon(icoPath);
                else trayIcon.Icon = Drawing.Icon.ExtractAssociatedIcon(exePath);
            } catch {
                trayIcon.Icon = Drawing.SystemIcons.Application;
            }

            trayIcon.DoubleClick += delegate {
                Dispatcher.BeginInvoke(new Action(RestoreFromTray));
            };
        }

        private void ToggleMiniHud() {
            if (miniHud == null) {
                miniHud = new MiniHudWindow();
                miniHud.BoostRequested += delegate {
                    if (settings.AudioChimeEnabled) HardwareOptimizer.PlayBoostChimeAsync();
                    ExecuteBoostAsync("HUD Boost", 0);
                };
                miniHud.IsVisibleChanged += delegate {
                    if (miniHud.IsVisible) FpsMonitor.Start();
                    else FpsMonitor.Stop();
                };
            }
            if (miniHud.IsVisible) {
                miniHud.Hide();
            } else {
                FpsMonitor.Start();
                miniHud.ShowAnimated();
                UpdateAllTelemetry(true);
            }
        }

        private void MinimizeOrHideToTray() {
            if (settings.MinimizeToTray) {
                this.Hide();
                ShowBalloon("PAPA ka Booster", "Active in background tray. Shortcut: " + HotkeyLabels[settings.HotkeyPresetIndex]);
            } else {
                this.WindowState = WindowState.Minimized;
            }
        }

        private void RestoreFromTray() {
            bool wasHidden = !this.IsVisible || this.WindowState == WindowState.Minimized;
            this.Show();
            this.WindowState = WindowState.Normal;
            this.Activate();
            if (wasHidden) PlayChassisEntrance();
            UpdateAllTelemetry(true);
        }

        private void ShutdownCleanly() {
            try { if (windowHwnd != IntPtr.Zero) UnregisterHotKey(windowHwnd, HOTKEY_ID); } catch {}
            try { if (settings.UltraTimer05ms) HardwareOptimizer.SetUltraLowLatencyTimer(false); } catch {}
            try { ProcessTrimmer.ResumeAllFrozenProcesses(); } catch {}
            try { FpsMonitor.Stop(); } catch {}
            try { if (miniHud != null) miniHud.Close(); } catch {}
            try {
                if (trayIcon != null) {
                    trayIcon.Visible = false;
                    trayIcon.Dispose();
                }
            } catch {}
            Application.Current.Shutdown();
        }

        private void OnTelemetryTick(object sender, EventArgs e) {
            tickCounter++;
            UpdateAllTelemetry(false);

            if (settings.AutoGamePriority && (tickCounter % 5 == 0) && !isCleaning) {
                ThreadPool.QueueUserWorkItem(delegate {
                    List<string> gameLogs = ProcessTrimmer.BoostActiveGamePriorities();
                    if (gameLogs.Count > 0) {
                        Dispatcher.BeginInvoke(new Action(delegate {
                            foreach (string gl in gameLogs) LogConsole(gl);
                        }));
                    }
                });
            }

            if (this.IsVisible && activeTabIndex == 0 && (tickCounter % 6 == 0) && !isCleaning) {
                RefreshTopHogsList();
            }

            if (settings.AutoCleanTimerEnabled && !isCleaning) {
                secondsUntilAutoClean--;
                if (secondsUntilAutoClean <= 0) {
                    secondsUntilAutoClean = settings.AutoCleanIntervalMinutes * 60;
                    ExecuteBoostAsync("Scheduled Auto-Clean (" + settings.AutoCleanIntervalMinutes + "m)", 0);
                }
                int mins = secondsUntilAutoClean / 60;
                int secs = secondsUntilAutoClean % 60;
                if (lblAutoCountdown != null) {
                    lblAutoCountdown.Text = string.Format("NEXT  {0:D2}:{1:D2}", mins, secs);
                }
            } else if (lblAutoCountdown != null) {
                lblAutoCountdown.Text = "STANDBY";
            }

            if (settings.AutoCleanThresholdEnabled && !isCleaning) {
                MemoryManager.MEMORYSTATUSEX mem = MemoryManager.GetMemoryStatus();
                if (mem.dwMemoryLoad >= (uint)settings.AutoCleanThresholdPercent) {
                    if ((DateTime.UtcNow - lastThresholdCleanTime).TotalSeconds >= 90) {
                        lastThresholdCleanTime = DateTime.UtcNow;
                        ExecuteBoostAsync("High Memory Trigger (>" + settings.AutoCleanThresholdPercent + "%)", 0);
                    }
                }
            }
        }

        private void UpdateAllTelemetry(bool forceVisuals) {
            try {
                MemoryManager.MEMORYSTATUSEX mem = MemoryManager.GetMemoryStatus();
                uint ramLoad = mem.dwMemoryLoad;
                double totalGB = mem.ullTotalPhys / 1073741824.0;
                double availGB = mem.ullAvailPhys / 1073741824.0;
                double usedGB = totalGB - availGB;

                double totalPfGB = mem.ullTotalPageFile / 1073741824.0;
                double availPfGB = mem.ullAvailPageFile / 1073741824.0;
                double usedPfGB = totalPfGB - availPfGB;

                int cpuPct = HardwareOptimizer.GetCpuUsagePercent();
                double timerMs = HardwareOptimizer.GetCurrentTimerResolutionMs();

                histRam.Add(ramLoad);
                if (histRam.Count > 28) histRam.RemoveAt(0);
                histCpu.Add(cpuPct);
                if (histCpu.Count > 28) histCpu.RemoveAt(0);

                Process[] procs = Process.GetProcesses();
                int procCount = procs.Length;
                int threadCount = 0;
                bool showVisuals = forceVisuals || (this.IsVisible && this.WindowState != WindowState.Minimized);
                if (showVisuals) {
                    foreach (Process p in procs) {
                        try { threadCount += p.Threads.Count; } catch {}
                    }
                }

                if (showVisuals) {
                    reactor3D.UpdateCoreState(ramLoad, isCleaning);

                    AnimateHeroRamTo(ramLoad, forceVisuals && displayedHeroRam < 0);
                    lblHeroSub.Text = string.Format("MEMORY LOAD  ·  {0:F1} / {1:F1} GB", usedGB, totalGB);

                    // Cell 0: Available Memory + Live Sparkline
                    lblStatAvailVal.Text = string.Format("{0:F2} GB", availGB);
                    lblStatAvailSub.Text = string.Format("Pagefile {0:F1} GB", usedPfGB);
                    Color ramCol = ramLoad >= 82 ? UI3DFactory.StatusCritical : UI3DFactory.AccentOrange;
                    barStatRam.Background = new SolidColorBrush(ramCol);
                    AnimateBarScale(scaleBarRam, ramLoad / 100.0, forceVisuals);
                    UpdateSparklineGeometry(sparkRam, histRam, ramCol);

                    // Cell 1: CPU Load + Live Sparkline
                    lblStatCpuVal.Text = cpuPct + "%";
                    lblStatCpuSub.Text = cpuPct <= 25 ? "Low utilization" : (cpuPct <= 70 ? "Moderate load" : "High utilization");
                    Color cpuCol = cpuPct >= 85 ? UI3DFactory.StatusCritical : UI3DFactory.InkPrimary;
                    barStatCpu.Background = new SolidColorBrush(cpuCol);
                    AnimateBarScale(scaleBarCpu, cpuPct / 100.0, forceVisuals);
                    UpdateSparklineGeometry(sparkCpu, histCpu, UI3DFactory.InkSecondary);

                    // Cell 2: Kernel Latency & Power Plan
                    lblStatTimerVal.Text = string.Format("{0:F2} ms", timerMs);
                    if (forceVisuals || tickCounter <= 1 || tickCounter % 5 == 1) {
                        string plan = HardwareOptimizer.GetActivePowerPlanName();
                        if (plan.Length > 18) plan = plan.Substring(0, 18);
                        lblStatTimerSub.Text = plan;
                    }
                    barStatTimer.Background = new SolidColorBrush(timerMs <= 1.05 ? UI3DFactory.StatusOptimal : UI3DFactory.InkMuted);
                    AnimateBarScale(scaleBarTimer, timerMs <= 1.05 ? 0.96 : 0.28, forceVisuals);

                    // Cell 3: Active Processes
                    lblStatProcVal.Text = procCount.ToString();
                    lblStatProcSub.Text = string.Format("{0:N0} threads", threadCount);
                    barStatProc.Background = new SolidColorBrush(procCount <= 90 ? UI3DFactory.StatusOptimal : (procCount <= 120 ? UI3DFactory.InkPrimary : UI3DFactory.StatusCritical));
                    AnimateBarScale(scaleBarProc, procCount / 180.0, forceVisuals);
                }

                if (miniHud != null && miniHud.IsVisible) {
                    int fps = FpsMonitor.GetCurrentFps();
                    miniHud.UpdateMetrics(fps, ramLoad, cpuPct, timerMs, procCount);
                }

                UpdateSessionLedger();

                string trayTxt = string.Format("PAPA Booster: {0}% RAM · {1}% CPU · {2}P", ramLoad, cpuPct, procCount);
                if (trayTxt.Length > 63) trayTxt = trayTxt.Substring(0, 63);
                trayIcon.Text = trayTxt;
            } catch {}
        }

        private void UpdateSessionLedger() {
            if (lblSessionSummary != null) {
                lblSessionSummary.Text = string.Format("{0:F1} MB RAM  ·  {1} Files  ·  {2} Frozen",
                    settings.TotalSessionFreedMB, settings.TotalSessionJunkFiles, ProcessTrimmer.FrozenCount);
            }
        }

        private void ExecuteBoostAsync(string triggerName, int mode) {
            if (isCleaning) return;
            isCleaning = true;

            btnTurboBoost.SetBusy(true, "Optimizing...");
            btnTrimProcs.SetBusy(true, "Working...");
            btnCleanJunk.SetBusy(true, "Purging...");
            if (reactor3D != null) reactor3D.UpdateCoreState(50, true);

            ThreadPool.QueueUserWorkItem(delegate {
                Stopwatch sw = Stopwatch.StartNew();

                if (mode == 1) {
                    ProcessTrimmer.ProcessTrimResult pRes = ProcessTrimmer.PerformProcessTrim(
                        settings.GroupSvcHost, settings.StopSysMain, settings.StopWSearch, settings.KillBloatApps, settings.CloseBrowsers);
                    sw.Stop();

                    Dispatcher.BeginInvoke(new Action(delegate {
                        FinishBoostUI();
                        LogConsole(string.Format("--- {0} ({1} ms) ---", triggerName, sw.ElapsedMilliseconds));
                        foreach (string d in pRes.Details) LogConsole("  " + d);
                        LogConsole(string.Format("Processes: {0} -> {1}", pRes.InitialProcessCount, pRes.FinalProcessCount));
                        RefreshTopHogsList();
                        string msg = string.Format("Processes trimmed ({0} → {1}) in {2} ms", pRes.InitialProcessCount, pRes.FinalProcessCount, sw.ElapsedMilliseconds);
                        ShowFloatingToast(msg);
                        if (settings.ShowNotifications) ShowBalloon("Processes Trimmed", msg);
                    }));
                } else if (mode == 2) {
                    JunkCleaner.JunkCleanResult jRes = JunkCleaner.PerformJunkClean(
                        settings.CleanRecycleBin, settings.CleanUserTemp, settings.CleanSystemTemp,
                        settings.CleanPrefetch, settings.CleanShaderCache, settings.CleanDnsAndCache,
                        settings.CleanBrowserCache, settings.CleanWindowsAppCache);
                    sw.Stop();

                    Dispatcher.BeginInvoke(new Action(delegate {
                        settings.TotalSessionJunkFiles += jRes.TotalDeletedFiles;
                        FinishBoostUI();
                        LogConsole(string.Format("--- {0} ({1} ms) ---", triggerName, sw.ElapsedMilliseconds));
                        foreach (string d in jRes.Details) LogConsole("  " + d);
                        LogConsole(string.Format("Removed {0} files ({1:F2} MB reclaimed).", jRes.TotalDeletedFiles, jRes.TotalFreedMB));
                        string msg = string.Format("Purged {0} cache files ({1:F1} MB)", jRes.TotalDeletedFiles, jRes.TotalFreedMB);
                        ShowFloatingToast(msg);
                        if (settings.ShowNotifications) ShowBalloon("Storage & Shaders Purged", msg);
                    }));
                } else {
                    MemoryManager.CleanResult res = MemoryManager.PerformFullClean(settings);
                    sw.Stop();

                    Dispatcher.BeginInvoke(new Action(delegate {
                        settings.TotalSessionFreedMB += res.FreedRAM_MB;
                        settings.TotalSessionJunkFiles += res.JunkFilesCount;
                        FinishBoostUI();
                        if (reactor3D != null) reactor3D.TriggerShockwavePulse();
                        LogConsole(string.Format("--- {0} ({1} ms) ---", triggerName, sw.ElapsedMilliseconds));
                        foreach (string d in res.Details) LogConsole("  " + d);
                        LogConsole(string.Format("Reclaimed {0:F1} MB RAM ({1}% -> {2}%) · {3} files · Procs {4} -> {5}",
                            res.FreedRAM_MB, res.BeforeLoad, res.AfterLoad, res.JunkFilesCount, res.BeforeProcs, res.AfterProcs));
                        RefreshTopHogsList();
                        string msg = string.Format("Reclaimed {0:F1} MB RAM ({1}% → {2}%) · {3} files",
                            res.FreedRAM_MB, res.BeforeLoad, res.AfterLoad, res.JunkFilesCount);
                        ShowFloatingToast(msg);
                        if (settings.ShowNotifications) ShowBalloon("System Boost Complete", msg);
                    }));
                }
            });
        }

        private void FinishBoostUI() {
            isCleaning = false;
            btnTurboBoost.SetBusy(false, "");
            btnTrimProcs.SetBusy(false, "");
            btnCleanJunk.SetBusy(false, "");
            UpdateAllTelemetry(false);
        }

        private void LogConsole(string message) {
            if (txtConsole == null) return;
            string line = string.Format("[{0}] {1}\r\n", DateTime.Now.ToString("HH:mm:ss"), message);
            txtConsole.AppendText(line);
            txtConsole.ScrollToEnd();
        }

        private void ShowBalloon(string title, string body) {
            try {
                if (trayIcon != null && trayIcon.Visible) {
                    trayIcon.ShowBalloonTip(2500, title, body, WinForms.ToolTipIcon.None);
                }
            } catch {}
        }

        private void RestartAsAdmin() {
            try {
                ProcessStartInfo psi = new ProcessStartInfo {
                    FileName = exePath,
                    UseShellExecute = true,
                    Verb = "runas"
                };
                Process.Start(psi);
                ShutdownCleanly();
            } catch {}
        }
    }
}

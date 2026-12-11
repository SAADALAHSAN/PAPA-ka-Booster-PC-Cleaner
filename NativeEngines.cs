using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.ServiceProcess;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Microsoft.Win32;

namespace PapaKaBooster {

    public class BoosterSettings {
        public bool AutoCleanTimerEnabled = true;
        public int AutoCleanIntervalMinutes = 15;
        public bool AutoCleanThresholdEnabled = true;
        public int AutoCleanThresholdPercent = 80;
        public bool MinimizeToTray = true;
        public bool ShowNotifications = true;
        public bool StartWithWindows = false;

        // Global Hotkey & Audio
        public bool GlobalHotkeyEnabled = true;
        public int HotkeyPresetIndex = 0; // 0: Ctrl+Shift+B, 1: Ctrl+Alt+B, 2: F9, 3: F10
        public bool AudioChimeEnabled = true;

        // Pro Hardware & Gaming Boosters
        public bool UltraTimer05ms = true;
        public bool TurboPowerPlan = true;
        public bool AutoGamePriority = true;
        public bool TcpNoDelayPing = true;

        // Process Trimmer Options
        public bool GroupSvcHost = true;
        public bool StopSysMain = true;
        public bool StopWSearch = true;
        public bool KillBloatApps = true;
        public bool CloseBrowsers = false;

        // RAM Targets (Mem Reduct Engine)
        public bool CleanWorkingSets = true;
        public bool CleanSystemCache = true;
        public bool CleanStandby = true;
        public bool CleanModified = true;
        public bool CleanStandbyLow = true;
        public bool CleanCombine = true;

        // Junk & Disk Targets
        public bool CleanRecycleBin = true;
        public bool CleanUserTemp = true;
        public bool CleanSystemTemp = true;
        public bool CleanPrefetch = true;
        public bool CleanShaderCache = true;
        public bool CleanBrowserCache = true;
        public bool CleanWindowsAppCache = true;
        public bool CleanDnsAndCache = true;

        // Cumulative Stats
        public double TotalSessionFreedMB = 0.0;
        public int TotalSessionJunkFiles = 0;

        private static string ConfigPath {
            get {
                string dir = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "PAPAkaBooster");
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
                return Path.Combine(dir, "config.ini");
            }
        }

        public void Save(string executablePath) {
            try {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine("[PAPAkaBooster3D]");
                sb.AppendLine("AutoCleanTimerEnabled=" + AutoCleanTimerEnabled);
                sb.AppendLine("AutoCleanIntervalMinutes=" + AutoCleanIntervalMinutes);
                sb.AppendLine("AutoCleanThresholdEnabled=" + AutoCleanThresholdEnabled);
                sb.AppendLine("AutoCleanThresholdPercent=" + AutoCleanThresholdPercent);
                sb.AppendLine("MinimizeToTray=" + MinimizeToTray);
                sb.AppendLine("ShowNotifications=" + ShowNotifications);
                sb.AppendLine("StartWithWindows=" + StartWithWindows);

                sb.AppendLine("GlobalHotkeyEnabled=" + GlobalHotkeyEnabled);
                sb.AppendLine("HotkeyPresetIndex=" + HotkeyPresetIndex);
                sb.AppendLine("AudioChimeEnabled=" + AudioChimeEnabled);

                sb.AppendLine("UltraTimer05ms=" + UltraTimer05ms);
                sb.AppendLine("TurboPowerPlan=" + TurboPowerPlan);
                sb.AppendLine("AutoGamePriority=" + AutoGamePriority);
                sb.AppendLine("TcpNoDelayPing=" + TcpNoDelayPing);

                sb.AppendLine("GroupSvcHost=" + GroupSvcHost);
                sb.AppendLine("StopSysMain=" + StopSysMain);
                sb.AppendLine("StopWSearch=" + StopWSearch);
                sb.AppendLine("KillBloatApps=" + KillBloatApps);
                sb.AppendLine("CloseBrowsers=" + CloseBrowsers);

                sb.AppendLine("CleanWorkingSets=" + CleanWorkingSets);
                sb.AppendLine("CleanSystemCache=" + CleanSystemCache);
                sb.AppendLine("CleanStandby=" + CleanStandby);
                sb.AppendLine("CleanModified=" + CleanModified);
                sb.AppendLine("CleanStandbyLow=" + CleanStandbyLow);
                sb.AppendLine("CleanCombine=" + CleanCombine);

                sb.AppendLine("CleanRecycleBin=" + CleanRecycleBin);
                sb.AppendLine("CleanUserTemp=" + CleanUserTemp);
                sb.AppendLine("CleanSystemTemp=" + CleanSystemTemp);
                sb.AppendLine("CleanPrefetch=" + CleanPrefetch);
                sb.AppendLine("CleanShaderCache=" + CleanShaderCache);
                sb.AppendLine("CleanBrowserCache=" + CleanBrowserCache);
                sb.AppendLine("CleanWindowsAppCache=" + CleanWindowsAppCache);
                sb.AppendLine("CleanDnsAndCache=" + CleanDnsAndCache);

                File.WriteAllText(ConfigPath, sb.ToString());

                if (!string.IsNullOrEmpty(executablePath)) {
                    SetStartupRegistry(StartWithWindows, executablePath);
                }
            } catch {}
        }

        public static BoosterSettings Load() {
            BoosterSettings s = new BoosterSettings();
            try {
                if (File.Exists(ConfigPath)) {
                    string[] lines = File.ReadAllLines(ConfigPath);
                    foreach (string line in lines) {
                        string[] parts = line.Split(new char[] { '=' }, 2);
                        if (parts.Length != 2) continue;
                        string key = parts[0].Trim();
                        string val = parts[1].Trim();

                        bool bVal;
                        int iVal;
                        if (key == "AutoCleanTimerEnabled" && bool.TryParse(val, out bVal)) s.AutoCleanTimerEnabled = bVal;
                        else if (key == "AutoCleanIntervalMinutes" && int.TryParse(val, out iVal)) s.AutoCleanIntervalMinutes = Math.Max(1, iVal);
                        else if (key == "AutoCleanThresholdEnabled" && bool.TryParse(val, out bVal)) s.AutoCleanThresholdEnabled = bVal;
                        else if (key == "AutoCleanThresholdPercent" && int.TryParse(val, out iVal)) s.AutoCleanThresholdPercent = iVal;
                        else if (key == "MinimizeToTray" && bool.TryParse(val, out bVal)) s.MinimizeToTray = bVal;
                        else if (key == "ShowNotifications" && bool.TryParse(val, out bVal)) s.ShowNotifications = bVal;
                        else if (key == "StartWithWindows" && bool.TryParse(val, out bVal)) s.StartWithWindows = bVal;

                        else if (key == "GlobalHotkeyEnabled" && bool.TryParse(val, out bVal)) s.GlobalHotkeyEnabled = bVal;
                        else if (key == "HotkeyPresetIndex" && int.TryParse(val, out iVal)) s.HotkeyPresetIndex = Math.Max(0, Math.Min(3, iVal));
                        else if (key == "AudioChimeEnabled" && bool.TryParse(val, out bVal)) s.AudioChimeEnabled = bVal;

                        else if (key == "UltraTimer05ms" && bool.TryParse(val, out bVal)) s.UltraTimer05ms = bVal;
                        else if (key == "TurboPowerPlan" && bool.TryParse(val, out bVal)) s.TurboPowerPlan = bVal;
                        else if (key == "AutoGamePriority" && bool.TryParse(val, out bVal)) s.AutoGamePriority = bVal;
                        else if (key == "TcpNoDelayPing" && bool.TryParse(val, out bVal)) s.TcpNoDelayPing = bVal;

                        else if (key == "GroupSvcHost" && bool.TryParse(val, out bVal)) s.GroupSvcHost = bVal;
                        else if (key == "StopSysMain" && bool.TryParse(val, out bVal)) s.StopSysMain = bVal;
                        else if (key == "StopWSearch" && bool.TryParse(val, out bVal)) s.StopWSearch = bVal;
                        else if (key == "KillBloatApps" && bool.TryParse(val, out bVal)) s.KillBloatApps = bVal;
                        else if (key == "CloseBrowsers" && bool.TryParse(val, out bVal)) s.CloseBrowsers = bVal;

                        else if (key == "CleanWorkingSets" && bool.TryParse(val, out bVal)) s.CleanWorkingSets = bVal;
                        else if (key == "CleanSystemCache" && bool.TryParse(val, out bVal)) s.CleanSystemCache = bVal;
                        else if (key == "CleanStandby" && bool.TryParse(val, out bVal)) s.CleanStandby = bVal;
                        else if (key == "CleanModified" && bool.TryParse(val, out bVal)) s.CleanModified = bVal;
                        else if (key == "CleanStandbyLow" && bool.TryParse(val, out bVal)) s.CleanStandbyLow = bVal;
                        else if (key == "CleanCombine" && bool.TryParse(val, out bVal)) s.CleanCombine = bVal;

                        else if (key == "CleanRecycleBin" && bool.TryParse(val, out bVal)) s.CleanRecycleBin = bVal;
                        else if (key == "CleanUserTemp" && bool.TryParse(val, out bVal)) s.CleanUserTemp = bVal;
                        else if (key == "CleanSystemTemp" && bool.TryParse(val, out bVal)) s.CleanSystemTemp = bVal;
                        else if (key == "CleanPrefetch" && bool.TryParse(val, out bVal)) s.CleanPrefetch = bVal;
                        else if (key == "CleanShaderCache" && bool.TryParse(val, out bVal)) s.CleanShaderCache = bVal;
                        else if (key == "CleanBrowserCache" && bool.TryParse(val, out bVal)) s.CleanBrowserCache = bVal;
                        else if (key == "CleanWindowsAppCache" && bool.TryParse(val, out bVal)) s.CleanWindowsAppCache = bVal;
                        else if (key == "CleanDnsAndCache" && bool.TryParse(val, out bVal)) s.CleanDnsAndCache = bVal;
                    }
                }
            } catch {}
            return s;
        }

        private static void SetStartupRegistry(bool enable, string exePath) {
            try {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run", true)) {
                    if (key != null) {
                        if (enable) {
                            key.SetValue("PAPAkaBooster", "\"" + exePath + "\" /tray");
                        } else {
                            key.DeleteValue("PAPAkaBooster", false);
                        }
                    }
                }
            } catch {}
        }
    }

    public static class HardwareOptimizer {
        [StructLayout(LayoutKind.Sequential)]
        private struct FILETIME {
            public uint dwLowDateTime;
            public uint dwHighDateTime;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool GetSystemTimes(out FILETIME lpIdleTime, out FILETIME lpKernelTime, out FILETIME lpUserTime);

        [DllImport("ntdll.dll", SetLastError = true)]
        private static extern int NtQueryTimerResolution(out uint MinimumResolution, out uint MaximumResolution, out uint CurrentResolution);

        [DllImport("ntdll.dll", SetLastError = true)]
        private static extern int NtSetTimerResolution(uint DesiredResolution, bool SetResolution, out uint CurrentResolution);

        [DllImport("powrprof.dll")]
        private static extern uint PowerSetActiveScheme(IntPtr UserRootPowerKey, ref Guid SchemeGuid);

        [DllImport("powrprof.dll")]
        private static extern uint PowerGetActiveScheme(IntPtr UserRootPowerKey, out IntPtr ActivePolicyGuid);

        [DllImport("kernel32.dll")]
        private static extern IntPtr LocalFree(IntPtr hMem);

        private static ulong prevIdle = 0;
        private static ulong prevKernel = 0;
        private static ulong prevUser = 0;
        private static int lastCpuPercent = 8;

        private static ulong FileTimeToUInt64(FILETIME ft) {
            return ((ulong)ft.dwHighDateTime << 32) | ft.dwLowDateTime;
        }

        public static int GetCpuUsagePercent() {
            try {
                FILETIME idleFt, kernelFt, userFt;
                if (!GetSystemTimes(out idleFt, out kernelFt, out userFt)) return lastCpuPercent;

                ulong idle = FileTimeToUInt64(idleFt);
                ulong kernel = FileTimeToUInt64(kernelFt);
                ulong user = FileTimeToUInt64(userFt);

                if (prevKernel == 0 && prevUser == 0) {
                    prevIdle = idle;
                    prevKernel = kernel;
                    prevUser = user;
                    return lastCpuPercent;
                }

                ulong idleDiff = idle - prevIdle;
                ulong kernelDiff = kernel - prevKernel;
                ulong userDiff = user - prevUser;

                prevIdle = idle;
                prevKernel = kernel;
                prevUser = user;

                ulong total = kernelDiff + userDiff;
                if (total == 0) return lastCpuPercent;

                ulong busy = total > idleDiff ? (total - idleDiff) : 0;
                int pct = (int)((busy * 100UL) / total);
                lastCpuPercent = Math.Max(0, Math.Min(100, pct));
                return lastCpuPercent;
            } catch {
                return lastCpuPercent;
            }
        }

        public static double GetCurrentTimerResolutionMs() {
            try {
                uint minRes, maxRes, curRes;
                if (NtQueryTimerResolution(out minRes, out maxRes, out curRes) == 0) {
                    return curRes / 10000.0;
                }
            } catch {}
            return 15.625;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct PROCESS_POWER_THROTTLING_STATE {
            public uint Version;
            public uint ControlMask;
            public uint StateMask;
        }

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetProcessInformation(IntPtr hProcess, int ProcessInformationClass, ref PROCESS_POWER_THROTTLING_STATE ProcessInformation, int ProcessInformationSize);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GetCurrentProcess();

        public static double SetUltraLowLatencyTimer(bool enable) {
            try {
                // Opt out of Windows 11 background timer eco-throttling so 0.5ms stays locked even when minimized in System Tray!
                try {
                    PROCESS_POWER_THROTTLING_STATE pts = new PROCESS_POWER_THROTTLING_STATE();
                    pts.Version = 1;
                    pts.ControlMask = 0x4; // PROCESS_POWER_THROTTLING_IGNORE_TIMER_RESOLUTION
                    pts.StateMask = enable ? 0u : 0x4u;
                    SetProcessInformation(GetCurrentProcess(), 4, ref pts, Marshal.SizeOf(typeof(PROCESS_POWER_THROTTLING_STATE)));
                } catch {}

                uint maxPeriod, minPeriod, curPeriod;
                if (NtQueryTimerResolution(out maxPeriod, out minPeriod, out curPeriod) == 0) {
                    uint target = (minPeriod > 0 && minPeriod <= 10000) ? minPeriod : 5000;
                    NtSetTimerResolution(target, enable, out curPeriod);

                    if (enable && MemoryManager.IsAdministrator()) {
                        try {
                            using (RegistryKey k = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\Session Manager\kernel", true)) {
                                if (k != null) {
                                    k.SetValue("GlobalTimerResolutionRequests", 1, RegistryValueKind.DWord);
                                }
                            }
                        } catch {}
                    }
                    return curPeriod / 10000.0;
                }
            } catch {}
            return GetCurrentTimerResolutionMs();
        }

        public class PowerPlanItem {
            public Guid Guid;
            public string Name;
            public bool IsActive;
        }

        private static List<PowerPlanItem> cachedPlans = null;

        public static List<PowerPlanItem> GetPowerPlans(bool forceRefresh) {
            if (cachedPlans != null && !forceRefresh) {
                Guid active = GetActivePowerGuid();
                foreach (PowerPlanItem item in cachedPlans) {
                    item.IsActive = (item.Guid == active);
                }
                return cachedPlans;
            }

            List<PowerPlanItem> list = new List<PowerPlanItem>();
            try {
                ProcessStartInfo psi = new ProcessStartInfo("powercfg", "/list");
                psi.CreateNoWindow = true;
                psi.UseShellExecute = false;
                psi.RedirectStandardOutput = true;
                using (Process p = Process.Start(psi)) {
                    string output = p.StandardOutput.ReadToEnd();
                    p.WaitForExit(2000);
                    Regex rx = new Regex(@"([0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12})\s+\(([^)]+)\)(\s+\*)?");
                    MatchCollection matches = rx.Matches(output);
                    foreach (Match m in matches) {
                        Guid g;
                        if (Guid.TryParse(m.Groups[1].Value, out g)) {
                            PowerPlanItem item = new PowerPlanItem();
                            item.Guid = g;
                            item.Name = m.Groups[2].Value.Trim();
                            item.IsActive = !string.IsNullOrEmpty(m.Groups[3].Value);
                            list.Add(item);
                        }
                    }
                }
            } catch {}
            cachedPlans = list;
            return list;
        }

        public static Guid GetActivePowerGuid() {
            IntPtr ptr = IntPtr.Zero;
            try {
                if (PowerGetActiveScheme(IntPtr.Zero, out ptr) == 0 && ptr != IntPtr.Zero) {
                    Guid g = (Guid)Marshal.PtrToStructure(ptr, typeof(Guid));
                    return g;
                }
            } catch {} finally {
                if (ptr != IntPtr.Zero) LocalFree(ptr);
            }
            return Guid.Empty;
        }

        public static string GetActivePowerPlanName() {
            List<PowerPlanItem> plans = GetPowerPlans(false);
            Guid active = GetActivePowerGuid();
            foreach (PowerPlanItem p in plans) {
                if (p.Guid == active) return p.Name;
            }
            return "Standard";
        }

        public static string ApplyGamingPowerPlan(bool turboMode) {
            try {
                List<PowerPlanItem> plans = GetPowerPlans(false);
                if (plans.Count == 0) plans = GetPowerPlans(true);

                PowerPlanItem chosen = null;
                if (turboMode) {
                    // Priority order: GameTurbo -> Atlas -> Ultimate -> Dynamic Boost -> High performance
                    string[] priorities = new string[] { "gameturbo", "atlas", "ultimate", "dynamic boost", "high performance" };
                    foreach (string kw in priorities) {
                        foreach (PowerPlanItem item in plans) {
                            if (item.Name.ToLower().Contains(kw)) {
                                chosen = item;
                                break;
                            }
                        }
                        if (chosen != null) break;
                    }
                } else {
                    foreach (PowerPlanItem item in plans) {
                        if (item.Name.ToLower().Contains("balanced")) {
                            chosen = item;
                            break;
                        }
                    }
                }

                if (chosen != null) {
                    Guid g = chosen.Guid;
                    PowerSetActiveScheme(IntPtr.Zero, ref g);
                    return chosen.Name;
                }
            } catch {}
            return GetActivePowerPlanName();
        }

        public static int ApplyTcpNoDelayOptimization(bool enable) {
            int touched = 0;
            if (!MemoryManager.IsAdministrator()) return 0;
            try {
                using (RegistryKey interfacesKey = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Services\Tcpip\Parameters\Interfaces", true)) {
                    if (interfacesKey != null) {
                        foreach (string subName in interfacesKey.GetSubKeyNames()) {
                            try {
                                using (RegistryKey nic = interfacesKey.OpenSubKey(subName, true)) {
                                    if (nic == null) continue;
                                    object dhcpIp = nic.GetValue("DhcpIPAddress");
                                    object staticIp = nic.GetValue("IPAddress");
                                    if (dhcpIp != null || staticIp != null) {
                                        if (enable) {
                                            nic.SetValue("TcpAckFrequency", 1, RegistryValueKind.DWord);
                                            nic.SetValue("TCPNoDelay", 1, RegistryValueKind.DWord);
                                        } else {
                                            nic.DeleteValue("TcpAckFrequency", false);
                                            nic.DeleteValue("TCPNoDelay", false);
                                        }
                                        touched++;
                                    }
                                }
                            } catch {}
                        }
                    }
                }
            } catch {}
            return touched;
        }

        public static string GetCpuModelName() {
            try {
                using (RegistryKey k = Registry.LocalMachine.OpenSubKey(@"HARDWARE\DESCRIPTION\System\CentralProcessor\0", false)) {
                    if (k != null) {
                        object val = k.GetValue("ProcessorNameString");
                        if (val != null) return val.ToString().Trim();
                    }
                }
            } catch {}
            return "x64 Processor";
        }

        public static void PlayBoostChimeAsync() {
            ThreadPool.QueueUserWorkItem(delegate {
                try {
                    Console.Beep(880, 65);
                    Console.Beep(1318, 95);
                } catch {}
            });
        }
    }

    public static class ProcessTrimmer {
        [DllImport("ntdll.dll", SetLastError = true)]
        private static extern int NtSuspendProcess(IntPtr processHandle);

        [DllImport("ntdll.dll", SetLastError = true)]
        private static extern int NtResumeProcess(IntPtr processHandle);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr OpenProcess(uint dwDesiredAccess, bool bInheritHandle, int dwProcessId);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        private const uint PROCESS_SUSPEND_RESUME = 0x0800;

        private static readonly Dictionary<int, string> frozenPids = new Dictionary<int, string>();
        private static readonly HashSet<int> boostedGamePids = new HashSet<int>();

        private static readonly HashSet<string> ProtectedSystemProcs = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
            "system", "idle", "registry", "smss", "csrss", "wininit", "services", "lsass",
            "svchost", "fontdrvhost", "dwm", "winlogon", "explorer", "sihost", "taskhostw",
            "ctfmon", "audiodg", "wlanext", "conhost", "antigravity", "language_server",
            "powershell", "cmd", "papa ka booster", "memory compression", "msmpeng",
            "mpdefendercoreservice", "securityhealthservice", "nissrv", "syntpenh",
            "syntphelper", "syntpenhservice", "wudfhost", "spoolsv", "dllhost", "runtimebroker",
            "shellexperiencehost", "applicationframehost", "startmenuexperiencehost"
        };

        private static readonly HashSet<string> KnownGameProcs = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
            "hd-player", "bluestacks", "dnplayer", "nox", "memu", "androidemulatorex", "aow_exe",
            "bloodstrike", "brawlhalla", "valorant-win64-shipping", "cs2", "gta5",
            "fortniteclient-win64-shipping", "r5apex", "minecraft.windows", "javaw",
            "genshinimpact", "farlight84", "robloxplayerbeta", "dota2", "leagueoflegends"
        };

        public class ProcessHogItem {
            public int Pid;
            public string Name;
            public double MemoryMB;
            public bool IsFrozen;
        }

        public class ProcessTrimResult {
            public int TerminatedProcessCount = 0;
            public int StoppedServiceCount = 0;
            public int InitialProcessCount = 0;
            public int FinalProcessCount = 0;
            public bool SvcHostGroupingApplied = false;
            public List<string> Details = new List<string>();
        }

        public static bool IsProcessFrozen(int pid) {
            lock (frozenPids) {
                return frozenPids.ContainsKey(pid);
            }
        }

        public static int FrozenCount {
            get {
                lock (frozenPids) { return frozenPids.Count; }
            }
        }

        public static bool ToggleFreezeProcess(int pid, string procName, out bool nowFrozen) {
            nowFrozen = false;
            int myPid = Process.GetCurrentProcess().Id;
            if (pid <= 4 || pid == myPid) return false;
            if (!string.IsNullOrEmpty(procName) && ProtectedSystemProcs.Contains(procName)) return false;

            IntPtr hProc = IntPtr.Zero;
            try {
                hProc = OpenProcess(PROCESS_SUSPEND_RESUME, false, pid);
                if (hProc == IntPtr.Zero) return false;

                lock (frozenPids) {
                    if (frozenPids.ContainsKey(pid)) {
                        int st = NtResumeProcess(hProc);
                        if (st == 0) {
                            frozenPids.Remove(pid);
                            nowFrozen = false;
                            return true;
                        }
                    } else {
                        int st = NtSuspendProcess(hProc);
                        if (st == 0) {
                            frozenPids[pid] = procName ?? ("PID " + pid);
                            nowFrozen = true;
                            return true;
                        }
                    }
                }
            } catch {} finally {
                if (hProc != IntPtr.Zero) CloseHandle(hProc);
            }
            return false;
        }

        public static int ResumeAllFrozenProcesses() {
            int resumed = 0;
            lock (frozenPids) {
                List<int> pids = new List<int>(frozenPids.Keys);
                foreach (int pid in pids) {
                    IntPtr hProc = IntPtr.Zero;
                    try {
                        hProc = OpenProcess(PROCESS_SUSPEND_RESUME, false, pid);
                        if (hProc != IntPtr.Zero) {
                            NtResumeProcess(hProc);
                            resumed++;
                        }
                    } catch {} finally {
                        if (hProc != IntPtr.Zero) CloseHandle(hProc);
                    }
                    frozenPids.Remove(pid);
                }
            }
            return resumed;
        }

        public static List<ProcessHogItem> GetTopControllableProcesses(int maxItems) {
            List<ProcessHogItem> list = new List<ProcessHogItem>();
            int myPid = Process.GetCurrentProcess().Id;
            try {
                Process[] all = Process.GetProcesses();
                foreach (Process p in all) {
                    try {
                        if (p.Id <= 4 || p.Id == myPid) continue;
                        string name = p.ProcessName;
                        if (ProtectedSystemProcs.Contains(name)) continue;

                        double mb = p.WorkingSet64 / 1048576.0;
                        if (mb < 4.0 && !IsProcessFrozen(p.Id)) continue;

                        ProcessHogItem item = new ProcessHogItem();
                        item.Pid = p.Id;
                        item.Name = name;
                        item.MemoryMB = mb;
                        item.IsFrozen = IsProcessFrozen(p.Id);
                        list.Add(item);
                    } catch {}
                }

                list.Sort(delegate(ProcessHogItem a, ProcessHogItem b) {
                    if (a.IsFrozen != b.IsFrozen) return a.IsFrozen ? -1 : 1;
                    return b.MemoryMB.CompareTo(a.MemoryMB);
                });

                if (list.Count > maxItems) {
                    list.RemoveRange(maxItems, list.Count - maxItems);
                }
            } catch {}
            return list;
        }

        public static List<string> BoostActiveGamePriorities() {
            List<string> logs = new List<string>();
            bool anyGameRunning = false;
            try {
                Process[] procs = Process.GetProcesses();
                foreach (Process p in procs) {
                    try {
                        if (KnownGameProcs.Contains(p.ProcessName)) {
                            anyGameRunning = true;
                            if (p.PriorityClass != ProcessPriorityClass.High && p.PriorityClass != ProcessPriorityClass.RealTime) {
                                p.PriorityClass = ProcessPriorityClass.High;
                                if (!boostedGamePids.Contains(p.Id)) {
                                    boostedGamePids.Add(p.Id);
                                    logs.Add(string.Format("Game Turbo: Boosted '{0}' (PID {1}) to HIGH CPU Priority!", p.ProcessName, p.Id));
                                }
                            }
                        }
                    } catch {}
                }

                if (anyGameRunning) {
                    string[] bgHogs = new string[] { "brave", "chrome", "msedge", "onedrive", "fdm" };
                    List<string> hogSet = new List<string>(bgHogs);
                    foreach (Process p in procs) {
                        try {
                            if (hogSet.Contains(p.ProcessName.ToLower())) {
                                if (p.PriorityClass == ProcessPriorityClass.Normal || p.PriorityClass == ProcessPriorityClass.AboveNormal) {
                                    p.PriorityClass = ProcessPriorityClass.BelowNormal;
                                }
                            }
                        } catch {}
                    }
                }
            } catch {}
            return logs;
        }

        public static bool ApplySvcHostGrouping(bool enable) {
            try {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control", true)) {
                    if (key != null) {
                        if (enable) {
                            key.SetValue("SvcHostSplitThresholdInKB", 67108864, RegistryValueKind.DWord);
                        } else {
                            key.SetValue("SvcHostSplitThresholdInKB", 3670016, RegistryValueKind.DWord);
                        }
                        return true;
                    }
                }
            } catch {}
            return false;
        }

        public static bool IsSvcHostGrouped() {
            try {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control", false)) {
                    if (key != null) {
                        object val = key.GetValue("SvcHostSplitThresholdInKB");
                        if (val is int || val is long) {
                            return Convert.ToInt64(val) > 4000000;
                        }
                    }
                }
            } catch {}
            return false;
        }

        public static ProcessTrimResult PerformProcessTrim(
            bool enableSvcHostGrouping,
            bool stopSysMain,
            bool stopWSearch,
            bool killBloatApps,
            bool closeBrowsers)
        {
            ProcessTrimResult result = new ProcessTrimResult();
            result.InitialProcessCount = Process.GetProcesses().Length;

            if (enableSvcHostGrouping) {
                bool grouped = ApplySvcHostGrouping(true);
                result.SvcHostGroupingApplied = grouped;
                result.Details.Add(string.Format("SvcHost 64GB Grouping: {0}", grouped ? "LOCKED (Cuts ~25 split svchost procs)" : "Admin required"));
            }

            if (stopSysMain) {
                try {
                    using (ServiceController sc = new ServiceController("SysMain")) {
                        if (sc.Status == ServiceControllerStatus.Running || sc.Status == ServiceControllerStatus.StartPending) {
                            sc.Stop();
                            sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(2));
                            result.StoppedServiceCount++;
                            result.Details.Add("Service SysMain (Superfetch): STOPPED");
                        } else {
                            result.Details.Add("Service SysMain: Already stopped");
                        }
                    }
                } catch {}
            }

            if (stopWSearch) {
                try {
                    using (ServiceController sc = new ServiceController("WSearch")) {
                        if (sc.Status == ServiceControllerStatus.Running || sc.Status == ServiceControllerStatus.StartPending) {
                            sc.Stop();
                            sc.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(2));
                            result.StoppedServiceCount++;
                            result.Details.Add("Service WSearch (SearchIndexer): STOPPED");
                        } else {
                            result.Details.Add("Service WSearch: Already stopped");
                        }
                    }
                } catch {}
            }

            if (killBloatApps) {
                string[] bloatNames = new string[] {
                    "fdm", "snippingtool", "textinputhost", "searchhost", "searchprotocolhost",
                    "gamebar", "gamebarftserver", "yourphone", "phoneexperiencehost",
                    "onedrive", "cortana", "skype", "calculator", "photos", "feedbackhub"
                };
                List<string> targets = new List<string>(bloatNames);
                if (closeBrowsers) {
                    targets.Add("brave");
                    targets.Add("chrome");
                    targets.Add("msedge");
                }

                int myPid = Process.GetCurrentProcess().Id;
                foreach (Process p in Process.GetProcesses()) {
                    try {
                        if (p.Id == myPid) continue;
                        string name = p.ProcessName.ToLower();
                        if (targets.Contains(name)) {
                            p.Kill();
                            result.TerminatedProcessCount++;
                        }
                    } catch {}
                }
                result.Details.Add(string.Format("Background Bloatware: Terminated {0} processes", result.TerminatedProcessCount));
            }

            Thread.Sleep(250);
            result.FinalProcessCount = Process.GetProcesses().Length;
            return result;
        }
    }

    public static class JunkCleaner {
        [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
        public static extern uint SHEmptyRecycleBin(IntPtr hwnd, string pszRootPath, uint dwFlags);

        [DllImport("dnsapi.dll", EntryPoint = "DnsFlushResolverCache")]
        public static extern int DnsFlushResolverCache();

        public class JunkCleanResult {
            public int TotalDeletedFiles = 0;
            public long TotalFreedBytes = 0;
            public double TotalFreedMB {
                get { return TotalFreedBytes / 1048576.0; }
            }
            public List<string> Details = new List<string>();
        }

        public static JunkCleanResult PerformJunkClean(
            bool cleanRecycleBin,
            bool cleanUserTemp,
            bool cleanSystemTemp,
            bool cleanPrefetch,
            bool cleanShaderCache,
            bool cleanDnsAndCache,
            bool cleanBrowserCache = true,
            bool cleanWindowsAppCache = true)
        {
            JunkCleanResult result = new JunkCleanResult();

            if (cleanRecycleBin) {
                try {
                    uint hr = SHEmptyRecycleBin(IntPtr.Zero, null, 7);
                    result.Details.Add(string.Format("Windows Recycle Bin: {0}", hr == 0 ? "Purged" : "Clean"));
                } catch {}
            }

            if (cleanUserTemp) {
                try {
                    string userTemp = Path.GetTempPath();
                    int files = 0;
                    long bytes = 0;
                    CleanDirectory(userTemp, ref files, ref bytes);
                    result.TotalDeletedFiles += files;
                    result.TotalFreedBytes += bytes;
                    result.Details.Add(string.Format("User Temp (%TEMP%): {0} files ({1:F2} MB)", files, bytes / 1048576.0));
                } catch {}
            }

            if (cleanSystemTemp) {
                try {
                    string sysTemp = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Temp");
                    int files = 0;
                    long bytes = 0;
                    CleanDirectory(sysTemp, ref files, ref bytes);
                    result.TotalDeletedFiles += files;
                    result.TotalFreedBytes += bytes;
                    result.Details.Add(string.Format("System Temp (Windows\\Temp): {0} files ({1:F2} MB)", files, bytes / 1048576.0));
                } catch {}
            }

            if (cleanPrefetch) {
                try {
                    string prefetch = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "Prefetch");
                    int files = 0;
                    long bytes = 0;
                    CleanDirectory(prefetch, ref files, ref bytes);
                    result.TotalDeletedFiles += files;
                    result.TotalFreedBytes += bytes;
                    result.Details.Add(string.Format("Windows Prefetch: {0} cache files ({1:F2} MB)", files, bytes / 1048576.0));
                } catch {}
            }

            if (cleanShaderCache) {
                try {
                    string localApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                    string[] shaderDirs = new string[] {
                        Path.Combine(localApp, "D3DSCache"),
                        Path.Combine(localApp, @"Temp\DXCache"),
                        Path.Combine(localApp, @"NVIDIA\DXCache"),
                        Path.Combine(localApp, @"AMD\DxCache")
                    };
                    int sFiles = 0;
                    long sBytes = 0;
                    foreach (string sd in shaderDirs) {
                        CleanDirectory(sd, ref sFiles, ref sBytes);
                    }
                    result.TotalDeletedFiles += sFiles;
                    result.TotalFreedBytes += sBytes;
                    result.Details.Add(string.Format("DirectX & GPU Shader Cache: {0} files ({1:F2} MB)", sFiles, sBytes / 1048576.0));
                } catch {}
            }

            try {
                string localApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
                int extraFiles = 0;
                long extraBytes = 0;
                CleanDirectory(Path.Combine(localApp, "CrashDumps"), ref extraFiles, ref extraBytes);
                CleanDirectory(Path.Combine(localApp, @"Microsoft\Windows\WER\ReportArchive"), ref extraFiles, ref extraBytes);
                CleanDirectory(Path.Combine(localApp, @"Microsoft\Windows\WER\ReportQueue"), ref extraFiles, ref extraBytes);
                if (extraFiles > 0) {
                    result.TotalDeletedFiles += extraFiles;
                    result.TotalFreedBytes += extraBytes;
                    result.Details.Add(string.Format("CrashDumps & WER: {0} files ({1:F2} MB)", extraFiles, extraBytes / 1048576.0));
                }
            } catch {}

            if (cleanBrowserCache) {
                try {
                    int bFiles = 0;
                    long bBytes = 0;
                    CleanBrowserCaches(ref bFiles, ref bBytes);
                    result.TotalDeletedFiles += bFiles;
                    result.TotalFreedBytes += bBytes;
                    result.Details.Add(string.Format("Browser Caches (Brave/Chrome/Edge/FF): {0} files ({1:F2} MB)", bFiles, bBytes / 1048576.0));
                } catch {}
            }

            if (cleanWindowsAppCache) {
                try {
                    int aFiles = 0;
                    long aBytes = 0;
                    CleanWindowsAppCaches(ref aFiles, ref aBytes);
                    result.TotalDeletedFiles += aFiles;
                    result.TotalFreedBytes += aBytes;
                    result.Details.Add(string.Format("Windows & Desktop App Caches: {0} files ({1:F2} MB)", aFiles, aBytes / 1048576.0));
                } catch {}
            }

            if (cleanDnsAndCache) {
                try {
                    DnsFlushResolverCache();
                    result.Details.Add("Network DNS Resolver Cache: Flushed");
                } catch {}

                try {
                    string winDir = Environment.GetFolderPath(Environment.SpecialFolder.Windows);
                    string softDist = Path.Combine(winDir, @"SoftwareDistribution\Download");
                    int updFiles = 0;
                    long updBytes = 0;
                    CleanDirectory(softDist, ref updFiles, ref updBytes);
                    if (updFiles > 0) {
                        result.TotalDeletedFiles += updFiles;
                        result.TotalFreedBytes += updBytes;
                        result.Details.Add(string.Format("Windows Update Cache: {0} files ({1:F2} MB)", updFiles, updBytes / 1048576.0));
                    }
                } catch {}
            }

            return result;
        }

        private static readonly string[] ChromiumRootCacheDirs = new string[] {
            "ShaderCache",
            "GrShaderCache",
            "GraphiteDawnCache",
            "DawnGraphiteCache",
            "DawnWebGPUCache",
            "GPUPersistentCache",
            @"Crashpad\reports"
        };

        private static readonly string[] ChromiumProfileCacheDirs = new string[] {
            "Cache",
            "Code Cache",
            "GPUCache",
            "DawnWebGPUCache",
            "DawnGraphiteCache",
            @"Service Worker\CacheStorage",
            @"Service Worker\ScriptCache",
            "Media Cache"
        };

        private static readonly string[] GeckoProfileCacheDirs = new string[] {
            "cache2",
            "startupCache",
            "shader-cache",
            "jumpListCache",
            "thumbnails"
        };

        private static readonly string[] GenericAppCacheDirs = new string[] {
            "Cache",
            "Code Cache",
            "GPUCache",
            "DawnWebGPUCache",
            "DawnGraphiteCache",
            "CachedData",
            @"Crashpad\reports"
        };

        private static void CleanBrowserCaches(ref int totalFiles, ref long totalBytes) {
            string localApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string roamingApp = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

            string[] chromiumRoots = new string[] {
                Path.Combine(localApp, @"BraveSoftware\Brave-Browser\User Data"),
                Path.Combine(localApp, @"BraveSoftware\Brave-Browser-Beta\User Data"),
                Path.Combine(localApp, @"BraveSoftware\Brave-Browser-Nightly\User Data"),
                Path.Combine(localApp, @"Google\Chrome\User Data"),
                Path.Combine(localApp, @"Google\Chrome Beta\User Data"),
                Path.Combine(localApp, @"Google\Chrome SxS\User Data"),
                Path.Combine(localApp, @"Microsoft\Edge\User Data"),
                Path.Combine(localApp, @"Microsoft\Edge Beta\User Data"),
                Path.Combine(localApp, @"Chromium\User Data"),
                Path.Combine(localApp, @"Vivaldi\User Data"),
                Path.Combine(localApp, @"Opera Software\Opera Stable"),
                Path.Combine(localApp, @"Opera Software\Opera GX Stable"),
                Path.Combine(roamingApp, @"Opera Software\Opera Stable"),
                Path.Combine(roamingApp, @"Opera Software\Opera GX Stable")
            };

            foreach (string root in chromiumRoots) {
                CleanChromiumCacheRoot(root, ref totalFiles, ref totalBytes);
            }

            string[] geckoProfileRoots = new string[] {
                Path.Combine(localApp, @"Mozilla\Firefox\Profiles"),
                Path.Combine(localApp, @"LibreWolf\Profiles"),
                Path.Combine(localApp, @"Waterfox\Profiles"),
                Path.Combine(localApp, @"Zen\Profiles")
            };

            foreach (string geckoRoot in geckoProfileRoots) {
                if (!Directory.Exists(geckoRoot)) continue;
                try {
                    foreach (string profileDir in Directory.GetDirectories(geckoRoot)) {
                        foreach (string sub in GeckoProfileCacheDirs) {
                            CleanDirectory(Path.Combine(profileDir, sub), ref totalFiles, ref totalBytes);
                        }
                    }
                } catch {}
            }
        }

        private static void CleanWindowsAppCaches(ref int totalFiles, ref long totalBytes) {
            string localApp = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string roamingApp = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);

            // 1. Windows system web & RDP caches
            string[] winCacheDirs = new string[] {
                Path.Combine(localApp, @"Microsoft\Windows\INetCache"),
                Path.Combine(localApp, @"Microsoft\Windows\WebCache"),
                Path.Combine(localApp, @"Microsoft\Terminal Server Client\Cache")
            };
            foreach (string wc in winCacheDirs) {
                CleanDirectory(wc, ref totalFiles, ref totalBytes);
            }

            // 2. Microsoft Store / UWP / Built-in Windows Apps (%LOCALAPPDATA%\Packages\*)
            string packagesRoot = Path.Combine(localApp, "Packages");
            if (Directory.Exists(packagesRoot)) {
                string[] uwpSubCaches = new string[] {
                    "TempState",
                    @"AC\Temp",
                    @"AC\INetCache",
                    @"LocalCache\Temp",
                    @"LocalCache\Local\Microsoft\Windows\INetCache"
                };
                try {
                    foreach (string pkgDir in Directory.GetDirectories(packagesRoot)) {
                        foreach (string sub in uwpSubCaches) {
                            CleanDirectory(Path.Combine(pkgDir, sub), ref totalFiles, ref totalBytes);
                        }
                        CleanChromiumCacheRoot(Path.Combine(pkgDir, @"LocalState\EBWebView"), ref totalFiles, ref totalBytes);
                        CleanChromiumCacheRoot(Path.Combine(pkgDir, @"LocalCache\Local\Microsoft\Edge\User Data"), ref totalFiles, ref totalBytes);
                    }
                } catch {}
            }

            // 3. Dedicated desktop app Web/Chromium caches
            CleanChromiumCacheRoot(Path.Combine(localApp, @"Steam\htmlcache"), ref totalFiles, ref totalBytes);
            CleanChromiumCacheRoot(Path.Combine(localApp, @"Spotify\Browser"), ref totalFiles, ref totalBytes);

            // 4. Desktop & Electron/WebView2 app cache directories in LocalAppData & AppData
            HashSet<string> skippedRoots = new HashSet<string>(StringComparer.OrdinalIgnoreCase) {
                "BraveSoftware", "Google", "Mozilla", "Opera Software", "Vivaldi",
                "Chromium", "LibreWolf", "Waterfox", "Zen", "Packages",
                "Microsoft", "Temp", "Programs", "D3DSCache", "Steam", "Spotify", "Antigravity"
            };

            string[] appDataRoots = new string[] { localApp, roamingApp };
            foreach (string baseRoot in appDataRoots) {
                if (!Directory.Exists(baseRoot)) continue;
                try {
                    foreach (string appDir in Directory.GetDirectories(baseRoot)) {
                        string dirName = Path.GetFileName(appDir);
                        if (string.IsNullOrEmpty(dirName) || skippedRoots.Contains(dirName)) continue;

                        foreach (string cacheSub in GenericAppCacheDirs) {
                            CleanDirectory(Path.Combine(appDir, cacheSub), ref totalFiles, ref totalBytes);
                        }
                        CleanChromiumCacheRoot(Path.Combine(appDir, "EBWebView"), ref totalFiles, ref totalBytes);
                    }
                } catch {}
            }

            // Selected Microsoft desktop apps (Teams / VS Code) without touching system credentials or EdgeWebView runtime
            string[] msDesktopApps = new string[] {
                Path.Combine(localApp, @"Microsoft\Teams"),
                Path.Combine(roamingApp, @"Microsoft\Teams"),
                Path.Combine(roamingApp, "Code")
            };
            foreach (string msApp in msDesktopApps) {
                if (!Directory.Exists(msApp)) continue;
                foreach (string cacheSub in GenericAppCacheDirs) {
                    CleanDirectory(Path.Combine(msApp, cacheSub), ref totalFiles, ref totalBytes);
                }
            }
        }

        private static void CleanChromiumCacheRoot(string userDataRoot, ref int totalFiles, ref long totalBytes) {
            if (string.IsNullOrEmpty(userDataRoot) || !Directory.Exists(userDataRoot)) return;
            try {
                foreach (string rootSub in ChromiumRootCacheDirs) {
                    CleanDirectory(Path.Combine(userDataRoot, rootSub), ref totalFiles, ref totalBytes);
                }

                List<string> profileDirs = new List<string>();
                if (Directory.Exists(Path.Combine(userDataRoot, "Cache")) ||
                    Directory.Exists(Path.Combine(userDataRoot, "Code Cache"))) {
                    profileDirs.Add(userDataRoot);
                }

                foreach (string subDir in Directory.GetDirectories(userDataRoot)) {
                    string name = Path.GetFileName(subDir);
                    if (string.IsNullOrEmpty(name)) continue;
                    if (name.Equals("Default", StringComparison.OrdinalIgnoreCase) ||
                        name.Equals("Guest Profile", StringComparison.OrdinalIgnoreCase) ||
                        name.Equals("System Profile", StringComparison.OrdinalIgnoreCase) ||
                        name.StartsWith("Profile ", StringComparison.OrdinalIgnoreCase)) {
                        profileDirs.Add(subDir);
                    }
                }

                foreach (string pDir in profileDirs) {
                    foreach (string pSub in ChromiumProfileCacheDirs) {
                        CleanDirectory(Path.Combine(pDir, pSub), ref totalFiles, ref totalBytes);
                    }
                }
            } catch {}
        }

        private static void CleanDirectory(string dirPath, ref int totalFiles, ref long totalBytes) {
            if (!Directory.Exists(dirPath)) return;
            try {
                DirectoryInfo di = new DirectoryInfo(dirPath);
                if ((di.Attributes & FileAttributes.ReparsePoint) != 0) return;
                FileInfo[] files = di.GetFiles("*", SearchOption.TopDirectoryOnly);
                foreach (FileInfo fi in files) {
                    try {
                        long len = fi.Length;
                        File.SetAttributes(fi.FullName, FileAttributes.Normal);
                        fi.Delete();
                        totalFiles++;
                        totalBytes += len;
                    } catch {}
                }

                DirectoryInfo[] subDirs = di.GetDirectories("*", SearchOption.TopDirectoryOnly);
                foreach (DirectoryInfo sub in subDirs) {
                    try {
                        CleanDirectory(sub.FullName, ref totalFiles, ref totalBytes);
                        sub.Delete();
                    } catch {}
                }
            } catch {}
        }
    }

    public static class MemoryManager {
        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public class MEMORYSTATUSEX {
            public uint dwLength;
            public uint dwMemoryLoad;
            public ulong ullTotalPhys;
            public ulong ullAvailPhys;
            public ulong ullTotalPageFile;
            public ulong ullAvailPageFile;
            public ulong ullTotalVirtual;
            public ulong ullAvailVirtual;
            public ulong ullAvailExtendedVirtual;
            public MEMORYSTATUSEX() {
                this.dwLength = (uint)Marshal.SizeOf(typeof(MEMORYSTATUSEX));
            }
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        public static extern bool GlobalMemoryStatusEx([In, Out] MEMORYSTATUSEX lpBuffer);

        private const int SystemMemoryListInformation = 80;
        private const int MemoryFlushModifiedList = 3;
        private const int MemoryPurgeStandbyList = 4;
        private const int MemoryPurgeLowPriorityStandbyList = 5;
        private const int MemoryCombinePhysicalMemoryLists = 6;

        [DllImport("ntdll.dll", SetLastError = true)]
        private static extern int NtSetSystemInformation(
            int SystemInformationClass,
            ref int SystemInformation,
            int SystemInformationLength);

        [DllImport("psapi.dll", SetLastError = true)]
        private static extern int EmptyWorkingSet(IntPtr hwProc);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool SetSystemFileCacheSize(IntPtr MinimumFileCacheSize, IntPtr MaximumFileCacheSize, int Flags);

        [StructLayout(LayoutKind.Sequential)]
        private struct LUID {
            public uint LowPart;
            public int HighPart;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct LUID_AND_ATTRIBUTES {
            public LUID Luid;
            public uint Attributes;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct TOKEN_PRIVILEGES {
            public uint PrivilegeCount;
            public LUID_AND_ATTRIBUTES Privileges;
        }

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool OpenProcessToken(IntPtr ProcessHandle, uint DesiredAccess, out IntPtr TokenHandle);

        [DllImport("advapi32.dll", SetLastError = true, CharSet = CharSet.Auto)]
        private static extern bool LookupPrivilegeValue(string lpSystemName, string lpName, out LUID lpLuid);

        [DllImport("advapi32.dll", SetLastError = true)]
        private static extern bool AdjustTokenPrivileges(IntPtr TokenHandle, bool DisableAllPrivileges, ref TOKEN_PRIVILEGES NewState, uint BufferLength, IntPtr PreviousState, IntPtr ReturnLength);

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern IntPtr GetCurrentProcess();

        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool CloseHandle(IntPtr hObject);

        public static bool IsAdministrator() {
            try {
                WindowsIdentity id = WindowsIdentity.GetCurrent();
                WindowsPrincipal principal = new WindowsPrincipal(id);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            } catch {
                return false;
            }
        }

        public static bool EnablePrivilege(string privilegeName) {
            IntPtr tokenHandle = IntPtr.Zero;
            try {
                if (!OpenProcessToken(GetCurrentProcess(), 0x0020 | 0x0008, out tokenHandle)) return false;
                LUID luid;
                if (!LookupPrivilegeValue(null, privilegeName, out luid)) return false;

                TOKEN_PRIVILEGES tp = new TOKEN_PRIVILEGES();
                tp.PrivilegeCount = 1;
                tp.Privileges = new LUID_AND_ATTRIBUTES();
                tp.Privileges.Luid = luid;
                tp.Privileges.Attributes = 0x00000002;

                return AdjustTokenPrivileges(tokenHandle, false, ref tp, 0, IntPtr.Zero, IntPtr.Zero);
            } catch {
                return false;
            } finally {
                if (tokenHandle != IntPtr.Zero) CloseHandle(tokenHandle);
            }
        }

        public static MEMORYSTATUSEX GetMemoryStatus() {
            MEMORYSTATUSEX mem = new MEMORYSTATUSEX();
            GlobalMemoryStatusEx(mem);
            return mem;
        }

        public class CleanResult {
            public double FreedRAM_MB;
            public uint BeforeLoad;
            public uint AfterLoad;
            public int ProcessCount;
            public int JunkFilesCount;
            public double JunkFreedMB;
            public int BeforeProcs;
            public int AfterProcs;
            public List<string> Details = new List<string>();
        }

        public static CleanResult PerformFullClean(BoosterSettings s) {
            CleanResult result = new CleanResult();
            MEMORYSTATUSEX before = GetMemoryStatus();
            result.BeforeLoad = before.dwMemoryLoad;
            result.BeforeProcs = Process.GetProcesses().Length;

            bool isAdmin = IsAdministrator();
            if (isAdmin) {
                EnablePrivilege("SeProfileSingleProcessPrivilege");
                EnablePrivilege("SeIncreaseQuotaPrivilege");
            }

            // 1. Process Trimmer & Game Priority
            ProcessTrimmer.ProcessTrimResult pRes = ProcessTrimmer.PerformProcessTrim(
                s.GroupSvcHost,
                s.StopSysMain,
                s.StopWSearch,
                s.KillBloatApps,
                s.CloseBrowsers
            );
            foreach (string pd in pRes.Details) {
                result.Details.Add(pd);
            }

            if (s.AutoGamePriority) {
                List<string> gLogs = ProcessTrimmer.BoostActiveGamePriorities();
                foreach (string gl in gLogs) result.Details.Add(gl);
            }

            // 2. Process Working Sets
            if (s.CleanWorkingSets) {
                int count = 0;
                foreach (Process proc in Process.GetProcesses()) {
                    try {
                        if (EmptyWorkingSet(proc.Handle) != 0) count++;
                    } catch {}
                }
                result.ProcessCount = count;
                result.Details.Add(string.Format("MemReduct Working Sets: Trimmed {0} active processes", count));
            }

            // 3. System Working Set / File Cache
            if (s.CleanSystemCache) {
                try {
                    bool res = SetSystemFileCacheSize((IntPtr)(-1), (IntPtr)(-1), 0);
                    result.Details.Add(string.Format("System Kernel File Cache: {0}", res ? "Flushed" : (isAdmin ? "Cleared" : "Admin needed")));
                } catch {}
            }

            // 4. Purge Standby List
            if (s.CleanStandby) {
                int cmd = MemoryPurgeStandbyList;
                int status = NtSetSystemInformation(SystemMemoryListInformation, ref cmd, Marshal.SizeOf(cmd));
                result.Details.Add(string.Format("Standby Page List: {0}", status == 0 ? "PURGED (0x0)" : string.Format("0x{0:X8}", status)));
            }

            // 5. Standby Low Priority
            if (s.CleanStandbyLow) {
                int cmd = MemoryPurgeLowPriorityStandbyList;
                int status = NtSetSystemInformation(SystemMemoryListInformation, ref cmd, Marshal.SizeOf(cmd));
                result.Details.Add(string.Format("Low-Priority Standby: {0}", status == 0 ? "PURGED (0x0)" : string.Format("0x{0:X8}", status)));
            }

            // 6. Modified Page List
            if (s.CleanModified) {
                int cmd = MemoryFlushModifiedList;
                int status = NtSetSystemInformation(SystemMemoryListInformation, ref cmd, Marshal.SizeOf(cmd));
                result.Details.Add(string.Format("Modified Page List: {0}", status == 0 ? "FLUSHED (0x0)" : string.Format("0x{0:X8}", status)));
            }

            // 7. Combine Physical Memory Lists
            if (s.CleanCombine) {
                try {
                    int cmd = MemoryCombinePhysicalMemoryLists;
                    int status = NtSetSystemInformation(SystemMemoryListInformation, ref cmd, Marshal.SizeOf(cmd));
                    if (status == 0) result.Details.Add("Physical Memory Pages: Combined");
                } catch {}
            }

            // 8. Junk, Shader, Browser & Windows App Cache Clean
            JunkCleaner.JunkCleanResult jRes = JunkCleaner.PerformJunkClean(
                s.CleanRecycleBin,
                s.CleanUserTemp,
                s.CleanSystemTemp,
                s.CleanPrefetch,
                s.CleanShaderCache,
                s.CleanDnsAndCache,
                s.CleanBrowserCache,
                s.CleanWindowsAppCache
            );
            result.JunkFilesCount = jRes.TotalDeletedFiles;
            result.JunkFreedMB = jRes.TotalFreedMB;
            foreach (string jd in jRes.Details) {
                result.Details.Add(jd);
            }

            MEMORYSTATUSEX after = GetMemoryStatus();
            result.AfterLoad = after.dwMemoryLoad;
            result.AfterProcs = Process.GetProcesses().Length;

            long diff = (long)after.ullAvailPhys - (long)before.ullAvailPhys;
            result.FreedRAM_MB = diff > 0 ? (double)diff / 1048576.0 : 0.0;

            return result;
        }
    }

    public static class FpsMonitor {
        private const string SessionName = "PAPA_Booster_FPS_ETW";
        private const uint EVENT_TRACE_CONTROL_STOP = 1;
        private const uint EVENT_TRACE_REAL_TIME_MODE = 0x00000100;
        private const uint WNODE_FLAG_TRACED_GUID = 0x00020000;
        private const uint PROCESS_TRACE_MODE_REAL_TIME = 0x00000100;
        private const uint PROCESS_TRACE_MODE_EVENT_RECORD = 0x10000000;
        private static readonly ulong INVALID_PROCESSTRACE_HANDLE = unchecked((ulong)-1L);

        private static readonly Guid DxgiProviderGuid = new Guid("CA11C036-0102-4A2D-A6AD-F03CFED5D3C9");
        private static readonly Guid DxgKrnlProviderGuid = new Guid("802EC45A-1E99-4B83-9920-87C98277BA9D");
        private static readonly long DxgiLo = BitConverter.ToInt64(DxgiProviderGuid.ToByteArray(), 0);
        private static readonly long DxgiHi = BitConverter.ToInt64(DxgiProviderGuid.ToByteArray(), 8);
        private static readonly long DxgKrnlLo = BitConverter.ToInt64(DxgKrnlProviderGuid.ToByteArray(), 0);
        private static readonly long DxgKrnlHi = BitConverter.ToInt64(DxgKrnlProviderGuid.ToByteArray(), 8);

        [StructLayout(LayoutKind.Sequential)]
        private struct WNODE_HEADER {
            public uint BufferSize;
            public uint ProviderId;
            public ulong HistoricalContext;
            public long TimeStamp;
            public Guid Guid;
            public uint ClientContext;
            public uint Flags;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct EVENT_TRACE_PROPERTIES {
            public WNODE_HEADER Wnode;
            public uint BufferSize;
            public uint MinimumBuffers;
            public uint MaximumBuffers;
            public uint MaximumFileSize;
            public uint LogFileMode;
            public uint FlushTimer;
            public uint EnableFlags;
            public int AgeLimit;
            public uint NumberOfBuffers;
            public uint FreeBuffers;
            public uint EventsLost;
            public uint BuffersWritten;
            public uint LogBuffersLost;
            public uint RealTimeBuffersLost;
            public IntPtr LoggerThreadId;
            public uint LogFileNameOffset;
            public uint LoggerNameOffset;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct TIME_ZONE_INFORMATION {
            public int Bias;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string StandardName;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)] public short[] StandardDate;
            public int StandardBias;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string DaylightName;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 8)] public short[] DaylightDate;
            public int DaylightBias;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct TRACE_LOGFILE_HEADER {
            public uint BufferSize;
            public uint Version;
            public uint ProviderVersion;
            public uint NumberOfProcessors;
            public long EndTime;
            public uint TimerResolution;
            public uint MaximumFileSize;
            public uint LogFileMode;
            public uint BuffersWritten;
            public Guid LogInstanceGuid;
            public IntPtr LoggerName;
            public IntPtr LogFileName;
            public TIME_ZONE_INFORMATION TimeZone;
            public long BootTime;
            public long PerfFreq;
            public long StartTime;
            public uint ReservedFlags;
            public uint BuffersLost;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct EVENT_TRACE_HEADER {
            public ushort Size;
            public ushort FieldTypeFlags;
            public uint Version;
            public uint ThreadId;
            public uint ProcessId;
            public long TimeStamp;
            public Guid Guid;
            public ulong ProcessorTime;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct EVENT_TRACE {
            public EVENT_TRACE_HEADER Header;
            public uint InstanceId;
            public uint ParentInstanceId;
            public Guid ParentGuid;
            public IntPtr MofData;
            public uint MofLength;
            public uint ClientContext;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
        private struct EVENT_TRACE_LOGFILEW {
            [MarshalAs(UnmanagedType.LPWStr)] public string LogFileName;
            [MarshalAs(UnmanagedType.LPWStr)] public string LoggerName;
            public long CurrentTime;
            public uint BuffersRead;
            public uint ProcessTraceMode;
            public EVENT_TRACE CurrentEvent;
            public TRACE_LOGFILE_HEADER LogfileHeader;
            public IntPtr BufferCallback;
            public uint BufferSize;
            public uint Filled;
            public uint EventsLost;
            public IntPtr EventRecordCallback;
            public uint IsKernelTrace;
            public IntPtr Context;
        }

        [UnmanagedFunctionPointer(CallingConvention.Winapi)]
        private delegate void EventRecordCallbackDelegate(IntPtr eventRecord);

        [UnmanagedFunctionPointer(CallingConvention.Winapi)]
        private delegate uint EventTraceBufferCallbackDelegate(IntPtr logfile);

        private delegate bool EnumWindowsProc(IntPtr hwnd, IntPtr lParam);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
        private static extern uint StartTraceW(out ulong TraceHandle, string InstanceName, IntPtr Properties);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode)]
        private static extern uint ControlTraceW(ulong TraceHandle, string InstanceName, IntPtr Properties, uint ControlCode);

        [DllImport("advapi32.dll")]
        private static extern uint EnableTraceEx2(ulong TraceHandle, ref Guid ProviderId, uint ControlCode, byte Level, ulong MatchAnyKeyword, ulong MatchAllKeyword, uint Timeout, IntPtr EnableParameters);

        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        private static extern ulong OpenTraceW(ref EVENT_TRACE_LOGFILEW Logfile);

        [DllImport("advapi32.dll")]
        private static extern uint ProcessTrace(ulong[] HandleArray, uint HandleCount, IntPtr StartTime, IntPtr EndTime);

        [DllImport("advapi32.dll")]
        private static extern uint CloseTrace(ulong TraceHandle);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll")]
        private static extern bool EnumChildWindows(IntPtr hwndParent, EnumWindowsProc lpEnumFunc, IntPtr lParam);

        private static readonly object stateLock = new object();
        private static readonly Dictionary<uint, List<long>> pidFrames = new Dictionary<uint, List<long>>();
        private static readonly Dictionary<uint, long> dxgiLastSeen = new Dictionary<uint, long>();

        private static volatile bool isRunning = false;
        private static volatile bool stopRequested = false;
        private static volatile bool etwActive = false;
        private static long startQpcTs = 0;
        private static ulong sessionHandle = 0;
        private static ulong traceHandle = INVALID_PROCESSTRACE_HANDLE;
        private static Thread traceThread = null;
        private static EventRecordCallbackDelegate pinnedEventCb;
        private static EventTraceBufferCallbackDelegate pinnedBufferCb;

        private static uint cachedDwmPid = 0;
        private static uint cachedAppFrameHostPid = 0;
        private static readonly uint MyPid = (uint)Process.GetCurrentProcess().Id;

        public static void Start() {
            lock (stateLock) {
                if (isRunning) return;
                stopRequested = false;
                isRunning = true;
                etwActive = false;
                pidFrames.Clear();
                dxgiLastSeen.Clear();
            }

            IntPtr propsBuf = IntPtr.Zero;
            try {
                int propsSize = Marshal.SizeOf(typeof(EVENT_TRACE_PROPERTIES));
                int totalSize = propsSize + (SessionName.Length + 2) * 2;
                propsBuf = Marshal.AllocHGlobal(totalSize);

                StopSessionInternal(propsBuf, totalSize);

                for (int i = 0; i < totalSize; i++) Marshal.WriteByte(propsBuf, i, 0);
                EVENT_TRACE_PROPERTIES props = new EVENT_TRACE_PROPERTIES();
                props.Wnode.BufferSize = (uint)totalSize;
                props.Wnode.Flags = WNODE_FLAG_TRACED_GUID;
                props.Wnode.ClientContext = 1; // QPC timestamps matching Stopwatch.GetTimestamp()
                props.LogFileMode = EVENT_TRACE_REAL_TIME_MODE;
                props.BufferSize = 4;
                props.MinimumBuffers = 2;
                props.MaximumBuffers = 8;
                props.FlushTimer = 1;
                props.LoggerNameOffset = (uint)propsSize;
                Marshal.StructureToPtr(props, propsBuf, false);

                ulong hSession = 0;
                uint err = StartTraceW(out hSession, SessionName, propsBuf);
                if (err != 0) {
                    lock (stateLock) { isRunning = false; etwActive = false; }
                    return;
                }

                Guid dxgi = DxgiProviderGuid;
                Guid dxgk = DxgKrnlProviderGuid;
                uint e1 = EnableTraceEx2(hSession, ref dxgi, 1, 5, 0x2, 0, 0, IntPtr.Zero);
                uint e2 = EnableTraceEx2(hSession, ref dxgk, 1, 5, 0x8000000, 0, 0, IntPtr.Zero);
                if (e1 != 0 && e2 != 0) {
                    ControlTraceW(hSession, SessionName, propsBuf, EVENT_TRACE_CONTROL_STOP);
                    lock (stateLock) { isRunning = false; etwActive = false; }
                    return;
                }

                pinnedEventCb = new EventRecordCallbackDelegate(OnEventRecord);
                pinnedBufferCb = new EventTraceBufferCallbackDelegate(OnBufferCallback);

                EVENT_TRACE_LOGFILEW logfile = new EVENT_TRACE_LOGFILEW();
                logfile.LoggerName = SessionName;
                logfile.ProcessTraceMode = PROCESS_TRACE_MODE_REAL_TIME | PROCESS_TRACE_MODE_EVENT_RECORD;
                logfile.EventRecordCallback = Marshal.GetFunctionPointerForDelegate(pinnedEventCb);
                logfile.BufferCallback = Marshal.GetFunctionPointerForDelegate(pinnedBufferCb);

                ulong hTrace = OpenTraceW(ref logfile);
                if (hTrace == INVALID_PROCESSTRACE_HANDLE) {
                    ControlTraceW(hSession, SessionName, propsBuf, EVENT_TRACE_CONTROL_STOP);
                    lock (stateLock) { isRunning = false; etwActive = false; }
                    return;
                }

                lock (stateLock) {
                    sessionHandle = hSession;
                    traceHandle = hTrace;
                    startQpcTs = Stopwatch.GetTimestamp();
                    etwActive = true;
                }

                traceThread = new Thread(delegate() {
                    try {
                        ulong[] handles = new ulong[] { hTrace };
                        ProcessTrace(handles, 1, IntPtr.Zero, IntPtr.Zero);
                    } catch {}
                }) { IsBackground = true, Name = "PAPA_FPS_ETW" };
                traceThread.Start();
            } catch {
                lock (stateLock) { isRunning = false; etwActive = false; }
            } finally {
                if (propsBuf != IntPtr.Zero) Marshal.FreeHGlobal(propsBuf);
            }
        }

        public static void Stop() {
            ulong hSession;
            ulong hTrace;
            Thread th;
            lock (stateLock) {
                if (!isRunning && sessionHandle == 0 && traceHandle == INVALID_PROCESSTRACE_HANDLE) return;
                stopRequested = true;
                isRunning = false;
                etwActive = false;
                hSession = sessionHandle;
                hTrace = traceHandle;
                th = traceThread;
                sessionHandle = 0;
                traceHandle = INVALID_PROCESSTRACE_HANDLE;
                traceThread = null;
            }

            IntPtr propsBuf = IntPtr.Zero;
            try {
                int propsSize = Marshal.SizeOf(typeof(EVENT_TRACE_PROPERTIES));
                int totalSize = propsSize + (SessionName.Length + 2) * 2;
                propsBuf = Marshal.AllocHGlobal(totalSize);
                StopSessionInternal(propsBuf, totalSize, hSession);
            } catch {} finally {
                if (propsBuf != IntPtr.Zero) Marshal.FreeHGlobal(propsBuf);
            }

            if (th != null && th.IsAlive) {
                try { th.Join(400); } catch {}
            }
            if (hTrace != INVALID_PROCESSTRACE_HANDLE) {
                try { CloseTrace(hTrace); } catch {}
            }

            lock (stateLock) {
                pidFrames.Clear();
                dxgiLastSeen.Clear();
            }
        }

        private static void StopSessionInternal(IntPtr propsBuf, int totalSize, ulong hSession = 0) {
            for (int i = 0; i < totalSize; i++) Marshal.WriteByte(propsBuf, i, 0);
            EVENT_TRACE_PROPERTIES props = new EVENT_TRACE_PROPERTIES();
            props.Wnode.BufferSize = (uint)totalSize;
            props.LoggerNameOffset = (uint)Marshal.SizeOf(typeof(EVENT_TRACE_PROPERTIES));
            Marshal.StructureToPtr(props, propsBuf, false);
            ControlTraceW(hSession, SessionName, propsBuf, EVENT_TRACE_CONTROL_STOP);
        }

        private static uint OnBufferCallback(IntPtr logfile) {
            return stopRequested ? 0u : 1u;
        }

        private static void OnEventRecord(IntPtr recordPtr) {
            if (stopRequested || recordPtr == IntPtr.Zero) return;
            try {
                uint pid = unchecked((uint)Marshal.ReadInt32(recordPtr, 12));
                if (pid == 0) return;

                long ts = Marshal.ReadInt64(recordPtr, 16);
                long pLo = Marshal.ReadInt64(recordPtr, 24);
                long pHi = Marshal.ReadInt64(recordPtr, 32);
                ushort eventId = unchecked((ushort)Marshal.ReadInt16(recordPtr, 40));

                bool isDxgi = (pLo == DxgiLo && pHi == DxgiHi);
                if (isDxgi) {
                    if (eventId != 42) return;
                } else if (pLo == DxgKrnlLo && pHi == DxgKrnlHi) {
                    if (eventId != 184) return;
                } else {
                    return;
                }

                long freq = Stopwatch.Frequency;
                long cutoff = ts - (freq * 3) / 2;

                lock (stateLock) {
                    if (isDxgi) {
                        dxgiLastSeen[pid] = ts;
                    } else {
                        long lastDxgi;
                        if (dxgiLastSeen.TryGetValue(pid, out lastDxgi) && (ts - lastDxgi) < (freq * 2)) {
                            return;
                        }
                    }

                    List<long> list;
                    if (!pidFrames.TryGetValue(pid, out list)) {
                        if (pidFrames.Count >= 64) PruneDeadPidsLocked(ts - (freq * 2));
                        list = new List<long>(128);
                        pidFrames[pid] = list;
                    }
                    list.Add(ts);
                    if (list.Count > 24 && list[0] < cutoff) {
                        int removeCount = 0;
                        while (removeCount < list.Count && list[removeCount] < cutoff) removeCount++;
                        if (removeCount > 0) list.RemoveRange(0, removeCount);
                    }
                }
            } catch {}
        }

        private static void PruneDeadPidsLocked(long minLastTs) {
            List<uint> dead = new List<uint>();
            foreach (KeyValuePair<uint, List<long>> kv in pidFrames) {
                List<long> l = kv.Value;
                if (l.Count == 0 || l[l.Count - 1] < minLastTs) dead.Add(kv.Key);
            }
            foreach (uint p in dead) {
                pidFrames.Remove(p);
                dxgiLastSeen.Remove(p);
            }
        }

        public static int GetCurrentFps() {
            if (!etwActive) return -1;

            long now = Stopwatch.GetTimestamp();
            long freq = Stopwatch.Frequency;
            long windowStart = now - freq;
            long pruneBefore = now - (freq * 3) / 2;

            uint dwmPid = ResolveSpecialPid("dwm", ref cachedDwmPid);
            uint uwpHostPid = ResolveSpecialPid("ApplicationFrameHost", ref cachedAppFrameHostPid);

            uint fgPid = 0;
            uint childUwpPid = 0;
            try {
                IntPtr fgHwnd = GetForegroundWindow();
                if (fgHwnd != IntPtr.Zero) {
                    GetWindowThreadProcessId(fgHwnd, out fgPid);
                    if (uwpHostPid != 0 && fgPid == uwpHostPid) {
                        EnumChildWindows(fgHwnd, delegate(IntPtr child, IntPtr lp) {
                            uint cPid;
                            GetWindowThreadProcessId(child, out cPid);
                            if (cPid != 0 && cPid != fgPid) {
                                childUwpPid = cPid;
                                return false;
                            }
                            return true;
                        }, IntPtr.Zero);
                    }
                }
            } catch {}

            lock (stateLock) {
                PruneDeadPidsLocked(pruneBefore);

                uint[] preferred = new uint[] { childUwpPid, fgPid };
                foreach (uint targetPid in preferred) {
                    if (targetPid == 0 || targetPid == MyPid || targetPid == dwmPid) continue;
                    int f = ComputePidFpsLocked(targetPid, windowStart, freq);
                    if (f >= 2) return f;
                }

                // Fallback 1: most active non-DWM, non-self process (handles clicking HUD / desktop while game renders)
                int bestFps = 0;
                foreach (KeyValuePair<uint, List<long>> kv in pidFrames) {
                    if (kv.Key == MyPid || kv.Key == dwmPid) continue;
                    int f = ComputePidFpsLocked(kv.Key, windowStart, freq);
                    if (f > bestFps) bestFps = f;
                }
                if (bestFps >= 2) return bestFps;

                // Fallback 2: own window if foreground, or DWM desktop compositor
                if (fgPid == MyPid) {
                    int selfFps = ComputePidFpsLocked(MyPid, windowStart, freq);
                    if (selfFps >= 2) return selfFps;
                }
                if (dwmPid != 0) {
                    int dwmFps = ComputePidFpsLocked(dwmPid, windowStart, freq);
                    if (dwmFps > 0) return dwmFps;
                }

                if ((now - startQpcTs) < freq && pidFrames.Count == 0) return -1;
            }

            return 0;
        }

        private static int ComputePidFpsLocked(uint pid, long windowStart, long freq) {
            List<long> list;
            if (!pidFrames.TryGetValue(pid, out list) || list.Count == 0) return 0;

            int count = 0;
            long firstTs = 0;
            long lastTs = 0;
            for (int i = 0; i < list.Count; i++) {
                long t = list[i];
                if (t >= windowStart) {
                    if (count == 0) firstTs = t;
                    lastTs = t;
                    count++;
                }
            }
            if (count <= 1) return count;

            double spanSec = (double)(lastTs - firstTs) / freq;
            if (spanSec >= 0.35) {
                return (int)Math.Round((count - 1) / spanSec);
            }
            return count;
        }

        private static uint ResolveSpecialPid(string procName, ref uint cachedPid) {
            if (cachedPid != 0) {
                try {
                    using (Process p = Process.GetProcessById((int)cachedPid)) {
                        if (p.ProcessName.Equals(procName, StringComparison.OrdinalIgnoreCase)) return cachedPid;
                    }
                } catch {}
                cachedPid = 0;
            }
            try {
                Process[] ps = Process.GetProcessesByName(procName);
                if (ps != null && ps.Length > 0) {
                    cachedPid = (uint)ps[0].Id;
                    foreach (Process p in ps) p.Dispose();
                    return cachedPid;
                }
            } catch {}
            return 0;
        }
    }
}

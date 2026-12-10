using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Script.Serialization;
using System.Windows.Automation;
using System.Windows.Automation.Text;
using System.Windows.Forms;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using Microsoft.Win32;

namespace QingYiDict
{
    internal static class NativeMethods
    {
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int WM_EXITSIZEMOVE = 0x0232;
        public const int WM_HOTKEY = 0x0312;
        public const int HTCAPTION = 0x2;
        public const int DWMWA_WINDOW_CORNER_PREFERENCE = 33;
        public const int DWMWCP_ROUND = 2;
        public const int SW_SHOWNOACTIVATE = 4;
        public const int SW_RESTORE = 9;

        public const int WS_EX_TOOLWINDOW = 0x00000080;
        public const int WS_EX_NOACTIVATE = 0x08000000;

        public const uint MOD_ALT = 0x0001;
        public const uint MOD_CONTROL = 0x0002;
        public const uint MOD_SHIFT = 0x0004;
        public const uint MOD_NOREPEAT = 0x4000;

        public const int WH_MOUSE_LL = 14;
        public const int WM_MOUSEMOVE = 0x0200;
        public const int WM_LBUTTONDOWN = 0x0201;
        public const int WM_LBUTTONUP = 0x0202;
        public const uint GA_ROOT = 2;
        public const int IDC_IBEAM = 32513;

        public const int VK_LBUTTON = 0x01;
        public const int VK_RBUTTON = 0x02;
        public const int VK_SHIFT = 0x10;
        public const int VK_CONTROL = 0x11;
        public const int VK_MENU = 0x12;
        public const int VK_SPACE = 0x20;
        public const uint VK_Q = 0x51;
        public const int VK_LWIN = 0x5B;
        public const int VK_RWIN = 0x5C;
        public const byte VK_C = 0x43;
        public const uint KEYEVENTF_KEYUP = 0x0002;

        public static readonly IntPtr HWND_TOP = IntPtr.Zero;
        public static readonly IntPtr HWND_TOPMOST = new IntPtr(-1);
        public static readonly IntPtr HWND_NOTOPMOST = new IntPtr(-2);
        public const int WS_EX_TOPMOST = 0x00000008;
        public const uint SWP_NOSIZE = 0x0001;
        public const uint SWP_NOMOVE = 0x0002;
        public const uint SWP_NOACTIVATE = 0x0010;

        public delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT
        {
            public int x;
            public int y;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public uint mouseData;
            public uint flags;
            public uint time;
            public IntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct CURSORINFO
        {
            public int cbSize;
            public int flags;
            public IntPtr hCursor;
            public POINT ptScreenPos;
        }

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool SetDllDirectory(string lpPathName);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        public static extern IntPtr SendMessage(IntPtr hWnd, int Msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern bool SetProcessDPIAware();

        [DllImport("user32.dll")]
        public static extern IntPtr SetProcessDpiAwarenessContext(IntPtr dpiContext);

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll")]
        public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);

        [DllImport("user32.dll")]
        public static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        public static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [DllImport("user32.dll")]
        public static extern bool SetWindowPos(IntPtr hWnd, IntPtr hWndInsertAfter, int X, int Y, int cx, int cy, uint uFlags);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll")]
        public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        public static extern IntPtr WindowFromPoint(POINT Point);

        [DllImport("user32.dll")]
        public static extern IntPtr GetAncestor(IntPtr hwnd, uint gaFlags);

        [DllImport("user32.dll")]
        public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        [DllImport("user32.dll")]
        public static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        [DllImport("user32.dll")]
        public static extern IntPtr LoadCursor(IntPtr hInstance, IntPtr lpCursorName);

        [DllImport("user32.dll")]
        public static extern bool GetCursorInfo(ref CURSORINFO pci);

        [DllImport("user32.dll")]
        public static extern short GetAsyncKeyState(int vKey);

        [DllImport("user32.dll")]
        public static extern void keybd_event(byte bVk, byte bScan, uint dwFlags, UIntPtr dwExtraInfo);

        [DllImport("user32.dll")]
        public static extern uint GetClipboardSequenceNumber();
    }

    internal class SelectionCapturedInfo
    {
        public string Text;
        public Point AnchorPt;
        public Rectangle SelectionBounds;
    }

    internal sealed class SelectionWatcher : IDisposable
    {
        private readonly MainForm _owner;
        private readonly uint _selfPid;
        private readonly IntPtr _hBeamCursor;
        private readonly NativeMethods.LowLevelMouseProc _hookProc;
        private IntPtr _hookHandle = IntPtr.Zero;

        private bool _isDown = false;
        private NativeMethods.POINT _downPt;
        private int _downTick = 0;
        private IntPtr _downRootHwnd = IntPtr.Zero;
        private NativeMethods.RECT _downWinRect;
        private bool _sawIBeam = false;

        private NativeMethods.POINT _lastUpPt;
        private int _lastUpTick = 0;

        private System.Threading.Timer _settleTimer;
        private System.Threading.Timer _holdTimer;
        private int _busy = 0;
        private string _lastDelivered = "";
        private int _lastDeliveredTick = 0;
        private bool _ctrlAtDown = false;
        private bool _holdArmed = false;
        private NativeMethods.POINT _holdDownPt;
        private IntPtr _triggerHwnd = IntPtr.Zero;
        private readonly object _ignoreLock = new object();
        private HashSet<string> _ignoredApps = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public volatile bool Enabled = true;
        public volatile bool AllowHiddenCapture = false;
        public volatile bool AutoTopOnHold = true;
        public volatile string SelectionMode = "direct";
        public volatile string SelectionLang = "both";
        public event Action<SelectionCapturedInfo> SelectionCaptured;
        public event Action OutsideClickDetected;
        public event Action MouseHoldDetected;

        public void SetTriggerHwnd(IntPtr hwnd)
        {
            _triggerHwnd = hwnd;
        }

        public void SetIgnoredApps(string raw)
        {
            HashSet<string> next = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (!string.IsNullOrEmpty(raw))
            {
                string[] parts = raw.Split(new char[] { ',', ';', '，', '；', '\n', '\r', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                for (int i = 0; i < parts.Length; i++)
                {
                    string name = parts[i].Trim();
                    if (name.EndsWith(".exe", StringComparison.OrdinalIgnoreCase))
                    {
                        name = name.Substring(0, name.Length - 4).Trim();
                    }
                    if (!string.IsNullOrEmpty(name)) next.Add(name);
                }
            }
            lock (_ignoreLock)
            {
                _ignoredApps = next;
            }
        }

        private bool IsUserIgnoredApp(uint pid)
        {
            lock (_ignoreLock)
            {
                if (_ignoredApps.Count == 0) return false;
            }
            try
            {
                using (Process p = Process.GetProcessById((int)pid))
                {
                    string name = (p.ProcessName ?? "").Trim();
                    if (string.IsNullOrEmpty(name)) return false;
                    lock (_ignoreLock)
                    {
                        return _ignoredApps.Contains(name);
                    }
                }
            }
            catch { }
            return false;
        }

        public SelectionWatcher(MainForm owner)
        {
            _owner = owner;
            _selfPid = (uint)Process.GetCurrentProcess().Id;
            _hBeamCursor = NativeMethods.LoadCursor(IntPtr.Zero, new IntPtr(NativeMethods.IDC_IBEAM));
            _hookProc = MouseHookCallback;
        }

        public void Start()
        {
            if (_hookHandle != IntPtr.Zero) return;
            using (Process curProcess = Process.GetCurrentProcess())
            using (ProcessModule curModule = curProcess.MainModule)
            {
                IntPtr hMod = NativeMethods.GetModuleHandle(curModule.ModuleName);
                _hookHandle = NativeMethods.SetWindowsHookEx(NativeMethods.WH_MOUSE_LL, _hookProc, hMod, 0);
            }
        }

        private bool IsCursorCurrentlyIBeam()
        {
            NativeMethods.CURSORINFO ci = new NativeMethods.CURSORINFO();
            ci.cbSize = Marshal.SizeOf(typeof(NativeMethods.CURSORINFO));
            if (NativeMethods.GetCursorInfo(ref ci))
            {
                return ci.hCursor == _hBeamCursor;
            }
            return false;
        }

        private static bool SameRect(NativeMethods.RECT a, NativeMethods.RECT b)
        {
            return a.Left == b.Left && a.Top == b.Top && a.Right == b.Right && a.Bottom == b.Bottom;
        }

        private IntPtr MouseHookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0 && _owner != null)
            {
                int msg = wParam.ToInt32();
                if (msg == NativeMethods.WM_LBUTTONDOWN)
                {
                    NativeMethods.MSLLHOOKSTRUCT hs = (NativeMethods.MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(NativeMethods.MSLLHOOKSTRUCT));
                    IntPtr hit = NativeMethods.WindowFromPoint(hs.pt);
                    IntPtr root = hit != IntPtr.Zero ? NativeMethods.GetAncestor(hit, NativeMethods.GA_ROOT) : IntPtr.Zero;

                    if (root != _owner.Handle && (_triggerHwnd == IntPtr.Zero || root != _triggerHwnd))
                    {
                        Action outside = OutsideClickDetected;
                        if (outside != null)
                        {
                            try { _owner.BeginInvoke(outside); } catch { }
                        }

                        if (AutoTopOnHold && _owner.Visible && _owner.WindowState != FormWindowState.Minimized)
                        {
                            _holdArmed = true;
                            _holdDownPt = hs.pt;
                            StartHoldTimer();
                        }
                    }

                    bool canCapture = Enabled && _owner.WindowState != FormWindowState.Minimized && (_owner.Visible || AllowHiddenCapture);
                    if (canCapture)
                    {
                        _downPt = hs.pt;
                        _downTick = Environment.TickCount;
                        _isDown = true;
                        _ctrlAtDown = (NativeMethods.GetAsyncKeyState(NativeMethods.VK_CONTROL) & 0x8000) != 0;
                        _sawIBeam = IsCursorCurrentlyIBeam();
                        _downRootHwnd = root;
                        if (_downRootHwnd != IntPtr.Zero)
                        {
                            NativeMethods.GetWindowRect(_downRootHwnd, out _downWinRect);
                        }
                    }
                }
                else if (msg == NativeMethods.WM_MOUSEMOVE)
                {
                    if (_holdArmed)
                    {
                        NativeMethods.MSLLHOOKSTRUCT hs = (NativeMethods.MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(NativeMethods.MSLLHOOKSTRUCT));
                        int hdx = hs.pt.x - _holdDownPt.x;
                        int hdy = hs.pt.y - _holdDownPt.y;
                        if ((long)hdx * hdx + (long)hdy * hdy >= 16)
                        {
                            TriggerHoldPromote();
                        }
                    }
                    if (_isDown && !_sawIBeam && IsCursorCurrentlyIBeam())
                    {
                        _sawIBeam = true;
                    }
                }
                else if (msg == NativeMethods.WM_LBUTTONUP)
                {
                    _holdArmed = false;
                    CancelHoldTimer();
                    if (_isDown)
                    {
                        _isDown = false;
                        bool canCapture = Enabled && _owner.WindowState != FormWindowState.Minimized && (_owner.Visible || AllowHiddenCapture);
                        if (canCapture)
                        {
                            if (!_sawIBeam && IsCursorCurrentlyIBeam()) _sawIBeam = true;
                            bool ctrlNow = (NativeMethods.GetAsyncKeyState(NativeMethods.VK_CONTROL) & 0x8000) != 0;
                            bool ctrlHeld = _ctrlAtDown || ctrlNow;

                            NativeMethods.MSLLHOOKSTRUCT hs = (NativeMethods.MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(NativeMethods.MSLLHOOKSTRUCT));
                            int now = Environment.TickCount;
                            int dx = hs.pt.x - _downPt.x;
                            int dy = hs.pt.y - _downPt.y;
                            long distSq = (long)dx * dx + (long)dy * dy;
                            int heldMs = unchecked(now - _downTick);

                            bool isDragSelect = distSq >= 36 && heldMs >= 45 && heldMs <= 20000;

                            int dblDx = hs.pt.x - _lastUpPt.x;
                            int dblDy = hs.pt.y - _lastUpPt.y;
                            bool isDoubleClickSelect = distSq < 36
                                && unchecked(now - _lastUpTick) <= SystemInformation.DoubleClickTime
                                && ((long)dblDx * dblDx + (long)dblDy * dblDy) <= 36;

                            _lastUpPt = hs.pt;
                            _lastUpTick = now;

                            if (isDragSelect || isDoubleClickSelect)
                            {
                                string mode = SelectionMode;
                                if (mode != "ctrl" || ctrlHeld)
                                {
                                    IntPtr hit = NativeMethods.WindowFromPoint(hs.pt);
                                    IntPtr root = hit != IntPtr.Zero ? NativeMethods.GetAncestor(hit, NativeMethods.GA_ROOT) : IntPtr.Zero;
                                    if (root != IntPtr.Zero && root != _owner.Handle && (_triggerHwnd == IntPtr.Zero || root != _triggerHwnd))
                                    {
                                        uint pid;
                                        NativeMethods.GetWindowThreadProcessId(root, out pid);
                                        if (pid != _selfPid)
                                        {
                                            NativeMethods.RECT upRect;
                                            NativeMethods.GetWindowRect(root, out upRect);
                                            if (_downRootHwnd == IntPtr.Zero || (root == _downRootHwnd && SameRect(_downWinRect, upRect)))
                                            {
                                                bool sawBeamSnapshot = _sawIBeam;
                                                bool inContentArea = (_downPt.y - upRect.Top > 34) && (upRect.Right - _downPt.x > 22);
                                                Point downCopy = new Point(_downPt.x, _downPt.y);
                                                Point upCopy = new Point(hs.pt.x, hs.pt.y);
                                                ScheduleCapture(root, pid, sawBeamSnapshot, inContentArea, downCopy, upCopy);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return NativeMethods.CallNextHookEx(_hookHandle, nCode, wParam, lParam);
        }

        private void StartHoldTimer()
        {
            CancelHoldTimer();
            _holdTimer = new System.Threading.Timer(delegate
            {
                if (_holdArmed && (NativeMethods.GetAsyncKeyState(NativeMethods.VK_LBUTTON) & 0x8000) != 0)
                {
                    TriggerHoldPromote();
                }
            }, null, 95, Timeout.Infinite);
        }

        private void CancelHoldTimer()
        {
            if (_holdTimer != null)
            {
                _holdTimer.Dispose();
                _holdTimer = null;
            }
        }

        private void TriggerHoldPromote()
        {
            _holdArmed = false;
            CancelHoldTimer();
            Action handler = MouseHoldDetected;
            if (handler != null && _owner != null && !_owner.IsDisposed)
            {
                try { _owner.BeginInvoke(handler); } catch { }
            }
        }

        private void ScheduleCapture(IntPtr targetRoot, uint targetPid, bool sawIBeam, bool inContentArea, Point downPt, Point upPt)
        {
            if (_settleTimer != null)
            {
                _settleTimer.Dispose();
                _settleTimer = null;
            }
            _settleTimer = new System.Threading.Timer(delegate
            {
                RunCaptureWorker(targetRoot, targetPid, sawIBeam, inContentArea, downPt, upPt);
            }, null, 85, Timeout.Infinite);
        }

        private static bool IsCursorVisible()
        {
            NativeMethods.CURSORINFO ci = new NativeMethods.CURSORINFO();
            ci.cbSize = Marshal.SizeOf(typeof(NativeMethods.CURSORINFO));
            if (NativeMethods.GetCursorInfo(ref ci))
            {
                // CURSOR_SHOWING == 1; hidden in fullscreen/3D camera drag
                return (ci.flags & 0x0001) != 0 && ci.hCursor != IntPtr.Zero;
            }
            return false;
        }

        private static bool IsExcludedFromCopyFallback(string cls, uint pid, bool sawIBeam)
        {
            if (IsTerminalWindow(cls)) return true;
            if (cls == "UnrealWindow" || cls == "UnityWndClass" || cls == "SDL_app") return true;
            if (!sawIBeam && (cls == "CabinetWClass" || cls == "ExploreWClass")) return true;

            try
            {
                using (Process p = Process.GetProcessById((int)pid))
                {
                    string name = (p.ProcessName ?? "").ToLowerInvariant();
                    if (name == "blender"
                        || name == "gameviewer"
                        || name == "mstsc"
                        || name.Contains("client-win64-shipping")
                        || name.Contains("wuthering")
                        || name == "cmd"
                        || name == "powershell"
                        || name == "pwsh"
                        || name == "windowsterminal")
                    {
                        return true;
                    }
                }
            }
            catch { }
            return false;
        }

        private static string GetWinClass(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return "";
            StringBuilder sb = new StringBuilder(128);
            NativeMethods.GetClassName(hwnd, sb, sb.Capacity);
            return sb.ToString();
        }

        private static bool IsIgnoredShellWindow(string cls)
        {
            return cls == "Progman" || cls == "WorkerW" || cls == "Shell_TrayWnd" || cls == "Shell_SecondaryTrayWnd";
        }

        private static bool IsTerminalWindow(string cls)
        {
            return cls == "ConsoleWindowClass"
                || cls == "CASCADIA_HOSTING_WINDOW_CLASS"
                || cls == "mintty"
                || cls == "PuTTY"
                || cls == "VirtualConsoleClass";
        }

        private static bool AnyModifierOrMouseHeld()
        {
            return (NativeMethods.GetAsyncKeyState(NativeMethods.VK_LBUTTON) & 0x8000) != 0
                || (NativeMethods.GetAsyncKeyState(NativeMethods.VK_RBUTTON) & 0x8000) != 0
                || (NativeMethods.GetAsyncKeyState(NativeMethods.VK_SHIFT) & 0x8000) != 0
                || (NativeMethods.GetAsyncKeyState(NativeMethods.VK_MENU) & 0x8000) != 0
                || (NativeMethods.GetAsyncKeyState(NativeMethods.VK_LWIN) & 0x8000) != 0
                || (NativeMethods.GetAsyncKeyState(NativeMethods.VK_RWIN) & 0x8000) != 0;
        }

        private class UiaCaptureResult
        {
            public string Text = "";
            public Rectangle Bounds = Rectangle.Empty;
        }

        private static UiaCaptureResult TryReadViaUIA()
        {
            UiaCaptureResult res = new UiaCaptureResult();
            try
            {
                Task<UiaCaptureResult> t = Task.Factory.StartNew<UiaCaptureResult>(delegate
                {
                    UiaCaptureResult inner = new UiaCaptureResult();
                    try
                    {
                        AutomationElement el = AutomationElement.FocusedElement;
                        if (el == null) return inner;
                        object patObj;
                        if (el.TryGetCurrentPattern(TextPattern.Pattern, out patObj))
                        {
                            TextPattern tp = patObj as TextPattern;
                            if (tp != null)
                            {
                                TextPatternRange[] sel = tp.GetSelection();
                                if (sel != null && sel.Length > 0)
                                {
                                    StringBuilder sb = new StringBuilder();
                                    Rectangle unionRect = Rectangle.Empty;
                                    for (int i = 0; i < sel.Length; i++)
                                    {
                                        string part = sel[i].GetText(320);
                                        if (!string.IsNullOrEmpty(part)) sb.Append(part);
                                        try
                                        {
                                            System.Windows.Rect[] rects = sel[i].GetBoundingRectangles();
                                            if (rects != null)
                                            {
                                                for (int rIdx = 0; rIdx < rects.Length; rIdx++)
                                                {
                                                    System.Windows.Rect wr = rects[rIdx];
                                                    if (!wr.IsEmpty && wr.Width > 0 && wr.Height > 0 && !double.IsInfinity(wr.Left) && !double.IsNaN(wr.Left))
                                                    {
                                                        Rectangle rc = new Rectangle(
                                                            (int)Math.Floor(wr.Left),
                                                            (int)Math.Floor(wr.Top),
                                                            (int)Math.Ceiling(wr.Width),
                                                            (int)Math.Ceiling(wr.Height)
                                                        );
                                                        unionRect = unionRect.IsEmpty ? rc : Rectangle.Union(unionRect, rc);
                                                    }
                                                }
                                            }
                                        }
                                        catch { }
                                    }
                                    inner.Text = sb.ToString();
                                    inner.Bounds = unionRect;
                                }
                            }
                        }
                    }
                    catch { }
                    return inner;
                });
                if (t.Wait(150))
                {
                    return t.Result ?? res;
                }
            }
            catch { }
            return res;
        }

        private string TryReadViaClipboardCopy()
        {
            if (_owner == null || _owner.IsDisposed || AnyModifierOrMouseHeld()) return "";
            if ((NativeMethods.GetAsyncKeyState(NativeMethods.VK_CONTROL) & 0x8000) != 0) return "";

            Dictionary<string, object> backup = new Dictionary<string, object>();
            uint seqBefore = 0;

            try
            {
                _owner.Invoke((MethodInvoker)delegate
                {
                    seqBefore = NativeMethods.GetClipboardSequenceNumber();
                    IDataObject old = Clipboard.GetDataObject();
                    if (old != null)
                    {
                        string[] fmts = new string[]
                        {
                            DataFormats.UnicodeText,
                            DataFormats.Text,
                            DataFormats.Html,
                            DataFormats.Rtf,
                            DataFormats.FileDrop,
                            DataFormats.Bitmap
                        };
                        for (int i = 0; i < fmts.Length; i++)
                        {
                            try
                            {
                                if (old.GetDataPresent(fmts[i], false))
                                {
                                    object v = old.GetData(fmts[i], false);
                                    if (v != null) backup[fmts[i]] = v;
                                }
                            }
                            catch { }
                        }
                    }
                });
            }
            catch { return ""; }

            // Simulate clean Ctrl+C
            NativeMethods.keybd_event((byte)NativeMethods.VK_CONTROL, 0, 0, UIntPtr.Zero);
            NativeMethods.keybd_event(NativeMethods.VK_C, 0, 0, UIntPtr.Zero);
            NativeMethods.keybd_event(NativeMethods.VK_C, 0, NativeMethods.KEYEVENTF_KEYUP, UIntPtr.Zero);
            NativeMethods.keybd_event((byte)NativeMethods.VK_CONTROL, 0, NativeMethods.KEYEVENTF_KEYUP, UIntPtr.Zero);

            bool changed = false;
            for (int i = 0; i < 8; i++)
            {
                Thread.Sleep(18);
                if (NativeMethods.GetClipboardSequenceNumber() != seqBefore)
                {
                    changed = true;
                    break;
                }
            }
            if (!changed) return "";

            string captured = "";
            try
            {
                _owner.Invoke((MethodInvoker)delegate
                {
                    try
                    {
                        if (Clipboard.ContainsText())
                        {
                            captured = Clipboard.GetText();
                        }
                    }
                    catch { }

                    // Restore user's original clipboard seamlessly
                    try
                    {
                        if (backup.Count > 0)
                        {
                            DataObject dobj = new DataObject();
                            foreach (KeyValuePair<string, object> kv in backup)
                            {
                                dobj.SetData(kv.Key, kv.Value);
                            }
                            Clipboard.SetDataObject(dobj, true);
                        }
                        else
                        {
                            Clipboard.Clear();
                        }
                    }
                    catch { }
                });
            }
            catch { }

            return captured ?? "";
        }

        private static string NormalizeValidQuery(string raw, string langFilter)
        {
            if (string.IsNullOrEmpty(raw)) return "";
            string s = Regex.Replace(raw.Trim(), "[\\r\\n\\t]+", " ").Trim();
            if (s.Length == 0 || s.Length > 260) return "";

            // Ignore URLs and local file paths
            if (s.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
                || s.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                || Regex.IsMatch(s, "^[a-zA-Z]:\\\\"))
            {
                return "";
            }

            int enCount = 0;
            int zhCount = 0;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if ((c >= 'a' && c <= 'z') || (c >= 'A' && c <= 'Z'))
                {
                    enCount++;
                }
                else if (c >= '\u4e00' && c <= '\u9fff')
                {
                    zhCount++;
                }
            }

            if (enCount == 0 && zhCount == 0) return "";
            if (langFilter == "zh") return zhCount > 0 ? s : "";
            if (langFilter == "en") return (enCount > 0 && zhCount == 0) ? s : "";
            return s;
        }

        private void RunCaptureWorker(IntPtr targetRoot, uint targetPid, bool sawIBeam, bool inContentArea, Point downPt, Point upPt)
        {
            if (!Enabled || AnyModifierOrMouseHeld()) return;
            if (Interlocked.CompareExchange(ref _busy, 1, 0) != 0) return;

            try
            {
                string cls = GetWinClass(targetRoot);
                if (IsIgnoredShellWindow(cls)) return;
                if (IsUserIgnoredApp(targetPid)) return;

                // 1. Passive zero-touch UI Automation first
                UiaCaptureResult uia = TryReadViaUIA();
                string text = uia.Text;
                Rectangle selBounds = uia.Bounds;

                // 2. Fallback to safe Ctrl+C + Clipboard Restore when in valid app content or I-Beam cursor
                if (string.IsNullOrEmpty(text)
                    && (sawIBeam || (inContentArea && IsCursorVisible()))
                    && !IsExcludedFromCopyFallback(cls, targetPid, sawIBeam))
                {
                    // If user is releasing Ctrl after Ctrl+drag, wait briefly before sending Ctrl+C
                    if (SelectionMode == "ctrl")
                    {
                        for (int w = 0; w < 22; w++)
                        {
                            if ((NativeMethods.GetAsyncKeyState(NativeMethods.VK_CONTROL) & 0x8000) == 0) break;
                            Thread.Sleep(25);
                        }
                    }
                    text = TryReadViaClipboardCopy();
                    selBounds = Rectangle.Empty;
                }

                string clean = NormalizeValidQuery(text, SelectionLang);
                if (string.IsNullOrEmpty(clean)) return;

                int now = Environment.TickCount;
                if (string.Equals(clean, _lastDelivered, StringComparison.Ordinal) && unchecked(now - _lastDeliveredTick) < 1200)
                {
                    return;
                }
                _lastDelivered = clean;
                _lastDeliveredTick = now;

                // Validate UIA rect; fallback to mouse selection bounding box if missing or off-anchor
                if (selBounds.IsEmpty || selBounds.Width <= 0 || selBounds.Height <= 0)
                {
                    int left = Math.Min(downPt.X, upPt.X);
                    int right = Math.Max(downPt.X, upPt.X);
                    int top = Math.Min(downPt.Y, upPt.Y) - 18;
                    int bottom = Math.Max(downPt.Y, upPt.Y) + 18;
                    selBounds = Rectangle.FromLTRB(left, top, Math.Max(left + 8, right), Math.Max(top + 36, bottom));
                }

                SelectionCapturedInfo info = new SelectionCapturedInfo();
                info.Text = clean;
                info.AnchorPt = upPt;
                info.SelectionBounds = selBounds;

                Action<SelectionCapturedInfo> handler = SelectionCaptured;
                if (handler != null) handler(info);
            }
            finally
            {
                Interlocked.Exchange(ref _busy, 0);
            }
        }

        public void ResetLastDelivered()
        {
            _lastDelivered = "";
            _lastDeliveredTick = 0;
        }

        public void Dispose()
        {
            CancelHoldTimer();
            if (_settleTimer != null)
            {
                _settleTimer.Dispose();
                _settleTimer = null;
            }
            if (_hookHandle != IntPtr.Zero)
            {
                NativeMethods.UnhookWindowsHookEx(_hookHandle);
                _hookHandle = IntPtr.Zero;
            }
        }
    }

    internal class OfflineSense
    {
        public string pos;
        public string tran;
    }

    internal class OfflineEnEntry
    {
        public string word;
        public List<OfflineSense> trs;
    }

    internal class OfflineZhEntry
    {
        public string word;
        public string pos;
        public string tran;
    }

    internal class OfflineLexicon
    {
        private readonly Dictionary<string, OfflineEnEntry> _enMap = new Dictionary<string, OfflineEnEntry>(StringComparer.OrdinalIgnoreCase);
        private readonly List<string> _enKeys = new List<string>();
        private readonly Dictionary<string, List<OfflineZhEntry>> _zhMap = new Dictionary<string, List<OfflineZhEntry>>(StringComparer.Ordinal);
        private readonly List<string> _zhKeys = new List<string>();
        private volatile bool _loaded = false;

        public void LoadAsync(string dataDir)
        {
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    string enPath = Path.Combine(dataDir, "offline_en.tsv");
                    if (File.Exists(enPath))
                    {
                        using (StreamReader sr = new StreamReader(enPath, Encoding.UTF8))
                        {
                            string line;
                            while ((line = sr.ReadLine()) != null)
                            {
                                string[] cols = line.Split('\t');
                                if (cols.Length < 3) continue;
                                string key = cols[0];
                                string word = cols[1];
                                string[] rawSenses = cols[2].Split(new string[] { "||" }, StringSplitOptions.RemoveEmptyEntries);
                                List<OfflineSense> list = new List<OfflineSense>();
                                for (int i = 0; i < rawSenses.Length; i++)
                                {
                                    int idx = rawSenses[i].IndexOf("::");
                                    if (idx >= 0)
                                    {
                                        OfflineSense s = new OfflineSense();
                                        s.pos = rawSenses[i].Substring(0, idx);
                                        s.tran = rawSenses[i].Substring(idx + 2);
                                        list.Add(s);
                                    }
                                }
                                if (list.Count > 0 && !_enMap.ContainsKey(key))
                                {
                                    OfflineEnEntry e = new OfflineEnEntry();
                                    e.word = word;
                                    e.trs = list;
                                    _enMap[key] = e;
                                    _enKeys.Add(key);
                                }
                            }
                        }
                    }

                    string zhPath = Path.Combine(dataDir, "offline_zh.tsv");
                    if (File.Exists(zhPath))
                    {
                        using (StreamReader sr = new StreamReader(zhPath, Encoding.UTF8))
                        {
                            string line;
                            while ((line = sr.ReadLine()) != null)
                            {
                                string[] cols = line.Split('\t');
                                if (cols.Length < 2) continue;
                                string term = cols[0];
                                string[] rawItems = cols[1].Split(new string[] { "||" }, StringSplitOptions.RemoveEmptyEntries);
                                List<OfflineZhEntry> list = new List<OfflineZhEntry>();
                                for (int i = 0; i < rawItems.Length; i++)
                                {
                                    string[] p = rawItems[i].Split(new string[] { "::" }, StringSplitOptions.None);
                                    if (p.Length >= 3)
                                    {
                                        OfflineZhEntry z = new OfflineZhEntry();
                                        z.word = p[0];
                                        z.pos = p[1];
                                        z.tran = p[2];
                                        list.Add(z);
                                    }
                                }
                                if (list.Count > 0 && !_zhMap.ContainsKey(term))
                                {
                                    _zhMap[term] = list;
                                    _zhKeys.Add(term);
                                }
                            }
                        }
                    }
                    _loaded = true;
                }
                catch { }
            });
        }

        public OfflineEnEntry LookupEnglish(string word)
        {
            if (!_loaded || string.IsNullOrEmpty(word)) return null;
            string q = word.Trim().ToLowerInvariant();
            OfflineEnEntry entry;
            if (_enMap.TryGetValue(q, out entry)) return entry;

            // Simple morphological fallback when offline
            string[] suffixes = new string[] { "s", "es", "ed", "d", "ing", "er", "est", "ly" };
            for (int i = 0; i < suffixes.Length; i++)
            {
                string suf = suffixes[i];
                if (q.Length > suf.Length + 2 && q.EndsWith(suf))
                {
                    string stem = q.Substring(0, q.Length - suf.Length);
                    if (_enMap.TryGetValue(stem, out entry)) return entry;
                    if (_enMap.TryGetValue(stem + "e", out entry)) return entry;
                }
            }
            if (q.Length > 4 && q.EndsWith("ies"))
            {
                string stem = q.Substring(0, q.Length - 3) + "y";
                if (_enMap.TryGetValue(stem, out entry)) return entry;
            }
            return null;
        }

        public List<OfflineZhEntry> LookupChinese(string term)
        {
            if (!_loaded || string.IsNullOrEmpty(term)) return null;
            string q = term.Trim();
            List<OfflineZhEntry> exact;
            if (_zhMap.TryGetValue(q, out exact)) return exact;

            // Partial containment search in offline Chinese terms
            List<OfflineZhEntry> partial = new List<OfflineZhEntry>();
            HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < _zhKeys.Count && partial.Count < 12; i++)
            {
                if (_zhKeys[i].Contains(q))
                {
                    List<OfflineZhEntry> items = _zhMap[_zhKeys[i]];
                    for (int j = 0; j < items.Count && partial.Count < 12; j++)
                    {
                        if (seen.Add(items[j].word))
                        {
                            partial.Add(items[j]);
                        }
                    }
                }
            }
            return partial.Count > 0 ? partial : null;
        }

        public List<Dictionary<string, string>> Suggest(string prefix, bool isZh)
        {
            List<Dictionary<string, string>> res = new List<Dictionary<string, string>>();
            if (!_loaded || string.IsNullOrEmpty(prefix)) return res;
            string q = prefix.Trim();
            if (isZh)
            {
                for (int i = 0; i < _zhKeys.Count && res.Count < 6; i++)
                {
                    if (_zhKeys[i].StartsWith(q, StringComparison.Ordinal))
                    {
                        List<OfflineZhEntry> list = _zhMap[_zhKeys[i]];
                        List<string> words = new List<string>();
                        for (int j = 0; j < list.Count && j < 4; j++) words.Add(list[j].word);
                        Dictionary<string, string> d = new Dictionary<string, string>();
                        d["entry"] = _zhKeys[i];
                        d["explain"] = string.Join("; ", words.ToArray());
                        res.Add(d);
                    }
                }
            }
            else
            {
                string ql = q.ToLowerInvariant();
                int idx = _enKeys.BinarySearch(ql, StringComparer.Ordinal);
                if (idx < 0) idx = ~idx;
                for (int i = idx; i < _enKeys.Count && res.Count < 6; i++)
                {
                    if (!_enKeys[i].StartsWith(ql, StringComparison.Ordinal)) break;
                    OfflineEnEntry e = _enMap[_enKeys[i]];
                    List<string> parts = new List<string>();
                    for (int j = 0; j < e.trs.Count && j < 3; j++)
                    {
                        parts.Add((e.trs[j].pos + " " + e.trs[j].tran).Trim());
                    }
                    Dictionary<string, string> d = new Dictionary<string, string>();
                    d["entry"] = e.word;
                    d["explain"] = string.Join("；", parts.ToArray());
                    res.Add(d);
                }
            }
            return res;
        }
    }

    internal sealed class FloatingTriggerForm : Form
    {
        private readonly Image _badgeImg;
        private readonly System.Windows.Forms.Timer _hideTimer;
        private SelectionCapturedInfo _pending;
        private Color _accent = Color.FromArgb(108, 92, 231);

        public event Action<SelectionCapturedInfo> TriggerClicked;

        public FloatingTriggerForm(string badgePath)
        {
            FormBorderStyle = FormBorderStyle.None;
            ShowInTaskbar = false;
            TopMost = true;
            StartPosition = FormStartPosition.Manual;
            DoubleBuffered = true;
            Cursor = Cursors.Hand;
            BackColor = Color.FromArgb(246, 244, 255);
            Size = new Size(34, 34);

            if (File.Exists(badgePath))
            {
                try
                {
                    using (Image tmp = Image.FromFile(badgePath))
                    {
                        _badgeImg = new Bitmap(tmp);
                    }
                }
                catch { }
            }

            _hideTimer = new System.Windows.Forms.Timer();
            _hideTimer.Interval = 4200;
            _hideTimer.Tick += delegate { HideTrigger(); };
        }

        protected override bool ShowWithoutActivation
        {
            get { return true; }
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= NativeMethods.WS_EX_TOOLWINDOW | NativeMethods.WS_EX_NOACTIVATE;
                return cp;
            }
        }

        public void ShowForSelection(SelectionCapturedInfo info, double dpr, Color accentColor)
        {
            if (IsDisposed || info == null) return;
            _pending = info;
            _accent = accentColor;

            int sz = (int)Math.Round(30 * dpr);
            if (sz < 28) sz = 28;
            if (Width != sz || Height != sz)
            {
                Size = new Size(sz, sz);
                using (GraphicsPath gp = new GraphicsPath())
                {
                    gp.AddEllipse(0, 0, sz, sz);
                    Region = new Region(gp);
                }
            }

            Rectangle wa = Screen.FromPoint(info.AnchorPt).WorkingArea;
            int offset = (int)Math.Round(10 * dpr);
            int x = info.AnchorPt.X + offset;
            int y = info.AnchorPt.Y + offset;
            if (x + Width > wa.Right - 6) x = info.AnchorPt.X - Width - offset;
            if (y + Height > wa.Bottom - 6) y = info.AnchorPt.Y - Height - offset;
            x = Math.Max(wa.Left + 4, Math.Min(wa.Right - Width - 4, x));
            y = Math.Max(wa.Top + 4, Math.Min(wa.Bottom - Height - 4, y));

            NativeMethods.SetWindowPos(
                Handle,
                NativeMethods.HWND_TOPMOST,
                x, y, sz, sz,
                NativeMethods.SWP_NOACTIVATE
            );
            NativeMethods.ShowWindow(Handle, NativeMethods.SW_SHOWNOACTIVATE);
            Invalidate();

            _hideTimer.Stop();
            _hideTimer.Start();
        }

        public void HideTrigger()
        {
            _hideTimer.Stop();
            _pending = null;
            if (Visible) Hide();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                SelectionCapturedInfo item = _pending;
                HideTrigger();
                if (item != null)
                {
                    Action<SelectionCapturedInfo> handler = TriggerClicked;
                    if (handler != null) handler(item);
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            int w = ClientSize.Width;
            int h = ClientSize.Height;
            using (SolidBrush bgBrush = new SolidBrush(Color.FromArgb(248, 246, 255)))
            {
                g.FillEllipse(bgBrush, 0, 0, w - 1, h - 1);
            }

            if (_badgeImg != null)
            {
                using (GraphicsPath clip = new GraphicsPath())
                {
                    clip.AddEllipse(2, 2, w - 4, h - 4);
                    g.SetClip(clip);
                    g.DrawImage(_badgeImg, new Rectangle(2, 2, w - 4, h - 4));
                    g.ResetClip();
                }
            }
            else
            {
                using (SolidBrush txtBrush = new SolidBrush(_accent))
                using (Font f = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold))
                using (StringFormat sf = new StringFormat())
                {
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    g.DrawString("译", f, txtBrush, new RectangleF(0, 0, w, h), sf);
                }
            }

            using (Pen borderPen = new Pen(_accent, 2f))
            {
                g.DrawEllipse(borderPen, 1, 1, w - 3, h - 3);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (_hideTimer != null) _hideTimer.Dispose();
                if (_badgeImg != null) _badgeImg.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    internal class MainForm : Form
    {
        private const int HOTKEY_ID = 0x5159;
        private const string AUTOSTART_REG_PATH = "Software\\Microsoft\\Windows\\CurrentVersion\\Run";
        private const string AUTOSTART_VALUE_NAME = "QingYiDict";

        private readonly string _baseDir;
        private readonly string _dataDir;
        private readonly string _configPath;
        private readonly string _historyPath;
        private readonly OfflineLexicon _lexicon = new OfflineLexicon();
        private readonly JavaScriptSerializer _json = new JavaScriptSerializer();
        private readonly Dictionary<string, string> _audioCache = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        private readonly object _audioLock = new object();

        private WebView2 _webView;
        private NotifyIcon _trayIcon;
        private SelectionWatcher _selectionWatcher;
        private FloatingTriggerForm _floatingTrigger;
        private MenuItem _traySelectMenuItem;
        private MenuItem _trayLangBothItem;
        private MenuItem _trayLangZhItem;
        private MenuItem _trayLangEnItem;
        private bool _webReady = false;
        private double _dpr = 1.0;
        private readonly string _initialQuery;
        private bool _followSelection = true;
        private bool _anchorBottomActive = false;
        private int _anchorBottomY = 0;
        private int _savedMaxHeightCss = 220;
        private bool _closeToTray = true;
        private bool _exiting = false;
        private string _hotkeySpec = "Alt+Q";
        private bool _hotkeyRegistered = false;
        private string _startupPosMode = "topRight";
        private int _savedWinX = int.MinValue;
        private int _savedWinY = int.MinValue;
        private bool _autoCollapseOnBlur = false;
        private bool _autoTopOnHold = true;
        private bool _desiredTopMost = false;
        private bool _startupHoldPromoted = false;
        private System.Windows.Forms.Timer _startupTopCheckTimer;
        private int _startupTopCheckTicks = 0;
        private bool _isUserDragging = false;
        private Color _themeAccentColor = Color.FromArgb(108, 92, 231);

        public MainForm(string initialQuery)
        {
            _initialQuery = initialQuery ?? "";
            _json.MaxJsonLength = int.MaxValue;
            _baseDir = AppDomain.CurrentDomain.BaseDirectory;
            _dataDir = Path.Combine(_baseDir, "data");
            Directory.CreateDirectory(_dataDir);
            _configPath = Path.Combine(_baseDir, "config.json");
            _historyPath = Path.Combine(_dataDir, "history.json");

            _lexicon.LoadAsync(_dataDir);

            Text = "轻译双语词典 · QingYi";
            FormBorderStyle = FormBorderStyle.None;
            StartPosition = FormStartPosition.Manual;
            ShowInTaskbar = true;
            BackColor = Color.FromArgb(245, 243, 255);
            DoubleBuffered = true;

            string iconPath = Path.Combine(_baseDir, "icon.ico");
            if (File.Exists(iconPath))
            {
                Icon = new Icon(iconPath);
            }

            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
            {
                _dpr = g.DpiX / 96.0;
            }
            if (_dpr < 1.0) _dpr = 1.0;

            int initW = (int)Math.Round(380 * _dpr);
            int initH = (int)Math.Round(72 * _dpr);
            Size = new Size(initW, initH);

            _selectionWatcher = new SelectionWatcher(this);
            _selectionWatcher.SelectionCaptured += OnExternalSelectionCaptured;
            _selectionWatcher.OutsideClickDetected += OnOutsideMouseDown;
            _selectionWatcher.MouseHoldDetected += OnMouseHoldDetected;

            string badgePath = Path.Combine(_baseDir, "assets", "avatar_badge.png");
            _floatingTrigger = new FloatingTriggerForm(badgePath);
            _floatingTrigger.TriggerClicked += delegate(SelectionCapturedInfo info)
            {
                DeliverSelectionToMainForm(info);
            };

            ApplySavedWindowDefaults();
            ApplyStartupPosition();
            InitTray();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                if (_desiredTopMost)
                {
                    cp.ExStyle |= NativeMethods.WS_EX_TOPMOST;
                }
                return cp;
            }
        }

        private void ApplyDesiredTopMost(bool enable)
        {
            _desiredTopMost = enable;
            if (TopMost != enable)
            {
                TopMost = enable;
            }
            if (IsHandleCreated)
            {
                NativeMethods.SetWindowPos(
                    Handle,
                    enable ? NativeMethods.HWND_TOPMOST : NativeMethods.HWND_NOTOPMOST,
                    0, 0, 0, 0,
                    NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE
                );
            }
        }

        private void ApplyStartupPosition()
        {
            if (_startupPosMode == "remember" && _savedWinX != int.MinValue && _savedWinY != int.MinValue)
            {
                Rectangle wa = Screen.FromPoint(new Point(_savedWinX, _savedWinY)).WorkingArea;
                int x = Math.Max(wa.Left + 4, Math.Min(wa.Right - Width - 4, _savedWinX));
                int y = Math.Max(wa.Top + 4, Math.Min(wa.Bottom - Height - 4, _savedWinY));
                Location = new Point(x, y);
            }
            else
            {
                SnapToTopRight();
            }
        }

        private void SnapToTopRight()
        {
            Rectangle wa = Screen.FromControl(this).WorkingArea;
            int margin = (int)Math.Round(12 * _dpr);
            int x = Math.Max(wa.Left + margin, wa.Right - Width - margin);
            int y = wa.Top + margin;
            Location = new Point(x, y);
        }

        private void SnapToTopRightAndSave()
        {
            _anchorBottomActive = false;
            if (!Visible)
            {
                RestoreAndFocus();
            }
            SnapToTopRight();
            _savedWinX = Left;
            _savedWinY = Top;
            PersistWindowPosToConfig();
            PostWindowPosSaved();
        }

        private void OnOutsideMouseDown()
        {
            if (_floatingTrigger != null && _floatingTrigger.Visible)
            {
                _floatingTrigger.HideTrigger();
            }
            if (_autoCollapseOnBlur && Visible && WindowState != FormWindowState.Minimized)
            {
                PostSimpleEvent("collapseOverlay", true);
            }
        }

        private void OnExternalSelectionCaptured(SelectionCapturedInfo info)
        {
            if (IsDisposed || info == null || string.IsNullOrEmpty(info.Text)) return;
            BeginInvoke((MethodInvoker)delegate
            {
                if (!_webReady || IsDisposed) return;

                if (_selectionWatcher != null && _selectionWatcher.SelectionMode == "icon" && _floatingTrigger != null)
                {
                    _floatingTrigger.ShowForSelection(info, _dpr, _themeAccentColor);
                    return;
                }

                DeliverSelectionToMainForm(info);
            });
        }

        private void OnMouseHoldDetected()
        {
            if (_autoTopOnHold && Visible && WindowState != FormWindowState.Minimized)
            {
                PromoteTopMostNoActivate(true);
            }
        }

        private void CheckStartupMouseHoldTopMost()
        {
            if (IsDisposed || !IsHandleCreated) return;
            if (_autoTopOnHold && (NativeMethods.GetAsyncKeyState(NativeMethods.VK_LBUTTON) & 0x8000) != 0)
            {
                _startupHoldPromoted = true;
                PromoteTopMostNoActivate(true);
            }
            else if (_desiredTopMost || TopMost)
            {
                ApplyDesiredTopMost(true);
            }
        }

        private void PromoteTopMostNoActivate(bool notifyUi)
        {
            if (IsDisposed || !IsHandleCreated) return;
            bool changed = !_desiredTopMost || !TopMost;
            ApplyDesiredTopMost(true);
            if (changed && notifyUi && _webReady)
            {
                PostSimpleEvent("topMostChanged", true);
            }
        }

        private void DeliverSelectionToMainForm(SelectionCapturedInfo info)
        {
            if (IsDisposed || !_webReady || info == null || string.IsNullOrEmpty(info.Text)) return;

            if (!Visible)
            {
                NativeMethods.ShowWindow(Handle, NativeMethods.SW_SHOWNOACTIVATE);
            }
            if (_selectionWatcher != null)
            {
                _selectionWatcher.AllowHiddenCapture = false;
            }
            if (_autoTopOnHold)
            {
                PromoteTopMostNoActivate(true);
            }

            if (_followSelection)
            {
                Rectangle wa = Screen.FromPoint(info.AnchorPt).WorkingArea;
                int gap = (int)Math.Round(12 * _dpr);
                int pad = (int)Math.Round(8 * _dpr);
                int expectedH = Math.Max(Height, (int)Math.Round((74 + _savedMaxHeightCss) * _dpr));

                int prefX = info.SelectionBounds.Width < Width
                    ? info.SelectionBounds.Left - (int)Math.Round(24 * _dpr)
                    : info.AnchorPt.X - (Width / 3);
                int targetX = Math.Max(wa.Left + pad, Math.Min(wa.Right - Width - pad, prefX));

                int targetY;
                if (info.SelectionBounds.Bottom + gap + expectedH <= wa.Bottom - pad)
                {
                    targetY = Math.Max(wa.Top + pad, info.SelectionBounds.Bottom + gap);
                    _anchorBottomActive = false;
                }
                else if (info.SelectionBounds.Top - gap - Height >= wa.Top + pad)
                {
                    _anchorBottomActive = true;
                    _anchorBottomY = info.SelectionBounds.Top - gap;
                    targetY = Math.Max(wa.Top + pad, _anchorBottomY - Height);
                }
                else
                {
                    _anchorBottomActive = false;
                    targetY = Math.Max(wa.Top + pad, Math.Min(wa.Bottom - Height - pad, info.AnchorPt.Y + gap));
                }

                NativeMethods.SetWindowPos(
                    Handle,
                    TopMost ? NativeMethods.HWND_TOPMOST : NativeMethods.HWND_TOP,
                    targetX, targetY, 0, 0,
                    NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE
                );
            }
            else
            {
                NativeMethods.SetWindowPos(
                    Handle,
                    TopMost ? NativeMethods.HWND_TOPMOST : NativeMethods.HWND_TOP,
                    0, 0, 0, 0,
                    NativeMethods.SWP_NOMOVE | NativeMethods.SWP_NOSIZE | NativeMethods.SWP_NOACTIVATE
                );
            }

            Dictionary<string, object> payload = new Dictionary<string, object>();
            payload["type"] = "externalSelection";
            payload["query"] = info.Text;
            PostJson(payload);
        }

        private bool _wvInitialized = false;

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            if (!_wvInitialized)
            {
                _wvInitialized = true;
                if (_floatingTrigger != null)
                {
                    _selectionWatcher.SetTriggerHwnd(_floatingTrigger.Handle);
                }
                InitWebView();
                _selectionWatcher.Start();
                CheckStartupMouseHoldTopMost();

                _startupTopCheckTicks = 0;
                _startupTopCheckTimer = new System.Windows.Forms.Timer();
                _startupTopCheckTimer.Interval = 350;
                _startupTopCheckTimer.Tick += delegate
                {
                    _startupTopCheckTicks++;
                    CheckStartupMouseHoldTopMost();
                    if (_startupTopCheckTicks >= 6 && _startupTopCheckTimer != null)
                    {
                        _startupTopCheckTimer.Stop();
                        _startupTopCheckTimer.Dispose();
                        _startupTopCheckTimer = null;
                    }
                };
                _startupTopCheckTimer.Start();
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            try
            {
                int pref = NativeMethods.DWMWCP_ROUND;
                NativeMethods.DwmSetWindowAttribute(Handle, NativeMethods.DWMWA_WINDOW_CORNER_PREFERENCE, ref pref, Marshal.SizeOf(typeof(int)));
            }
            catch { }
            ApplyHotkey(_hotkeySpec, false);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == NativeMethods.WM_HOTKEY && m.WParam.ToInt32() == HOTKEY_ID)
            {
                ToggleByHotkey();
            }
            else if (m.Msg == NativeMethods.WM_EXITSIZEMOVE && _isUserDragging)
            {
                _isUserDragging = false;
                _savedWinX = Left;
                _savedWinY = Top;
                PersistWindowPosToConfig();
                PostWindowPosSaved();
            }
            base.WndProc(ref m);
        }

        private void ToggleByHotkey()
        {
            if (!Visible || WindowState == FormWindowState.Minimized)
            {
                RestoreAndFocus();
            }
            else if (NativeMethods.GetForegroundWindow() == Handle)
            {
                if (_closeToTray)
                {
                    HideToTray();
                }
                else
                {
                    WindowState = FormWindowState.Minimized;
                }
            }
            else
            {
                RestoreAndFocus();
            }
        }

        private bool ApplyHotkey(string spec, bool notifyUi)
        {
            _hotkeySpec = string.IsNullOrEmpty(spec) ? "off" : spec;
            if (IsHandleCreated)
            {
                try { NativeMethods.UnregisterHotKey(Handle, HOTKEY_ID); } catch { }
            }
            _hotkeyRegistered = false;

            uint mods = 0;
            uint vk = 0;
            if (_hotkeySpec == "Alt+Q")
            {
                mods = NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT;
                vk = NativeMethods.VK_Q;
            }
            else if (_hotkeySpec == "Alt+Space")
            {
                mods = NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT;
                vk = NativeMethods.VK_SPACE;
            }
            else if (_hotkeySpec == "Ctrl+Alt+Q")
            {
                mods = NativeMethods.MOD_CONTROL | NativeMethods.MOD_ALT | NativeMethods.MOD_NOREPEAT;
                vk = NativeMethods.VK_Q;
            }
            else if (_hotkeySpec == "Ctrl+Shift+Q")
            {
                mods = NativeMethods.MOD_CONTROL | NativeMethods.MOD_SHIFT | NativeMethods.MOD_NOREPEAT;
                vk = NativeMethods.VK_Q;
            }

            if (vk != 0 && IsHandleCreated)
            {
                _hotkeyRegistered = NativeMethods.RegisterHotKey(Handle, HOTKEY_ID, mods, vk);
            }
            else if (vk == 0)
            {
                _hotkeyRegistered = true;
            }

            if (notifyUi && _webReady)
            {
                Dictionary<string, object> p = new Dictionary<string, object>();
                p["type"] = "hotkeyStatus";
                p["spec"] = _hotkeySpec;
                p["ok"] = _hotkeyRegistered;
                PostJson(p);
            }
            return _hotkeyRegistered;
        }

        private static bool IsAutoStartEnabled()
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(AUTOSTART_REG_PATH, false))
                {
                    if (key == null) return false;
                    object val = key.GetValue(AUTOSTART_VALUE_NAME);
                    return val != null && !string.IsNullOrEmpty(Convert.ToString(val));
                }
            }
            catch { return false; }
        }

        private static bool SetAutoStart(bool enable)
        {
            try
            {
                using (RegistryKey key = Registry.CurrentUser.OpenSubKey(AUTOSTART_REG_PATH, true))
                {
                    if (key == null) return false;
                    if (enable)
                    {
                        key.SetValue(AUTOSTART_VALUE_NAME, "\"" + Application.ExecutablePath + "\"");
                    }
                    else
                    {
                        if (key.GetValue(AUTOSTART_VALUE_NAME) != null)
                        {
                            key.DeleteValue(AUTOSTART_VALUE_NAME, false);
                        }
                    }
                    return true;
                }
            }
            catch { return false; }
        }

        private void PersistWindowPosToConfig()
        {
            try
            {
                Dictionary<string, object> cfg = ReadJsonFile(_configPath) as Dictionary<string, object>;
                if (cfg == null) cfg = new Dictionary<string, object>();
                cfg["savedX"] = _savedWinX;
                cfg["savedY"] = _savedWinY;
                File.WriteAllText(_configPath, _json.Serialize(cfg), Encoding.UTF8);
            }
            catch { }
        }

        private void PostWindowPosSaved()
        {
            if (!_webReady) return;
            Dictionary<string, object> p = new Dictionary<string, object>();
            p["type"] = "windowPosSaved";
            p["x"] = _savedWinX;
            p["y"] = _savedWinY;
            PostJson(p);
        }

        private void ApplySavedWindowDefaults()
        {
            try
            {
                if (File.Exists(_configPath))
                {
                    string raw = File.ReadAllText(_configPath, Encoding.UTF8);
                    Dictionary<string, object> cfg = _json.DeserializeObject(raw) as Dictionary<string, object>;
                    if (cfg != null)
                    {
                        if (cfg.ContainsKey("opacity"))
                        {
                            double op = Convert.ToDouble(cfg["opacity"]);
                            if (op >= 0.65 && op <= 1.0) Opacity = op;
                        }
                        if (cfg.ContainsKey("alwaysOnTop"))
                        {
                            _desiredTopMost = Convert.ToBoolean(cfg["alwaysOnTop"]);
                            TopMost = _desiredTopMost;
                        }
                        if (cfg.ContainsKey("selectionTranslate") && _selectionWatcher != null)
                        {
                            _selectionWatcher.Enabled = Convert.ToBoolean(cfg["selectionTranslate"]);
                        }
                        if (cfg.ContainsKey("selectionFollow"))
                        {
                            _followSelection = Convert.ToBoolean(cfg["selectionFollow"]);
                        }
                        if (cfg.ContainsKey("maxHeight"))
                        {
                            int mh = Convert.ToInt32(cfg["maxHeight"]);
                            if (mh >= 120 && mh <= 420) _savedMaxHeightCss = mh;
                        }
                        if (cfg.ContainsKey("width"))
                        {
                            int lw = Convert.ToInt32(cfg["width"]);
                            if (lw >= 280 && lw <= 800)
                            {
                                Width = (int)Math.Round(lw * _dpr);
                            }
                        }
                        if (cfg.ContainsKey("closeToTray"))
                        {
                            _closeToTray = Convert.ToBoolean(cfg["closeToTray"]);
                        }
                        if (cfg.ContainsKey("hotkey"))
                        {
                            _hotkeySpec = Convert.ToString(cfg["hotkey"]) ?? "Alt+Q";
                        }
                        if (cfg.ContainsKey("startupPosMode"))
                        {
                            _startupPosMode = Convert.ToString(cfg["startupPosMode"]) ?? "topRight";
                        }
                        if (cfg.ContainsKey("savedX") && cfg["savedX"] != null)
                        {
                            _savedWinX = Convert.ToInt32(cfg["savedX"]);
                        }
                        if (cfg.ContainsKey("savedY") && cfg["savedY"] != null)
                        {
                            _savedWinY = Convert.ToInt32(cfg["savedY"]);
                        }
                        if (cfg.ContainsKey("autoCollapseOnBlur"))
                        {
                            _autoCollapseOnBlur = Convert.ToBoolean(cfg["autoCollapseOnBlur"]);
                        }
                        if (cfg.ContainsKey("selectionMode") && _selectionWatcher != null)
                        {
                            _selectionWatcher.SelectionMode = Convert.ToString(cfg["selectionMode"]) ?? "direct";
                        }
                        if (cfg.ContainsKey("selectionLang") && _selectionWatcher != null)
                        {
                            _selectionWatcher.SelectionLang = Convert.ToString(cfg["selectionLang"]) ?? "both";
                        }
                        if (cfg.ContainsKey("autoTopOnHold"))
                        {
                            _autoTopOnHold = Convert.ToBoolean(cfg["autoTopOnHold"]);
                        }
                        if (_selectionWatcher != null)
                        {
                            _selectionWatcher.AutoTopOnHold = _autoTopOnHold;
                        }
                        if (cfg.ContainsKey("ignoredApps") && _selectionWatcher != null)
                        {
                            _selectionWatcher.SetIgnoredApps(Convert.ToString(cfg["ignoredApps"]));
                        }
                    }
                }
            }
            catch { }
        }

        private void InitTray()
        {
            ContextMenu menu = new ContextMenu();
            menu.MenuItems.Add("显示主窗口", delegate { RestoreAndFocus(); });
            menu.MenuItems.Add("贴回右上角", delegate { SnapToTopRightAndSave(); });
            _traySelectMenuItem = new MenuItem("鼠标划词翻译", delegate
            {
                if (_selectionWatcher != null)
                {
                    _selectionWatcher.Enabled = !_selectionWatcher.Enabled;
                    _traySelectMenuItem.Checked = _selectionWatcher.Enabled;
                    PostSimpleEvent("selectionTranslateChanged", _selectionWatcher.Enabled);
                }
            });
            _traySelectMenuItem.Checked = _selectionWatcher == null || _selectionWatcher.Enabled;
            menu.MenuItems.Add(_traySelectMenuItem);

            MenuItem langMenu = new MenuItem("划词识别语言");
            _trayLangBothItem = new MenuItem("中英双语", delegate { SetSelectionLangFromTray("both"); });
            _trayLangZhItem = new MenuItem("只识别中文", delegate { SetSelectionLangFromTray("zh"); });
            _trayLangEnItem = new MenuItem("只识别英文", delegate { SetSelectionLangFromTray("en"); });
            _trayLangBothItem.RadioCheck = true;
            _trayLangZhItem.RadioCheck = true;
            _trayLangEnItem.RadioCheck = true;
            langMenu.MenuItems.Add(_trayLangBothItem);
            langMenu.MenuItems.Add(_trayLangZhItem);
            langMenu.MenuItems.Add(_trayLangEnItem);
            UpdateTrayLangChecks(_selectionWatcher != null ? _selectionWatcher.SelectionLang : "both");
            menu.MenuItems.Add(langMenu);

            menu.MenuItems.Add("置顶切换", delegate { ApplyDesiredTopMost(!_desiredTopMost); PostSimpleEvent("topMostChanged", _desiredTopMost); });
            menu.MenuItems.Add("-");
            menu.MenuItems.Add("退出轻译", delegate { CloseAndExit(); });

            _trayIcon = new NotifyIcon();
            _trayIcon.Icon = Icon ?? SystemIcons.Application;
            _trayIcon.Text = "轻译双语词典 · QingYi";
            _trayIcon.ContextMenu = menu;
            _trayIcon.Visible = true;
            _trayIcon.DoubleClick += delegate { RestoreAndFocus(); };
        }

        private void UpdateTrayLangChecks(string lang)
        {
            string l = string.IsNullOrEmpty(lang) ? "both" : lang;
            if (_trayLangBothItem != null) _trayLangBothItem.Checked = (l == "both");
            if (_trayLangZhItem != null) _trayLangZhItem.Checked = (l == "zh");
            if (_trayLangEnItem != null) _trayLangEnItem.Checked = (l == "en");
        }

        private void SetSelectionLangFromTray(string lang)
        {
            if (_selectionWatcher != null) _selectionWatcher.SelectionLang = lang;
            UpdateTrayLangChecks(lang);
            PostSimpleEvent("selectionLangChanged", lang);
        }

        public void HideToTray()
        {
            if (_floatingTrigger != null) _floatingTrigger.HideTrigger();
            if (_selectionWatcher != null) _selectionWatcher.AllowHiddenCapture = true;
            Hide();
        }

        public void RestoreAndFocus()
        {
            if (_selectionWatcher != null) _selectionWatcher.AllowHiddenCapture = false;
            if (WindowState == FormWindowState.Minimized)
            {
                WindowState = FormWindowState.Normal;
            }
            Show();
            Activate();
            NativeMethods.SetForegroundWindow(Handle);
            if (_webReady && _webView != null && _webView.CoreWebView2 != null)
            {
                _webView.Focus();
                PostSimpleEvent("focusInput", true);
            }
        }

        private void CloseAndExit()
        {
            _exiting = true;
            if (IsHandleCreated)
            {
                try { NativeMethods.UnregisterHotKey(Handle, HOTKEY_ID); } catch { }
            }
            if (_startupTopCheckTimer != null)
            {
                _startupTopCheckTimer.Stop();
                _startupTopCheckTimer.Dispose();
                _startupTopCheckTimer = null;
            }
            if (_floatingTrigger != null)
            {
                _floatingTrigger.Dispose();
                _floatingTrigger = null;
            }
            if (_selectionWatcher != null)
            {
                _selectionWatcher.Dispose();
                _selectionWatcher = null;
            }
            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
                _trayIcon = null;
            }
            Application.Exit();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (!_exiting && _closeToTray && e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                HideToTray();
                return;
            }
            if (IsHandleCreated)
            {
                try { NativeMethods.UnregisterHotKey(Handle, HOTKEY_ID); } catch { }
            }
            if (_startupTopCheckTimer != null)
            {
                _startupTopCheckTimer.Stop();
                _startupTopCheckTimer.Dispose();
                _startupTopCheckTimer = null;
            }
            if (_floatingTrigger != null)
            {
                _floatingTrigger.Dispose();
                _floatingTrigger = null;
            }
            if (_selectionWatcher != null)
            {
                _selectionWatcher.Dispose();
                _selectionWatcher = null;
            }
            if (_trayIcon != null)
            {
                _trayIcon.Visible = false;
                _trayIcon.Dispose();
                _trayIcon = null;
            }
            base.OnFormClosing(e);
        }

        private async void InitWebView()
        {
            try
            {
                _webView = new WebView2();
                _webView.Dock = DockStyle.Fill;
                _webView.DefaultBackgroundColor = Color.Transparent;
                Controls.Add(_webView);

                string cacheDir = Path.Combine(_dataDir, "webview_cache");
                Directory.CreateDirectory(cacheDir);

                CoreWebView2Environment env = await CoreWebView2Environment.CreateAsync(null, cacheDir);
                await _webView.EnsureCoreWebView2Async(env);
                OnCoreWebView2Ready();
            }
            catch (Exception ex)
            {
                MessageBox.Show("界面初始化失败: " + ex.Message, "轻译双语词典", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnCoreWebView2Ready()
        {
            CoreWebView2 core = _webView.CoreWebView2;
            core.Settings.AreDefaultContextMenusEnabled = false;
            core.Settings.AreDevToolsEnabled = false;
            core.Settings.IsStatusBarEnabled = false;
            core.Settings.IsZoomControlEnabled = false;

            core.SetVirtualHostNameToFolderMapping("app.local", _baseDir, CoreWebView2HostResourceAccessKind.Allow);
            core.WebMessageReceived += OnWebMessageReceived;
            core.NavigationCompleted += delegate
            {
                _webReady = true;
                CheckStartupMouseHoldTopMost();
                SendInitState();
            };

            core.Navigate("https://app.local/ui/index.html");
        }

        private void SendInitState()
        {
            Dictionary<string, object> payload = new Dictionary<string, object>();
            payload["type"] = "initState";
            payload["alwaysOnTop"] = _desiredTopMost;
            payload["startupHoldPromoted"] = _startupHoldPromoted;
            payload["opacity"] = Opacity;
            payload["dpr"] = _dpr;
            payload["autoStart"] = IsAutoStartEnabled();
            payload["hotkey"] = _hotkeySpec;
            payload["hotkeyOk"] = _hotkeyRegistered;
            payload["windowX"] = Left;
            payload["windowY"] = Top;
            payload["config"] = ReadJsonFile(_configPath);
            payload["history"] = ReadJsonFile(_historyPath);
            if (!string.IsNullOrEmpty(_initialQuery))
            {
                payload["initialQuery"] = _initialQuery;
            }
            PostJson(payload);
        }

        private object ReadJsonFile(string path)
        {
            try
            {
                if (File.Exists(path))
                {
                    string txt = File.ReadAllText(path, Encoding.UTF8);
                    return _json.DeserializeObject(txt);
                }
            }
            catch { }
            return null;
        }

        private void PostSimpleEvent(string type, object value)
        {
            Dictionary<string, object> payload = new Dictionary<string, object>();
            payload["type"] = type;
            payload["value"] = value;
            PostJson(payload);
        }

        private void PostJson(object obj)
        {
            if (!_webReady && _webView == null) return;
            string jsonStr = _json.Serialize(obj);
            if (InvokeRequired)
            {
                BeginInvoke((MethodInvoker)delegate
                {
                    if (_webView != null && _webView.CoreWebView2 != null)
                    {
                        _webView.CoreWebView2.PostWebMessageAsJson(jsonStr);
                    }
                });
            }
            else
            {
                if (_webView != null && _webView.CoreWebView2 != null)
                {
                    _webView.CoreWebView2.PostWebMessageAsJson(jsonStr);
                }
            }
        }

        private void OnWebMessageReceived(object sender, CoreWebView2WebMessageReceivedEventArgs e)
        {
            try
            {
                Dictionary<string, object> msg = _json.DeserializeObject(e.WebMessageAsJson) as Dictionary<string, object>;
                if (msg == null || !msg.ContainsKey("type")) return;
                string type = Convert.ToString(msg["type"]);

                if (type == "drag")
                {
                    _anchorBottomActive = false;
                    _isUserDragging = true;
                    NativeMethods.ReleaseCapture();
                    NativeMethods.SendMessage(Handle, NativeMethods.WM_NCLBUTTONDOWN, (IntPtr)NativeMethods.HTCAPTION, IntPtr.Zero);
                }
                else if (type == "resize")
                {
                    int cssW = msg.ContainsKey("width") ? Convert.ToInt32(msg["width"]) : 0;
                    int cssH = msg.ContainsKey("height") ? Convert.ToInt32(msg["height"]) : 0;
                    ApplyLogicalSize(cssW, cssH);
                }
                else if (type == "snapTopRight")
                {
                    SnapToTopRightAndSave();
                }
                else if (type == "setOpacity")
                {
                    double op = Convert.ToDouble(msg["value"]);
                    if (op >= 0.65 && op <= 1.0) Opacity = op;
                }
                else if (type == "setTopMost")
                {
                    ApplyDesiredTopMost(Convert.ToBoolean(msg["value"]));
                }
                else if (type == "setCloseToTray")
                {
                    _closeToTray = Convert.ToBoolean(msg["value"]);
                }
                else if (type == "setHotkey")
                {
                    string spec = Convert.ToString(msg["value"]) ?? "off";
                    ApplyHotkey(spec, true);
                }
                else if (type == "setAutoStart")
                {
                    bool en = Convert.ToBoolean(msg["value"]);
                    bool ok = SetAutoStart(en);
                    Dictionary<string, object> resp = new Dictionary<string, object>();
                    resp["type"] = "autoStartStatus";
                    resp["enabled"] = IsAutoStartEnabled();
                    resp["ok"] = ok;
                    PostJson(resp);
                }
                else if (type == "setSelectionTranslate")
                {
                    bool en = Convert.ToBoolean(msg["value"]);
                    if (_selectionWatcher != null) _selectionWatcher.Enabled = en;
                    if (_traySelectMenuItem != null) _traySelectMenuItem.Checked = en;
                    if (!en && _floatingTrigger != null) _floatingTrigger.HideTrigger();
                }
                else if (type == "setSelectionMode")
                {
                    string mode = Convert.ToString(msg["value"]) ?? "direct";
                    if (_selectionWatcher != null) _selectionWatcher.SelectionMode = mode;
                    if (_floatingTrigger != null) _floatingTrigger.HideTrigger();
                }
                else if (type == "setSelectionLang")
                {
                    string lang = Convert.ToString(msg["value"]) ?? "both";
                    if (_selectionWatcher != null) _selectionWatcher.SelectionLang = lang;
                    UpdateTrayLangChecks(lang);
                }
                else if (type == "setAutoTopOnHold")
                {
                    _autoTopOnHold = Convert.ToBoolean(msg["value"]);
                    if (_selectionWatcher != null) _selectionWatcher.AutoTopOnHold = _autoTopOnHold;
                }
                else if (type == "setSelectionFollow")
                {
                    _followSelection = Convert.ToBoolean(msg["value"]);
                }
                else if (type == "setAutoCollapse")
                {
                    _autoCollapseOnBlur = Convert.ToBoolean(msg["value"]);
                }
                else if (type == "setIgnoredApps")
                {
                    string raw = Convert.ToString(msg["value"]) ?? "";
                    if (_selectionWatcher != null) _selectionWatcher.SetIgnoredApps(raw);
                }
                else if (type == "setStartupPosMode")
                {
                    _startupPosMode = Convert.ToString(msg["value"]) ?? "topRight";
                }
                else if (type == "cleared")
                {
                    _anchorBottomActive = false;
                    if (_selectionWatcher != null) _selectionWatcher.ResetLastDelivered();
                }
                else if (type == "setBackColor")
                {
                    try
                    {
                        string hex = Convert.ToString(msg["value"]);
                        if (!string.IsNullOrEmpty(hex)) BackColor = ColorTranslator.FromHtml(hex);
                        if (msg.ContainsKey("accent"))
                        {
                            string acc = Convert.ToString(msg["accent"]);
                            if (!string.IsNullOrEmpty(acc)) _themeAccentColor = ColorTranslator.FromHtml(acc);
                        }
                    }
                    catch { }
                }
                else if (type == "minimize")
                {
                    WindowState = FormWindowState.Minimized;
                }
                else if (type == "close")
                {
                    if (_closeToTray)
                    {
                        HideToTray();
                    }
                    else
                    {
                        CloseAndExit();
                    }
                }
                else if (type == "exitApp")
                {
                    CloseAndExit();
                }
                else if (type == "saveConfig")
                {
                    if (msg.ContainsKey("data"))
                    {
                        Dictionary<string, object> cfg = msg["data"] as Dictionary<string, object>;
                        if (cfg != null && cfg.ContainsKey("maxHeight"))
                        {
                            int mh = Convert.ToInt32(cfg["maxHeight"]);
                            if (mh >= 120 && mh <= 420) _savedMaxHeightCss = mh;
                        }
                        File.WriteAllText(_configPath, _json.Serialize(msg["data"]), Encoding.UTF8);
                    }
                }
                else if (type == "saveHistory")
                {
                    if (msg.ContainsKey("data"))
                    {
                        File.WriteAllText(_historyPath, _json.Serialize(msg["data"]), Encoding.UTF8);
                    }
                }
                else if (type == "lookup")
                {
                    string query = msg.ContainsKey("query") ? Convert.ToString(msg["query"]).Trim() : "";
                    int reqId = msg.ContainsKey("reqId") ? Convert.ToInt32(msg["reqId"]) : 0;
                    HandleLookupAsync(query, reqId);
                }
                else if (type == "suggest")
                {
                    string query = msg.ContainsKey("query") ? Convert.ToString(msg["query"]).Trim() : "";
                    int reqId = msg.ContainsKey("reqId") ? Convert.ToInt32(msg["reqId"]) : 0;
                    HandleSuggestAsync(query, reqId);
                }
                else if (type == "speak")
                {
                    string text = msg.ContainsKey("text") ? Convert.ToString(msg["text"]).Trim() : "";
                    int voiceType = msg.ContainsKey("voiceType") ? Convert.ToInt32(msg["voiceType"]) : 2;
                    HandleSpeakAsync(text, voiceType);
                }
                else if (type == "copyText")
                {
                    string text = msg.ContainsKey("text") ? Convert.ToString(msg["text"]) : "";
                    if (!string.IsNullOrEmpty(text))
                    {
                        Clipboard.SetText(text);
                    }
                }
            }
            catch { }
        }

        private void ApplyLogicalSize(int cssW, int cssH)
        {
            Rectangle wa = Screen.FromControl(this).WorkingArea;
            int targetW = Width;
            if (cssW > 0)
            {
                targetW = Math.Max((int)Math.Round(280 * _dpr), Math.Min(wa.Width - 40, (int)Math.Ceiling(cssW * _dpr)));
            }
            int targetH = Height;
            if (cssH > 0)
            {
                targetH = Math.Max((int)Math.Round(58 * _dpr), Math.Min(wa.Height - 48, (int)Math.Ceiling(cssH * _dpr)));
            }
            if (Width != targetW || Height != targetH)
            {
                Size = new Size(targetW, targetH);
                int pad = (int)Math.Round(8 * _dpr);
                if (_anchorBottomActive)
                {
                    Top = Math.Max(wa.Top + pad, _anchorBottomY - Height);
                }
                if (Bottom > wa.Bottom) Top = Math.Max(wa.Top, wa.Bottom - Height);
                if (Right > wa.Right) Left = Math.Max(wa.Left, wa.Right - Width);
            }
        }

        private static bool ContainsChinese(string s)
        {
            for (int i = 0; i < s.Length; i++)
            {
                if (s[i] >= '\u4e00' && s[i] <= '\u9fff') return true;
            }
            return false;
        }

        private static bool IsLikelySentence(string q, bool isZh)
        {
            if (q.IndexOfAny(new char[] { '。', '！', '？', '，', '；', '、', '.', '!', '?', ',', ';', '\n' }) >= 0) return true;
            if (isZh) return q.Length > 5;
            string[] words = q.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return words.Length >= 4 || q.Length > 45;
        }

        private void HandleSuggestAsync(string query, int reqId)
        {
            if (string.IsNullOrEmpty(query)) return;
            bool isZh = ContainsChinese(query);

            // Instant local suggestions
            List<Dictionary<string, string>> local = _lexicon.Suggest(query, isZh);
            Dictionary<string, object> fastPayload = new Dictionary<string, object>();
            fastPayload["type"] = "suggestResult";
            fastPayload["reqId"] = reqId;
            fastPayload["items"] = local;
            PostJson(fastPayload);

            // Online autocomplete enrichment
            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    string url = "https://dict.youdao.com/suggest?num=6&ver=3.0&doctype=json&cache=false&le=en&q=" + Uri.EscapeDataString(query);
                    string raw = HttpGet(url, 2500);
                    if (string.IsNullOrEmpty(raw)) return;
                    Dictionary<string, object> root = _json.DeserializeObject(raw) as Dictionary<string, object>;
                    if (root == null || !root.ContainsKey("data")) return;
                    Dictionary<string, object> data = root["data"] as Dictionary<string, object>;
                    if (data == null || !data.ContainsKey("entries")) return;
                    ArrayList entries = data["entries"] as ArrayList;
                    if (entries == null || entries.Count == 0) return;

                    List<Dictionary<string, string>> merged = new List<Dictionary<string, string>>();
                    HashSet<string> seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
                    for (int i = 0; i < entries.Count; i++)
                    {
                        Dictionary<string, object> item = entries[i] as Dictionary<string, object>;
                        if (item == null) continue;
                        string ent = item.ContainsKey("entry") ? Convert.ToString(item["entry"]) : "";
                        string exp = item.ContainsKey("explain") ? Convert.ToString(item["explain"]) : "";
                        if (!string.IsNullOrEmpty(ent) && seen.Add(ent))
                        {
                            Dictionary<string, string> d = new Dictionary<string, string>();
                            d["entry"] = ent;
                            d["explain"] = exp;
                            merged.Add(d);
                        }
                    }
                    for (int i = 0; i < local.Count && merged.Count < 7; i++)
                    {
                        if (seen.Add(local[i]["entry"])) merged.Add(local[i]);
                    }
                    Dictionary<string, object> payload = new Dictionary<string, object>();
                    payload["type"] = "suggestResult";
                    payload["reqId"] = reqId;
                    payload["items"] = merged;
                    PostJson(payload);
                }
                catch { }
            });
        }

        private void HandleLookupAsync(string query, int reqId)
        {
            if (string.IsNullOrEmpty(query)) return;
            bool isZh = ContainsChinese(query);
            bool isSentence = IsLikelySentence(query, isZh);

            OfflineEnEntry offEn = isZh ? null : _lexicon.LookupEnglish(query);
            List<OfflineZhEntry> offZh = isZh ? _lexicon.LookupChinese(query) : null;

            // If we have an instant offline match, send immediate preview so UI responds in <10ms
            if (offEn != null || (offZh != null && offZh.Count > 0))
            {
                Dictionary<string, object> offPayload = new Dictionary<string, object>();
                offPayload["type"] = "lookupResult";
                offPayload["reqId"] = reqId;
                offPayload["query"] = query;
                offPayload["lang"] = isZh ? "zh" : "en";
                offPayload["isSentence"] = isSentence;
                offPayload["isPreview"] = true;
                offPayload["onlineOk"] = false;
                offPayload["offlineEn"] = offEn;
                offPayload["offlineZh"] = offZh;
                PostJson(offPayload);
            }

            ThreadPool.QueueUserWorkItem(delegate
            {
                object youdaoObj = null;
                string sentenceTrans = "";
                string sentenceEngine = "";
                bool onlineOk = false;

                // 1. Query Youdao Dictionary for words/phrases
                if (query.Length <= 80)
                {
                    try
                    {
                        string dictUrl = "https://dict.youdao.com/jsonapi?q=" + Uri.EscapeDataString(query) + "&doctype=json";
                        string dictRaw = HttpGet(dictUrl, 4500);
                        if (!string.IsNullOrEmpty(dictRaw))
                        {
                            youdaoObj = _json.DeserializeObject(dictRaw);
                            onlineOk = true;
                        }
                    }
                    catch { }
                }

                // 2. Determine if we also need neural sentence/phrase translation
                bool hasDictEntry = false;
                Dictionary<string, object> ydMap = youdaoObj as Dictionary<string, object>;
                if (ydMap != null)
                {
                    if (isZh && (ydMap.ContainsKey("ce") || ydMap.ContainsKey("ce_new"))) hasDictEntry = true;
                    if (!isZh && (ydMap.ContainsKey("ec") || ydMap.ContainsKey("expand_ec"))) hasDictEntry = true;
                }

                if (isSentence || !hasDictEntry || isZh)
                {
                    try
                    {
                        sentenceTrans = TranslateYoudaoMobile(query, isZh ? "ZH_CN2EN" : "EN2ZH_CN");
                        if (!string.IsNullOrEmpty(sentenceTrans))
                        {
                            sentenceEngine = "有道翻译";
                            onlineOk = true;
                        }
                    }
                    catch { }

                    if (string.IsNullOrEmpty(sentenceTrans))
                    {
                        try
                        {
                            sentenceTrans = TranslateGoogleGtx(query, isZh ? "en" : "zh-CN");
                            if (!string.IsNullOrEmpty(sentenceTrans))
                            {
                                sentenceEngine = "Google 翻译";
                                onlineOk = true;
                            }
                        }
                        catch { }
                    }
                }

                Dictionary<string, object> finalPayload = new Dictionary<string, object>();
                finalPayload["type"] = "lookupResult";
                finalPayload["reqId"] = reqId;
                finalPayload["query"] = query;
                finalPayload["lang"] = isZh ? "zh" : "en";
                finalPayload["isSentence"] = isSentence;
                finalPayload["isPreview"] = false;
                finalPayload["onlineOk"] = onlineOk;
                finalPayload["youdao"] = youdaoObj;
                finalPayload["sentenceTrans"] = sentenceTrans;
                finalPayload["sentenceEngine"] = sentenceEngine;
                finalPayload["offlineEn"] = offEn;
                finalPayload["offlineZh"] = offZh;
                PostJson(finalPayload);
            });
        }

        private void HandleSpeakAsync(string text, int voiceType)
        {
            if (string.IsNullOrEmpty(text)) return;
            string cacheKey = voiceType + "|" + text;
            string cached;
            lock (_audioLock)
            {
                if (_audioCache.TryGetValue(cacheKey, out cached))
                {
                    PostSimpleEvent("audioData", cached);
                    return;
                }
            }

            ThreadPool.QueueUserWorkItem(delegate
            {
                try
                {
                    string url = "https://dict.youdao.com/dictvoice?audio=" + Uri.EscapeDataString(text) + "&type=" + voiceType;
                    byte[] bytes = HttpGetBytes(url, 4000);
                    if (bytes != null && bytes.Length > 200)
                    {
                        string dataUrl = "data:audio/mpeg;base64," + Convert.ToBase64String(bytes);
                        lock (_audioLock)
                        {
                            if (_audioCache.Count > 120) _audioCache.Clear();
                            _audioCache[cacheKey] = dataUrl;
                        }
                        PostSimpleEvent("audioData", dataUrl);
                        return;
                    }
                }
                catch { }
                PostSimpleEvent("audioFallback", text);
            });
        }

        private static string HttpGet(string url, int timeoutMs)
        {
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "GET";
            req.Timeout = timeoutMs;
            req.ReadWriteTimeout = timeoutMs;
            req.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36";
            using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
            using (Stream s = resp.GetResponseStream())
            using (StreamReader sr = new StreamReader(s, Encoding.UTF8))
            {
                return sr.ReadToEnd();
            }
        }

        private static byte[] HttpGetBytes(string url, int timeoutMs)
        {
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create(url);
            req.Method = "GET";
            req.Timeout = timeoutMs;
            req.ReadWriteTimeout = timeoutMs;
            req.UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36";
            using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
            using (Stream s = resp.GetResponseStream())
            using (MemoryStream ms = new MemoryStream())
            {
                byte[] buf = new byte[8192];
                int read;
                while ((read = s.Read(buf, 0, buf.Length)) > 0)
                {
                    ms.Write(buf, 0, read);
                }
                return ms.ToArray();
            }
        }

        private static string TranslateYoudaoMobile(string text, string type)
        {
            HttpWebRequest req = (HttpWebRequest)WebRequest.Create("https://m.youdao.com/translate");
            req.Method = "POST";
            req.Timeout = 3500;
            req.ReadWriteTimeout = 3500;
            req.ContentType = "application/x-www-form-urlencoded";
            req.UserAgent = "Mozilla/5.0 (iPhone; CPU iPhone OS 16_0 like Mac OS X) AppleWebKit/605.1.15";
            byte[] postBytes = Encoding.UTF8.GetBytes("inputtext=" + Uri.EscapeDataString(text) + "&type=" + Uri.EscapeDataString(type));
            req.ContentLength = postBytes.Length;
            using (Stream rs = req.GetRequestStream())
            {
                rs.Write(postBytes, 0, postBytes.Length);
            }
            string html;
            using (HttpWebResponse resp = (HttpWebResponse)req.GetResponse())
            using (Stream s = resp.GetResponseStream())
            using (StreamReader sr = new StreamReader(s, Encoding.UTF8))
            {
                html = sr.ReadToEnd();
            }

            Match ulMatch = Regex.Match(html, "<ul[^>]*id=[\"']translateResult[\"'][^>]*>(.*?)</ul>", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            if (!ulMatch.Success) return "";
            MatchCollection lis = Regex.Matches(ulMatch.Groups[1].Value, "<li>(.*?)</li>", RegexOptions.Singleline | RegexOptions.IgnoreCase);
            List<string> lines = new List<string>();
            for (int i = 0; i < lis.Count; i++)
            {
                string cleaned = Regex.Replace(lis[i].Groups[1].Value, "<[^>]+>", "");
                cleaned = WebUtility.HtmlDecode(cleaned).Trim();
                if (!string.IsNullOrEmpty(cleaned)) lines.Add(cleaned);
            }
            return string.Join("\n", lines.ToArray());
        }

        private string TranslateGoogleGtx(string text, string tl)
        {
            string url = "https://translate.googleapis.com/translate_a/single?client=gtx&sl=auto&tl=" + tl + "&dt=t&q=" + Uri.EscapeDataString(text);
            string raw = HttpGet(url, 3000);
            ArrayList arr = _json.DeserializeObject(raw) as ArrayList;
            if (arr == null || arr.Count == 0) return "";
            ArrayList sentences = arr[0] as ArrayList;
            if (sentences == null) return "";
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < sentences.Count; i++)
            {
                ArrayList part = sentences[i] as ArrayList;
                if (part != null && part.Count > 0 && part[0] != null)
                {
                    sb.Append(Convert.ToString(part[0]));
                }
            }
            return sb.ToString().Trim();
        }
    }

    internal static class Program
    {
        private static Mutex _singleMutex;

        [STAThread]
        static void Main(string[] args)
        {
            string initialQuery = (args != null && args.Length > 0) ? string.Join(" ", args).Trim() : "";
            bool createdNew;
            _singleMutex = new Mutex(true, "Global\\QingYiBilingualDict_SingleInstance_Mutex", out createdNew);
            if (!createdNew)
            {
                IntPtr existing = NativeMethods.FindWindow(null, "轻译双语词典 · QingYi");
                if (existing != IntPtr.Zero)
                {
                    NativeMethods.ShowWindow(existing, NativeMethods.SW_RESTORE);
                    NativeMethods.SetForegroundWindow(existing);
                    return;
                }
            }

            try
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072 | SecurityProtocolType.Tls12 | SecurityProtocolType.Tls11 | SecurityProtocolType.Tls;
            }
            catch
            {
                ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;
            }

            try
            {
                // Per-Monitor DPI awareness v2 (-4)
                NativeMethods.SetProcessDpiAwarenessContext((IntPtr)(-4));
            }
            catch
            {
                try { NativeMethods.SetProcessDPIAware(); } catch { }
            }

            string libDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "lib");
            NativeMethods.SetDllDirectory(libDir);
            AppDomain.CurrentDomain.AssemblyResolve += delegate(object sender, ResolveEventArgs resolveArgs)
            {
                string name = new AssemblyName(resolveArgs.Name).Name + ".dll";
                string path = Path.Combine(libDir, name);
                return File.Exists(path) ? Assembly.LoadFrom(path) : null;
            };

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm(initialQuery));
            GC.KeepAlive(_singleMutex);
        }
    }
}

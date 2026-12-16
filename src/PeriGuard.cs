using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Win32;

namespace PeriGuard
{
    internal static class Native
    {
        public const int WH_MOUSE_LL = 14;
        public const int WM_INPUT = 0x00FF;
        public const int WM_TIMER = 0x0113;
        public const int WM_MOUSEMOVE = 0x0200;
        public const int WM_LBUTTONDOWN = 0x0201;
        public const int WM_LBUTTONUP = 0x0202;
        public const int WM_RBUTTONDOWN = 0x0204;
        public const int WM_RBUTTONUP = 0x0205;
        public const int WM_MBUTTONDOWN = 0x0207;
        public const int WM_MBUTTONUP = 0x0208;
        public const int WM_DPICHANGED = 0x02E0;
        public const int WM_APP_STOP_HOOK = 0x8001;
        public const uint MONITOR_DEFAULTTOPRIMARY = 1;
        public const uint MONITOR_DEFAULTTONEAREST = 2;

        public const uint LLMHF_INJECTED = 0x00000001;
        public const uint LLMHF_LOWER_IL_INJECTED = 0x00000002;

        public const uint MOUSEEVENTF_LEFTDOWN = 0x0002;
        public const uint MOUSEEVENTF_LEFTUP = 0x0004;
        public const uint MOUSEEVENTF_RIGHTDOWN = 0x0008;
        public const uint MOUSEEVENTF_RIGHTUP = 0x0010;
        public const uint MOUSEEVENTF_MIDDLEDOWN = 0x0020;
        public const uint MOUSEEVENTF_MIDDLEUP = 0x0040;

        public const uint INPUT_MOUSE = 0;
        public const uint RIDEV_INPUTSINK = 0x00000100;
        public const uint RID_INPUT = 0x10000003;
        public const uint RIDI_DEVICENAME = 0x20000007;
        public const uint RIM_TYPEMOUSE = 0;

        public const uint GENERIC_READ = 0x80000000;
        public const uint GENERIC_WRITE = 0x40000000;
        public const uint FILE_SHARE_READ = 1;
        public const uint FILE_SHARE_WRITE = 2;
        public const uint OPEN_EXISTING = 3;
        public const uint FILE_FLAG_OVERLAPPED = 0x40000000;
        public const uint DIGCF_PRESENT = 0x02;
        public const uint DIGCF_ALLCLASSES = 0x04;
        public const uint DIGCF_DEVICEINTERFACE = 0x10;
        public const uint ERROR_IO_PENDING = 997;
        public const int HIDP_STATUS_SUCCESS = 0x00110000;

        public static readonly IntPtr INVALID_HANDLE_VALUE = new IntPtr(-1);
        public static readonly IntPtr HWND_BROADCAST = new IntPtr(0xFFFF);
        public static readonly UIntPtr MAGIC_EXTRA = new UIntPtr(0x50475244); // 'PGRD'

        public delegate IntPtr LowLevelMouseProc(int nCode, IntPtr wParam, IntPtr lParam);

        [StructLayout(LayoutKind.Sequential)]
        public struct POINT { public int x; public int y; }

        [StructLayout(LayoutKind.Sequential)]
        public struct MSLLHOOKSTRUCT
        {
            public POINT pt;
            public uint mouseData;
            public uint flags;
            public uint time;
            public UIntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct MOUSEINPUT
        {
            public int dx;
            public int dy;
            public uint mouseData;
            public uint dwFlags;
            public uint time;
            public UIntPtr dwExtraInfo;
        }

        [StructLayout(LayoutKind.Explicit)]
        public struct INPUTUNION
        {
            [FieldOffset(0)] public MOUSEINPUT mi;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct INPUT
        {
            public uint type;
            public INPUTUNION u;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RAWINPUTDEVICE
        {
            public ushort usUsagePage;
            public ushort usUsage;
            public uint dwFlags;
            public IntPtr hwndTarget;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct RAWINPUTHEADER
        {
            public uint dwType;
            public uint dwSize;
            public IntPtr hDevice;
            public IntPtr wParam;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SP_DEVICE_INTERFACE_DATA
        {
            public uint cbSize;
            public Guid InterfaceClassGuid;
            public uint Flags;
            public IntPtr Reserved;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct SP_DEVINFO_DATA
        {
            public uint cbSize;
            public Guid ClassGuid;
            public uint DevInst;
            public IntPtr Reserved;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct DEVPROPKEY
        {
            public Guid fmtid;
            public uint pid;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct HIDD_ATTRIBUTES
        {
            public uint Size;
            public ushort VendorID;
            public ushort ProductID;
            public ushort VersionNumber;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct HIDP_CAPS
        {
            public ushort Usage;
            public ushort UsagePage;
            public ushort InputReportByteLength;
            public ushort OutputReportByteLength;
            public ushort FeatureReportByteLength;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 17)]
            public ushort[] Reserved;
            public ushort NumberLinkCollectionNodes;
            public ushort NumberInputButtonCaps;
            public ushort NumberInputValueCaps;
            public ushort NumberInputDataIndices;
            public ushort NumberOutputButtonCaps;
            public ushort NumberOutputValueCaps;
            public ushort NumberOutputDataIndices;
            public ushort NumberFeatureButtonCaps;
            public ushort NumberFeatureValueCaps;
            public ushort NumberFeatureDataIndices;
        }

        [StructLayout(LayoutKind.Sequential)]
        public struct OVERLAPPED
        {
            public UIntPtr Internal;
            public UIntPtr InternalHigh;
            public uint Offset;
            public uint OffsetHigh;
            public IntPtr hEvent;
        }

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool SetProcessDpiAwarenessContext(IntPtr value);

        [DllImport("user32.dll")]
        public static extern uint GetDpiForWindow(IntPtr hwnd);

        [DllImport("user32.dll")]
        public static extern uint GetDpiForSystem();

        [DllImport("user32.dll")]
        public static extern IntPtr MonitorFromPoint(POINT pt, uint dwFlags);

        [DllImport("user32.dll")]
        public static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint dwFlags);

        [DllImport("shcore.dll")]
        public static extern int GetDpiForMonitor(IntPtr hmonitor, int dpiType, out uint dpiX, out uint dpiY);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern uint RegisterWindowMessage(string lpString);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern UIntPtr SetTimer(IntPtr hWnd, UIntPtr nIDEvent, uint uElapse, IntPtr lpTimerFunc);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool KillTimer(IntPtr hWnd, UIntPtr uIDEvent);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr SetWindowsHookEx(int idHook, LowLevelMouseProc lpfn, IntPtr hMod, uint dwThreadId);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool UnhookWindowsHookEx(IntPtr hhk);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern IntPtr CallNextHookEx(IntPtr hhk, int nCode, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint SendInput(uint nInputs, INPUT[] pInputs, int cbSize);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool RegisterRawInputDevices(RAWINPUTDEVICE[] pRawInputDevices, uint uiNumDevices, uint cbSize);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern uint GetRawInputData(IntPtr hRawInput, uint uiCommand, IntPtr pData, ref uint pcbSize, uint cbSizeHeader);

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern uint GetRawInputDeviceInfoW(IntPtr hDevice, uint uiCommand, StringBuilder pData, ref uint pcbSize);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool DestroyIcon(IntPtr hIcon);

        [DllImport("dwmapi.dll")]
        public static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

        [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
        public static extern int SetWindowTheme(IntPtr hwnd, string pszSubAppName, string pszSubIdList);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr GetModuleHandle(string lpModuleName);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr CreateFileW(string lpFileName, uint dwDesiredAccess, uint dwShareMode, IntPtr lpSecurityAttributes, uint dwCreationDisposition, uint dwFlagsAndAttributes, IntPtr hTemplateFile);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool CloseHandle(IntPtr hObject);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool WriteFile(IntPtr hFile, byte[] lpBuffer, uint nNumberOfBytesToWrite, out uint lpNumberOfBytesWritten, ref OVERLAPPED lpOverlapped);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool ReadFile(IntPtr hFile, byte[] lpBuffer, uint nNumberOfBytesToRead, out uint lpNumberOfBytesRead, ref OVERLAPPED lpOverlapped);

        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr CreateEventW(IntPtr lpEventAttributes, bool bManualReset, bool bInitialState, string lpName);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern uint WaitForSingleObject(IntPtr hHandle, uint dwMilliseconds);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool GetOverlappedResult(IntPtr hFile, ref OVERLAPPED lpOverlapped, out uint lpNumberOfBytesTransferred, bool bWait);

        [DllImport("kernel32.dll", SetLastError = true)]
        public static extern bool CancelIo(IntPtr hFile);

        [DllImport("hid.dll")]
        public static extern void HidD_GetHidGuid(out Guid hidGuid);

        [DllImport("hid.dll", SetLastError = true)]
        public static extern bool HidD_GetAttributes(IntPtr hidDeviceObject, ref HIDD_ATTRIBUTES attributes);

        [DllImport("hid.dll", SetLastError = true)]
        public static extern bool HidD_GetProductString(IntPtr hidDeviceObject, StringBuilder buffer, uint bufferLength);

        [DllImport("hid.dll", SetLastError = true)]
        public static extern bool HidD_GetPreparsedData(IntPtr hidDeviceObject, out IntPtr preparsedData);

        [DllImport("hid.dll", SetLastError = true)]
        public static extern bool HidD_FreePreparsedData(IntPtr preparsedData);

        [DllImport("hid.dll", SetLastError = true)]
        public static extern int HidP_GetCaps(IntPtr preparsedData, out HIDP_CAPS capabilities);

        [DllImport("hid.dll", SetLastError = true)]
        public static extern int HidP_GetValueCaps(int reportType, byte[] valueCaps, ref ushort valueCapsLength, IntPtr preparsedData);

        [DllImport("hid.dll", SetLastError = true)]
        public static extern bool HidD_SetFeature(IntPtr hidDeviceObject, byte[] lpReportBuffer, uint reportBufferLength);

        [DllImport("hid.dll", SetLastError = true)]
        public static extern bool HidD_GetFeature(IntPtr hidDeviceObject, byte[] lpReportBuffer, uint reportBufferLength);

        [DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr SetupDiGetClassDevsW(ref Guid classGuid, string enumerator, IntPtr hwndParent, uint flags);

        [DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern IntPtr SetupDiGetClassDevsW(IntPtr classGuid, string enumerator, IntPtr hwndParent, uint flags);

        [DllImport("setupapi.dll", SetLastError = true)]
        public static extern bool SetupDiEnumDeviceInterfaces(IntPtr deviceInfoSet, IntPtr deviceInfoData, ref Guid interfaceClassGuid, uint memberIndex, ref SP_DEVICE_INTERFACE_DATA deviceInterfaceData);

        [DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool SetupDiGetDeviceInterfaceDetailW(IntPtr deviceInfoSet, ref SP_DEVICE_INTERFACE_DATA deviceInterfaceData, IntPtr deviceInterfaceDetailData, uint deviceInterfaceDetailDataSize, out uint requiredSize, IntPtr deviceInfoData);

        [DllImport("setupapi.dll", SetLastError = true)]
        public static extern bool SetupDiEnumDeviceInfo(IntPtr deviceInfoSet, uint memberIndex, ref SP_DEVINFO_DATA deviceInfoData);

        [DllImport("setupapi.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern bool SetupDiGetDevicePropertyW(IntPtr deviceInfoSet, ref SP_DEVINFO_DATA deviceInfoData, ref DEVPROPKEY propertyKey, out uint propertyType, byte[] propertyBuffer, uint propertyBufferSize, out uint requiredSize, uint flags);

        [DllImport("setupapi.dll", SetLastError = true)]
        public static extern bool SetupDiDestroyDeviceInfoList(IntPtr deviceInfoSet);

        public static void SendMouseFlag(uint flag)
        {
            var inputs = new INPUT[1];
            inputs[0].type = INPUT_MOUSE;
            inputs[0].u.mi.dwFlags = flag;
            inputs[0].u.mi.dwExtraInfo = MAGIC_EXTRA;
            SendInput(1, inputs, Marshal.SizeOf(typeof(INPUT)));
        }

        public static void EnableDarkTitleBar(IntPtr hwnd)
        {
            try
            {
                int val = 1;
                DwmSetWindowAttribute(hwnd, 20, ref val, sizeof(int)); // DWMWA_USE_IMMERSIVE_DARK_MODE
            }
            catch { }
        }

        public static void ApplyDarkTheme(IntPtr hwnd, string theme = "DarkMode_Explorer")
        {
            try { SetWindowTheme(hwnd, theme, null); } catch { }
        }

        public static float DetectDpiScale(IntPtr hwnd)
        {
            // Prefer live physical monitor DPI (immune to hidden/boot-time unmapped window 96-DPI bug!)
            try
            {
                IntPtr hMon = IntPtr.Zero;
                if (hwnd != IntPtr.Zero)
                    hMon = MonitorFromWindow(hwnd, MONITOR_DEFAULTTONEAREST);
                if (hMon == IntPtr.Zero)
                {
                    Point cp = Cursor.Position;
                    hMon = MonitorFromPoint(new POINT { x = cp.X, y = cp.Y }, MONITOR_DEFAULTTOPRIMARY);
                }
                if (hMon != IntPtr.Zero)
                {
                    uint dx, dy;
                    if (GetDpiForMonitor(hMon, 0, out dx, out dy) == 0 && dx >= 96 && dx <= 480)
                        return dx / 96.0f;
                }
            }
            catch { }
            try
            {
                uint d = hwnd != IntPtr.Zero ? GetDpiForWindow(hwnd) : GetDpiForSystem();
                if (d >= 96 && d <= 480) return d / 96.0f;
            }
            catch { }
            try
            {
                using (var g = Graphics.FromHwnd(IntPtr.Zero))
                    if (g.DpiX >= 96) return g.DpiX / 96.0f;
            }
            catch { }
            return 1.0f;
        }
    }

    internal enum DeviceKind { Mouse, Keyboard, Peripheral }

    internal sealed class PeripheralDevice
    {
        public string Key;
        public string Brand;
        public string Name;
        public string ShortTag;
        public DeviceKind Kind;
        public Color BrandColor;
        public int Percent = -1;
        public bool Charging;
        public bool Online;
        public int VoltageMv;
        public int PeakVoltageMv;
        public string FactoryCapacityNote;
        public DateTime LastSeen = DateTime.MinValue;
        public bool LowBatteryNotified;

        public PeripheralDevice Clone()
        {
            return new PeripheralDevice
            {
                Key = Key,
                Brand = Brand,
                Name = Name,
                ShortTag = ShortTag,
                Kind = Kind,
                BrandColor = BrandColor,
                Percent = Percent,
                Charging = Charging,
                Online = Online,
                VoltageMv = VoltageMv,
                PeakVoltageMv = PeakVoltageMv,
                FactoryCapacityNote = FactoryCapacityNote,
                LastSeen = LastSeen,
                LowBatteryNotified = LowBatteryNotified
            };
        }
    }

    internal static class PeripheralScanner
    {
        private struct HidInfo
        {
            public string Path;
            public ushort Vid;
            public ushort Pid;
            public ushort UsagePage;
            public ushort Usage;
            public ushort InputLen;
            public ushort OutputLen;
            public ushort FeatureLen;
            public byte[] OutReportIds;
            public string ProductName;
        }

        private static List<HidInfo> EnumerateAllHid()
        {
            var list = new List<HidInfo>();
            Guid guid;
            Native.HidD_GetHidGuid(out guid);
            IntPtr hdev = Native.SetupDiGetClassDevsW(ref guid, null, IntPtr.Zero, Native.DIGCF_PRESENT | Native.DIGCF_DEVICEINTERFACE);
            if (hdev == Native.INVALID_HANDLE_VALUE) return list;
            try
            {
                uint idx = 0;
                while (true)
                {
                    var did = new Native.SP_DEVICE_INTERFACE_DATA();
                    did.cbSize = (uint)Marshal.SizeOf(typeof(Native.SP_DEVICE_INTERFACE_DATA));
                    if (!Native.SetupDiEnumDeviceInterfaces(hdev, IntPtr.Zero, ref guid, idx, ref did)) break;
                    idx++;

                    uint req = 0;
                    Native.SetupDiGetDeviceInterfaceDetailW(hdev, ref did, IntPtr.Zero, 0, out req, IntPtr.Zero);
                    if (req < 8) continue;

                    IntPtr mem = Marshal.AllocHGlobal((int)req);
                    try
                    {
                        Marshal.WriteInt32(mem, IntPtr.Size == 8 ? 8 : 6);
                        uint dummy;
                        if (!Native.SetupDiGetDeviceInterfaceDetailW(hdev, ref did, mem, req, out dummy, IntPtr.Zero)) continue;
                        string path = Marshal.PtrToStringUni(IntPtr.Add(mem, 4));
                        if (string.IsNullOrEmpty(path)) continue;

                        string pl = path.ToLowerInvariant();
                        if (!pl.Contains("vid_046d") && !pl.Contains("vid_1532") && !pl.Contains("vid_0b05")) continue;

                        IntPtr h = Native.CreateFileW(path, 0, Native.FILE_SHARE_READ | Native.FILE_SHARE_WRITE, IntPtr.Zero, Native.OPEN_EXISTING, 0, IntPtr.Zero);
                        if (h == Native.INVALID_HANDLE_VALUE) continue;
                        try
                        {
                            var attr = new Native.HIDD_ATTRIBUTES { Size = (uint)Marshal.SizeOf(typeof(Native.HIDD_ATTRIBUTES)) };
                            if (!Native.HidD_GetAttributes(h, ref attr)) continue;

                            var sb = new StringBuilder(128);
                            string pname = Native.HidD_GetProductString(h, sb, 256) ? sb.ToString().Trim() : "";

                            var caps = new Native.HIDP_CAPS();
                            var outRids = new HashSet<byte>();
                            IntPtr pp;
                            if (Native.HidD_GetPreparsedData(h, out pp))
                            {
                                Native.HidP_GetCaps(pp, out caps);
                                if (caps.NumberOutputValueCaps > 0 && caps.NumberOutputValueCaps < 64)
                                {
                                    ushort vcLen = caps.NumberOutputValueCaps;
                                    byte[] vcBuf = new byte[vcLen * 72];
                                    if (Native.HidP_GetValueCaps(1, vcBuf, ref vcLen, pp) == Native.HIDP_STATUS_SUCCESS)
                                    {
                                        for (int i = 0; i < vcLen; i++) outRids.Add(vcBuf[i * 72 + 2]);
                                    }
                                }
                                Native.HidD_FreePreparsedData(pp);
                            }

                            list.Add(new HidInfo
                            {
                                Path = path,
                                Vid = attr.VendorID,
                                Pid = attr.ProductID,
                                UsagePage = caps.UsagePage,
                                Usage = caps.Usage,
                                InputLen = caps.InputReportByteLength,
                                OutputLen = caps.OutputReportByteLength,
                                FeatureLen = caps.FeatureReportByteLength,
                                OutReportIds = outRids.OrderBy(x => x).ToArray(),
                                ProductName = pname
                            });
                        }
                        finally { Native.CloseHandle(h); }
                    }
                    finally { Marshal.FreeHGlobal(mem); }
                }
            }
            finally { Native.SetupDiDestroyDeviceInfoList(hdev); }
            return list;
        }

        private static byte[] OverlappedWriteRead(IntPtr h, byte[] outBuf, int inLen, Func<byte[], bool> matcher, int timeoutMs = 420)
        {
            IntPtr evW = Native.CreateEventW(IntPtr.Zero, true, false, null);
            try
            {
                var ovW = new Native.OVERLAPPED { hEvent = evW };
                uint bw;
                if (!Native.WriteFile(h, outBuf, (uint)outBuf.Length, out bw, ref ovW))
                {
                    if ((uint)Marshal.GetLastWin32Error() == Native.ERROR_IO_PENDING)
                    {
                        if (Native.WaitForSingleObject(evW, 220) == 0)
                            Native.GetOverlappedResult(h, ref ovW, out bw, false);
                        else { Native.CancelIo(h); return null; }
                    }
                    else return null;
                }
            }
            finally { Native.CloseHandle(evW); }

            var sw = Stopwatch.StartNew();
            while (sw.ElapsedMilliseconds < timeoutMs)
            {
                uint rem = (uint)Math.Max(40, timeoutMs - sw.ElapsedMilliseconds);
                IntPtr evR = Native.CreateEventW(IntPtr.Zero, true, false, null);
                try
                {
                    var ovR = new Native.OVERLAPPED { hEvent = evR };
                    var rbuf = new byte[inLen];
                    uint br = 0;
                    if (!Native.ReadFile(h, rbuf, (uint)inLen, out br, ref ovR))
                    {
                        if ((uint)Marshal.GetLastWin32Error() == Native.ERROR_IO_PENDING)
                        {
                            if (Native.WaitForSingleObject(evR, rem) == 0)
                                Native.GetOverlappedResult(h, ref ovR, out br, false);
                            else { Native.CancelIo(h); return null; }
                        }
                        else return null;
                    }
                    if (br > 0 && matcher(rbuf)) return rbuf;
                }
                finally { Native.CloseHandle(evR); }
            }
            return null;
        }

        // ---------------- 1. RAZER (VID_1532) ----------------
        private static byte[] RazerFeatureCmd(IntPtr h, byte txId, byte cmdClass, byte cmdId, byte dataSize = 2, int tries = 5)
        {
            var req = new byte[91];
            req[0] = 0x00;
            req[2] = txId;
            req[6] = dataSize;
            req[7] = cmdClass;
            req[8] = cmdId;
            byte crc = 0;
            for (int i = 3; i <= 88; i++) crc ^= req[i];
            req[89] = crc;

            for (int t = 0; t < tries; t++)
            {
                if (!Native.HidD_SetFeature(h, req, 91)) return null;
                int[] waits = { 4, 7, 11, 16 };
                foreach (int w in waits)
                {
                    Thread.Sleep(w);
                    var resp = new byte[91];
                    resp[0] = 0x00;
                    if (Native.HidD_GetFeature(h, resp, 91))
                    {
                        if (resp[7] == cmdClass && resp[8] == cmdId && resp[1] != 0x01)
                            return resp;
                    }
                }
            }
            return null;
        }

        private static string GuessRazerCapacity(ushort pid, string name)
        {
            string nl = (name ?? "").ToLowerInvariant();
            if (pid == 0x00A4 || nl.Contains("dock pro") || nl.Contains("basilisk"))
                return "参考规格 ~550 mAh LiPo · 仅上报电量 % 与充电状态";
            if (nl.Contains("viper") || nl.Contains("deathadder"))
                return "参考规格 ~300 mAh LiPo · 仅上报电量 % 与充电状态";
            if (nl.Contains("keyboard") || nl.Contains("blackwidow") || nl.Contains("deathstalker"))
                return "参考规格 ~3000-4000 mAh LiPo · 仅上报电量 % 与充电状态";
            return "无线 HID 协议上报电量 % 与充电状态";
        }

        private static void PollRazerDevices(List<HidInfo> all, Dictionary<string, PeripheralDevice> map)
        {
            var seenPids = new HashSet<ushort>();
            foreach (var e in all)
            {
                if (e.Vid != 0x1532 || e.FeatureLen != 91) continue;
                if (!seenPids.Add(e.Pid)) continue;

                IntPtr h = Native.CreateFileW(e.Path, 0, Native.FILE_SHARE_READ | Native.FILE_SHARE_WRITE, IntPtr.Zero, Native.OPEN_EXISTING, 0, IntPtr.Zero);
                if (h == Native.INVALID_HANDLE_VALUE) continue;
                try
                {
                    byte[] txs = { 0x1F, 0xFF, 0x3F };
                    foreach (byte tx in txs)
                    {
                        var rb = RazerFeatureCmd(h, tx, 0x07, 0x80, 2, 5);
                        if (rb == null || rb[1] != 0x02) continue;
                        int raw = rb[10];
                        var rc = RazerFeatureCmd(h, tx, 0x07, 0x84, 2, 4);
                        bool chg = (rc != null && rc[1] == 0x02 && rc[10] != 0);

                        string key = string.Format("razer:{0:X4}", e.Pid);
                        PeripheralDevice dev;
                        if (!map.TryGetValue(key, out dev))
                        {
                            string dispName = string.IsNullOrEmpty(e.ProductName) ? string.Format("Razer Wireless ({0:X4})", e.Pid) : e.ProductName;
                            if (e.Pid == 0x00A4) dispName = "Razer 鼠标 (Mouse Dock Pro)";
                            bool isKbd = dispName.IndexOf("Keyboard", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                         dispName.IndexOf("BlackWidow", StringComparison.OrdinalIgnoreCase) >= 0 ||
                                         dispName.IndexOf("DeathStalker", StringComparison.OrdinalIgnoreCase) >= 0;
                            dev = new PeripheralDevice
                            {
                                Key = key,
                                Brand = "Razer",
                                Name = dispName,
                                ShortTag = "雷蛇",
                                Kind = isKbd ? DeviceKind.Keyboard : DeviceKind.Mouse,
                                BrandColor = Color.FromArgb(98, 240, 125),
                                FactoryCapacityNote = GuessRazerCapacity(e.Pid, dispName)
                            };
                            map[key] = dev;
                        }

                        if (raw == 0 && !chg)
                        {
                            dev.Online = false;
                        }
                        else
                        {
                            dev.Percent = Math.Max(0, Math.Min(100, (int)Math.Round(raw * 100.0 / 255.0)));
                            dev.Charging = chg;
                            dev.Online = true;
                            dev.LastSeen = DateTime.Now;
                        }
                        break;
                    }
                }
                finally { Native.CloseHandle(h); }
            }
        }

        // ---------------- 2. LOGITECH HID++ 2.0 (VID_046D) ----------------
        private static readonly int[] LogiVoltMv = { 3500, 3671, 3717, 3751, 3778, 3811, 3859, 3922, 3989, 4067, 4186 };
        private static readonly int[] LogiVoltPct = { 0, 10, 20, 30, 40, 50, 60, 70, 80, 90, 100 };

        private static int LogiVoltageToPct(int mv)
        {
            if (mv <= LogiVoltMv[0]) return 0;
            if (mv >= LogiVoltMv[LogiVoltMv.Length - 1]) return 100;
            for (int i = 0; i < LogiVoltMv.Length - 1; i++)
            {
                if (mv >= LogiVoltMv[i] && mv <= LogiVoltMv[i + 1])
                {
                    double t = (double)(mv - LogiVoltMv[i]) / (LogiVoltMv[i + 1] - LogiVoltMv[i]);
                    return (int)Math.Round(LogiVoltPct[i] + t * (LogiVoltPct[i + 1] - LogiVoltPct[i]));
                }
            }
            return 50;
        }

        private static byte[] HidppXfer(IntPtr h, byte devIdx, byte featIdx, byte funcId, byte[] paramBytes, byte swId = 0x0A)
        {
            var pkt = new byte[20];
            pkt[0] = 0x11;
            pkt[1] = devIdx;
            pkt[2] = featIdx;
            pkt[3] = (byte)(((funcId & 0x0F) << 4) | (swId & 0x0F));
            if (paramBytes != null) Array.Copy(paramBytes, 0, pkt, 4, Math.Min(paramBytes.Length, 16));
            return OverlappedWriteRead(h, pkt, 20, r =>
                (r[0] == 0x10 || r[0] == 0x11) && r[1] == devIdx &&
                ((r[2] == featIdx && (r[3] & 0x0F) == swId) || r[2] == 0x8F || (r[2] == 0xFF && r[3] == featIdx)), 420);
        }

        private static string GuessLogiCapacity(string name)
        {
            string nl = (name ?? "").ToLowerInvariant();
            if (nl.Contains("g502") || nl.Contains("superlight") || nl.Contains("g pro"))
                return "标称 240 mAh 3.7V LiPo · 满电参考 ~4180 mV";
            if (nl.Contains("mx master"))
                return "标称 500 mAh LiPo · HID++ 实时监测";
            if (nl.Contains("g915") || nl.Contains("mx keys"))
                return "标称 1500 mAh LiPo · HID++ 实时监测";
            return "HID++ 协议上报实时电量与电芯电压";
        }

        private static void PollLogitechDevices(List<HidInfo> all, Dictionary<string, PeripheralDevice> map)
        {
            var seenPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var e in all)
            {
                if (e.Vid != 0x046D || e.UsagePage != 0xFF00 || e.Usage != 0x0002 || e.InputLen < 20) continue;
                if (!seenPaths.Add(e.Path)) continue;

                IntPtr h = Native.CreateFileW(e.Path, Native.GENERIC_READ | Native.GENERIC_WRITE, Native.FILE_SHARE_READ | Native.FILE_SHARE_WRITE, IntPtr.Zero, Native.OPEN_EXISTING, Native.FILE_FLAG_OVERLAPPED, IntPtr.Zero);
                if (h == Native.INVALID_HANDLE_VALUE) continue;
                try
                {
                    byte[] slots = { 1, 2, 3, 4, 5, 6, 0xFF };
                    foreach (byte slot in slots)
                    {
                        var ping = HidppXfer(h, slot, 0x00, 0x01, new byte[] { 0x00, 0x00, 0xAA });
                        if (ping == null || ping[2] != 0x00)
                        {
                            string offKey = string.Format("logi:{0:X4}:{1}", e.Pid, slot);
                            PeripheralDevice existing;
                            if (map.TryGetValue(offKey, out existing)) existing.Online = false;
                            continue;
                        }

                        string key = string.Format("logi:{0:X4}:{1}", e.Pid, slot);
                        PeripheralDevice dev;
                        if (!map.TryGetValue(key, out dev))
                        {
                            string devName = "Logitech Wireless Device";
                            DeviceKind kind = DeviceKind.Mouse;
                            var rn = HidppXfer(h, slot, 0x00, 0x00, new byte[] { 0x00, 0x05 });
                            if (rn != null && rn[2] == 0x00 && rn[4] > 0)
                            {
                                byte nf = rn[4];
                                var rlen = HidppXfer(h, slot, nf, 0x00, null);
                                if (rlen != null && rlen[2] == nf && rlen[4] > 0)
                                {
                                    int nlen = Math.Min(64, (int)rlen[4]);
                                    var nb = new List<byte>();
                                    while (nb.Count < nlen)
                                    {
                                        var rc = HidppXfer(h, slot, nf, 0x01, new byte[] { (byte)nb.Count });
                                        if (rc == null || rc[2] != nf) break;
                                        int take = Math.Min(16, nlen - nb.Count);
                                        for (int k = 0; k < take; k++) nb.Add(rc[4 + k]);
                                    }
                                    string parsed = Encoding.UTF8.GetString(nb.ToArray()).Trim('\0', ' ');
                                    if (!string.IsNullOrEmpty(parsed)) devName = parsed;
                                }
                                var rtype = HidppXfer(h, slot, nf, 0x02, null);
                                if (rtype != null && rtype[2] == nf)
                                {
                                    if (rtype[4] == 0) kind = DeviceKind.Keyboard;
                                    else if (rtype[4] == 3) kind = DeviceKind.Mouse;
                                    else kind = DeviceKind.Peripheral;
                                }
                            }
                            dev = new PeripheralDevice
                            {
                                Key = key,
                                Brand = "Logitech",
                                Name = devName,
                                ShortTag = "罗技",
                                Kind = kind,
                                BrandColor = Color.FromArgb(96, 206, 255),
                                FactoryCapacityNote = GuessLogiCapacity(devName)
                            };
                            map[key] = dev;
                        }

                        bool gotBat = false;
                        var r1004 = HidppXfer(h, slot, 0x00, 0x00, new byte[] { 0x10, 0x04 });
                        if (r1004 != null && r1004[2] == 0x00 && r1004[4] > 0)
                        {
                            var b = HidppXfer(h, slot, r1004[4], 0x01, null);
                            if (b != null && b[2] == r1004[4])
                            {
                                dev.Percent = Math.Max(0, Math.Min(100, (int)b[4]));
                                dev.Charging = (b[6] == 1 || b[6] == 2 || b[6] == 3);
                                dev.Online = true;
                                dev.LastSeen = DateTime.Now;
                                gotBat = true;
                            }
                        }
                        if (!gotBat)
                        {
                            var r1000 = HidppXfer(h, slot, 0x00, 0x00, new byte[] { 0x10, 0x00 });
                            if (r1000 != null && r1000[2] == 0x00 && r1000[4] > 0)
                            {
                                var b = HidppXfer(h, slot, r1000[4], 0x00, null);
                                if (b != null && b[2] == r1000[4])
                                {
                                    dev.Percent = Math.Max(0, Math.Min(100, (int)b[4]));
                                    dev.Charging = (b[6] >= 1 && b[6] <= 4);
                                    dev.Online = true;
                                    dev.LastSeen = DateTime.Now;
                                    gotBat = true;
                                }
                            }
                        }
                        if (!gotBat)
                        {
                            var r1001 = HidppXfer(h, slot, 0x00, 0x00, new byte[] { 0x10, 0x01 });
                            if (r1001 != null && r1001[2] == 0x00 && r1001[4] > 0)
                            {
                                var b = HidppXfer(h, slot, r1001[4], 0x00, null);
                                if (b != null && b[2] == r1001[4])
                                {
                                    int mv = (b[4] << 8) | b[5];
                                    byte flags = b[6];
                                    dev.VoltageMv = mv;
                                    if (mv > dev.PeakVoltageMv) dev.PeakVoltageMv = mv;
                                    dev.Percent = LogiVoltageToPct(mv);
                                    dev.Charging = ((flags & 0x80) != 0) && ((flags & 0x07) != 0);
                                    dev.Online = true;
                                    dev.LastSeen = DateTime.Now;
                                    gotBat = true;
                                }
                            }
                        }
                        if (slot == 1 && e.Pid == 0xC539) break;
                    }
                }
                finally { Native.CloseHandle(h); }
            }
        }

        // ---------------- 3. ASUS ROG WIRELESS / OMNI RECEIVER (VID_0B05) ----------------
        private static void PollAsusRogDevices(List<HidInfo> all, Dictionary<string, PeripheralDevice> map)
        {
            foreach (var e in all)
            {
                if (e.Vid != 0x0B05 || e.OutputLen < 64 || e.InputLen < 64) continue;
                if (e.UsagePage < 0xFF00) continue;

                byte[] rids = (e.OutReportIds != null && e.OutReportIds.Length > 0) ? e.OutReportIds : new byte[] { 0x00 };
                IntPtr h = Native.CreateFileW(e.Path, Native.GENERIC_READ | Native.GENERIC_WRITE, Native.FILE_SHARE_READ | Native.FILE_SHARE_WRITE, IntPtr.Zero, Native.OPEN_EXISTING, Native.FILE_FLAG_OVERLAPPED, IntPtr.Zero);
                if (h == Native.INVALID_HANDLE_VALUE) continue;
                try
                {
                    foreach (byte rid in rids)
                    {
                        if (e.Pid == 0x1ACE && rid == 0x01) continue;

                        var pkt1 = new byte[e.OutputLen];
                        pkt1[0] = rid; pkt1[1] = 0x12; pkt1[2] = 0x01;
                        byte[] r1 = null;
                        for (int attempt = 0; attempt < 2 && r1 == null; attempt++)
                        {
                            r1 = OverlappedWriteRead(h, pkt1, e.InputLen, r =>
                                r[0] == rid && ((r[1] == 0x12 && r[2] == 0x01) || (r[1] == 0xFF && r[2] == 0xAA)), 380);
                            if (r1 == null && attempt == 0) Thread.Sleep(30);
                        }

                        if (r1 != null && r1[1] == 0x12 && r1[2] == 0x01)
                        {
                            int pct = r1[6];
                            int mv = r1[12] | (r1[13] << 8);
                            bool valid = (pct >= 1 && pct <= 100) || (mv >= 2800 && mv <= 4500);
                            if (valid)
                            {
                                bool chg = (r1[4] == 1 || r1[5] == 1 || r1[4] == 2);
                                string key = string.Format("asus:{0:X4}:{1}", e.Pid, rid);
                                PeripheralDevice dev;
                                if (!map.TryGetValue(key, out dev))
                                {
                                    bool isKbd = (e.Pid == 0x1ACE && rid == 0x02) || (e.ProductName ?? "").IndexOf("Mouse", StringComparison.OrdinalIgnoreCase) < 0;
                                    string name = (e.Pid == 0x1ACE)
                                        ? (rid == 0x02 ? "ASUS ROG 无线键盘 (Omni Receiver)" : "ASUS ROG 无线鼠标 (Omni Receiver)")
                                        : (string.IsNullOrEmpty(e.ProductName) ? "ASUS ROG Wireless" : e.ProductName);
                                    dev = new PeripheralDevice
                                    {
                                        Key = key,
                                        Brand = "ASUS ROG",
                                        Name = name,
                                        ShortTag = "ROG",
                                        Kind = isKbd ? DeviceKind.Keyboard : DeviceKind.Mouse,
                                        BrandColor = Color.FromArgb(255, 130, 96),
                                        FactoryCapacityNote = isKbd
                                            ? "参考规格 2000-4000 mAh LiPo · 实时精准电量与电压"
                                            : "参考规格 ~300-500 mAh LiPo · 实时读取电量 %"
                                    };
                                    map[key] = dev;
                                }
                                dev.Percent = Math.Max(0, Math.Min(100, pct));
                                if (mv >= 2800 && mv <= 4500)
                                {
                                    dev.VoltageMv = mv;
                                    if (mv > dev.PeakVoltageMv) dev.PeakVoltageMv = mv;
                                }
                                dev.Charging = chg;
                                dev.Online = true;
                                dev.LastSeen = DateTime.Now;
                                continue;
                            }
                        }

                        var pkt7 = new byte[e.OutputLen];
                        pkt7[0] = rid; pkt7[1] = 0x12; pkt7[2] = 0x07;
                        var r7 = OverlappedWriteRead(h, pkt7, e.InputLen, r =>
                            r[0] == rid && ((r[1] == 0x12 && r[2] == 0x07) || (r[1] == 0xFF && r[2] == 0xAA)), 300);
                        if (r7 != null && r7[1] == 0x12 && r7[2] == 0x07 && r7[6] >= 1 && r7[6] <= 100)
                        {
                            string key = string.Format("asus:{0:X4}:{1}", e.Pid, rid);
                            PeripheralDevice dev;
                            if (!map.TryGetValue(key, out dev))
                            {
                                string name = (e.Pid == 0x1ACE && rid == 0x03) ? "ASUS ROG 无线鼠标 (Omni Receiver)" : (string.IsNullOrEmpty(e.ProductName) ? "ASUS ROG Wireless Mouse" : e.ProductName);
                                dev = new PeripheralDevice
                                {
                                    Key = key,
                                    Brand = "ASUS ROG",
                                    Name = name,
                                    ShortTag = "ROG",
                                    Kind = DeviceKind.Mouse,
                                    BrandColor = Color.FromArgb(255, 130, 96),
                                    FactoryCapacityNote = "参考规格 ~300-500 mAh LiPo · 实时读取电量 %"
                                };
                                map[key] = dev;
                            }
                            dev.Percent = Math.Max(0, Math.Min(100, (int)r7[6]));
                            dev.Charging = (r7[5] == 1);
                            dev.Online = true;
                            dev.LastSeen = DateTime.Now;
                        }
                    }
                }
                finally { Native.CloseHandle(h); }
            }
        }

        // ---------------- 4. GENERIC BLUETOOTH / WINDOWS PNP BATTERY ----------------
        private static readonly Native.DEVPROPKEY DEVPKEY_Device_BatteryLevel = new Native.DEVPROPKEY
        {
            fmtid = new Guid("104EA319-6EE2-4701-BD47-8DDBF425BBE5"),
            pid = 2
        };
        private static readonly Native.DEVPROPKEY DEVPKEY_NAME = new Native.DEVPROPKEY
        {
            fmtid = new Guid("B725F130-47EF-101A-A5F1-02608C9EEBAC"),
            pid = 10
        };

        private static void PollBluetoothBatteryDevices(Dictionary<string, PeripheralDevice> map)
        {
            IntPtr hdev = Native.SetupDiGetClassDevsW(IntPtr.Zero, "BTHENUM", IntPtr.Zero, Native.DIGCF_PRESENT | Native.DIGCF_ALLCLASSES);
            if (hdev == Native.INVALID_HANDLE_VALUE) return;
            try
            {
                uint idx = 0;
                var devInfo = new Native.SP_DEVINFO_DATA();
                devInfo.cbSize = (uint)Marshal.SizeOf(typeof(Native.SP_DEVINFO_DATA));
                var keyBat = DEVPKEY_Device_BatteryLevel;
                var keyName = DEVPKEY_NAME;
                var buf = new byte[512];
                while (Native.SetupDiEnumDeviceInfo(hdev, idx++, ref devInfo))
                {
                    uint ptype, req;
                    if (!Native.SetupDiGetDevicePropertyW(hdev, ref devInfo, ref keyBat, out ptype, buf, 4, out req, 0)) continue;
                    int pct = buf[0];
                    if (pct < 0 || pct > 100) continue;

                    string name = "Bluetooth Peripheral";
                    if (Native.SetupDiGetDevicePropertyW(hdev, ref devInfo, ref keyName, out ptype, buf, (uint)buf.Length, out req, 0) && req >= 2)
                    {
                        name = Encoding.Unicode.GetString(buf, 0, (int)req).Trim('\0', ' ');
                    }
                    string key = "bt:" + name;
                    PeripheralDevice dev;
                    if (!map.TryGetValue(key, out dev))
                    {
                        bool isKbd = name.IndexOf("Key", StringComparison.OrdinalIgnoreCase) >= 0 || name.IndexOf("键盘", StringComparison.OrdinalIgnoreCase) >= 0;
                        dev = new PeripheralDevice
                        {
                            Key = key,
                            Brand = "Bluetooth",
                            Name = name,
                            ShortTag = "蓝牙",
                            Kind = isKbd ? DeviceKind.Keyboard : DeviceKind.Mouse,
                            BrandColor = Color.FromArgb(192, 132, 252),
                            FactoryCapacityNote = "标准 Windows Bluetooth GATT 电池服务"
                        };
                        map[key] = dev;
                    }
                    dev.Percent = pct;
                    dev.Online = true;
                    dev.LastSeen = DateTime.Now;
                }
            }
            finally { Native.SetupDiDestroyDeviceInfoList(hdev); }
        }

        public static void PollAll(Dictionary<string, PeripheralDevice> map)
        {
            var hidList = EnumerateAllHid();
            PollRazerDevices(hidList, map);
            PollLogitechDevices(hidList, map);
            PollAsusRogDevices(hidList, map);
            PollBluetoothBatteryDevices(map);
        }
    }

    // ---------------- DEDICATED MOUSE HOOK ENGINE (ISOLATED THREAD, ZERO UI DEADLOCK) ----------------
    internal sealed class MouseHookEngine : IDisposable
    {
        private static readonly UIntPtr TIMER_MID_HOLD = new UIntPtr(1);
        private const uint MidHoldDelayMs = 180;
        private const int ClickBounceMs = 65;

        private Thread _thread;
        private readonly ManualResetEventSlim _ready = new ManualResetEventSlim(false);
        private IntPtr _sinkHwnd = IntPtr.Zero;
        private IntPtr _hookId = IntPtr.Zero;
        private Native.LowLevelMouseProc _hookProc;
        private readonly Dictionary<IntPtr, string> _rawDevCache = new Dictionary<IntPtr, string>();
        private volatile string _lastMouseDevName = "";
        private volatile string _dragTarget = "VID_046D";
        private volatile string _debounceTarget = "VID_046D";
        private readonly int _moveThresholdPx;

        // Middle-hold drag state (only touched on hook thread)
        private bool _midPending;
        private bool _midDragging;
        private Native.POINT _midDownPt;

        // Pure zero-delay bounce filter state (NEVER delays or swallows real WM_LBUTTONUP / WM_RBUTTONUP!)
        private int _lastLeftUpTick = unchecked(Environment.TickCount - 10000);
        private int _lastRightUpTick = unchecked(Environment.TickCount - 10000);
        private bool _swallowNextLeftUp;
        private int _swallowLeftUpDeadline;
        private bool _swallowNextRightUp;
        private int _swallowRightUpDeadline;

        private sealed class HookSinkWindow : NativeWindow
        {
            private readonly MouseHookEngine _owner;
            public HookSinkWindow(MouseHookEngine owner)
            {
                _owner = owner;
                CreateHandle(new CreateParams { Caption = "PeriGuardMouseHookSink" });
                var rid = new Native.RAWINPUTDEVICE[1];
                rid[0].usUsagePage = 0x01;
                rid[0].usUsage = 0x02;
                rid[0].dwFlags = Native.RIDEV_INPUTSINK;
                rid[0].hwndTarget = Handle;
                Native.RegisterRawInputDevices(rid, 1, (uint)Marshal.SizeOf(typeof(Native.RAWINPUTDEVICE)));
            }

            protected override void WndProc(ref Message m)
            {
                if (m.Msg == Native.WM_INPUT)
                {
                    _owner.OnRawInput(m.LParam);
                }
                else if (m.Msg == Native.WM_TIMER && m.WParam == (IntPtr)TIMER_MID_HOLD.ToUInt64())
                {
                    _owner.OnMidHoldTimer();
                }
                else if (m.Msg == Native.WM_APP_STOP_HOOK)
                {
                    _owner.TeardownOnThread();
                    Application.ExitThread();
                    return;
                }
                base.WndProc(ref m);
            }
        }

        public MouseHookEngine(float dpiScale)
        {
            _moveThresholdPx = Math.Max(6, (int)Math.Round(5.0 * dpiScale));
        }

        public void SetTargets(string dragTarget, string debounceTarget)
        {
            _dragTarget = dragTarget ?? "OFF";
            _debounceTarget = debounceTarget ?? "OFF";
        }

        public void Start()
        {
            if (_thread != null) return;
            _thread = new Thread(ThreadMain) { IsBackground = true, Name = "PeriGuardMouseHook", Priority = ThreadPriority.AboveNormal };
            _thread.SetApartmentState(ApartmentState.STA);
            _thread.Start();
            _ready.Wait(2000);
        }

        private void ThreadMain()
        {
            var sink = new HookSinkWindow(this);
            _sinkHwnd = sink.Handle;
            _hookProc = HookCallback;
            using (var proc = Process.GetCurrentProcess())
            using (var mod = proc.MainModule)
            {
                _hookId = Native.SetWindowsHookEx(Native.WH_MOUSE_LL, _hookProc, Native.GetModuleHandle(mod.ModuleName), 0);
            }
            _ready.Set();
            try
            {
                Application.Run();
            }
            finally
            {
                TeardownOnThread();
                if (sink.Handle != IntPtr.Zero) sink.DestroyHandle();
                _sinkHwnd = IntPtr.Zero;
            }
        }

        private void TeardownOnThread()
        {
            if (_sinkHwnd != IntPtr.Zero)
                Native.KillTimer(_sinkHwnd, TIMER_MID_HOLD);
            if (_midDragging)
            {
                _midDragging = false;
                Native.SendMouseFlag(Native.MOUSEEVENTF_LEFTUP);
            }
            _midPending = false;
            if (_hookId != IntPtr.Zero)
            {
                Native.UnhookWindowsHookEx(_hookId);
                _hookId = IntPtr.Zero;
            }
        }

        private void OnRawInput(IntPtr hRawInput)
        {
            uint size = 0;
            uint hdrSize = (uint)Marshal.SizeOf(typeof(Native.RAWINPUTHEADER));
            Native.GetRawInputData(hRawInput, Native.RID_INPUT, IntPtr.Zero, ref size, hdrSize);
            if (size == 0 || size > 512) return;

            IntPtr buf = Marshal.AllocHGlobal((int)size);
            try
            {
                if (Native.GetRawInputData(hRawInput, Native.RID_INPUT, buf, ref size, hdrSize) != size) return;
                var hdr = (Native.RAWINPUTHEADER)Marshal.PtrToStructure(buf, typeof(Native.RAWINPUTHEADER));
                if (hdr.dwType != Native.RIM_TYPEMOUSE || hdr.hDevice == IntPtr.Zero) return;

                uint buttons = (uint)Marshal.ReadInt32(buf, (int)hdrSize + 4);
                int dx = Marshal.ReadInt32(buf, (int)hdrSize + 12);
                int dy = Marshal.ReadInt32(buf, (int)hdrSize + 16);
                if ((buttons & 0xFFFF) == 0 && dx == 0 && dy == 0) return;

                string devName;
                if (!_rawDevCache.TryGetValue(hdr.hDevice, out devName))
                {
                    uint nLen = 0;
                    Native.GetRawInputDeviceInfoW(hdr.hDevice, Native.RIDI_DEVICENAME, null, ref nLen);
                    var sb = new StringBuilder((int)nLen + 2);
                    devName = (nLen > 0 && Native.GetRawInputDeviceInfoW(hdr.hDevice, Native.RIDI_DEVICENAME, sb, ref nLen) != unchecked((uint)-1))
                        ? sb.ToString() : "";
                    _rawDevCache[hdr.hDevice] = devName;
                }
                _lastMouseDevName = devName;
            }
            finally { Marshal.FreeHGlobal(buf); }
        }

        private bool MatchesTarget(string target)
        {
            if (string.IsNullOrEmpty(target) || target == "OFF") return false;
            if (target == "ALL") return true;
            return _lastMouseDevName.IndexOf(target, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        private void OnMidHoldTimer()
        {
            if (_sinkHwnd != IntPtr.Zero) Native.KillTimer(_sinkHwnd, TIMER_MID_HOLD);
            if (_midPending && !_midDragging)
            {
                _midPending = false;
                _midDragging = true;
                Native.SendMouseFlag(Native.MOUSEEVENTF_LEFTDOWN);
            }
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                int msg = wParam.ToInt32();
                // Zero-allocation fast-path: wheel scrolling and ordinary mouse moves bypass managed marshaling completely
                bool needMove = (msg == Native.WM_MOUSEMOVE && _midPending && !_midDragging);
                bool isButton = (msg == Native.WM_MBUTTONDOWN || msg == Native.WM_MBUTTONUP ||
                                 msg == Native.WM_LBUTTONDOWN || msg == Native.WM_LBUTTONUP ||
                                 msg == Native.WM_RBUTTONDOWN || msg == Native.WM_RBUTTONUP);
                if (!isButton && !needMove)
                    return Native.CallNextHookEx(_hookId, nCode, wParam, lParam);

                var info = (Native.MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(Native.MSLLHOOKSTRUCT));
                if ((info.flags & (Native.LLMHF_INJECTED | Native.LLMHF_LOWER_IL_INJECTED)) != 0 || info.dwExtraInfo == Native.MAGIC_EXTRA)
                    return Native.CallNextHookEx(_hookId, nCode, wParam, lParam);

                // 1) Middle-Hold => Left-Drag (short tap stays standard middle click)
                string dt = _dragTarget;
                if (dt != "OFF")
                {
                    if (msg == Native.WM_MBUTTONDOWN && MatchesTarget(dt))
                    {
                        _midPending = true;
                        _midDragging = false;
                        _midDownPt = info.pt;
                        if (_sinkHwnd != IntPtr.Zero)
                            Native.SetTimer(_sinkHwnd, TIMER_MID_HOLD, MidHoldDelayMs, IntPtr.Zero);
                        return (IntPtr)1;
                    }
                    else if (msg == Native.WM_MOUSEMOVE && _midPending && !_midDragging)
                    {
                        if (Math.Abs(info.pt.x - _midDownPt.x) >= _moveThresholdPx ||
                            Math.Abs(info.pt.y - _midDownPt.y) >= _moveThresholdPx)
                        {
                            if (_sinkHwnd != IntPtr.Zero) Native.KillTimer(_sinkHwnd, TIMER_MID_HOLD);
                            _midPending = false;
                            _midDragging = true;
                            Native.SendMouseFlag(Native.MOUSEEVENTF_LEFTDOWN);
                        }
                    }
                    else if (msg == Native.WM_MBUTTONUP)
                    {
                        if (_midDragging)
                        {
                            if (_sinkHwnd != IntPtr.Zero) Native.KillTimer(_sinkHwnd, TIMER_MID_HOLD);
                            _midDragging = false;
                            _midPending = false;
                            Native.SendMouseFlag(Native.MOUSEEVENTF_LEFTUP);
                            return (IntPtr)1;
                        }
                        if (_midPending)
                        {
                            if (_sinkHwnd != IntPtr.Zero) Native.KillTimer(_sinkHwnd, TIMER_MID_HOLD);
                            _midPending = false;
                            Native.SendMouseFlag(Native.MOUSEEVENTF_MIDDLEDOWN);
                            Native.SendMouseFlag(Native.MOUSEEVENTF_MIDDLEUP);
                            return (IntPtr)1;
                        }
                    }
                }

                // 2) Zero-Latency Double-Click Microswitch Bounce Filter (NEVER delays real WM_LBUTTONUP/WM_RBUTTONUP!)
                string dbt = _debounceTarget;
                if (dbt != "OFF" && MatchesTarget(dbt))
                {
                    int now = Environment.TickCount;
                    if (msg == Native.WM_LBUTTONDOWN)
                    {
                        if (unchecked(now - _lastLeftUpTick) < ClickBounceMs)
                        {
                            _swallowNextLeftUp = true;
                            _swallowLeftUpDeadline = unchecked(now + 120);
                            return (IntPtr)1;
                        }
                        _swallowNextLeftUp = false;
                    }
                    else if (msg == Native.WM_LBUTTONUP)
                    {
                        if (_swallowNextLeftUp && unchecked(now - _swallowLeftUpDeadline) < 0)
                        {
                            _swallowNextLeftUp = false;
                            _lastLeftUpTick = now;
                            return (IntPtr)1;
                        }
                        _swallowNextLeftUp = false;
                        _lastLeftUpTick = now;
                        // Pass real WM_LBUTTONUP straight through immediately!
                    }
                    else if (msg == Native.WM_RBUTTONDOWN)
                    {
                        if (unchecked(now - _lastRightUpTick) < ClickBounceMs)
                        {
                            _swallowNextRightUp = true;
                            _swallowRightUpDeadline = unchecked(now + 120);
                            return (IntPtr)1;
                        }
                        _swallowNextRightUp = false;
                    }
                    else if (msg == Native.WM_RBUTTONUP)
                    {
                        if (_swallowNextRightUp && unchecked(now - _swallowRightUpDeadline) < 0)
                        {
                            _swallowNextRightUp = false;
                            _lastRightUpTick = now;
                            return (IntPtr)1;
                        }
                        _swallowNextRightUp = false;
                        _lastRightUpTick = now;
                        // Pass real WM_RBUTTONUP straight through immediately!
                    }
                }
            }
            return Native.CallNextHookEx(_hookId, nCode, wParam, lParam);
        }

        public void Dispose()
        {
            IntPtr h = _sinkHwnd;
            if (h != IntPtr.Zero)
            {
                Native.PostMessage(h, Native.WM_APP_STOP_HOOK, IntPtr.Zero, IntPtr.Zero);
            }
            if (_thread != null && _thread.IsAlive)
            {
                _thread.Join(1000);
            }
            _ready.Dispose();
        }
    }

    // ---------------- MODERN CUSTOM CONTROLS (DPI-EXACT, ZERO CLIPPING) ----------------
    internal static class DrawHelpers
    {
        public static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            int d = Math.Max(2, Math.Min(radius * 2, Math.Min(r.Width, r.Height)));
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }

    internal sealed class RoundedCard : Panel
    {
        public Color FillColor = Color.FromArgb(26, 31, 43);
        public Color BorderColor = Color.FromArgb(46, 55, 74);
        public int Radius = 10;

        public RoundedCard()
        {
            DoubleBuffered = true;
            ResizeRedraw = true;
            BackColor = Color.FromArgb(18, 21, 28);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = DrawHelpers.RoundedRect(rect, Radius))
            using (var fill = new SolidBrush(FillColor))
            using (var pen = new Pen(BorderColor, 1f))
            {
                e.Graphics.FillPath(fill, path);
                e.Graphics.DrawPath(pen, path);
            }
        }
    }

    internal sealed class ModernButton : Control
    {
        private bool _hover;
        private bool _down;
        public Color NormalBg;
        public Color HoverBg;
        public Color BorderColor;
        public int Radius;

        public ModernButton(string text, int w, int h, Color bg, Color hoverBg, Color borderColor, int radius, Font font)
        {
            Text = text;
            Size = new Size(w, h);
            NormalBg = bg;
            HoverBg = hoverBg;
            BorderColor = borderColor;
            Radius = radius;
            Font = font;
            ForeColor = Color.White;
            Cursor = Cursors.Hand;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.SupportsTransparentBackColor, true);
            BackColor = Color.Transparent;
        }

        protected override void OnMouseEnter(EventArgs e) { _hover = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { _hover = false; _down = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnMouseDown(MouseEventArgs e) { if (e.Button == MouseButtons.Left) { _down = true; Invalidate(); } base.OnMouseDown(e); }
        protected override void OnMouseUp(MouseEventArgs e) { if (_down) { _down = false; Invalidate(); } base.OnMouseUp(e); }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            Color bg = _down ? ControlPaint.Dark(NormalBg, 0.08f) : (_hover ? HoverBg : NormalBg);
            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = DrawHelpers.RoundedRect(rect, Radius))
            using (var br = new SolidBrush(bg))
            using (var pen = new Pen(BorderColor, 1f))
            {
                g.FillPath(br, path);
                g.DrawPath(pen, path);
            }
            TextRenderer.DrawText(g, Text, Font, ClientRectangle, ForeColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }
    }

    internal sealed class ModernComboBox : ComboBox
    {
        public ModernComboBox(Font font, int itemHeight)
        {
            DropDownStyle = ComboBoxStyle.DropDownList;
            DrawMode = DrawMode.OwnerDrawFixed;
            FlatStyle = FlatStyle.Standard;
            Font = font;
            ItemHeight = itemHeight;
            BackColor = Color.FromArgb(35, 42, 58);
            ForeColor = Color.FromArgb(240, 245, 252);
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            Native.ApplyDarkTheme(Handle, "DarkMode_CFD");
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= Items.Count) return;
            bool selected = (e.State & DrawItemState.Selected) != 0;
            bool editBox = (e.State & DrawItemState.ComboBoxEdit) != 0;
            Color bg = editBox
                ? Color.FromArgb(35, 42, 58)
                : (selected ? Color.FromArgb(56, 78, 118) : Color.FromArgb(30, 36, 49));
            using (var br = new SolidBrush(bg))
                e.Graphics.FillRectangle(br, e.Bounds);

            var textRect = new Rectangle(e.Bounds.X + 8, e.Bounds.Y, Math.Max(10, e.Bounds.Width - 12), e.Bounds.Height);
            TextRenderer.DrawText(e.Graphics, Items[e.Index].ToString(), Font, textRect, Color.FromArgb(240, 245, 252),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        }
    }

    internal sealed class DeviceCardControl : Control
    {
        private readonly PeripheralDevice _dev;
        private readonly float _dpi;
        private readonly Font _fName;
        private readonly Font _fBadge;
        private readonly Font _fPct;
        private readonly Font _fSub;

        private int S(int px) { return (int)Math.Round(px * _dpi); }

        public DeviceCardControl(PeripheralDevice dev, float dpi, int width, Font fName, Font fBadge, Font fPct, Font fSub)
        {
            _dev = dev;
            _dpi = dpi;
            _fName = fName;
            _fBadge = fBadge;
            _fPct = fPct;
            _fSub = fSub;
            Size = new Size(width, S(78));
            Margin = new Padding(0, 0, 0, S(8));
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Color.FromArgb(18, 21, 28);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;

            var cardRect = new Rectangle(0, 0, Width - 1, Height - 1);
            using (var path = DrawHelpers.RoundedRect(cardRect, S(10)))
            using (var fill = new SolidBrush(Color.FromArgb(27, 32, 44)))
            using (var border = new Pen(Color.FromArgb(48, 57, 76), 1f))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }

            // Left rounded brand accent pill
            var accentRect = new Rectangle(S(6), S(10), S(5), Height - S(20));
            using (var ap = DrawHelpers.RoundedRect(accentRect, S(3)))
            using (var ab = new SolidBrush(_dev.BrandColor))
                g.FillPath(ab, ap);

            int left = S(22);
            int right = Width - S(18);
            int innerW = Math.Max(S(100), right - left);

            // Top row: Brand+Kind pill + Device Name on left, Large % on right
            Color pctColor = _dev.Charging
                ? Color.FromArgb(255, 220, 88)
                : (_dev.Percent >= 0 && _dev.Percent <= 15 ? Color.FromArgb(255, 96, 104) : _dev.BrandColor);
            string pctText = (_dev.Percent >= 0 ? _dev.Percent + "%" : "--") +
                             (_dev.Charging ? " ⚡" : (_dev.Online ? "" : " 休眠"));
            Size pctSize = TextRenderer.MeasureText(g, pctText, _fPct, new Size(S(200), S(36)), TextFormatFlags.NoPadding);
            var pctRect = new Rectangle(right - pctSize.Width, S(7), pctSize.Width + S(2), S(28));
            TextRenderer.DrawText(g, pctText, _fPct, pctRect, pctColor,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            string kindStr = _dev.Brand + " · " + (_dev.Kind == DeviceKind.Keyboard ? "键盘" : (_dev.Kind == DeviceKind.Mouse ? "鼠标" : "外设"));
            Size badgeSz = TextRenderer.MeasureText(g, kindStr, _fBadge, new Size(S(180), S(26)), TextFormatFlags.NoPadding);
            int badgeW = badgeSz.Width + S(14);
            int badgeH = S(21);
            var badgeRect = new Rectangle(left, S(11), badgeW, badgeH);
            using (var bp = DrawHelpers.RoundedRect(badgeRect, S(6)))
            using (var bfill = new SolidBrush(Color.FromArgb(36, _dev.BrandColor)))
            using (var bpen = new Pen(Color.FromArgb(110, _dev.BrandColor), 1f))
            {
                g.FillPath(bfill, bp);
                g.DrawPath(bpen, bp);
            }
            TextRenderer.DrawText(g, kindStr, _fBadge, badgeRect, _dev.BrandColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);

            int nameX = badgeRect.Right + S(10);
            int nameW = Math.Max(S(60), pctRect.Left - nameX - S(10));
            var nameRect = new Rectangle(nameX, S(8), nameW, S(26));
            TextRenderer.DrawText(g, _dev.Name, _fName, nameRect, Color.FromArgb(244, 248, 255),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

            // Middle row: Smooth rounded pill battery bar
            var barRect = new Rectangle(left, S(41), innerW, S(7));
            using (var trackPath = DrawHelpers.RoundedRect(barRect, S(4)))
            using (var trackBr = new SolidBrush(Color.FromArgb(44, 52, 68)))
                g.FillPath(trackBr, trackPath);

            if (_dev.Percent > 0)
            {
                int fw = Math.Max(S(8), (int)Math.Round(barRect.Width * Math.Min(100, _dev.Percent) / 100.0));
                var fillRect = new Rectangle(barRect.X, barRect.Y, fw, barRect.Height);
                using (var fillPath = DrawHelpers.RoundedRect(fillRect, S(4)))
                using (var fillBr = new SolidBrush(pctColor))
                    g.FillPath(fillBr, fillPath);
            }

            // Bottom row: Live voltage + peak + reference spec
            string voltInfo = _dev.VoltageMv > 0
                ? string.Format("实时电压 {0} mV（历史峰值 {1} mV） · ", _dev.VoltageMv, Math.Max(_dev.VoltageMv, _dev.PeakVoltageMv))
                : "";
            string subText = voltInfo + (_dev.FactoryCapacityNote ?? "");
            var subRect = new Rectangle(left, S(52), innerW, S(20));
            TextRenderer.DrawText(g, subText, _fSub, subRect, Color.FromArgb(152, 166, 188),
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        }
    }

    // ---------------- MAIN DASHBOARD WINDOW ----------------
    internal sealed class DashboardForm : Form
    {
        private readonly PeriGuardContext _ctx;
        private readonly float _dpi;
        private bool _dpiRebuildPending;
        public float ActiveDpi { get { return _dpi; } }
        private readonly FlowLayoutPanel _cardsPanel;
        private readonly ModernComboBox _cbDragTarget;
        private readonly ModernComboBox _cbDebounceTarget;
        private readonly CheckBox _chkIndividualIcons;
        private readonly CheckBox _chkAutoStart;
        private bool _updatingControls;

        // Shared pixel-exact DPI fonts (mathematically guaranteed 1:1 with S() at 100%~300% DPI!)
        private readonly Font _fBase;
        private readonly Font _fTitle;
        private readonly Font _fSub;
        private readonly Font _fSection;
        private readonly Font _fBtn;
        private readonly Font _fCardName;
        private readonly Font _fCardBadge;
        private readonly Font _fCardPct;
        private readonly Font _fCardSub;

        private int S(int px) { return (int)Math.Round(px * _dpi); }
        private Font F(float logicalPx, FontStyle style = FontStyle.Regular, string family = "Microsoft YaHei UI")
        {
            return new Font(family, logicalPx * _dpi, style, GraphicsUnit.Pixel);
        }

        public DashboardForm(PeriGuardContext ctx)
        {
            _ctx = ctx;
            AutoScaleMode = AutoScaleMode.None;
            DoubleBuffered = true;

            IntPtr hEarly = Handle;
            _dpi = Native.DetectDpiScale(IntPtr.Zero);

            _fBase      = F(13.0f);
            _fTitle     = F(19.0f, FontStyle.Bold);
            _fSub       = F(11.5f);
            _fSection   = F(14.0f, FontStyle.Bold);
            _fBtn       = F(12.5f);
            _fCardName  = F(14.5f, FontStyle.Bold);
            _fCardBadge = F(11.5f, FontStyle.Bold);
            _fCardPct   = F(20.0f, FontStyle.Bold, "Segoe UI");
            _fCardSub   = F(11.5f);

            Text = "PeriGuard — 无线外设电量 & 鼠标增强控制面板";
            FormBorderStyle = FormBorderStyle.Sizable;
            ControlBox = true;
            MinimizeBox = true;
            MaximizeBox = true;
            ShowInTaskbar = true;
            StartPosition = FormStartPosition.CenterScreen;

            var wa = Screen.FromPoint(Cursor.Position).WorkingArea;
            int chromeH = Math.Max(S(34), Height - ClientSize.Height);
            int targetClientW = Math.Min(S(680), wa.Width - S(40));
            int targetClientH = Math.Min(S(582), wa.Height - chromeH - S(18));
            ClientSize = new Size(targetClientW, targetClientH);
            MinimumSize = new Size(Math.Min(S(560), wa.Width - S(40)), Math.Min(S(490), wa.Height - S(20)));

            BackColor = Color.FromArgb(18, 21, 28);
            ForeColor = Color.FromArgb(238, 243, 250);
            Font = _fBase;
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            // 1) Header bar (Dock = Top)
            var header = new Panel
            {
                Dock = DockStyle.Top,
                Height = S(58),
                BackColor = Color.FromArgb(24, 28, 38),
                Padding = new Padding(S(20), S(8), S(20), S(8))
            };
            header.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(42, 50, 66), 1f))
                    e.Graphics.DrawLine(pen, 0, header.Height - 1, header.Width, header.Height - 1);
            };

            var headerGrid = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 2,
                BackColor = Color.Transparent
            };
            headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            headerGrid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            headerGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 58f));
            headerGrid.RowStyles.Add(new RowStyle(SizeType.Percent, 42f));

            var title = new Label
            {
                Text = "PeriGuard 外设管家",
                Font = _fTitle,
                ForeColor = Color.White,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.BottomLeft,
                AutoEllipsis = true
            };
            var sub = new Label
            {
                Text = "原生 USB HID 实时监测 · 零雷云 / 零 G HUB / 零奥创",
                Font = _fSub,
                ForeColor = Color.FromArgb(146, 160, 182),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.TopLeft,
                AutoEllipsis = true
            };
            var btnRefresh = new ModernButton(
                "↻ 立即刷新", S(106), S(32),
                Color.FromArgb(40, 52, 74), Color.FromArgb(56, 74, 106), Color.FromArgb(76, 94, 128), S(7), _fBtn);
            btnRefresh.Anchor = AnchorStyles.Right;
            btnRefresh.Click += (s, e) => { if (_ctx != null) _ctx.TriggerPollAsync(); };

            headerGrid.Controls.Add(title, 0, 0);
            headerGrid.Controls.Add(sub, 0, 1);
            headerGrid.Controls.Add(btnRefresh, 1, 0);
            headerGrid.SetRowSpan(btnRefresh, 2);
            header.Controls.Add(headerGrid);

            // 2) Bottom Settings & Actions section (Dock = Bottom)
            var bottomWrap = new Panel
            {
                Dock = DockStyle.Bottom,
                Height = S(246),
                BackColor = Color.FromArgb(18, 21, 28),
                Padding = new Padding(S(18), S(4), S(18), S(10))
            };

            var settingsCard = new RoundedCard
            {
                Dock = DockStyle.Fill,
                Radius = S(10),
                Padding = new Padding(S(16), S(10), S(16), S(10))
            };

            var tbl = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 6,
                BackColor = Color.FromArgb(26, 31, 43)
            };
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 44f));
            tbl.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 56f));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, S(24)));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, S(34)));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, S(34)));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, S(26)));
            tbl.RowStyles.Add(new RowStyle(SizeType.Absolute, S(26)));
            tbl.RowStyles.Add(new RowStyle(SizeType.Percent, 100f));

            var secTitle = new Label
            {
                Text = "鼠标增强与托盘设置",
                Font = _fSection,
                ForeColor = Color.FromArgb(98, 240, 125),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            tbl.Controls.Add(secTitle, 0, 0);
            tbl.SetColumnSpan(secTitle, 2);

            var lblDrag = new Label
            {
                Text = "按住滚轮中键 = 左键拖动：",
                Font = _fBase,
                ForeColor = Color.FromArgb(228, 234, 244),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            _cbDragTarget = MakeCombo();
            _cbDragTarget.SelectedIndexChanged += (s, e) =>
            {
                if (_updatingControls || _ctx == null) return;
                _ctx.SetDragTarget(GetComboTarget(_cbDragTarget));
            };
            tbl.Controls.Add(lblDrag, 0, 1);
            tbl.Controls.Add(_cbDragTarget, 1, 1);

            var lblDeb = new Label
            {
                Text = "左右键微动防双击连击过滤：",
                Font = _fBase,
                ForeColor = Color.FromArgb(228, 234, 244),
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleLeft
            };
            _cbDebounceTarget = MakeCombo();
            _cbDebounceTarget.SelectedIndexChanged += (s, e) =>
            {
                if (_updatingControls || _ctx == null) return;
                _ctx.SetDebounceTarget(GetComboTarget(_cbDebounceTarget));
            };
            tbl.Controls.Add(lblDeb, 0, 2);
            tbl.Controls.Add(_cbDebounceTarget, 1, 2);

            _chkIndividualIcons = new CheckBox
            {
                Text = "托盘独立大数字彩色图标（每台无线外设单独一格，类似 HDSentinel）",
                Font = _fBase,
                ForeColor = Color.FromArgb(222, 230, 242),
                Dock = DockStyle.Fill,
                AutoEllipsis = true
            };
            _chkIndividualIcons.CheckedChanged += (s, e) =>
            {
                if (_updatingControls || _ctx == null) return;
                _ctx.SetIndividualTrayIcons(_chkIndividualIcons.Checked);
            };
            tbl.Controls.Add(_chkIndividualIcons, 0, 3);
            tbl.SetColumnSpan(_chkIndividualIcons, 2);

            _chkAutoStart = new CheckBox
            {
                Text = "开机自动启动 PeriGuard（静默驻留托盘，不弹窗打扰）",
                Font = _fBase,
                ForeColor = Color.FromArgb(222, 230, 242),
                Dock = DockStyle.Fill,
                AutoEllipsis = true
            };
            _chkAutoStart.CheckedChanged += (s, e) =>
            {
                if (_updatingControls || _ctx == null) return;
                _ctx.SetAutoStart(_chkAutoStart.Checked);
            };
            tbl.Controls.Add(_chkAutoStart, 0, 4);
            tbl.SetColumnSpan(_chkAutoStart, 2);

            var btnRow = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = Color.Transparent,
                Padding = new Padding(0, S(6), 0, 0)
            };
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            btnRow.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            var btnPin = new ModernButton(
                "固定托盘图标 (^)", S(146), S(32),
                Color.FromArgb(40, 52, 74), Color.FromArgb(56, 74, 106), Color.FromArgb(72, 88, 120), S(7), _fBtn);
            btnPin.Anchor = AnchorStyles.Left;
            btnPin.Click += (s, e) => { try { Process.Start(new ProcessStartInfo("ms-settings:taskbar") { UseShellExecute = true }); } catch { } };

            var btnHide = new ModernButton(
                "收纳到托盘", S(112), S(32),
                Color.FromArgb(46, 54, 72), Color.FromArgb(62, 74, 98), Color.FromArgb(78, 90, 114), S(7), _fBtn);
            btnHide.Anchor = AnchorStyles.Right;
            btnHide.Margin = new Padding(0, 0, S(10), 0);
            btnHide.Click += (s, e) => Hide();

            var btnExit = new ModernButton(
                "彻底退出", S(94), S(32),
                Color.FromArgb(156, 46, 56), Color.FromArgb(186, 58, 70), Color.FromArgb(204, 82, 92), S(7), _fBtn);
            btnExit.Anchor = AnchorStyles.Right;
            btnExit.Click += (s, e) => { if (_ctx != null) _ctx.ExitCleanly(); else Close(); };

            btnRow.Controls.Add(btnPin, 0, 0);
            btnRow.Controls.Add(btnHide, 2, 0);
            btnRow.Controls.Add(btnExit, 3, 0);
            tbl.Controls.Add(btnRow, 0, 5);
            tbl.SetColumnSpan(btnRow, 2);

            settingsCard.Controls.Add(tbl);

            var lblFooter = new Label
            {
                Text = "提示：短按滚轮保留中键点击 · 按住 >180ms 或拖动切换左键拖动 · 右上角 × 收纳到托盘，点红色按钮彻底退出",
                Dock = DockStyle.Bottom,
                Height = S(22),
                Font = _fSub,
                ForeColor = Color.FromArgb(132, 146, 168),
                TextAlign = ContentAlignment.BottomLeft,
                AutoEllipsis = true
            };

            bottomWrap.Controls.Add(settingsCard);
            bottomWrap.Controls.Add(lblFooter);

            // 3) Device Battery Cards Area (Dock = Fill)
            var cardsWrap = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(18, 21, 28),
                Padding = new Padding(S(18), S(10), S(18), S(4))
            };
            _cardsPanel = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.FromArgb(18, 21, 28)
            };
            _cardsPanel.HorizontalScroll.Enabled = false;
            _cardsPanel.HorizontalScroll.Visible = false;
            _cardsPanel.HorizontalScroll.Maximum = 0;
            _cardsPanel.HandleCreated += (s, e) => Native.ApplyDarkTheme(_cardsPanel.Handle, "DarkMode_Explorer");
            _cardsPanel.Resize += (s, e) => ResizeCardsToFit();
            cardsWrap.Controls.Add(_cardsPanel);

            Controls.Add(cardsWrap);
            Controls.Add(bottomWrap);
            Controls.Add(header);

            Native.EnableDarkTitleBar(hEarly);

            FormClosing += (s, e) =>
            {
                if (_ctx != null && e.CloseReason == CloseReason.UserClosing)
                {
                    e.Cancel = true;
                    Hide();
                }
            };
        }

        private ModernComboBox MakeCombo()
        {
            var cb = new ModernComboBox(_fBase, S(24))
            {
                Dock = DockStyle.Fill,
                Margin = new Padding(0, S(2), 0, S(2))
            };
            cb.Items.Add("仅 Logitech 罗技鼠标 (VID_046D)");
            cb.Items.Add("仅 Razer 雷蛇鼠标 (VID_1532)");
            cb.Items.Add("仅 ASUS ROG 鼠标 (VID_0B05)");
            cb.Items.Add("全部鼠标生效");
            cb.Items.Add("关闭此功能");
            return cb;
        }

        private static string GetComboTarget(ComboBox cb)
        {
            switch (cb.SelectedIndex)
            {
                case 0: return "VID_046D";
                case 1: return "VID_1532";
                case 2: return "VID_0B05";
                case 3: return "ALL";
                default: return "OFF";
            }
        }

        private static void SelectComboTarget(ComboBox cb, string target)
        {
            if (target == "VID_046D") cb.SelectedIndex = 0;
            else if (target == "VID_1532") cb.SelectedIndex = 1;
            else if (target == "VID_0B05") cb.SelectedIndex = 2;
            else if (target == "ALL") cb.SelectedIndex = 3;
            else cb.SelectedIndex = 4;
        }

        private int CardWidth(int itemCount)
        {
            int neededH = itemCount * S(86);
            bool needScroll = neededH > _cardsPanel.ClientSize.Height;
            int scrollW = (needScroll || _cardsPanel.VerticalScroll.Visible) ? SystemInformation.VerticalScrollBarWidth + S(4) : 0;
            return Math.Max(S(360), _cardsPanel.ClientSize.Width - scrollW - S(2));
        }

        private void ResizeCardsToFit()
        {
            int count = _cardsPanel.Controls.Count;
            int w = CardWidth(count);
            foreach (Control c in _cardsPanel.Controls)
            {
                if (c is DeviceCardControl) c.Width = w;
            }
        }

        public void RefreshView(List<PeripheralDevice> devices)
        {
            _updatingControls = true;
            SelectComboTarget(_cbDragTarget, _ctx != null ? _ctx.DragTarget : "VID_046D");
            SelectComboTarget(_cbDebounceTarget, _ctx != null ? _ctx.DebounceTarget : "VID_046D");
            _chkIndividualIcons.Checked = _ctx == null || _ctx.IndividualTrayIcons;
            _chkAutoStart.Checked = _ctx == null || _ctx.IsAutoStartEnabled();
            _updatingControls = false;

            _cardsPanel.SuspendLayout();
            foreach (Control old in _cardsPanel.Controls) old.Dispose();
            _cardsPanel.Controls.Clear();

            if (devices.Count == 0)
            {
                _cardsPanel.Controls.Add(new Label
                {
                    Text = "暂未检测到无线鼠标/键盘，请晃动唤醒设备后点击右上角“立即刷新”。",
                    Font = _fBase,
                    ForeColor = Color.FromArgb(160, 174, 194),
                    AutoSize = true,
                    Padding = new Padding(S(6), S(20), S(6), S(8))
                });
            }
            else
            {
                int cw = CardWidth(devices.Count);
                foreach (var d in devices)
                {
                    _cardsPanel.Controls.Add(new DeviceCardControl(d, _dpi, cw, _fCardName, _fCardBadge, _fCardPct, _fCardSub));
                }
            }

            _cardsPanel.ResumeLayout(true);
            ResizeCardsToFit();
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == Native.WM_DPICHANGED && !_dpiRebuildPending && _ctx != null)
            {
                _dpiRebuildPending = true;
                BeginInvoke((Action)(() => _ctx.RebuildDashboardForDpiChange()));
            }
            base.WndProc(ref m);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _fBase.Dispose(); _fTitle.Dispose(); _fSub.Dispose();
                _fSection.Dispose(); _fBtn.Dispose();
                _fCardName.Dispose(); _fCardBadge.Dispose();
                _fCardPct.Dispose(); _fCardSub.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    internal sealed class PeriGuardContext : ApplicationContext
    {
        private const string RegKeyPath = @"Software\PeriGuard";
        private const string PeaksKeyPath = @"Software\PeriGuard\Peaks";
        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string AppName = "PeriGuard";

        public static readonly uint WM_SHOW_PERIGUARD = Native.RegisterWindowMessage("PeriGuard_ShowDashboard_Msg");

        private readonly Control _uiInvoker;
        private DashboardForm _dashboard;
        private readonly MouseHookEngine _hookEngine;
        private readonly Dictionary<string, PeripheralDevice> _devices = new Dictionary<string, PeripheralDevice>();
        private readonly Dictionary<string, NotifyIcon> _perDeviceIcons = new Dictionary<string, NotifyIcon>();
        private readonly Dictionary<string, string> _lastDeviceIconSig = new Dictionary<string, string>();
        private readonly Dictionary<string, string> _lastDeviceTip = new Dictionary<string, string>();
        private string _lastMainIconSig;
        private string _lastMainTip;
        private NotifyIcon _mainTray;
        private readonly ContextMenuStrip _trayMenu;
        private readonly System.Windows.Forms.Timer _pollTimer;
        private readonly Thread _wakeListenerThread;
        private readonly EventWaitHandle _wakeEvent;
        private volatile bool _exiting;
        private int _pollingFlag;

        public string DragTarget { get; private set; }
        public string DebounceTarget { get; private set; }
        public bool IndividualTrayIcons { get; private set; }

        public PeriGuardContext(bool startMinimized, EventWaitHandle wakeEvent)
        {
            _wakeEvent = wakeEvent;
            DragTarget = "VID_046D";
            DebounceTarget = "VID_046D";
            IndividualTrayIcons = true;
            LoadSettings();

            _uiInvoker = new Control();
            IntPtr h = _uiInvoker.Handle;
            _trayMenu = BuildTrayMenu();
            // DashboardForm is lazily created on ShowDashboard() so it ALWAYS binds to live monitor DPI!

            float dpi = Native.DetectDpiScale(IntPtr.Zero);
            _hookEngine = new MouseHookEngine(dpi);
            _hookEngine.SetTargets(DragTarget, DebounceTarget);
            _hookEngine.Start();

            _wakeListenerThread = new Thread(() =>
            {
                while (!_exiting)
                {
                    if (_wakeEvent.WaitOne(400) && !_exiting)
                    {
                        try
                        {
                            if (_uiInvoker != null && _uiInvoker.IsHandleCreated && !_uiInvoker.IsDisposed)
                                _uiInvoker.BeginInvoke((Action)ShowDashboard);
                        }
                        catch { }
                    }
                }
            }) { IsBackground = true };
            _wakeListenerThread.Start();

            EnsureMainTrayIcon();

            _pollTimer = new System.Windows.Forms.Timer { Interval = 30000 };
            _pollTimer.Tick += (s, e) => TriggerPollAsync();
            _pollTimer.Start();
            TriggerPollAsync();

            if (!startMinimized)
            {
                ShowDashboard();
            }
        }

        private ContextMenuStrip BuildTrayMenu()
        {
            var m = new ContextMenuStrip();
            m.Items.Add(new ToolStripMenuItem("打开 PeriGuard 控制面板", null, (s, e) => ShowDashboard()) { Font = new Font("Microsoft YaHei UI", 9f, FontStyle.Bold) });
            m.Items.Add(new ToolStripMenuItem("立即刷新全部外设电量", null, (s, e) => TriggerPollAsync()));
            m.Items.Add(new ToolStripSeparator());
            m.Items.Add(new ToolStripMenuItem("固定托盘图标（打开任务栏设置）", null, (s, e) =>
            {
                try { Process.Start(new ProcessStartInfo("ms-settings:taskbar") { UseShellExecute = true }); } catch { }
            }));
            m.Items.Add(new ToolStripSeparator());
            m.Items.Add(new ToolStripMenuItem("彻底退出 PeriGuard", null, (s, e) => ExitCleanly()));
            return m;
        }

        private void EnsureMainTrayIcon()
        {
            if (_mainTray != null) return;
            _mainTray = new NotifyIcon { Visible = true, Text = "PeriGuard 正在读取外设电量...", ContextMenuStrip = _trayMenu };
            _mainTray.MouseClick += (s, e) => { if (e.Button == MouseButtons.Left) ShowDashboard(); };
            SetTrayIconBitmap(_mainTray, RenderBadgeTile("--", Color.FromArgb(98, 240, 125), false, false));
        }

        public void ShowDashboard()
        {
            float liveDpi = Native.DetectDpiScale(IntPtr.Zero);
            if (_dashboard == null || _dashboard.IsDisposed || Math.Abs(_dashboard.ActiveDpi - liveDpi) > 0.05f)
            {
                if (_dashboard != null && !_dashboard.IsDisposed)
                {
                    try { _dashboard.Dispose(); } catch { }
                }
                _dashboard = new DashboardForm(this);
            }
            _dashboard.RefreshView(GetOrderedDevices());
            if (!_dashboard.Visible) _dashboard.Show();
            if (_dashboard.WindowState == FormWindowState.Minimized) _dashboard.WindowState = FormWindowState.Normal;
            _dashboard.BringToFront();
            _dashboard.Activate();
        }

        public void RebuildDashboardForDpiChange()
        {
            if (_dashboard == null || _dashboard.IsDisposed) return;
            bool wasVisible = _dashboard.Visible;
            try { _dashboard.Dispose(); } catch { }
            _dashboard = null;
            if (wasVisible) ShowDashboard();
        }

        public void SetDragTarget(string target)
        {
            DragTarget = target;
            _hookEngine.SetTargets(DragTarget, DebounceTarget);
            SaveSettings();
        }

        public void SetDebounceTarget(string target)
        {
            DebounceTarget = target;
            _hookEngine.SetTargets(DragTarget, DebounceTarget);
            SaveSettings();
        }

        public void SetIndividualTrayIcons(bool val)
        {
            IndividualTrayIcons = val;
            SaveSettings();
            UpdateUi();
        }

        private void LoadSettings()
        {
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(RegKeyPath))
                {
                    if (k != null)
                    {
                        DragTarget = Convert.ToString(k.GetValue("DragTarget", "VID_046D"));
                        DebounceTarget = Convert.ToString(k.GetValue("DebounceTarget", "VID_046D"));
                        IndividualTrayIcons = Convert.ToInt32(k.GetValue("IndividualTrayIcons", 1)) != 0;
                    }
                }
            }
            catch { }
        }

        private void SaveSettings()
        {
            try
            {
                using (var k = Registry.CurrentUser.CreateSubKey(RegKeyPath))
                {
                    if (k != null)
                    {
                        k.SetValue("DragTarget", DragTarget ?? "VID_046D");
                        k.SetValue("DebounceTarget", DebounceTarget ?? "VID_046D");
                        k.SetValue("IndividualTrayIcons", IndividualTrayIcons ? 1 : 0, RegistryValueKind.DWord);
                    }
                }
            }
            catch { }
        }

        private static void LoadAndSavePeaks(Dictionary<string, PeripheralDevice> map)
        {
            try
            {
                using (var k = Registry.CurrentUser.CreateSubKey(PeaksKeyPath))
                {
                    if (k == null) return;
                    foreach (var d in map.Values)
                    {
                        if (d.VoltageMv <= 0) continue;
                        int saved = Convert.ToInt32(k.GetValue(d.Key, 0));
                        int best = Math.Max(saved, Math.Max(d.VoltageMv, d.PeakVoltageMv));
                        d.PeakVoltageMv = best;
                        if (best > saved) k.SetValue(d.Key, best, RegistryValueKind.DWord);
                    }
                }
            }
            catch { }
        }

        public bool IsAutoStartEnabled()
        {
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(RunKeyPath))
                    return k != null && k.GetValue(AppName) != null;
            }
            catch { return false; }
        }

        public void SetAutoStart(bool enable)
        {
            try
            {
                using (var k = Registry.CurrentUser.OpenSubKey(RunKeyPath, true))
                {
                    if (k == null) return;
                    if (enable) k.SetValue(AppName, "\"" + Application.ExecutablePath + "\" --minimized");
                    else k.DeleteValue(AppName, false);
                }
            }
            catch { }
        }

        public void TriggerPollAsync()
        {
            if (Interlocked.Exchange(ref _pollingFlag, 1) == 1) return;
            Task.Run(() =>
            {
                try
                {
                    // Lock-free snapshot -> HID I/O NEVER blocks UI thread!
                    var work = new Dictionary<string, PeripheralDevice>();
                    lock (_devices)
                    {
                        foreach (var kv in _devices) work[kv.Key] = kv.Value.Clone();
                    }

                    PeripheralScanner.PollAll(work);
                    LoadAndSavePeaks(work);

                    lock (_devices)
                    {
                        foreach (var kv in work) _devices[kv.Key] = kv.Value;
                    }
                }
                catch { }
                finally
                {
                    Interlocked.Exchange(ref _pollingFlag, 0);
                    try
                    {
                        if (!_exiting && _uiInvoker != null && _uiInvoker.IsHandleCreated && !_uiInvoker.IsDisposed)
                            _uiInvoker.BeginInvoke((Action)UpdateUi);
                    }
                    catch { }
                }
            });
        }

        private List<PeripheralDevice> GetOrderedDevices()
        {
            lock (_devices)
            {
                return _devices.Values.OrderBy(d => d.Brand).ThenBy(d => d.Kind).ThenBy(d => d.Key).Select(d => d.Clone()).ToList();
            }
        }

        private void UpdateUi()
        {
            if (_exiting) return;
            var list = GetOrderedDevices();

            foreach (var d in list)
            {
                if (d.Online && !d.Charging && d.Percent >= 0 && d.Percent <= 15 && !d.LowBatteryNotified)
                {
                    lock (_devices) { if (_devices.ContainsKey(d.Key)) _devices[d.Key].LowBatteryNotified = true; }
                    var anchor = _perDeviceIcons.ContainsKey(d.Key) ? _perDeviceIcons[d.Key] : _mainTray;
                    if (anchor != null) anchor.ShowBalloonTip(5000, d.Name + " 电量低", "剩余电量 " + d.Percent + "%，请及时充电。", ToolTipIcon.Warning);
                }
                else if (d.Percent > 25 || d.Charging)
                {
                    lock (_devices) { if (_devices.ContainsKey(d.Key)) _devices[d.Key].LowBatteryNotified = false; }
                }
            }

            if (IndividualTrayIcons && list.Count > 0)
            {
                if (_mainTray != null && _mainTray.Visible) _mainTray.Visible = false;
                var activeKeys = new HashSet<string>(list.Select(x => x.Key));
                foreach (var dead in _perDeviceIcons.Keys.Where(k => !activeKeys.Contains(k)).ToList())
                {
                    var ni = _perDeviceIcons[dead];
                    ni.Visible = false; ni.Dispose();
                    _perDeviceIcons.Remove(dead);
                    _lastDeviceIconSig.Remove(dead);
                    _lastDeviceTip.Remove(dead);
                }
                foreach (var d in list)
                {
                    NotifyIcon ni;
                    bool created = false;
                    if (!_perDeviceIcons.TryGetValue(d.Key, out ni))
                    {
                        ni = new NotifyIcon { Visible = false, ContextMenuStrip = _trayMenu };
                        ni.MouseClick += (s, e) => { if (e.Button == MouseButtons.Left) ShowDashboard(); };
                        _perDeviceIcons[d.Key] = ni;
                        created = true;
                    }
                    string txt = d.Percent >= 0 ? d.Percent.ToString() : "--";
                    bool isLow = d.Percent >= 0 && d.Percent <= 15 && !d.Charging;
                    bool isSleeping = !d.Online;
                    string iconSig = txt + "|" + d.BrandColor.ToArgb() + "|" + (d.Charging ? "1" : "0") + "|" + (isLow ? "1" : "0") + "|" + (isSleeping ? "1" : "0");

                    string prevSig;
                    if (created || !_lastDeviceIconSig.TryGetValue(d.Key, out prevSig) || prevSig != iconSig)
                    {
                        SetTrayIconBitmap(ni, RenderBadgeTile(txt, d.BrandColor, d.Charging, isLow, isSleeping));
                        _lastDeviceIconSig[d.Key] = iconSig;
                    }

                    string tip = string.Format("{0}: {1}%{2}{3}",
                        d.ShortTag + (d.Kind == DeviceKind.Keyboard ? "键盘" : "鼠标"),
                        d.Percent >= 0 ? d.Percent.ToString() : "--",
                        d.Charging ? " ⚡充电中" : (d.Online ? "" : " (休眠)"),
                        d.VoltageMv > 0 ? " " + d.VoltageMv + "mV" : "");
                    if (tip.Length > 63) tip = tip.Substring(0, 63);
                    string prevTip;
                    if (created || !_lastDeviceTip.TryGetValue(d.Key, out prevTip) || prevTip != tip)
                    {
                        ni.Text = tip;
                        _lastDeviceTip[d.Key] = tip;
                    }
                    if (!ni.Visible) ni.Visible = true;
                }
            }
            else
            {
                foreach (var ni in _perDeviceIcons.Values) { ni.Visible = false; ni.Dispose(); }
                _perDeviceIcons.Clear();
                _lastDeviceIconSig.Clear();
                _lastDeviceTip.Clear();
                EnsureMainTrayIcon();
                string summary = list.Count == 0
                    ? "PeriGuard: 未检测到无线外设"
                    : string.Join("\n", list.Select(d => d.ShortTag + ": " + (d.Percent >= 0 ? d.Percent + "%" : "--") + (d.Charging ? "⚡" : "")));
                if (summary.Length > 63) summary = summary.Substring(0, 63);
                string mainSig = string.Join(";", list.Select(d => d.Key + ":" + d.Percent + ":" + d.BrandColor.ToArgb() + ":" + (d.Charging ? "1" : "0") + ":" + (d.Online ? "1" : "0")));
                if (_lastMainIconSig != mainSig)
                {
                    SetTrayIconBitmap(_mainTray, RenderCompactMultiIcon(list));
                    _lastMainIconSig = mainSig;
                }
                if (_lastMainTip != summary)
                {
                    _mainTray.Text = summary;
                    _lastMainTip = summary;
                }
                if (!_mainTray.Visible) _mainTray.Visible = true;
            }

            if (_dashboard != null && !_dashboard.IsDisposed && _dashboard.Visible) _dashboard.RefreshView(list);
        }

        private static void SetTrayIconBitmap(NotifyIcon ni, Bitmap bmp)
        {
            using (bmp)
            {
                IntPtr hIcon = bmp.GetHicon();
                try
                {
                    var old = ni.Icon;
                    ni.Icon = (Icon)Icon.FromHandle(hIcon).Clone();
                    if (old != null) old.Dispose();
                }
                finally { Native.DestroyIcon(hIcon); }
            }
        }

        private static Bitmap RenderBadgeTile(string txt, Color brandColor, bool charging, bool low, bool sleeping = false)
        {
            var bmp = new Bitmap(64, 64);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                Color bg = brandColor;
                if (low) bg = Color.FromArgb(255, 78, 86);
                else if (charging) bg = Color.FromArgb(255, 224, 102);
                else if (sleeping) bg = Color.FromArgb(145, 152, 165);

                g.Clear(bg);
                if (charging || low || sleeping)
                {
                    using (var strip = new SolidBrush(brandColor))
                        g.FillRectangle(strip, 0, 0, 64, 10);
                }

                float fontSize = txt.Length >= 3 ? 32f : 42f;
                using (var font = new Font("Segoe UI", fontSize, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var fg = new SolidBrush(low ? Color.White : Color.FromArgb(12, 15, 20)))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString(txt, font, fg, new RectangleF(-2, charging || low || sleeping ? 6 : 0, 68, charging || low || sleeping ? 58 : 64), sf);
                }
            }
            return bmp;
        }

        private static Bitmap RenderCompactMultiIcon(List<PeripheralDevice> list)
        {
            var bmp = new Bitmap(64, 64);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(22, 26, 34));
                int n = Math.Min(3, Math.Max(1, list.Count));
                int rowH = 64 / n;
                for (int i = 0; i < Math.Min(3, list.Count); i++)
                {
                    var d = list[i];
                    int y = i * rowH;
                    using (var b = new SolidBrush(d.BrandColor))
                    {
                        int w = d.Percent >= 0 ? Math.Max(6, (int)Math.Round(56.0 * d.Percent / 100.0)) : 8;
                        g.FillRectangle(b, 4, y + 4, w, Math.Max(8, rowH - 8));
                    }
                }
            }
            return bmp;
        }

        public void ExitCleanly()
        {
            _exiting = true;
            try { _wakeEvent.Set(); } catch { }
            _pollTimer.Stop();
            _hookEngine.Dispose();
            _uiInvoker.Dispose();
            foreach (var ni in _perDeviceIcons.Values) { ni.Visible = false; ni.Dispose(); }
            _perDeviceIcons.Clear();
            if (_mainTray != null) { _mainTray.Visible = false; _mainTray.Dispose(); }
            if (_dashboard != null && !_dashboard.IsDisposed) _dashboard.Dispose();
            ExitThread();
        }
    }

    internal static class Program
    {
        private static Mutex _singleInstance;

        [STAThread]
        private static void Main(string[] args)
        {
            try { Native.SetProcessDpiAwarenessContext(new IntPtr(-4)); } catch { }

            if (args != null && args.Length > 0 && args[0] == "--once")
            {
                var map = new Dictionary<string, PeripheralDevice>();
                PeripheralScanner.PollAll(map);
                var lines = new List<string>();
                foreach (var d in map.Values.OrderBy(x => x.Brand).ThenBy(x => x.Key))
                {
                    lines.Add(string.Format("{0} | {1} | {2} | online={3} | pct={4}% | chg={5} | mv={6}",
                        d.Brand, d.Kind, d.Name, d.Online, d.Percent, d.Charging, d.VoltageMv));
                }
                File.WriteAllLines(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "selftest.txt"), lines, Encoding.UTF8);
                return;
            }

            if (args != null && args.Length >= 2 && args[0] == "--render-preview")
            {
                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);
                var map = new Dictionary<string, PeripheralDevice>();
                PeripheralScanner.PollAll(map);
                var list = map.Values.OrderBy(d => d.Brand).ThenBy(d => d.Kind).ThenBy(d => d.Key).ToList();
                if (list.Count < 3 && !list.Any(x => x.Brand == "ASUS ROG"))
                {
                    list.Insert(0, new PeripheralDevice
                    {
                        Key = "preview:asus",
                        Brand = "ASUS ROG",
                        Name = "ASUS ROG 无线键盘 (Omni Receiver)",
                        ShortTag = "ROG",
                        Kind = DeviceKind.Keyboard,
                        BrandColor = Color.FromArgb(255, 130, 96),
                        Percent = 44,
                        VoltageMv = 3802,
                        PeakVoltageMv = 3804,
                        Online = true,
                        FactoryCapacityNote = "参考规格 2000-4000 mAh LiPo · 实时精准电量与电压"
                    });
                }
                if (list.Count < 3 && !list.Any(x => x.Brand == "Logitech"))
                {
                    list.Add(new PeripheralDevice
                    {
                        Key = "preview:logi",
                        Brand = "Logitech",
                        Name = "G502 LIGHTSPEED Wireless Gaming Mouse",
                        ShortTag = "罗技",
                        Kind = DeviceKind.Mouse,
                        BrandColor = Color.FromArgb(96, 206, 255),
                        Percent = 85,
                        VoltageMv = 4027,
                        PeakVoltageMv = 4035,
                        Online = true,
                        FactoryCapacityNote = "标称 240 mAh 3.7V LiPo · 满电参考 ~4180 mV"
                    });
                }
                using (var form = new DashboardForm(null))
                {
                    form.Show();
                    form.RefreshView(list);
                    Application.DoEvents();
                    using (var bmp = new Bitmap(form.Width, form.Height))
                    {
                        form.DrawToBitmap(bmp, new Rectangle(0, 0, form.Width, form.Height));
                        bmp.Save(args[1], ImageFormat.Png);
                    }
                    // Also verify Maximize + Restore + Minimize state transitions!
                    form.WindowState = FormWindowState.Maximized;
                    Application.DoEvents();
                    bool maxOk = form.WindowState == FormWindowState.Maximized;
                    form.WindowState = FormWindowState.Normal;
                    Application.DoEvents();
                    bool normOk = form.WindowState == FormWindowState.Normal;
                    form.WindowState = FormWindowState.Minimized;
                    Application.DoEvents();
                    bool minOk = form.WindowState == FormWindowState.Minimized;
                    string info = string.Format("DPI={0:F2} Form={1}x{2} Client={3}x{4} MaxBox={5} MinBox={6} Transitions(Max={7},Norm={8},Min={9}) Devices={10}",
                        Native.DetectDpiScale(form.Handle), form.Width, form.Height, form.ClientSize.Width, form.ClientSize.Height,
                        form.MaximizeBox, form.MinimizeBox, maxOk, normOk, minOk, list.Count);
                    File.WriteAllText(args[1] + ".txt", info, Encoding.UTF8);
                    form.Close();
                }
                return;
            }

            try
            {
                bool createdNew;
                _singleInstance = new Mutex(true, "Local\\PeriGuard_SingleInstance_Mutex", out createdNew);
                var wakeEvent = new EventWaitHandle(false, EventResetMode.AutoReset, "Local\\PeriGuard_WakeEvent");
                if (!createdNew)
                {
                    wakeEvent.Set();
                    Native.PostMessage(Native.HWND_BROADCAST, PeriGuardContext.WM_SHOW_PERIGUARD, IntPtr.Zero, IntPtr.Zero);
                    return;
                }

                Application.EnableVisualStyles();
                Application.SetCompatibleTextRenderingDefault(false);

                bool startMin = args != null && args.Any(a => a.Equals("--minimized", StringComparison.OrdinalIgnoreCase));
                Application.Run(new PeriGuardContext(startMin, wakeEvent));
            }
            catch (Exception ex)
            {
                try
                {
                    File.WriteAllText(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PeriGuard.error.log"),
                        DateTime.Now.ToString("s") + "\r\n" + ex.ToString());
                }
                catch { }
                MessageBox.Show("PeriGuard 启动失败：\n" + ex.Message, "PeriGuard Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}

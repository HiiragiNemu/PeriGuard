using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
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
        public const int WM_LBUTTONDOWN = 0x0201;
        public const int WM_LBUTTONUP = 0x0202;
        public const int WM_RBUTTONDOWN = 0x0204;
        public const int WM_RBUTTONUP = 0x0205;
        public const int WM_MBUTTONDOWN = 0x0207;
        public const int WM_MBUTTONUP = 0x0208;
        public const int WM_MOUSEMOVE = 0x0200;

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

        [DllImport("user32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        public static extern uint RegisterWindowMessage(string lpString);

        [DllImport("user32.dll", SetLastError = true)]
        public static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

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
    }

    internal enum DeviceKind { Mouse, Keyboard, Peripheral }

    internal sealed class PeripheralDevice
    {
        public string Key;          // Stable ID (e.g. "razer:00A4", "logi:C539:1", "asus:1ACE:2")
        public string Brand;        // "Razer", "Logitech", "ASUS ROG", "Bluetooth"
        public string Name;
        public string ShortTag;     // "雷蛇", "罗技", "ROG", "蓝牙"
        public DeviceKind Kind;
        public Color BrandColor;
        public int Percent = -1;
        public bool Charging;
        public bool Online;
        public int VoltageMv;
        public int PeakVoltageMv;
        public string FactoryCapacityNote; // Reference mAh spec
        public DateTime LastSeen = DateTime.MinValue;
        public bool LowBatteryNotified;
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
                return "出厂参考 ~550 mAh LiPo（无线 HID 不提供实际容量寄存器）";
            if (nl.Contains("viper") || nl.Contains("deathadder"))
                return "出厂参考 ~300 mAh LiPo（无线 HID 不提供实际容量寄存器）";
            if (nl.Contains("keyboard") || nl.Contains("blackwidow") || nl.Contains("deathstalker"))
                return "出厂参考 ~3000-4000 mAh LiPo（无线 HID 不提供实际容量寄存器）";
            return "无线 HID 协议仅上报电量 % 与充电状态";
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
                            if (e.Pid == 0x00A4) dispName = "Razer 鼠标 (经 Mouse Dock Pro)";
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
                                BrandColor = Color.FromArgb(92, 230, 110),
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
                return "出厂标称 240 mAh 3.7V LiPo（充满正常电压 ~4180mV，可借峰值电压观察老化）";
            if (nl.Contains("mx master"))
                return "出厂标称 500 mAh LiPo（无线 HID 不提供实际容量寄存器）";
            if (nl.Contains("g915") || nl.Contains("mx keys"))
                return "出厂标称 1500 mAh LiPo（无线 HID 不提供实际容量寄存器）";
            return "HID++ 协议上报实时电量/电压（不支持读取设计容量 mAh）";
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
                            // Mark previously known slot offline if sleeping
                            string offKey = string.Format("logi:{0:X4}:{1}", e.Pid, slot);
                            PeripheralDevice existing;
                            if (map.TryGetValue(offKey, out existing)) existing.Online = false;
                            if (slot >= 2 && slot != 0xFF && ping != null && ping[2] == 0x8F) continue;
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
                                BrandColor = Color.FromArgb(90, 200, 250),
                                FactoryCapacityNote = GuessLogiCapacity(devName)
                            };
                            map[key] = dev;
                        }

                        // Query 0x1004 -> 0x1000 -> 0x1001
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
                        if (slot == 1 && e.Pid == 0xC539) break; // Single-device LIGHTSPEED dongle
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
                        if (e.Pid == 0x1ACE && rid == 0x01) continue; // Omni Receiver itself (no battery)

                        // Try 0x12 0x01 (ASUS ROG wireless keyboard exact % + mV telemetry)
                        var pkt1 = new byte[e.OutputLen];
                        pkt1[0] = rid; pkt1[1] = 0x12; pkt1[2] = 0x01;
                        var r1 = OverlappedWriteRead(h, pkt1, e.InputLen, r =>
                            r[0] == rid && ((r[1] == 0x12 && r[2] == 0x01) || (r[1] == 0xFF && r[2] == 0xAA)), 350);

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
                                        BrandColor = Color.FromArgb(255, 122, 89),
                                        FactoryCapacityNote = isKbd
                                            ? "出厂参考 2000-4000 mAh LiPo（实时读取精准电芯电压 mV 与 %）"
                                            : "出厂参考 ~300-500 mAh LiPo（实时读取电量 %）"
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

                        // Fallback: 0x12 0x07 (ASUS ROG wireless mice battery query)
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
                                    BrandColor = Color.FromArgb(255, 122, 89),
                                    FactoryCapacityNote = "出厂参考 ~300-500 mAh LiPo（无线 HID 不提供实际容量寄存器）"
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

    internal sealed class DashboardForm : Form
    {
        private readonly PeriGuardContext _ctx;
        private readonly FlowLayoutPanel _cardsPanel;
        private readonly ComboBox _cbDragTarget;
        private readonly ComboBox _cbDebounceTarget;
        private readonly CheckBox _chkIndividualIcons;
        private readonly CheckBox _chkAutoStart;
        private readonly Label _lblFooter;
        private bool _updatingControls;

        public DashboardForm(PeriGuardContext ctx)
        {
            _ctx = ctx;
            Text = "PeriGuard — 无线外设电量 & 鼠标增强控制面板";
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(560, 610);
            BackColor = Color.FromArgb(20, 23, 30);
            ForeColor = Color.FromArgb(235, 240, 248);
            Font = new Font("Microsoft YaHei UI", 9.5f);
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            var header = new Panel { Dock = DockStyle.Top, Height = 56, BackColor = Color.FromArgb(27, 31, 41), Padding = new Padding(16, 10, 16, 8) };
            var title = new Label { Text = "PeriGuard 外设管家", Font = new Font("Microsoft YaHei UI", 13f, FontStyle.Bold), ForeColor = Color.White, AutoSize = true, Location = new Point(16, 8) };
            var sub = new Label { Text = "零雷云 / 零 G HUB / 零奥创 · 原生 HID 实时电量 + 中键拖动 + 微动防抖", Font = new Font("Microsoft YaHei UI", 8.2f), ForeColor = Color.FromArgb(148, 163, 184), AutoSize = true, Location = new Point(16, 33) };
            var btnRefresh = MakeBtn("立即刷新", 88, 28);
            btnRefresh.Location = new Point(456, 14);
            btnRefresh.Click += (s, e) => _ctx.TriggerPollAsync();
            header.Controls.AddRange(new Control[] { title, sub, btnRefresh });

            _cardsPanel = new FlowLayoutPanel
            {
                Location = new Point(14, 66),
                Size = new Size(532, 282),
                AutoScroll = true,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                BackColor = Color.FromArgb(20, 23, 30)
            };

            // Settings card
            var settingsBox = new Panel
            {
                Location = new Point(14, 356),
                Size = new Size(532, 212),
                BackColor = Color.FromArgb(28, 32, 42),
                Padding = new Padding(14)
            };

            var secTitle = new Label { Text = "输入增强与托盘设置", Font = new Font("Microsoft YaHei UI", 10f, FontStyle.Bold), ForeColor = Color.FromArgb(120, 220, 160), Location = new Point(14, 10), AutoSize = true };

            var lblDrag = new Label { Text = "按住滚轮中键 = 左键拖动：", Location = new Point(14, 42), AutoSize = true, ForeColor = Color.FromArgb(220, 226, 236) };
            _cbDragTarget = new ComboBox { Location = new Point(210, 38), Width = 304, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(38, 44, 58), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            PopulateTargetCombo(_cbDragTarget);
            _cbDragTarget.SelectedIndexChanged += (s, e) =>
            {
                if (_updatingControls) return;
                _ctx.SetDragTarget(GetComboTarget(_cbDragTarget));
            };

            var lblDeb = new Label { Text = "左右键微动老化防抖 (防连击/断触)：", Location = new Point(14, 76), AutoSize = true, ForeColor = Color.FromArgb(220, 226, 236) };
            _cbDebounceTarget = new ComboBox { Location = new Point(242, 72), Width = 272, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = Color.FromArgb(38, 44, 58), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
            PopulateTargetCombo(_cbDebounceTarget);
            _cbDebounceTarget.SelectedIndexChanged += (s, e) =>
            {
                if (_updatingControls) return;
                _ctx.SetDebounceTarget(GetComboTarget(_cbDebounceTarget));
            };

            _chkIndividualIcons = new CheckBox
            {
                Text = "托盘独立大数字彩色图标（类似 Hard Disk Sentinel，每个设备单独一格）",
                Location = new Point(14, 110),
                AutoSize = true,
                ForeColor = Color.FromArgb(225, 232, 242)
            };
            _chkIndividualIcons.CheckedChanged += (s, e) =>
            {
                if (_updatingControls) return;
                _ctx.SetIndividualTrayIcons(_chkIndividualIcons.Checked);
            };

            _chkAutoStart = new CheckBox
            {
                Text = "开机自动启动 PeriGuard（静默驻留任务栏托盘）",
                Location = new Point(14, 138),
                AutoSize = true,
                ForeColor = Color.FromArgb(225, 232, 242)
            };
            _chkAutoStart.CheckedChanged += (s, e) =>
            {
                if (_updatingControls) return;
                _ctx.SetAutoStart(_chkAutoStart.Checked);
            };

            var btnPinHint = MakeBtn("固定托盘图标不折叠 (^)", 172, 28);
            btnPinHint.Location = new Point(14, 170);
            btnPinHint.Click += (s, e) =>
            {
                try { Process.Start(new ProcessStartInfo("ms-settings:taskbar") { UseShellExecute = true }); } catch { }
            };

            var btnHide = MakeBtn("最小化到托盘", 110, 28);
            btnHide.Location = new Point(296, 170);
            btnHide.Click += (s, e) => Hide();

            var btnExit = MakeBtn("彻底退出", 96, 28);
            btnExit.BackColor = Color.FromArgb(140, 46, 52);
            btnExit.Location = new Point(418, 170);
            btnExit.Click += (s, e) => _ctx.ExitCleanly();

            settingsBox.Controls.AddRange(new Control[] { secTitle, lblDrag, _cbDragTarget, lblDeb, _cbDebounceTarget, _chkIndividualIcons, _chkAutoStart, btnPinHint, btnHide, btnExit });

            _lblFooter = new Label
            {
                Text = "提示：短按滚轮中键仍保留原中键点击；按住 >170ms 或拖动 >5px 自动变左键拖动。",
                Location = new Point(16, 578),
                AutoSize = true,
                Font = new Font("Microsoft YaHei UI", 8.2f),
                ForeColor = Color.FromArgb(130, 145, 165)
            };

            Controls.AddRange(new Control[] { header, _cardsPanel, settingsBox, _lblFooter });

            HandleCreated += (s, e) => Native.EnableDarkTitleBar(Handle);
            FormClosing += (s, e) =>
            {
                if (e.CloseReason == CloseReason.UserClosing)
                {
                    e.Cancel = true;
                    Hide();
                }
            };
        }

        private static Button MakeBtn(string text, int w, int h)
        {
            return new Button
            {
                Text = text,
                Size = new Size(w, h),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(46, 55, 72),
                ForeColor = Color.White,
                Cursor = Cursors.Hand
            };
        }

        private static void PopulateTargetCombo(ComboBox cb)
        {
            cb.Items.Clear();
            cb.Items.Add("仅 Logitech 罗技鼠标 (VID_046D)");
            cb.Items.Add("仅 Razer 雷蛇鼠标 (VID_1532)");
            cb.Items.Add("仅 ASUS ROG 鼠标 (VID_0B05)");
            cb.Items.Add("全部鼠标生效");
            cb.Items.Add("关闭此功能");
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

        public void RefreshView(List<PeripheralDevice> devices)
        {
            _updatingControls = true;
            SelectComboTarget(_cbDragTarget, _ctx.DragTarget);
            SelectComboTarget(_cbDebounceTarget, _ctx.DebounceTarget);
            _chkIndividualIcons.Checked = _ctx.IndividualTrayIcons;
            _chkAutoStart.Checked = _ctx.IsAutoStartEnabled();
            _updatingControls = false;

            _cardsPanel.SuspendLayout();
            _cardsPanel.Controls.Clear();

            if (devices.Count == 0)
            {
                _cardsPanel.Controls.Add(new Label
                {
                    Text = "暂未检测到受支持的无线鼠标/键盘（点击右上角“立即刷新”或晃动唤醒设备）",
                    ForeColor = Color.FromArgb(160, 170, 185),
                    AutoSize = true,
                    Padding = new Padding(8, 24, 8, 8)
                });
            }
            else
            {
                foreach (var d in devices)
                {
                    var card = new Panel
                    {
                        Size = new Size(508, 84),
                        Margin = new Padding(0, 0, 0, 8),
                        BackColor = Color.FromArgb(30, 35, 46)
                    };

                    var accent = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = d.BrandColor };
                    card.Controls.Add(accent);

                    string kindTxt = d.Kind == DeviceKind.Keyboard ? "键盘" : (d.Kind == DeviceKind.Mouse ? "鼠标" : "外设");
                    var lblName = new Label
                    {
                        Text = string.Format("[{0} {1}]  {2}", d.Brand, kindTxt, d.Name),
                        Font = new Font("Microsoft YaHei UI", 9.8f, FontStyle.Bold),
                        ForeColor = Color.White,
                        Location = new Point(16, 8),
                        AutoSize = true
                    };

                    string pctText = d.Percent >= 0 ? (d.Percent + "%") : "--";
                    Color pctColor = d.Charging ? Color.FromArgb(255, 215, 70) : (d.Percent >= 0 && d.Percent <= 15 ? Color.FromArgb(255, 90, 90) : d.BrandColor);
                    var lblPct = new Label
                    {
                        Text = pctText + (d.Charging ? " ⚡" : (d.Online ? "" : " 休眠")),
                        Font = new Font("Segoe UI", 14f, FontStyle.Bold),
                        ForeColor = pctColor,
                        Location = new Point(406, 6),
                        Size = new Size(94, 28),
                        TextAlign = ContentAlignment.MiddleRight
                    };

                    // Progress bar background & fill
                    var barBg = new Panel { Location = new Point(16, 36), Size = new Size(478, 8), BackColor = Color.FromArgb(48, 54, 68) };
                    int fillW = d.Percent >= 0 ? (int)Math.Round(478.0 * d.Percent / 100.0) : 0;
                    var barFill = new Panel { Location = new Point(0, 0), Size = new Size(fillW, 8), BackColor = pctColor };
                    barBg.Controls.Add(barFill);

                    string voltInfo = d.VoltageMv > 0
                        ? string.Format("实时电压: {0} mV（历史峰值: {1} mV） | ", d.VoltageMv, Math.Max(d.VoltageMv, d.PeakVoltageMv))
                        : "";
                    var lblSub = new Label
                    {
                        Text = voltInfo + d.FactoryCapacityNote,
                        Font = new Font("Microsoft YaHei UI", 8.0f),
                        ForeColor = Color.FromArgb(148, 163, 184),
                        Location = new Point(16, 52),
                        Size = new Size(480, 26)
                    };

                    card.Controls.AddRange(new Control[] { lblName, lblPct, barBg, lblSub });
                    _cardsPanel.Controls.Add(card);
                }
            }

            _cardsPanel.ResumeLayout();
        }
    }

    internal sealed class PeriGuardContext : ApplicationContext
    {
        private const string RegKeyPath = @"Software\PeriGuard";
        private const string PeaksKeyPath = @"Software\PeriGuard\Peaks";
        private const string RunKeyPath = @"Software\Microsoft\Windows\CurrentVersion\Run";
        private const string AppName = "PeriGuard";

        public static readonly uint WM_SHOW_PERIGUARD = Native.RegisterWindowMessage("PeriGuard_ShowDashboard_Msg");

        private readonly RawInputWindow _rawWin;
        private readonly Control _uiInvoker;
        private readonly DashboardForm _dashboard;
        private readonly Dictionary<string, PeripheralDevice> _devices = new Dictionary<string, PeripheralDevice>();
        private readonly Dictionary<string, NotifyIcon> _perDeviceIcons = new Dictionary<string, NotifyIcon>();
        private NotifyIcon _mainTray;
        private readonly ContextMenuStrip _trayMenu;

        private readonly System.Windows.Forms.Timer _pollTimer;
        private readonly System.Windows.Forms.Timer _midHoldTimer;
        private readonly System.Windows.Forms.Timer _leftUpDebounceTimer;
        private readonly System.Windows.Forms.Timer _rightUpDebounceTimer;

        private readonly Dictionary<IntPtr, string> _rawDevCache = new Dictionary<IntPtr, string>();
        private volatile string _lastMouseDevName = "";

        private IntPtr _hookId = IntPtr.Zero;
        private Native.LowLevelMouseProc _hookProc;
        private int _pollingFlag = 0;

        public string DragTarget { get; private set; }
        public string DebounceTarget { get; private set; }
        public bool IndividualTrayIcons { get; private set; }

        // Middle-hold drag state
        private bool _midPending;
        private bool _midDragging;
        private Native.POINT _midDownPt;
        private const int MidHoldDelayMs = 170;
        private const int MidMoveThresholdPx = 5;

        // Microswitch debounce state
        private const int ClickBounceMs = 55;
        private const int HoldDropBounceMs = 42;
        private bool _leftPendingUp;
        private bool _rightPendingUp;
        private long _lastLeftRealUpTick;
        private long _lastRightRealUpTick;

        private sealed class RawInputWindow : NativeWindow
        {
            private readonly PeriGuardContext _owner;
            public RawInputWindow(PeriGuardContext owner)
            {
                _owner = owner;
                CreateHandle(new CreateParams { Caption = "PeriGuardRawInputSink" });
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
                else if (m.Msg == (int)WM_SHOW_PERIGUARD)
                {
                    _owner.ShowDashboard();
                }
                base.WndProc(ref m);
            }
        }

        private readonly Thread _wakeListenerThread;
        private readonly EventWaitHandle _wakeEvent;
        private volatile bool _exiting;

        public PeriGuardContext(bool startMinimized, EventWaitHandle wakeEvent)
        {
            _wakeEvent = wakeEvent;
            DragTarget = "VID_046D";
            DebounceTarget = "VID_046D";
            IndividualTrayIcons = true;
            LoadSettings();

            _uiInvoker = new Control();
            var h = _uiInvoker.Handle;
            _rawWin = new RawInputWindow(this);
            _trayMenu = BuildTrayMenu();
            _dashboard = new DashboardForm(this);

            _wakeListenerThread = new Thread(() =>
            {
                while (!_exiting)
                {
                    if (_wakeEvent.WaitOne(500) && !_exiting)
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

            _midHoldTimer = new System.Windows.Forms.Timer { Interval = MidHoldDelayMs };
            _midHoldTimer.Tick += (s, e) =>
            {
                _midHoldTimer.Stop();
                if (_midPending && !_midDragging) StartMiddleLeftDrag();
            };

            _leftUpDebounceTimer = new System.Windows.Forms.Timer { Interval = HoldDropBounceMs };
            _leftUpDebounceTimer.Tick += (s, e) =>
            {
                _leftUpDebounceTimer.Stop();
                if (_leftPendingUp)
                {
                    _leftPendingUp = false;
                    _lastLeftRealUpTick = Environment.TickCount;
                    Native.SendMouseFlag(Native.MOUSEEVENTF_LEFTUP);
                }
            };

            _rightUpDebounceTimer = new System.Windows.Forms.Timer { Interval = HoldDropBounceMs };
            _rightUpDebounceTimer.Tick += (s, e) =>
            {
                _rightUpDebounceTimer.Stop();
                if (_rightPendingUp)
                {
                    _rightPendingUp = false;
                    _lastRightRealUpTick = Environment.TickCount;
                    Native.SendMouseFlag(Native.MOUSEEVENTF_RIGHTUP);
                }
            };

            EnsureMainTrayIcon();
            InstallHook();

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
            m.Items.Add(new ToolStripMenuItem("退出 PeriGuard", null, (s, e) => ExitCleanly()));
            return m;
        }

        private void EnsureMainTrayIcon()
        {
            if (_mainTray != null) return;
            _mainTray = new NotifyIcon { Visible = true, Text = "PeriGuard 正在读取外设电量...", ContextMenuStrip = _trayMenu };
            _mainTray.MouseClick += (s, e) => { if (e.Button == MouseButtons.Left) ShowDashboard(); };
            SetTrayIconBitmap(_mainTray, RenderBadgeTile("--", Color.FromArgb(92, 230, 110), false, false));
        }

        public void ShowDashboard()
        {
            _dashboard.RefreshView(GetOrderedDevices());
            if (!_dashboard.Visible) _dashboard.Show();
            if (_dashboard.WindowState == FormWindowState.Minimized) _dashboard.WindowState = FormWindowState.Normal;
            _dashboard.Activate();
        }

        public void SetDragTarget(string target) { ReleaseAnyDrag(); DragTarget = target; SaveSettings(); }
        public void SetDebounceTarget(string target) { ReleaseAnyDrag(); DebounceTarget = target; SaveSettings(); }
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

        private void LoadAndSavePeaks()
        {
            try
            {
                using (var k = Registry.CurrentUser.CreateSubKey(PeaksKeyPath))
                {
                    if (k == null) return;
                    foreach (var d in _devices.Values)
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

        private void InstallHook()
        {
            _hookProc = HookCallback;
            using (var proc = Process.GetCurrentProcess())
            using (var mod = proc.MainModule)
            {
                _hookId = Native.SetWindowsHookEx(Native.WH_MOUSE_LL, _hookProc, Native.GetModuleHandle(mod.ModuleName), 0);
            }
        }

        private void StartMiddleLeftDrag()
        {
            _midPending = false;
            _midDragging = true;
            Native.SendMouseFlag(Native.MOUSEEVENTF_LEFTDOWN);
        }

        private void ReleaseAnyDrag()
        {
            _midHoldTimer.Stop();
            _midPending = false;
            if (_midDragging) { _midDragging = false; Native.SendMouseFlag(Native.MOUSEEVENTF_LEFTUP); }
            if (_leftPendingUp) { _leftUpDebounceTimer.Stop(); _leftPendingUp = false; Native.SendMouseFlag(Native.MOUSEEVENTF_LEFTUP); }
            if (_rightPendingUp) { _rightUpDebounceTimer.Stop(); _rightPendingUp = false; Native.SendMouseFlag(Native.MOUSEEVENTF_RIGHTUP); }
        }

        private IntPtr HookCallback(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode >= 0)
            {
                var info = (Native.MSLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(Native.MSLLHOOKSTRUCT));
                if ((info.flags & (Native.LLMHF_INJECTED | Native.LLMHF_LOWER_IL_INJECTED)) != 0 || info.dwExtraInfo == Native.MAGIC_EXTRA)
                    return Native.CallNextHookEx(_hookId, nCode, wParam, lParam);

                int msg = wParam.ToInt32();

                // 1) Middle-hold => Left-drag
                if (DragTarget != "OFF")
                {
                    if (msg == Native.WM_MBUTTONDOWN && MatchesTarget(DragTarget))
                    {
                        _midPending = true;
                        _midDragging = false;
                        _midDownPt = info.pt;
                        _midHoldTimer.Stop();
                        _midHoldTimer.Start();
                        return (IntPtr)1;
                    }
                    else if (msg == Native.WM_MOUSEMOVE && _midPending && !_midDragging)
                    {
                        if (Math.Abs(info.pt.x - _midDownPt.x) >= MidMoveThresholdPx || Math.Abs(info.pt.y - _midDownPt.y) >= MidMoveThresholdPx)
                        {
                            _midHoldTimer.Stop();
                            StartMiddleLeftDrag();
                        }
                    }
                    else if (msg == Native.WM_MBUTTONUP)
                    {
                        if (_midDragging)
                        {
                            _midDragging = false;
                            _midPending = false;
                            _midHoldTimer.Stop();
                            Native.SendMouseFlag(Native.MOUSEEVENTF_LEFTUP);
                            return (IntPtr)1;
                        }
                        if (_midPending)
                        {
                            _midPending = false;
                            _midHoldTimer.Stop();
                            Native.SendMouseFlag(Native.MOUSEEVENTF_MIDDLEDOWN);
                            Native.SendMouseFlag(Native.MOUSEEVENTF_MIDDLEUP);
                            return (IntPtr)1;
                        }
                    }
                }

                // 2) Microswitch software debounce (Left & Right)
                if (DebounceTarget != "OFF" && MatchesTarget(DebounceTarget))
                {
                    long now = Environment.TickCount;
                    if (msg == Native.WM_LBUTTONDOWN)
                    {
                        if (_leftPendingUp) { _leftUpDebounceTimer.Stop(); _leftPendingUp = false; return (IntPtr)1; }
                        if (unchecked(now - _lastLeftRealUpTick) < ClickBounceMs) return (IntPtr)1;
                    }
                    else if (msg == Native.WM_LBUTTONUP)
                    {
                        _leftPendingUp = true; _leftUpDebounceTimer.Stop(); _leftUpDebounceTimer.Start(); return (IntPtr)1;
                    }
                    else if (msg == Native.WM_RBUTTONDOWN)
                    {
                        if (_rightPendingUp) { _rightUpDebounceTimer.Stop(); _rightPendingUp = false; return (IntPtr)1; }
                        if (unchecked(now - _lastRightRealUpTick) < ClickBounceMs) return (IntPtr)1;
                    }
                    else if (msg == Native.WM_RBUTTONUP)
                    {
                        _rightPendingUp = true; _rightUpDebounceTimer.Stop(); _rightUpDebounceTimer.Start(); return (IntPtr)1;
                    }
                }
            }
            return Native.CallNextHookEx(_hookId, nCode, wParam, lParam);
        }

        public void TriggerPollAsync()
        {
            if (Interlocked.Exchange(ref _pollingFlag, 1) == 1) return;
            Task.Run(() =>
            {
                try
                {
                    lock (_devices)
                    {
                        PeripheralScanner.PollAll(_devices);
                        LoadAndSavePeaks();
                    }
                }
                catch { }
                finally
                {
                    Interlocked.Exchange(ref _pollingFlag, 0);
                    try
                    {
                        if (_uiInvoker != null && _uiInvoker.IsHandleCreated && !_uiInvoker.IsDisposed)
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
                return _devices.Values.OrderBy(d => d.Brand).ThenBy(d => d.Kind).ThenBy(d => d.Key).ToList();
            }
        }

        private void UpdateUi()
        {
            var list = GetOrderedDevices();

            // Low battery balloon alerts (<= 15%)
            foreach (var d in list)
            {
                if (d.Online && !d.Charging && d.Percent >= 0 && d.Percent <= 15 && !d.LowBatteryNotified)
                {
                    d.LowBatteryNotified = true;
                    var anchor = _perDeviceIcons.ContainsKey(d.Key) ? _perDeviceIcons[d.Key] : _mainTray;
                    if (anchor != null) anchor.ShowBalloonTip(5000, d.Name + " 电量低", "剩余电量 " + d.Percent + "%，请及时充电。", ToolTipIcon.Warning);
                }
                else if (d.Percent > 25 || d.Charging) d.LowBatteryNotified = false;
            }

            if (IndividualTrayIcons && list.Count > 0)
            {
                if (_mainTray != null) _mainTray.Visible = false;
                var activeKeys = new HashSet<string>(list.Select(x => x.Key));
                foreach (var dead in _perDeviceIcons.Keys.Where(k => !activeKeys.Contains(k)).ToList())
                {
                    var ni = _perDeviceIcons[dead];
                    ni.Visible = false; ni.Dispose();
                    _perDeviceIcons.Remove(dead);
                }
                foreach (var d in list)
                {
                    NotifyIcon ni;
                    if (!_perDeviceIcons.TryGetValue(d.Key, out ni))
                    {
                        ni = new NotifyIcon { Visible = true, ContextMenuStrip = _trayMenu };
                        ni.MouseClick += (s, e) => { if (e.Button == MouseButtons.Left) ShowDashboard(); };
                        _perDeviceIcons[d.Key] = ni;
                    }
                    string txt = d.Percent >= 0 ? d.Percent.ToString() : "--";
                    SetTrayIconBitmap(ni, RenderBadgeTile(txt, d.BrandColor, d.Charging, d.Percent >= 0 && d.Percent <= 15 && !d.Charging, !d.Online));
                    string tip = string.Format("{0}: {1}%{2}{3}",
                        d.ShortTag + (d.Kind == DeviceKind.Keyboard ? "键盘" : "鼠标"),
                        d.Percent >= 0 ? d.Percent.ToString() : "--",
                        d.Charging ? " ⚡充电中" : (d.Online ? "" : " (休眠)"),
                        d.VoltageMv > 0 ? " " + d.VoltageMv + "mV" : "");
                    ni.Text = tip.Length > 63 ? tip.Substring(0, 63) : tip;
                    ni.Visible = true;
                }
            }
            else
            {
                foreach (var ni in _perDeviceIcons.Values) { ni.Visible = false; ni.Dispose(); }
                _perDeviceIcons.Clear();
                EnsureMainTrayIcon();
                _mainTray.Visible = true;
                string summary = list.Count == 0
                    ? "PeriGuard: 未检测到无线外设"
                    : string.Join("\n", list.Select(d => d.ShortTag + ": " + (d.Percent >= 0 ? d.Percent + "%" : "--") + (d.Charging ? "⚡" : "")));
                _mainTray.Text = summary.Length > 63 ? summary.Substring(0, 63) : summary;
                SetTrayIconBitmap(_mainTray, RenderCompactMultiIcon(list));
            }

            if (_dashboard.Visible) _dashboard.RefreshView(list);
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

        // Crisp Hard-Disk-Sentinel-style high-contrast solid tile with bold digits
        private static Bitmap RenderBadgeTile(string txt, Color brandColor, bool charging, bool low, bool sleeping = false)
        {
            var bmp = new Bitmap(32, 32);
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;

                Color bg = brandColor;
                if (low) bg = Color.FromArgb(255, 82, 82);
                else if (charging) bg = Color.FromArgb(255, 224, 102);
                else if (sleeping) bg = Color.FromArgb(145, 152, 165);

                g.Clear(bg);
                // Top 4px brand strip if charging/low/sleeping so you still know which device it is!
                if (charging || low || sleeping)
                {
                    using (var strip = new SolidBrush(brandColor))
                        g.FillRectangle(strip, 0, 0, 32, 5);
                }

                float fontSize = txt.Length >= 3 ? 16.5f : 21f;
                using (var font = new Font("Segoe UI", fontSize, FontStyle.Bold, GraphicsUnit.Pixel))
                using (var fg = new SolidBrush(low ? Color.White : Color.FromArgb(12, 15, 20)))
                {
                    var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
                    g.DrawString(txt, font, fg, new RectangleF(-1, charging || low || sleeping ? 3 : 0, 34, charging || low || sleeping ? 29 : 32), sf);
                }
            }
            return bmp;
        }

        private static Bitmap RenderCompactMultiIcon(List<PeripheralDevice> list)
        {
            var bmp = new Bitmap(32, 32);
            using (var g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.FromArgb(22, 26, 34));
                int n = Math.Min(3, Math.Max(1, list.Count));
                int rowH = 32 / n;
                for (int i = 0; i < Math.Min(3, list.Count); i++)
                {
                    var d = list[i];
                    int y = i * rowH;
                    using (var b = new SolidBrush(d.BrandColor))
                    {
                        int w = d.Percent >= 0 ? Math.Max(3, (int)Math.Round(28.0 * d.Percent / 100.0)) : 4;
                        g.FillRectangle(b, 2, y + 2, w, Math.Max(4, rowH - 4));
                    }
                }
            }
            return bmp;
        }

        public void ExitCleanly()
        {
            _exiting = true;
            try { _wakeEvent.Set(); } catch { }
            ReleaseAnyDrag();
            _pollTimer.Stop();
            if (_hookId != IntPtr.Zero) { Native.UnhookWindowsHookEx(_hookId); _hookId = IntPtr.Zero; }
            _rawWin.DestroyHandle();
            _uiInvoker.Dispose();
            foreach (var ni in _perDeviceIcons.Values) { ni.Visible = false; ni.Dispose(); }
            _perDeviceIcons.Clear();
            if (_mainTray != null) { _mainTray.Visible = false; _mainTray.Dispose(); }
            if (!_dashboard.IsDisposed) _dashboard.Dispose();
            ExitThread();
        }
    }

    internal static class Program
    {
        private static Mutex _singleInstance;

        [STAThread]
        private static void Main(string[] args)
        {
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

            try
            {
                bool createdNew;
                _singleInstance = new Mutex(true, "Local\\PeriGuard_SingleInstance_Mutex", out createdNew);
                var wakeEvent = new EventWaitHandle(false, EventResetMode.AutoReset, "Local\\PeriGuard_WakeEvent");
                if (!createdNew)
                {
                    // Reliably wake existing running instance's Dashboard window
                    wakeEvent.Set();
                    Native.PostMessage(Native.HWND_BROADCAST, PeriGuardContext.WM_SHOW_PERIGUARD, IntPtr.Zero, IntPtr.Zero);
                    return;
                }

                try { Native.SetProcessDpiAwarenessContext(new IntPtr(-4)); } catch { }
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

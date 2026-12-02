using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Launcher.Native;

namespace Launcher.Core
{
    /// <summary>
    /// Sends a remote key as if the remote had sent it. Tizen's key router names a key from the evdev code in
    /// /usr/share/X11/xkb/tizen_key_layout.txt; the WM's own Test.EventKey (the old fallback on firmware without
    /// input_keyevent) never reaches e-keyrouter-tv, so a named key sent that way did nothing — the same reason the
    /// Home pill needed a real input device. The throw-away uinput device below is named "Vetro Key" on purpose:
    /// Vetro's readers and the tuner only take "smart control", "rc device" and "mcirb", so the press reaches the
    /// router and the focused window alone, without coming back to Vetro as a second press. The teletext key is the
    /// exception: tv-viewer shows Samsung's teletext sidebar only when the press comes from a "Smart Control 20xx"
    /// device, so the caller may name the device <see cref="SmartControlName"/>. Vetro's readers leave that press out
    /// by its physical path ("vetro-key"), not by its name.
    /// </summary>
    internal static class UinputKey
    {
        /// <summary>The name tv-viewer looks for before showing its teletext sidebar (the Smart Control of this TV family).</summary>
        public const string SmartControlName = "Smart Control 2016";
        private const string LayoutPath = "/usr/share/X11/xkb/tizen_key_layout.txt";
        private const ushort EventSync = 0;
        private const ushort EventKey = 1;
        private const uint UiSetEventBit = 0x40045564;    // _IOW('U', 100, int)
        private const uint UiSetKeyBit = 0x40045565;      // _IOW('U', 101, int)
        private const uint UiSetPhysical32 = 0x4004556c;  // _IOW('U', 108, char *)
        private const uint UiSetPhysical64 = 0x4008556c;
        private const uint UiDeviceCreate = 0x00005501;   // _IO('U', 1)
        private const uint UiDeviceDestroy = 0x00005502;  // _IO('U', 2)
        private const int DefinitionSize = 1116;          // struct uinput_user_dev, same on 32 and 64 bit
        private const string DeviceName = "Vetro Key";
        private const string DevicePhys = "vetro-key";

        private static readonly object Gate = new object();
        private static Dictionary<string, int> _codes;

        /// <summary>Presses a key by its Tizen name (XF86TTXMIX, XF86Red, XF86Info...). False when the TV has no
        /// such key in its layout or /dev/uinput refuses: the caller then falls back to the old command.</summary>
        public static bool Press(string name) { return Press(name, null); }

        /// <summary>Presses a key as a device with the given name (null/empty keeps "Vetro Key").</summary>
        public static bool Press(string name, string deviceName)
        {
            int code;
            if (string.IsNullOrEmpty(name) || !Codes().TryGetValue(name, out code) || code <= 0 || code > 767) return false;
            return Press((ushort)code, deviceName);
        }

        /// <summary>The evdev code for a Tizen key name, or -1.</summary>
        public static int Code(string name)
        {
            int code;
            return name != null && Codes().TryGetValue(name, out code) ? code : -1;
        }

        public static bool Press(ushort code) { return Press(code, null); }

        private static bool Press(ushort code, string deviceName)
        {
            int fd = Libc.open("/dev/uinput", Libc.O_WRONLY | Libc.O_NONBLOCK);
            if (fd < 0) return false;
            bool created = false;
            try
            {
                if (Libc.ioctl(fd, UiSetEventBit, EventSync) != 0) return false;
                if (Libc.ioctl(fd, UiSetEventBit, EventKey) != 0) return false;
                if (Libc.ioctl(fd, UiSetKeyBit, code) != 0) return false;
                uint physical = IntPtr.Size == 8 ? UiSetPhysical64 : UiSetPhysical32;
                if (Libc.ioctlString(fd, physical, DevicePhys) != 0) return false;

                byte[] definition = new byte[DefinitionSize];
                byte[] name = Encoding.ASCII.GetBytes(string.IsNullOrEmpty(deviceName) ? DeviceName : deviceName);
                Array.Copy(name, definition, Math.Min(name.Length, 79));
                // Bus 5 (Bluetooth), vendor and product as the paired Smart Control 2016 for the teletext identity; a plain USB
                // keyboard for every other key, which is what the rest of the pad was verified with.
                Put16(definition, 80, deviceName == SmartControlName ? 5 : 3);
                Put16(definition, 82, 0x04e8);    // vendor: Samsung
                Put16(definition, 84, 0x2075);    // product: Smart Control 2016
                Put16(definition, 86, 1);
                if (Write(fd, definition) != definition.Length) return false;

                if (Libc.ioctlNone(fd, UiDeviceCreate) != 0) return false;
                created = true;
                Libc.usleep(150000);   // the WM has to add the node before the events, or it drops them

                byte[] down = Event(EventKey, code, 1);
                byte[] syncDown = Event(EventSync, 0, 0);
                byte[] up = Event(EventKey, code, 0);
                byte[] syncUp = Event(EventSync, 0, 0);
                if (Write(fd, down) != down.Length || Write(fd, syncDown) != syncDown.Length) return false;
                Libc.usleep(60000);
                if (Write(fd, up) != up.Length || Write(fd, syncUp) != syncUp.Length) return false;
                Libc.usleep(60000);
                return true;
            }
            finally
            {
                if (created) Libc.ioctlNone(fd, UiDeviceDestroy);
                Libc.close(fd);
            }
        }

        /// <summary>The TV's own name → evdev code table, read once. A missing file leaves the old command in charge.</summary>
        private static Dictionary<string, int> Codes()
        {
            lock (Gate)
            {
                if (_codes != null) return _codes;
                var codes = new Dictionary<string, int>(StringComparer.Ordinal);
                try
                {
                    foreach (string line in File.ReadAllLines(LayoutPath))
                    {
                        string[] parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                        int code;
                        if (parts.Length < 2 || parts[0].StartsWith("#", StringComparison.Ordinal)) continue;
                        if (!int.TryParse(parts[1], out code) || code <= 0 || code > 767) continue;
                        if (!codes.ContainsKey(parts[0])) codes[parts[0]] = code;
                    }
                }
                catch (Exception) { }
                _codes = codes;
                return _codes;
            }
        }

        private static int Write(int fd, byte[] buffer)
        {
            return (int)Libc.write(fd, buffer, (UIntPtr)buffer.Length);
        }

        private static byte[] Event(ushort type, ushort code, int value)
        {
            int size = IntPtr.Size == 8 ? 24 : 16;   // struct input_event: timeval + type + code + value
            int at = size - 8;
            byte[] buffer = new byte[size];
            Put16(buffer, at, type);
            Put16(buffer, at + 2, code);
            Put32(buffer, at + 4, value);
            return buffer;
        }

        private static void Put16(byte[] buffer, int offset, int value)
        {
            buffer[offset] = (byte)value;
            buffer[offset + 1] = (byte)(value >> 8);
        }

        private static void Put32(byte[] buffer, int offset, int value)
        {
            buffer[offset] = (byte)value;
            buffer[offset + 1] = (byte)(value >> 8);
            buffer[offset + 2] = (byte)(value >> 16);
            buffer[offset + 3] = (byte)(value >> 24);
        }
    }
}

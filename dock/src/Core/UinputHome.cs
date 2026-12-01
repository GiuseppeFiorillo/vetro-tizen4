using System;
using System.Text;
using Launcher.Native;

namespace Launcher.Core
{
    /// <summary>
    /// Sends one key as if a real remote had sent it. Samsung's Home is an app-context rule of the TV's window
    /// manager: e-keyrouter-tv reads the key from an input device and hands it to tvctx-manager, which then
    /// launches csfs with entry_point smarthub_key. The WM's own Test.EventKey never reaches that path (it only
    /// moves keys between windows), which is why the Home pill used to log "released key to Samsung" and nothing
    /// opened. The throw-away uinput device below is named "Vetro Home" on purpose: Vetro's readers and the tuner
    /// only take "smart control", "rc device" and "mcirb", so the press reaches the router alone. Verified on the
    /// QE49Q6FNA (Kant-M2, Tizen 4) on 2026-11-23: with the device the router logs the press and csfs comes up
    /// visible, with Test.EventKey the router logs nothing.
    /// </summary>
    internal static class UinputHome
    {
        private const ushort EventSync = 0;
        private const ushort EventKey = 1;
        private const ushort KeyHome = 63;                // the remote's Home, the same code --home-code passes
        private const uint UiSetEventBit = 0x40045564;    // _IOW('U', 100, int)
        private const uint UiSetKeyBit = 0x40045565;      // _IOW('U', 101, int)
        private const uint UiSetPhysical32 = 0x4004556c;  // _IOW('U', 108, char *)
        private const uint UiSetPhysical64 = 0x4008556c;
        private const uint UiDeviceCreate = 0x00005501;   // _IO('U', 1)
        private const uint UiDeviceDestroy = 0x00005502;  // _IO('U', 2)
        private const int DefinitionSize = 1116;          // struct uinput_user_dev, same on 32 and 64 bit
        private const string DeviceName = "Vetro Home";
        private const string DevicePhys = "vetro-home-key";

        /// <summary>Presses Home twice. The device lives for the presses only, so nothing on the TV keeps seeing it.</summary>
        public static bool Press(Action beforePress)
        {
            int fd = Libc.open("/dev/uinput", Libc.O_WRONLY | Libc.O_NONBLOCK);
            if (fd < 0) return false;
            bool created = false;
            try
            {
                if (Libc.ioctl(fd, UiSetEventBit, EventSync) != 0) return false;
                if (Libc.ioctl(fd, UiSetEventBit, EventKey) != 0) return false;
                if (Libc.ioctl(fd, UiSetKeyBit, KeyHome) != 0) return false;
                uint physical = IntPtr.Size == 8 ? UiSetPhysical64 : UiSetPhysical32;
                if (Libc.ioctlString(fd, physical, DevicePhys) != 0) return false;

                byte[] definition = new byte[DefinitionSize];
                byte[] name = Encoding.ASCII.GetBytes(DeviceName);
                Array.Copy(name, definition, Math.Min(name.Length, 79));
                Put16(definition, 80, 5);         // bus: Bluetooth, as the Smart Control remote
                Put16(definition, 82, 0x04e8);    // vendor: Samsung
                Put16(definition, 84, 0x2075);    // product: Smart Control 2016
                Put16(definition, 86, 1);
                if (Write(fd, definition) != definition.Length) return false;

                if (Libc.ioctlNone(fd, UiDeviceCreate) != 0) return false;
                created = true;
                Libc.usleep(150000);   // the WM has to add the node before the events, or it drops them

                // Two presses, and the second one a full second later. A cold csfs takes the first press to start
                // and only shows its window with the second (measured on the QE49Q6FNA: 600 ms apart it stayed
                // STATUS_LAUNCHING, 1 s apart it came up STATUS_VISIBLE); a csfs already running is raised by the
                // first, and the second leaves it up. The gap has to be longer than the router's own repeat window.
                byte[] down = Event(EventKey, KeyHome, 1);
                byte[] syncDown = Event(EventSync, 0, 0);
                byte[] up = Event(EventKey, KeyHome, 0);
                byte[] syncUp = Event(EventSync, 0, 0);
                if (beforePress != null) beforePress();
                if (!SendPress(fd, down, syncDown, up, syncUp)) return false;
                Libc.usleep(1300000);
                if (beforePress != null) beforePress();
                if (!SendPress(fd, down, syncDown, up, syncUp)) return false;
                Libc.usleep(60000);
                return true;
            }
            finally
            {
                if (created) Libc.ioctlNone(fd, UiDeviceDestroy);
                Libc.close(fd);
            }
        }

        private static bool SendPress(int fd, byte[] down, byte[] syncDown, byte[] up, byte[] syncUp)
        {
            if (Write(fd, down) != down.Length || Write(fd, syncDown) != syncDown.Length) return false;
            Libc.usleep(60000);
            if (Write(fd, up) != up.Length || Write(fd, syncUp) != syncUp.Length) return false;
            Libc.usleep(60000);
            return true;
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

using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using Launcher.Core;

namespace Launcher.Native
{
    // Kant-M2: use only the dedicated CEC UART already configured by Samsung.
    // Never read it, change its settings or write to a generic serial console.
    internal static class ReceiverVolume
    {
        private const string Port = "/dev/ttyS2";
        private const int NoControllingTerminal = 0x100;
        private static string service, descriptor;
        private static readonly byte[] Release = { 0xff, 0xfe, 2, 5, 0x45, 0x42 };
        internal enum Result { Unavailable, Sent, Incomplete }

        [DllImport("libc.so.6", EntryPoint="readlink")]
        private static extern IntPtr ReadLink(string path, byte[] buffer, UIntPtr size);

        private static string Link(string path)
        {
            var bytes = new byte[256];
            int n = (int)ReadLink(path, bytes, (UIntPtr)bytes.Length);
            return n > 0 && n < bytes.Length ? Encoding.UTF8.GetString(bytes, 0, n) : "";
        }

        private static bool Ready()
        {
            if (descriptor != null && Link(service) == "/usr/bin/hdmicec-service" && Link(descriptor) == Port) return true;
            descriptor = null;
            if (!File.ReadAllText("/etc/tizen-release").StartsWith("Tizen4/TV 4.0", StringComparison.Ordinal) ||
                File.ReadAllText("/sys/class/tty/ttyS2/dev").Trim() != "204:66" ||
                !Link("/sys/class/tty/ttyS2/device/driver").EndsWith("/sdp-uart2", StringComparison.Ordinal)) return false;
            foreach (string dir in Directory.GetDirectories("/proc"))
            {
                if (!int.TryParse(Path.GetFileName(dir), out int pid) || pid <= 1) continue;
                if (Link(dir + "/exe") != "/usr/bin/hdmicec-service") continue;
                foreach (string fd in Directory.GetFileSystemEntries(dir + "/fd"))
                {
                    if (Link(fd) != Port) continue;
                    service = dir + "/exe"; descriptor = fd;
                    return true;
                }
            }
            return false;
        }

        internal static byte[] Press(Command key)
        {
            int code = key == Command.VolUp ? 0x41 : key == Command.VolDown ? 0x42 : key == Command.VolMute ? 0x43 : -1;
            if (code < 0) return null;
            // FF FE, length, TV -> audio system, User Control Pressed, UI command, XOR.
            return new byte[] { 0xff, 0xfe, 3, 5, 0x44, (byte)code, (byte)(3 ^ 5 ^ 0x44 ^ code) };
        }

        internal static Result Send(Command key, Func<byte[], int> write, Action hold)
        {
            byte[] press = Press(key);
            if (press == null) return Result.Unavailable;
            int n = write(press);
            if (n <= 0) return Result.Unavailable;
            // After any bytes went out, never repeat the press through Samsung's router.
            int released = -1;
            try { hold(); }
            finally { released = write(Release); }
            return n == press.Length && released == Release.Length ? Result.Sent : Result.Incomplete;
        }

        internal static Result TryPress(Command key)
        {
            int fd = -1;
            try
            {
                if (!Ready()) return Result.Unavailable;
                fd = Libc.open(Port, Libc.O_WRONLY | Libc.O_NONBLOCK | NoControllingTerminal);
                if (fd < 0) return Result.Unavailable;
                return Send(key, b => (int)Libc.write(fd, b, (UIntPtr)b.Length), () => Libc.usleep(60000));
            }
            catch (Exception) { return fd < 0 ? Result.Unavailable : Result.Incomplete; }
            finally { if (fd >= 0) Libc.close(fd); }
        }
    }
}
using System;
using System.Text;
using Launcher.Core;

namespace Launcher.Native
{
    // On the owner's Kant-M2, physical Bluetooth volume works but WM Test.EventKey
    // answers success without changing it. Re-enter the physical keyrouter path.
    // As with UinputHome, use a separately named device, never the grabbed remote
    // or its forwarding node. Only the three volume keys are advertised.
    internal interface IVolumeInputIo
    {
        int Open();
        int Ioctl(int fd, uint request, int value);
        int Physical(int fd, uint request, string value);
        int Device(int fd, uint request);
        int Write(int fd, byte[] bytes);
        void Sleep(uint microseconds);
        void Close(int fd);
    }

    internal sealed class VolumeInputIo : IVolumeInputIo
    {
        public int Open() { return Libc.open("/dev/uinput", Libc.O_WRONLY | Libc.O_NONBLOCK); }
        public int Ioctl(int fd, uint request, int value) { return Libc.ioctl(fd, request, value); }
        public int Physical(int fd, uint request, string value) { return Libc.ioctlString(fd, request, value); }
        public int Device(int fd, uint request) { return Libc.ioctlNone(fd, request); }
        public int Write(int fd, byte[] bytes) { return (int)Libc.write(fd, bytes, (UIntPtr)bytes.Length); }
        public void Sleep(uint microseconds) { Libc.usleep(microseconds); }
        public void Close(int fd) { Libc.close(fd); }
    }

    internal sealed class UinputVolume : IDisposable
    {
        private const uint SetEvent = 0x40045564, SetKey = 0x40045565;
        private const uint Create = 0x5501, Destroy = 0x5502;
        private readonly IVolumeInputIo _io;
        private readonly int _pointerSize;
        private int _fd = -1;
        private bool _created;
        private string _stage;
        public string LastError { get; private set; }

        public UinputVolume() : this(new VolumeInputIo(), IntPtr.Size) { }
        internal UinputVolume(IVolumeInputIo io, int pointerSize)
        {
            if (pointerSize != 4 && pointerSize != 8) throw new ArgumentException("Invalid pointer size");
            _io = io; _pointerSize = pointerSize;
        }

        internal static int Code(Command command)
        {
            // Samsung remote codes, confirmed in the owner's input report; not
            // Linux keyboard KEY_VOLUMEUP/DOWN (115/114).
            return command == Command.VolUp ? 68 : command == Command.VolDown ? 67 : command == Command.VolMute ? 66 : -1;
        }

        public bool TryPress(Command command)
        {
            int code = Code(command);
            if (code < 0) return false;
            try
            {
                EnsureDevice();
                _stage = "press";
                WriteEvent(1, code, 1); WriteEvent(0, 0, 0);
                _io.Sleep(60000);
                _stage = "release";
                WriteEvent(1, code, 0); WriteEvent(0, 0, 0);
                LastError = null;
                return true; // events written, not a claim that Bluetooth acknowledged them
            }
            catch (Exception)
            {
                LastError = _stage + " failed";
                Dispose(); // closing the device also releases a partially sent press
                return false;
            }
        }

        private void EnsureDevice()
        {
            if (_created) return;
            _stage = "open";
            _fd = _io.Open();
            if (_fd < 0) throw new InvalidOperationException();
            _stage = "capabilities";
            Check(_io.Ioctl(_fd, SetEvent, 0)); Check(_io.Ioctl(_fd, SetEvent, 1));
            foreach (int code in new[] { 66, 67, 68 }) Check(_io.Ioctl(_fd, SetKey, code));
            _stage = "physical";
            Check(_io.Physical(_fd, _pointerSize == 8 ? 0x4008556cu : 0x4004556cu, "vetro-volume-key"));
            byte[] definition = new byte[1116];
            byte[] name = Encoding.ASCII.GetBytes("Vetro Volume");
            Array.Copy(name, definition, name.Length);
            // Same Samsung Smart Control identity as the working Kant-M2 Home emitter.
            Put16(definition, 80, 5); Put16(definition, 82, 0x04e8);
            Put16(definition, 84, 0x2075); Put16(definition, 86, 1);
            _stage = "definition"; Write(definition);
            _stage = "create"; Check(_io.Device(_fd, Create)); _created = true;
            _stage = "settle";
            _io.Sleep(150000); // allow the router to discover the device before its first key
        }

        private static void Check(int rc) { if (rc != 0) throw new InvalidOperationException(); }
        private void Write(byte[] bytes) { if (_io.Write(_fd, bytes) != bytes.Length) throw new InvalidOperationException(); }
        private void WriteEvent(int type, int code, int value)
        {
            byte[] bytes = new byte[_pointerSize == 8 ? 24 : 16];
            int at = bytes.Length - 8;
            Put16(bytes, at, type); Put16(bytes, at + 2, code);
            for (int i = 0; i < 4; i++) bytes[at + 4 + i] = (byte)(value >> (i * 8));
            Write(bytes);
        }
        private static void Put16(byte[] b, int at, int value) { b[at] = (byte)value; b[at + 1] = (byte)(value >> 8); }

        public void Dispose()
        {
            int fd = _fd; bool created = _created;
            _fd = -1; _created = false;
            if (fd < 0) return;
            try { if (created) _io.Device(fd, Destroy); }
            catch (Exception) { }
            finally { try { _io.Close(fd); } catch (Exception) { } }
        }
    }
}

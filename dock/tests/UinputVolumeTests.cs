using System;
using System.Collections.Generic;
using System.Text;
using Launcher.Core;
using Launcher.Native;

namespace Launcher.Tests
{
    internal static class UinputVolumeTests
    {
        private sealed class Io : IVolumeInputIo
        {
            public int Opens, Closes, Creates, Destroys, Writes, FailWrite, FailIoctl;
            public bool DenyOpen;
            public uint PhysicalRequest;
            public readonly List<byte[]> Bytes = new List<byte[]>();
            public readonly List<int> Keys = new List<int>();
            public readonly List<uint> Sleeps = new List<uint>();
            public int Open() { Opens++; return DenyOpen ? -1 : 42; }
            public int Ioctl(int fd, uint request, int value)
            {
                if (request == 0x40045565) Keys.Add(value);
                return FailIoctl != 0 ? -1 : 0;
            }
            public int Physical(int fd, uint request, string value) { PhysicalRequest = request; return 0; }
            public int Device(int fd, uint request)
            {
                if (request == 0x5501) Creates++; else if (request == 0x5502) Destroys++;
                return 0;
            }
            public int Write(int fd, byte[] bytes)
            {
                Writes++; Bytes.Add((byte[])bytes.Clone());
                return Writes == FailWrite ? bytes.Length - 1 : bytes.Length;
            }
            public void Sleep(uint n) { Sleeps.Add(n); }
            public void Close(int fd) { Closes++; }
        }
        private static void Record(byte[] b, int size, int type, int code, int value)
        {
            T.Eq(b.Length, size, "native input_event width");
            int at = size - 8;
            T.Eq(BitConverter.ToUInt16(b, at), (ushort)type, "event type");
            T.Eq(BitConverter.ToUInt16(b, at + 2), (ushort)code, "Samsung key code");
            T.Eq(BitConverter.ToInt32(b, at + 4), value, "event value");
        }
        public static void Run()
        {
            T.Run("Receiver estimates follow each key and settle without overshoot", () =>
            {
                T.Eq(VolumeModel.EstimateReceiver(54, Command.VolUp), 59, "up step");
                T.Eq(VolumeModel.EstimateReceiver(54, Command.VolDown), 49, "down step");
                T.Eq(VolumeModel.EstimateReceiver(54, Command.VolMute), 54, "mute keeps level");
                T.Eq(VolumeModel.EstimateReceiver(2, Command.VolDown), 0, "minimum");
                T.Eq(VolumeModel.EstimateReceiver(99, Command.VolUp), 100, "maximum");
                foreach (int target in new[] { 10, 90 })
                {
                    int prior = 50;
                    for (int i = 0; i <= 12; i++)
                    {
                        int next = VolumeModel.EaseReceiver(50, target, i / 10.0);
                        T.True(target < 50 ? next >= target && next <= prior : next <= target && next >= prior, "monotonic correction");
                        prior = next;
                    }
                    T.Eq(prior, target, "final level");
                }
            });
            T.Run("Receiver status: validate reported levels, keep mute separate", () =>
            {
                int level;
                bool muted;
                T.True(VolumeModel.TryReceiverStatus("74 1", out level, out muted) && level == 74 && muted, "muted at 74");
                T.True(VolumeModel.TryReceiverStatus("74 0\n", out level, out muted) && level == 74 && !muted, "unmuted at 74");
                T.True(VolumeModel.TryReceiverStatus("0 0", out level, out muted) && level == 0 && !muted, "reported silence");
                T.True(VolumeModel.TryReceiverStatus("100 0", out level, out muted) && level == 100, "full scale");
                T.True(VolumeModel.TryReceiverStatus("? 1", out level, out muted) && level == -1 && muted, "unknown level but known mute");
                foreach (string input in new[] {null,"","-9 0","101 0","127 1","50 2","50","50 0 1","{}"})
                    T.True(!VolumeModel.TryReceiverStatus(input, out level, out muted), "no fake receiver level");
            });
            T.Run("Receiver pill follows the active HDMI port, not the sound route alone", () =>
            {
                const string home = "{\"source_type\":\"tv-service\",\"uuid\":\"SOURCE_TYPE_HDMI4\"}";
                T.True(VolumeModel.IsReceiverInput(-1, home, 4), "Kant unknown numeric source and HDMI4 in Home");
                T.True(VolumeModel.IsReceiverInput(16, null, 4), "HDMI4 receiver");
                T.True(VolumeModel.IsReceiverInput(14, null, 2), "receiver moved to HDMI2");
                T.True(!VolumeModel.IsReceiverInput(15, home, 4), "known HDMI3 overrides stale Home");
                T.True(!VolumeModel.IsReceiverInput(0, home, 4), "TV input");
                T.True(!VolumeModel.IsReceiverInput(-1, null, 0), "unknown input and receiver");
                T.True(!VolumeModel.IsReceiverInput(-1, home.Replace("HDMI4", "HDMI40"), 4), "malformed port");
                bool muted = VolumeModel.AfterReceiverKey(false, Command.VolMute);
                T.True(muted && !VolumeModel.AfterReceiverKey(muted, Command.VolMute), "mute then unmute");
                T.True(!VolumeModel.AfterReceiverKey(muted, Command.VolUp), "volume step clears mute hint");
            });
            T.Run("Kant-M2 CEC: only receiver keys, release exactly once, no duplicate mute", () =>
            {
                T.Eq(BitConverter.ToString(ReceiverVolume.Press(Command.VolUp)), "FF-FE-03-05-44-41-03", "up");
                T.Eq(BitConverter.ToString(ReceiverVolume.Press(Command.VolDown)), "FF-FE-03-05-44-42-00", "down");
                T.True(ReceiverVolume.Press(Command.Pad) == null, "no other commands");
                var writes = new List<string>();
                var result = ReceiverVolume.Send(Command.VolMute, bytes => {
                    writes.Add(BitConverter.ToString(bytes));return writes.Count == 1 ? bytes.Length : -1;
                }, () => {});
                T.Eq(string.Join(" ", writes), "FF-FE-03-05-44-43-01 FF-FE-02-05-45-42", "mute then release");
                T.True(result == ReceiverVolume.Result.Incomplete, "no fallback after mute press");
                T.True(ReceiverVolume.Send(Command.VolUp, b => -1, () => {}) == ReceiverVolume.Result.Unavailable, "fallback before press");
            });
            T.Run("Kant-M2 external outputs: raw volume events, reuse, release and failure cleanup", () =>
            {
                for (int output = -1; output <= 20; output++)
                {
                    T.Eq(OutputPickerModel.UseRawVolume(output, false), !OutputPickerModel.VetroSetsLevel(output), "legacy external routes");
                    T.True(!OutputPickerModel.UseRawVolume(output, true), "modern tool route unchanged");
                }
                foreach (int receiver in new[] { 2, 8, 12, 17 })
                    T.True(OutputPickerModel.UseRawVolume(receiver, false), "ARC uses relative keys");
                T.Eq(InputDevices.RemoteNodes("N: Name=\"Vetro Volume\"\nH: Handlers=event99\n\n").Count, 0, "launcher does not read its injected volume keys again");
                foreach (int width in new[] { 4, 8 })
                {
                    var io = new Io(); var device = new UinputVolume(io, width);
                    T.True(!device.TryPress(Command.Pad), "not a general key injector");
                    T.Eq(io.Opens, 0, "invalid command never creates a device");
                    T.True(device.TryPress(Command.VolUp), "Vol+ emitted");
                    T.Eq(io.Opens, 1, "one descriptor");
                    T.Eq(io.Creates, 1, "one device");
                    T.Eq(string.Join(",", io.Keys), "66,67,68", "only volume keys advertised, never Home");
                    T.Eq(io.PhysicalRequest, width == 8 ? 0x4008556cu : 0x4004556cu, "architecture-specific physical ioctl");
                    T.Eq(io.Bytes[0].Length, 1116, "uinput definition ABI");
                    T.True(Encoding.ASCII.GetString(io.Bytes[0], 0, 80).StartsWith("Vetro Volume\0"), "not a remote the input helper reads again");
                    T.Eq(io.Sleeps[0], 150000u, "router discovers device before first press");
                    int size = width == 8 ? 24 : 16;
                    Record(io.Bytes[1], size, 1, 68, 1); Record(io.Bytes[2], size, 0, 0, 0);
                    Record(io.Bytes[3], size, 1, 68, 0); Record(io.Bytes[4], size, 0, 0, 0);
                    T.True(device.TryPress(Command.VolDown), "Vol- emitted on same device");
                    T.True(device.TryPress(Command.VolMute), "one Mute press");
                    Record(io.Bytes[5], size, 1, 67, 1); Record(io.Bytes[7], size, 1, 67, 0);
                    Record(io.Bytes[9], size, 1, 66, 1); Record(io.Bytes[11], size, 1, 66, 0);
                    T.Eq(io.Opens, 1, "held volume never recreates device");
                    device.Dispose(); device.Dispose();
                    T.Eq(io.Destroys, 1, "device destroyed once"); T.Eq(io.Closes, 1, "descriptor closed once");
                }
                for (int fail = 1; fail <= 5; fail++)
                {
                    var io = new Io { FailWrite = fail }; var device = new UinputVolume(io, 4);
                    T.True(!device.TryPress(Command.VolMute), "short write is not success");
                    T.Eq(io.Closes, 1, "short write closes descriptor and releases any key");
                    T.Eq(io.Destroys, fail == 1 ? 0 : 1, "created device removed on error");
                    T.True(device.LastError != null, "stage reported");
                    io.FailWrite = 0;
                    T.True(device.TryPress(Command.VolUp), "next key can retry"); device.Dispose();
                }
                var denied = new Io { DenyOpen = true };
                using (var d = new UinputVolume(denied, 4))
                {
                    T.True(!d.TryPress(Command.VolUp), "missing uinput fails closed");
                    T.Eq(d.LastError, "open failed", "open failure reported");
                    T.Eq(denied.Writes, 0, "no input written without descriptor");
                }
                var bad = new Io { FailIoctl = 1 };
                using (var d = new UinputVolume(bad, 4)) T.True(!d.TryPress(Command.VolDown), "capability failure refused");
                T.Eq(bad.Closes, 1, "setup failure cleaned up");
            });
        }
    }
}

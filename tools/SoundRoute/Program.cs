using System;
using Launcher.Native;

class SoundRoute
{
    static bool Receiver(int route) => route == 2 || route == 8 || route == 12 || route == 17;

    static int Main(string[] args)
    {
        if (args.Length != 1 || !Sound.TryGetSpeakerSelection(out int route) || route < 0) return 1;
        Console.WriteLine(route);
        if (args[0] == "read") return 0;
        if (args[0] != "receiver") return 3;
        if (Receiver(route)) return 0;
        if (!Sound.TrySetSpeakerSelection(2)) return 4;
        for (int i = 0; i < 8; i++)
        {
            System.Threading.Thread.Sleep(250);
            if (Sound.TryGetSpeakerSelection(out route) && Receiver(route))
            {
                Console.WriteLine(route);
                return 0;
            }
        }
        return 5;
    }
}
using Tuner.Input;

internal static partial class Tests
{
    private static void InjectedInputTests()
    {
        // The fork's dock borrows the Smart Control name for Samsung's teletext sidebar.
        // Its own injected device must not be read as a second physical remote.
        string text =
            "I: Bus=0005\nN: Name=\"Smart Control 2016\"\nP: Phys=wt61p807/rc_sc\nH: Handlers=kbd event3\n\n" +
            "I: Bus=0003\nN: Name=\"Smart Control 2016\"\nP: Phys=vetro-key\nH: Handlers=kbd event22\n\n" +
            "I: Bus=0005\nN: Name=\"Smart Control\"\nP: Phys=vetro-forwarded-remote\nH: Handlers=kbd event20\n\n";
        var nodes = InputDevices.RemoteNodes(text);
        Check(nodes.Count == 2, "teletext: the injected Smart Control node is not read back");
        Check(nodes.Count > 0 && nodes[0] == "/dev/input/event3", "teletext: the real remote comes first");
        Check(nodes.Count > 1 && nodes[1] == "/dev/input/event20", "teletext: the forwarded remote is still watched");
    }
}

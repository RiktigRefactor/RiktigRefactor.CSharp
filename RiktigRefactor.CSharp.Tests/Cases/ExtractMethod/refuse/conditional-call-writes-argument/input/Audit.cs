using System.Diagnostics;

static class Audit
{
    public static int Count;

    [Conditional("AUDIT")]
    public static void Record(int value) => Count += value;

    [Conditional("AUDIT")]
    public static void Record(ref int value) => value += 5;
}

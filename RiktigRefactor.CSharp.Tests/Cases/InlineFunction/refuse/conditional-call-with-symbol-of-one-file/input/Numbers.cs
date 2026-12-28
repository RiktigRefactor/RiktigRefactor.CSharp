#define AUDIT

using System.Diagnostics;

static class Audit
{
    public static int Count;

    [Conditional("AUDIT")]
    public static void Record() => Count++;
}

static class Numbers
{
    public static int Twice(int size)
    {
        Audit.Record();
        return size * 2;
    }
}

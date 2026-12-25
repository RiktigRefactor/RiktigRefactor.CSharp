using System;

class Counter
{
    readonly int _start;

    public Counter()
    {
        Load(ref _start);
    }

    void Load(ref int start)
    {
        Program.Show(_start, /*[*/Program.Read(ref start)/*]*/);
    }
}

static class Program
{
    static string shown = "";

    public static void Show(int start, string state) => shown = $"{start} {state}";

    public static string Read(ref int start)
    {
        start = 9;
        return "read";
    }

    static void Main()
    {
        new Counter();
        if (shown != "0 read")
        {
            throw new Exception("Got " + shown);
        }
    }
}

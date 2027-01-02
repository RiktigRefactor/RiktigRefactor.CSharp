using System;

struct P
{
    static unsafe P* saved;
    public int X;

    public unsafe P(int x)
    {
        X = x;
        fixed (P* self = &this)
            saved = self;
    }

    public static unsafe int SetThroughPointer()
    {
        if (saved->X == 1)
            saved->X = 99;
        return 0;
    }
}

class Program
{
    static void Main()
    {
        int kind = Environment.ProcessorCount;
        string seen = /*[*/new P(1)/*]*/ switch
        {
            P p when P.SetThroughPointer() == kind - kind => p.X.ToString(),
            _ => "none",
        };
        Console.WriteLine(seen);
        if (seen != "99")
            throw new Exception("write through pointer not seen: " + seen);
    }
}

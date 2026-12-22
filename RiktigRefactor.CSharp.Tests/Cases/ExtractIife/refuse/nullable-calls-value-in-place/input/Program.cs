using System;

struct Counter
{
    public int Calls;

    public override string ToString() => "call " + ++Calls;
}

class Program
{
    static void Main()
    {
        Counter? counter = new Counter();
        var text = /*[*/counter.ToString()/*]*/;
        if (text != "call 1" || counter.Value.Calls != 1)
            throw new Exception(text + ", total " + counter.Value.Calls);
    }
}

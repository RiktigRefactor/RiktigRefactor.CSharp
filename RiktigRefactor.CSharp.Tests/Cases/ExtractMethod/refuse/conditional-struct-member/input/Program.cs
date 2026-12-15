struct Counter
{
    public int Value;
#if DEBUG
    public readonly int Peek() => Value;
#else
    public int Peek() => ++Value;
#endif
}

class Program
{
    static void Main()
    {
        var counter = new Counter();
        /*[*/var seen = counter.Peek();/*]*/
        if (seen != 1 || counter.Value != 1)
        {
            throw new System.Exception("Without DEBUG, Peek changes the counter.");
        }
    }
}

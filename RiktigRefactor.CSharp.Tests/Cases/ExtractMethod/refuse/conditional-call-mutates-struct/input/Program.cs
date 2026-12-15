struct Counter
{
    public int Value;

    public int Next() => ++Value;
}

class Program
{
    static void Main()
    {
        var counter = new Counter();
        /*[*/Audit.Record(counter.Next());/*]*/
        if (counter.Value != 0)
        {
            throw new System.Exception("AUDIT is not defined, so the call and its argument are left out.");
        }
    }
}

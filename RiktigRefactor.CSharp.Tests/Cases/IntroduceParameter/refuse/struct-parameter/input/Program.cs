class Program
{
    struct Counter
    {
        public int Count;

        public int Next() => ++Count;
    }

    static int Advance(Counter counter)
    {
        return /*[*/counter.Next()/*]*/;
    }

    static void Main()
    {
        var counter = new Counter();
        Check(Advance(counter), 1);
        Check(counter.Count, 0);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

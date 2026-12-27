class Program
{
    struct Counter
    {
        int _count;

        int Next() => ++_count;

        int Twice()
        {
            return /*[*/Next()/*]*/ + _count;
        }

        public readonly int Read() => Twice();
    }

    static void Main()
    {
        Check(new Counter().Read(), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

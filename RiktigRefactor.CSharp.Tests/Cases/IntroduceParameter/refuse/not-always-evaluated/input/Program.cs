class Program
{
    static int Reads;

    static bool Read() => ++Reads > 0;

    static bool Total(bool isNew)
    {
        return isNew && /*[*/Read()/*]*/;
    }

    static void Main()
    {
        Total(false);
        Check(Reads, 0);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

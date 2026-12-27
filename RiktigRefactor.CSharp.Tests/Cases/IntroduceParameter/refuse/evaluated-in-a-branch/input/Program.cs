class Program
{
    static int Reads;

    static int Read() => ++Reads;

    static int Total(bool isNew)
    {
        if (isNew)
        {
            return /*[*/Read()/*]*/;
        }

        return 0;
    }

    static void Main()
    {
        Check(Total(false), 0);
        Check(Total(true), 1);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

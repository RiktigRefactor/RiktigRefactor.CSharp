class Program
{
    static int Reads;

    static int Read() => ++Reads;

    static int Total(int count)
    {
        var total = 0;
        while (count-- > 0)
        {
            total += /*[*/Read()/*]*/;
        }

        return total;
    }

    static void Main()
    {
        Check(Total(3), 6);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

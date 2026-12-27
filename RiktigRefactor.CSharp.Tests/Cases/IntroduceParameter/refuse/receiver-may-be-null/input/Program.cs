class Program
{
    static int Reads;

    static int Read() => ++Reads;

    int Total()
    {
        return /*[*/Read()/*]*/;
    }

    static int Sell(Program? program) => program!.Total();

    static void Main()
    {
        try
        {
            Sell(null);
        }
        catch (System.NullReferenceException)
        {
        }
        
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

class Program
{
    static int Reads;

    static bool IsNew => ++Reads > 0;

    static int Run()
    {
        /*|*/return Reads;
    }

    static void Main()
    {
        Check(Run(), 0);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

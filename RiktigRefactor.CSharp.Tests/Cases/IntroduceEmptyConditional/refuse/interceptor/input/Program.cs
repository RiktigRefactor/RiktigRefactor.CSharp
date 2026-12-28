class Program
{
    static int Run(bool isNew)
    {
        var one = 1;
        /*|*/return one;
    }

    static void Main()
    {
        Check(Run(true), 1);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

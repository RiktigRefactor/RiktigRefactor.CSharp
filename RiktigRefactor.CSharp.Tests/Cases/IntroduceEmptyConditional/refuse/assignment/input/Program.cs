class Program
{
    static bool Run(bool isNew)
    {
        /*|*/return isNew;
    }

    static void Main()
    {
        Check(Run(false), false);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

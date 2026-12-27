class Program
{
    static bool isNew = true;

    static int Run()
    {
        /*|*/System.Console.Write("");
        var isNew = false;
        return isNew ? 1 : 0;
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

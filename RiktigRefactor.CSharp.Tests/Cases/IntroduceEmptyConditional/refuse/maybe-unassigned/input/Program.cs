class Program
{
    static int Run(int count)
    {
        bool isNew;
        if (count == 1)
        {
            isNew = true;
            return isNew ? 1 : 0;
        }

        /*|*/return 2;
    }

    static void Main()
    {
        Check(Run(2), 2);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

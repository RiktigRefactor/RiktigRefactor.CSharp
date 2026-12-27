class Program
{
    static bool Pick(bool isNew)
    {
        if (isNew)
        {
            Log();
        }
#if !LEGACY
        else
#endif
        {
            return /*[*/!isNew/*]*/;
        }

        return false;
    }

    static void Log()
    {
    }

    static void Main()
    {
        Check(Pick(false), true);
        Check(Pick(true), false);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

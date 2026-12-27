class Program
{
    static bool Same(bool isNew)
    {
        if (isNew)
        {
            return/*[*/(isNew)/*]*/;
        }

        return false;
    }

    static void Main()
    {
        Check(Same(true), true);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

class Program
{
    static int observedInFinally = -1;

    static int Pick(bool flag)
    {
        var result = 0;
        try
        {
            if (flag)
            {
                result = 1;
            }
            else
            {
                result = 2;
            }
            return /*|*/result;
        }
        finally
        {
            observedInFinally = result;
        }
    }

    static void Main()
    {
        if (Pick(true) != 1 || observedInFinally != 1)
        {
            throw new System.Exception($"Expected 1 and 1 but got a finally that observed {observedInFinally}.");
        }
    }
}

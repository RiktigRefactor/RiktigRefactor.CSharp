class Program
{
    static int Pick(bool flag, ref int result)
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

    static void Main()
    {
        var caller = 0;
        Pick(true, ref caller);
        if (caller != 1)
        {
            throw new System.Exception($"Expected the caller's variable to hold 1 but it holds {caller}.");
        }
    }
}

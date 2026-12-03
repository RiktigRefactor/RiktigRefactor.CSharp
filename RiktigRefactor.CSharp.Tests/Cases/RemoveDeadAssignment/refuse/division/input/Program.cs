class Program
{
    static void Main()
    {
        var zero = 0;
        var failed = false;
        int ignored = 0;
        try
        {
            /*|*/ignored = 1 / zero;
        }
        catch (System.DivideByZeroException)
        {
            failed = true;
        }

        if (!failed)
        {
            throw new System.Exception("Expected a division by zero.");
        }
    }
}

class Program
{
    static int Compute(bool flag)
    {
        var last = 0;
        if (flag)
        {
            /*|*/last = 5;
        }

        return flag ? 1 : 2;
    }

    static void Main()
    {
        if (Compute(true) != 1 || Compute(false) != 2)
        {
            throw new System.Exception("Expected 1 and 2.");
        }
    }
}

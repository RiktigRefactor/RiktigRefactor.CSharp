class Program
{
    static int Twice(int value)
    {
        var twice = /*[*/value * 2/*]*/;
#pragma warning disable CS0168
        int unused;
        return twice;
    }

    static void Main()
    {
        if (Twice(4) != 8)
        {
            throw new System.Exception("The result should be 8.");
        }
    }
}

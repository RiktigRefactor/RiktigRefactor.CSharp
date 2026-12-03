class Program
{
    static int Fee(int value) => value + 2/*[*/5/*]*/;

    static void Main()
    {
        if (Fee(1) != 26)
        {
            throw new System.Exception("Fee(1) should be 26.");
        }
    }
}

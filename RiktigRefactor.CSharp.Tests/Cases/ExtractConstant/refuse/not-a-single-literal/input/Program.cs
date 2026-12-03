class Program
{
    static int Three() => /*[*/1 + 2/*]*/;

    static void Main()
    {
        if (Three() != 3)
        {
            throw new System.Exception("Three should be 3.");
        }
    }
}

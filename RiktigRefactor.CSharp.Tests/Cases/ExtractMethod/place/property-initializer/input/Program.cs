class Program
{
    static int Size { get; } = /*[*/3 * 4/*]*/;

    static void Main()
    {
        if (Size != 12)
        {
            throw new System.Exception("The size should be 12.");
        }
    }
}

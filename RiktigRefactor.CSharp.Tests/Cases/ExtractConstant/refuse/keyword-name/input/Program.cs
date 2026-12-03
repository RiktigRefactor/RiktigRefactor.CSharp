class Program
{
    static int Twice(int value) => value * /*[*/2/*]*/;

    static void Main()
    {
        if (Twice(4) != 8)
        {
            throw new System.Exception("Twice(4) should be 8.");
        }
    }
}

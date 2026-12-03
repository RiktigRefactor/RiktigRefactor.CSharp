class Program
{
    int _total;

    static int Twice(int value) => value * /*[*/2/*]*/;

    static void Main()
    {
        var program = new Program();
        program._total = Twice(21);
        if (program._total != 42)
        {
            throw new System.Exception("Twice(21) should be 42.");
        }
    }
}

class Program
{
    const int Limit = 100;

    static int Twice(int value) => value * /*[*/2/*]*/;

    static void Main()
    {
        if (Twice(Limit) != 200)
        {
            throw new System.Exception("Twice(Limit) should be 200.");
        }
    }
}

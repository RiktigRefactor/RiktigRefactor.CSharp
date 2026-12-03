class Program
{
    static int Offset(int value) => value + 10;

    static void Main()
    {
        var start = 5;
        int value = start;
        var shifted = value + 10;
        Check(shifted, 15);
        Check(Offset(shifted), 25);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

class Program
{
    static int Twice(int value) => value * 2;

    static void Main()
    {
        int value = 4;
        var result = value * 2;
        Check(result, 8);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

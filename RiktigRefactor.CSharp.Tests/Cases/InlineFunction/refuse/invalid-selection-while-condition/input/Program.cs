class Program
{
    static bool Below(int value, int limit) => value < limit;

    static void Main()
    {
        var number = 0;
        while (/*|*/Below(number, 3))
        {
            number++;
        }

        Check(number, 3);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

class Program
{
    static int SumTo(int number)
    {
        var rest = 0;
        if (number > 0)
        {
            rest = /*|*/SumTo(number - 1);
        }

        return rest + number;
    }

    static void Main()
    {
        Check(SumTo(4), 10);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

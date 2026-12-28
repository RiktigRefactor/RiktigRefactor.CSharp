class Program
{
    static int Highest(int first, int second)
    {
        if (first > second)
        {
            return first;
        }
        else
        {
            return second;
        }
    }

    static void Main()
    {
        var highest = /*|*/Highest(4, 5);
        Check(highest, 5);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

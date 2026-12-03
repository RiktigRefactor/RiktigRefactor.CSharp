class Program
{
    static int Total(int a, int b)
    {
        var sum = a + b;
        return sum * 2;
    }

    static void Main()
    {
        var total = /*|*/Total(1, 2);
        Check(total, 6);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

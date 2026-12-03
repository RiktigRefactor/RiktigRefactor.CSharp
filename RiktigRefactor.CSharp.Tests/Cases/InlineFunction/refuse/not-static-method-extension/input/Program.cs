static class Extensions
{
    public static int Doubled(this int value) => value * 2;
}

class Program
{
    static void Main()
    {
        var number = 3;
        var result = number./*|*/Doubled();
        Check(result, 6);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

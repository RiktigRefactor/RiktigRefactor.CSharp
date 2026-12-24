class Program
{
    static int Twice(int value) => value * 2;

    static void Main()
    {
        var result = /*|*/Twice(/* the input */ 4);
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

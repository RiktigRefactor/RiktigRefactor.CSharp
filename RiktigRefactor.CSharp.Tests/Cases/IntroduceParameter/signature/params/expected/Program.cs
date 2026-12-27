class Program
{
    static int Sum(int tax, params int[] values)
    {
        var sum = tax;
        foreach (var value in values)
        {
            sum += value;
        }

        return sum;
    }

    static void Main()
    {
        Check(Sum(100), 100);
        Check(Sum(100, 1, 2), 103);
        Check(Sum(100, new[] { 5 }), 105);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

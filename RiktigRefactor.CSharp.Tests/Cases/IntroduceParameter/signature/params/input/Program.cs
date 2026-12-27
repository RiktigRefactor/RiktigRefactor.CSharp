class Program
{
    static int Sum(params int[] values)
    {
        var sum = /*[*/100/*]*/;
        foreach (var value in values)
        {
            sum += value;
        }

        return sum;
    }

    static void Main()
    {
        Check(Sum(), 100);
        Check(Sum(1, 2), 103);
        Check(Sum(new[] { 5 }), 105);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

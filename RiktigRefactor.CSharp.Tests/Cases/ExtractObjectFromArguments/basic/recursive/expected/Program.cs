class Program
{
    static int Sum(Range range)
    {
        if (range.Low > range.High)
        {
            return 0;
        }

        return range.Low + Sum(new Range(range.Low + 1, range.High));
    }

    static void Main()
    {
        Check(Sum(new Range(1, 4)), 10);
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

public record Range(int Low, int High);

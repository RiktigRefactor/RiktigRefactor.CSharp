class Program
{
    static string RunningScore(int[] game)
    {
        string result = "";
        for (var n = 1; n < 3; n++)
        {
            if (n == 2)
            {
                result += "-";
            }
            result += game[n - 1];
        }
        return result;
    }

    static void Main()
    {
        Check(RunningScore(new[] { 4, 5 }), "4-5");
        Check(RunningScore(new[] { 7, 8 }), "7-8");
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

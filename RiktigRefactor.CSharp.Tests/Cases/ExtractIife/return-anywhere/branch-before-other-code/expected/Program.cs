using System;

class Program
{
    static string Score(int first, int second)
    {
        if (first >= 4 || second >= 4)
        {
            return ((Func<int, int, string>)(static (first, second) =>
            {
                var lead = first - second;
                if (lead >= 2)
                {
                    return "Win";
                }

                return "Advantage";
            }))(first, second);
        }

        return $"{first}-{second}";
    }

    static void Main()
    {
        Check(Score(6, 4), "Win");
        Check(Score(5, 4), "Advantage");
        Check(Score(2, 1), "2-1");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new Exception($"Expected {expected} but got {actual}.");
        }
    }
}

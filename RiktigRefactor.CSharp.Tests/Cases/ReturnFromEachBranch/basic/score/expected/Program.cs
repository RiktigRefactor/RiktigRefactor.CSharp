class Program
{
    static int Score(int points, bool tie, bool endgame)
    {
        var result = 0;
        if (tie)
        {
            return 1;
        }
        else if (endgame)
        {
            return points * 2;
        }
        else
        {
            return result + points;
        }
    }
    static void Main()
    {
        Check(Score(5, true, false), 1);
        Check(Score(5, false, true), 10);
        Check(Score(5, false, false), 5);
    }

    static void Check<T>(T actual, T expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

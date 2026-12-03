class Program
{
    static int Score(int points, bool tie, bool endgame)
    {
        var result = 0;
        if (tie)
        {
            result = 1;
        }
        else if (endgame)
        {
            result = points * 2;
        }
        else
        {
            result = result + points;
        }
        return /*|*/result;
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

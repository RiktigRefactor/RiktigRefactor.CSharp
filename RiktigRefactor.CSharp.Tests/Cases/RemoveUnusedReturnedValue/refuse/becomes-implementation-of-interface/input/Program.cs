interface IScore
{
    int Total() => 1;
}

class Game : IScore
{
    public (int, int) Total()
    {
        var points = 5;
        return (/*|*/points, 6);
    }
}

class Program
{
    static int Score()
    {
        var (first, second) = new Game().Total();
        return second;
    }

    static void Main()
    {
        Check(Score(), 6);
        IScore score = new Game();
        Check(score.Total(), 1);
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

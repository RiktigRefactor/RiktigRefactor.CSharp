interface IScore
{
    static virtual int Total() => 1;
}

class Game : IScore
{
    public static int Total() => 5;
}

class Program
{
    static int TotalOf<T>()
        where T : IScore
        => T.Total();

    static void Main()
    {
        var total = Game./*|*/Total();
        Check(total, 5);
        Check(TotalOf<Game>(), 5);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

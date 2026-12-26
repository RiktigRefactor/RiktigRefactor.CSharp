class Program
{
    static int Sum((int x, int y) point) => point.x + point.y;

    static void Main()
    {
        (int x, int y) point = (1, 2);
        var sum = point.x + point.y;
        Check(sum, 3);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

class Program
{
    static int Sum((int x, int y) point) => point.x + point.y;

    static void Main()
    {
        var sum = /*|*/Sum((1, 2));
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

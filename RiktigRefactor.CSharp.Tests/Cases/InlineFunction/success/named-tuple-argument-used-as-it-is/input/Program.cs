class Program
{
    static int Sum((int x, int y) point) => point.x + point.y;

    static void Main()
    {
        (int x, int y) corner = (1, 2);
        var sum = /*|*/Sum(corner);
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

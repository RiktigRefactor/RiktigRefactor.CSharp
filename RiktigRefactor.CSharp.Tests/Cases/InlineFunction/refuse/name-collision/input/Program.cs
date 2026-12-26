class Program
{
    static int Area(int width, int height) => width * height;

    static void Main()
    {
        var width = 3;
        var result = /*|*/Area(width + 0, 2);
        Check(result, 6);
    }

    static void Check(int actual, int expected)
    {
        if (actual != expected)
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

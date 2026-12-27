class Program
{
    class RouteAttribute : System.Attribute;

    [Route]
    public static (int, int) Both(int number)
    {
        return (/*|*/number, number + 1);
    }

    static int Score()
    {
        var (first, second) = Both(5);
        return second;
    }

    static void Main()
    {
        foreach (var method in typeof(Program).GetMethods())
        {
            if (method.IsDefined(typeof(RouteAttribute), false))
            {
                Check(method.Invoke(null, [Score()])!.ToString()!, "(6, 7)");
            }
        }
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

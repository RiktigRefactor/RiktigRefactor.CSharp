class Program
{
    class RouteAttribute : System.Attribute;

    [Route]
    public static int Total(int price) => price * /*[*/2/*]*/;

    static void Main()
    {
        foreach (var method in typeof(Program).GetMethods())
        {
            if (method.IsDefined(typeof(RouteAttribute), false))
            {
                Check(method.Invoke(null, [3])!, 6);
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

static class Outer
{
    private static class Inner
    {
        public static int /*keep:|*/Twice(int value) => value * 2;
    }

    public static int Four() => Inner.Twice(2);
}

static class Other
{
    public static int /*|*/Double(int value) => value * 2;
}

class Program
{
    static void Main()
    {
        if (Other.Double(2) != 4 || Outer.Four() != 4)
        {
            throw new System.Exception("wrong double");
        }
    }
}

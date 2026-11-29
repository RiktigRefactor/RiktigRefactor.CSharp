static class Local
{
    public static int /*|*/Double(int value) => value * 2;
}

class Program
{
    static void Main()
    {
        if (Local.Double(2) != 4 || Rules.Twice(1) != 2)
        {
            throw new System.Exception("wrong double");
        }
    }
}

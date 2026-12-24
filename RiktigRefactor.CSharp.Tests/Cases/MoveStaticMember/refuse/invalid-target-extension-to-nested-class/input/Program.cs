static class Extensions
{
    public static int /*|*/Twice(this int number) => number * 2;
}

static class Outer
{
    public static class Target
    {
    }
}

class Program
{
    static void Main()
    {
        if (3.Twice() != 6)
        {
            throw new System.Exception("The member gives the same as before.");
        }
    }
}

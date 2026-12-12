static class Scaling
{
    public static int Scale(this int value) => value * 10;
}

class Other
{
    public static int Ten() => 1.Scale();
}

class Program
{
    static int Twice(int value)
    {
        return Scale(value);
    }

    private static int Scale(int value) => value * 2;

    static void Main()
    {
        if (Twice(4) != 8 || Other.Ten() != 10)
        {
            throw new System.Exception("The results should be 8 and 10.");
        }
    }
}

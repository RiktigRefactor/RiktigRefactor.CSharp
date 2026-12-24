class Program
{
    public static int /*|*/Twice(int number) => number * 2;

    static void Main()
    {
        var method = typeof(Program).GetMethod("Double");
        if (method is not null || Twice(3) != 6)
        {
            throw new System.Exception("Reflection finds no method named Double.");
        }
    }
}

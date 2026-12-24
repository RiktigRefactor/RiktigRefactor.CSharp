class Program
{
    public static int /*|*/Twice(int number) => number * 2;

    static void Main()
    {
        if (Twice(3) != 6 || typeof(Program).Assembly.GetType("Input") is not null)
        {
            throw new System.Exception("There is no type named Input.");
        }
    }
}

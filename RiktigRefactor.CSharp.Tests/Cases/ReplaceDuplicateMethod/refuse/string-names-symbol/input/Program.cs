class Program
{
    public static int /*keep:|*/Double(int number) => number * 2;

    public static int /*|*/Twice(int number) => number * 2;

    static void Main()
    {
        if (Twice(3) != 6)
        {
            throw new System.Exception("The call gives 6.");
        }

        var result = typeof(Program).GetMethod("Twice").Invoke(null, new object[] { 3 });
        if (!6.Equals(result))
        {
            throw new System.Exception("Reflection calls the method: " + result);
        }
    }
}

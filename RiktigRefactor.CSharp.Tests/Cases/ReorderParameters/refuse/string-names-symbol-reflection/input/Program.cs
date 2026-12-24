class Program
{
    public static int /*|*/Minus(int first, int second) => first - second;

    static void Main()
    {
        if (Minus(9, 3) != 6)
        {
            throw new System.Exception("The call gives 6.");
        }

        var result = typeof(Program).GetMethod("Minus").Invoke(null, new object[] { 9, 3 });
        if (!6.Equals(result))
        {
            throw new System.Exception("Reflection calls the method: " + result);
        }
    }
}

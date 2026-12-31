static class Target
{
}

class Program
{
    public static int /*|*/Twice(int number) => number * 2;

    static void Main()
    {
        if (Twice(3) != 6)
        {
            throw new System.Exception("The call gives 6.");
        }

        var result = typeof(Program).GetMethod(System.Environment.ProcessorCount > 0 ? "Twice" : "Main").Invoke(null, new object[] { 3 });
        if (!6.Equals(result))
        {
            throw new System.Exception("Reflection calls the method: " + result);
        }
    }
}

class Program
{
    int size = 3;

    public static int /*|*/Twice(Program program) => program.size * 2;

    static void Main()
    {
        if (Twice(new Program()) != 6)
        {
            throw new System.Exception("The call gives 6.");
        }

        var result = typeof(Program).GetMethod("Twice").Invoke(null, new object[] { new Program() });
        if (!6.Equals(result))
        {
            throw new System.Exception("Reflection calls the method: " + result);
        }
    }
}

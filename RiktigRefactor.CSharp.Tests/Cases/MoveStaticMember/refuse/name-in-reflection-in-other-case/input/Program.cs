using System.Reflection;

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

        var method = typeof(Program).GetMethod("twice", BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Static);
        if (method is null || !6.Equals(method.Invoke(null, new object[] { 3 })))
        {
            throw new System.Exception("Reflection finds the method by its name in another case.");
        }
    }
}

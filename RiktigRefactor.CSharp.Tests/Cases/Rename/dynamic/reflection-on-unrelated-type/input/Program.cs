class Other
{
    public static int Twice(int number) => number * 2;
}

class Program
{
    public static int /*|*/Twice(int number) => number * 2;

    static void Main()
    {
        var method = typeof(Other).GetMethod("Twice");
        if (Program.Twice(1) != 2 || method is null || !6.Equals(method.Invoke(null, new object[] { 3 })))
        {
            throw new System.Exception("Reflection finds the method by its name.");
        }
    }
}

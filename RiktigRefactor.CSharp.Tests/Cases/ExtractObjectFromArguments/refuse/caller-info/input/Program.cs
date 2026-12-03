using System.Runtime.CompilerServices;

class Program
{
    static string /*|*/Describe(int x, int y, [CallerArgumentExpression("y")] string? text = null)
    {
        return x + "," + text;
    }

    static void Main()
    {
        Check(Describe(1, 2 + 3), "1,2 + 3");
    }

    static void Check(object actual, object expected)
    {
        if (!Equals(actual, expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

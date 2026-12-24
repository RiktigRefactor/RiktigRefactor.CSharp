using System.Runtime.CompilerServices;

static class Describe
{
    public static string /*keep:|*/First(int a, int b, [CallerArgumentExpression("a")] string text = "") => text;

    public static string /*|*/Leading(int b, int a, [CallerArgumentExpression("a")] string text = "") => text;
}

class Program
{
    static void Main()
    {
        var shown = Describe.Leading(1 + 1, 2);
        if (shown != "2")
        {
            throw new System.Exception(shown);
        }
    }
}

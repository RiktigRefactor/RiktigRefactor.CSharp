using System.Runtime.CompilerServices;

static class Ops
{
    public static int /*keep:|*/One() => 1;

    public static int /*|*/Uno() => 1;

    public static string Show(int value, [CallerArgumentExpression("value")] string text = "") => text;
}

class Program
{
    static void Main()
    {
        var shown = Ops.Show(Ops.Uno());
        if (!shown.Contains("Uno"))
        {
            throw new System.Exception(shown);
        }
    }
}

using System.Runtime.CompilerServices;

class Program
{
    static string Describe(int value, [CallerArgumentExpression("value")] string text = "") => text;

    static void Main()
    {
        var text = Describe(/*[*/5/*]*/);
        if (text != "5")
        {
            throw new System.Exception($"Expected 5 but got {text}.");
        }
    }
}

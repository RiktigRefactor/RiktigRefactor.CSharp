using System.Runtime.CompilerServices;

class Program
{
    static string Describe(int value, [CallerArgumentExpression("value")] string text = "") => text;

    static void Main()
    {
        var text = Describe(/*[*/5/*]*/);
        if (text.Length == 0)
        {
            throw new System.Exception("The argument text should not be empty.");
        }
    }
}

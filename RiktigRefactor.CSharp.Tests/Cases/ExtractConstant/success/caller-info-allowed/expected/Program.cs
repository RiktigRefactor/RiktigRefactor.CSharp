using System.Runtime.CompilerServices;

class Program
{
    private const int Quantity = 5;
    static string Describe(int value, [CallerArgumentExpression("value")] string text = "") => text;

    static void Main()
    {
        var text = Describe(Quantity);
        if (text.Length == 0)
        {
            throw new System.Exception("The argument text should not be empty.");
        }
    }
}

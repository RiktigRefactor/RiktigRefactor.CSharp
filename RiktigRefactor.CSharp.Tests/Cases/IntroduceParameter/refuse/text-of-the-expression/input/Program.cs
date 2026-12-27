class Program
{
    static string Show(int value, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string text = "") => text;

    static string Total() => Show(/*[*/5/*]*/);

    static void Main()
    {
        Check(Total(), "5");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

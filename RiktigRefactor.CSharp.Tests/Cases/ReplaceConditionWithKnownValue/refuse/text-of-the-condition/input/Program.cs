class Program
{
    static string Show(bool value, [System.Runtime.CompilerServices.CallerArgumentExpression(nameof(value))] string text = "") => text;

    static string Pick(bool isNew)
    {
        if (isNew)
        {
            return Show(/*[*/isNew/*]*/);
        }

        return "";
    }

    static void Main()
    {
        Check(Pick(true), "isNew");
    }

    static void Check(object actual, object expected)
    {
        if (!actual.Equals(expected))
        {
            throw new System.Exception($"Expected {expected} but got {actual}.");
        }
    }
}

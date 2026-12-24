class Program
{
    static string Text(int value, [System.Runtime.CompilerServices.CallerArgumentExpression("value")] string text = "") => text;

    static void Main()
    {
        var texts = "";
        /*|*/for (var i = 0; i < 2; i++)
        {
            texts += Text(i +
                1);
        }

        if (texts != "i +\n                1i +\n                1")
        {
            throw new System.Exception("The text is that of the argument.");
        }
    }
}

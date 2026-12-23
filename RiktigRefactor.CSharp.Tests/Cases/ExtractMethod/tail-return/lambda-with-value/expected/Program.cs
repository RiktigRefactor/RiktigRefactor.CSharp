using System;

class Program
{
    static string Show(Func<int, object> make, int value) => make(value).GetType().Name;

    static void Main()
    {
        var shown = Show(value =>
        {
            return Extracted(value);
        }, 3);
        if (shown != "Int32")
        {
            throw new Exception($"It should be an Int32, but is {shown}.");
        }
    }

    private static object Extracted(int value)
    {
        if (value > 0)
        {
            return value;
        }

        return "none";
    }
}

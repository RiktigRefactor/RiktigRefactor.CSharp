#nullable enable
class Program
{
    static string Twice(string value)
    {
        var twice = /*[*/value + value/*]*/;
#nullable disable
        return twice;
    }

    static void Main()
    {
        if (Twice("a") != "aa")
        {
            throw new System.Exception("The result should be aa.");
        }
    }
}

static class Program
{
    static string Repeat(this string text, int count, string tax)
    {
        var all = "";
        for (var index = 0; index < count; index++)
        {
            all += text + tax;
        }

        return all;
    }

    static string First(this string text) => text.Substring(0, /*no selection*/ 1);

    static void Main()
    {
        if ("a".Repeat(2, ",") != "a,a," || Repeat("b", 1, ",") != "b," || "cd".First() != "c")
        {
            throw new System.Exception();
        }
    }
}

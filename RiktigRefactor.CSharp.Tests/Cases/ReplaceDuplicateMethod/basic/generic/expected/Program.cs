using System.Collections.Generic;

static class Lists
{
    public static T First<T>(IReadOnlyList<T> items)
        where T : notnull
        => items[0];
}

class Program
{
    static void Main()
    {
        var number = Lists.First(new[] { 3, 4 });
        var text = Lists.First<string>(new[] { "x" });
        if (number != 3 || text != "x")
        {
            throw new System.Exception("wrong head");
        }
    }
}

using System.Collections.Generic;

static class Lists
{
    public static T /*keep:|*/First<T>(IReadOnlyList<T> items)
        where T : notnull
        => items[0];

    public static U /*|*/Head<U>(IReadOnlyList<U> values)
        where U : notnull
        => values[0];
}

class Program
{
    static void Main()
    {
        var number = Lists.Head(new[] { 3, 4 });
        var text = Lists.Head<string>(new[] { "x" });
        if (number != 3 || text != "x")
        {
            throw new System.Exception("wrong head");
        }
    }
}

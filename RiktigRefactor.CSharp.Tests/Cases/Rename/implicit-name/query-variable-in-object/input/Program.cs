using System;
using System.Collections.Generic;

class Source<T>(T item)
{
    public T Item => item;

    public Source<TResult> Select<TResult>(Func<T, TResult> selector)
    {
        Console.WriteLine(item);
        Program.Trace.Add(item?.ToString() ?? "");
        return new Source<TResult>(selector(item));
    }
}

class Program
{
    public static List<string> Trace = new();

    static void Main()
    {
        var sums = from /*|*/first in new Source<int>(1)
                   let second = first + 1
                   select first + second;
        Console.WriteLine(sums.Item);
        if (string.Join("|", Trace) != "1|{ first = 1, second = 2 }")
            throw new Exception("range variable name changed: " + string.Join("|", Trace));
    }
}

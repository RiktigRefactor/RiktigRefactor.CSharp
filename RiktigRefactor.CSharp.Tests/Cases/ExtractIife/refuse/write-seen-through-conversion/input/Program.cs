using System;
using System.Diagnostics.CodeAnalysis;

ref struct Watcher
{
    ref readonly int watched;

    public Watcher(in int variable) => watched = ref variable;

    public void Dispose()
    {
        if (watched != 9)
        {
            throw new Exception("The watcher should see what was assigned, but saw " + watched);
        }
    }
}

ref struct Converted
{
    Watcher watcher;

    public static implicit operator Converted(in int variable) => new() { watcher = new Watcher(in variable) };

    public void Dispose() => watcher.Dispose();
}

class Program
{
    static int Set(int number)
    {
        using Converted watcher = number;
        /*[*/number = 9;
        return number;/*]*/
    }

    static void Main() => Set(1);
}

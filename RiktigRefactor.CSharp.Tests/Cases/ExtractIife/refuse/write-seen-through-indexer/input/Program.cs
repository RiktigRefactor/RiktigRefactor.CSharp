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

class Watchers
{
    public Watcher this[in int variable] => new(in variable);
}

class Program
{
    static int Set(int number)
    {
        using var watcher = new Watchers()[number];
        /*[*/number = 9;
        return number;/*]*/
    }

    static void Main() => Set(1);
}

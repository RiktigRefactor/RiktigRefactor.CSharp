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

struct Holder
{
    public int Number;

    public int Length => 1;

    [UnscopedRef]
    public Watcher Slice(int start, int length) => new(in Number);
}

class Program
{
    static int Set(int number)
    {
        var holder = new Holder();
        using var watcher = holder[0..1];
        /*[*/holder.Number = number + 8;
        return holder.Number;/*]*/
    }

    static void Main() => Set(1);
}

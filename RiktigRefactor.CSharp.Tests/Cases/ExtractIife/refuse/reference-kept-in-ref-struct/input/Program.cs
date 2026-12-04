using System;

ref struct Watcher
{
    readonly ref int watched;

    public Watcher(ref int variable) => watched = ref variable;

    public int Value => watched;
}

class Program
{
    static void Main()
    {
        int level = 1;
        var watcher = new Watcher(ref level);
        /*[*/level = 2;/*]*/
        Console.WriteLine(watcher.Value);
    }
}

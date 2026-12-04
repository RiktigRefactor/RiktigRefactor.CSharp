using System;
using System.Threading;

class Source
{
    [ThreadStatic]
    public static int /*|*/Level = 5;
}

class Target
{
    public static int Uses;
}

class Program
{
    static void Main()
    {
        Target.Uses = 1;
        var level = 0;
        var thread = new Thread(() =>
        {
            Target.Uses++;
            level = Source.Level;
        });
        thread.Start();
        thread.Join();
        Console.WriteLine(level);
    }
}

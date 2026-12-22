using System;
using System.Threading;

class Source
{
    public static int Uses = 1;

    [field: ThreadStatic]
    public static int /*|*/Level { get; set; } = 5;
}

class Target
{
}

class Program
{
    static void Main()
    {
        Source.Uses++;
        var level = 0;
        var thread = new Thread(() =>
        {
            level = Source.Level;
        });
        thread.Start();
        thread.Join();
        if (level != 0)
        {
            throw new Exception("The initializer should only run for the first thread, not set " + level);
        }
    }
}

using System;

class Program
{
    static void Main()
    {
#if DEBUG
        Console.WriteLine(Source.W\u006frk());
#endif
        Console.WriteLine("done");
    }
}

class Source
{
    public static string /*|*/Work() => "work";
}

class Target
{
}

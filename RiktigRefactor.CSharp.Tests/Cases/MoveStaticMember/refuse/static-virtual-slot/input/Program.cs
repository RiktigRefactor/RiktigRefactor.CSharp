using System;

interface INamed
{
    static virtual string Name() => "default";
}

class Source
{
    public static string /*|*/Name() => "source";
}

class Target : INamed
{
}

class Program
{
    static string NameOf<T>()
        where T : INamed
        => T.Name();

    static void Main()
    {
        Console.WriteLine(NameOf<Target>());
        Console.WriteLine(Source.Name());
    }
}

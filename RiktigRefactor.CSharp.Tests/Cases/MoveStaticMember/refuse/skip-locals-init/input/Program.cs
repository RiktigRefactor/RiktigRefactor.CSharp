using System;
using System.Runtime.CompilerServices;

class Source
{
    public static int /*|*/First()
    {
        Span<int> buffer = stackalloc int[4];
        return buffer[0];
    }
}

[SkipLocalsInit]
class Target
{
}

class Program
{
    static void Main() => Console.WriteLine(Source.First());
}

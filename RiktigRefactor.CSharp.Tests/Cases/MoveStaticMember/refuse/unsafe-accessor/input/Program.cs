using System;
using System.Runtime.CompilerServices;

class Source
{
    static int /*|*/Secret() => 42;
}

class Target
{
}

class Program
{
    [UnsafeAccessor(UnsafeAccessorKind.StaticMethod, Name = "Secret")]
    static extern int Secret(Source source);

    static void Main() => Console.WriteLine(Secret(null!));
}

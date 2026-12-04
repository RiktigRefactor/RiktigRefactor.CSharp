using System;
using System.Runtime.CompilerServices;

class Safe
{
    int /*|*/secret = 42;

    public int Read() => secret;
}

class Program
{
    [UnsafeAccessor(UnsafeAccessorKind.Field, Name = "secret")]
    static extern ref int SecretOf(Safe safe);

    static void Main()
    {
        var safe = new Safe();
        Console.WriteLine(SecretOf(safe) + safe.Read());
    }
}

using System;
using System.Runtime.CompilerServices;

class Vault
{
    int /*|*/Secret => 42;
}

class Program
{
    [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "get_Secret")]
    static extern int Read(Vault vault);

    static void Main()
    {
        if (Read(new Vault()) != 42)
            throw new Exception("wrong secret");
    }
}

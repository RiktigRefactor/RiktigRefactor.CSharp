using System;

class Base
{
    public string Name() => "base";
}

class Derived : Base
{
    public new string /*|*/Name() => "derived";
}

class Program
{
    static void Main()
    {
#if DEBUG
        Console.WriteLine(new Derived().N\u0061me());
#endif
        Console.WriteLine("done");
    }
}

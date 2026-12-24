using System;

enum Level
{
    Low,
    High,
}

class Foo
{
    public readonly string Picked;

    public Foo(object value) => Picked = "object";

    public Foo(Level value) => Picked = "enum";
}

class Program
{
    static void Main()
    {
        var /*|*/zero = 0;
        var foo = new Foo(zero);
        if (foo.Picked != "object")
        {
            throw new Exception("picked " + foo.Picked);
        }
    }
}

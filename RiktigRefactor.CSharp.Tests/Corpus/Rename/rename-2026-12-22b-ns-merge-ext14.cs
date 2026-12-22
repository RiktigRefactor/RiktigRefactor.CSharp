// ATTACK a N2
using System;
using A;
class Foo { public int V; }
namespace A
{
    static class X
    {
        extension(Foo)
        {
            public static Foo operator +(Foo a, Foo b) => new Foo { V = 100 };
        }
        extension(Foo f)
        {
            public int Size => 1;
        }
    }
}
namespace /*@a*/N1
{
    static class Y
    {
        extension(Foo)
        {
            public static Foo operator +(Foo a, Foo b) => new Foo { V = 200 };
        }
        extension(Foo f)
        {
            public int Size => 2;
        }
    }
}
namespace N2
{
    class P
    {
        static void Main()
        {
            Console.WriteLine((new Foo() + new Foo()).V);
            Console.WriteLine(new Foo().Size);
            Console.WriteLine(new Foo() is { Size: 1 });
        }
    }
}

// ATTACK a -
// ATTACK b -
using System;
struct S(int p)
{
    public void M()
    {
        /*@a*/if (false)
        {
            Console.WriteLine(p);
        }
        Console.WriteLine(nameof(p));
    }
}
class C(int q)
{
    public void M()
    {
        /*@b*/if (false) { Console.WriteLine(q); }
        Console.WriteLine(nameof(q));
    }
}
class P
{
    static void Main()
    {
        Console.WriteLine(new S(1).Equals(new S(2)));
        Console.WriteLine(System.Runtime.CompilerServices.Unsafe.SizeOf<S>());
        new S(1).M(); new C(1).M();
    }
}

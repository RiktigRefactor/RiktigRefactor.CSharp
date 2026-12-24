// ATTACK a -
// ATTACK b -
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
class D
{
    public int this[int v, [CallerArgumentExpression("v")] string e = ""]
    {
        set { Console.WriteLine("set[" + e + "]"); }
    }
}
class Src { }
static class X
{
    public static IEnumerator<int> GetEnumerator(this Src s, [CallerArgumentExpression("s")] string e = "")
    {
        Console.WriteLine("enum[" + e + "]");
        yield return 1;
    }
    public static Src Plus(this Src s, int i) => s;
}
class P
{
    static void Use(object o) { }
    static void Main()
    {
        int a = 1, b = 2;
        var s = new Src();
        if (a > 0)
        {
            Console.WriteLine("pos");
        }
        else
        {
            Console.WriteLine("neg");
        }
        /*@a*/Use(new D { [a +
                    b] = 1 });
        if (a > 0)
        {
            Console.WriteLine("pos");
        }
        else
        {
            Console.WriteLine("neg");
        }
        /*@b*/foreach (var x in s.Plus(a)
                       .Plus(b))
        {
            Console.WriteLine(x);
        }
    }
}

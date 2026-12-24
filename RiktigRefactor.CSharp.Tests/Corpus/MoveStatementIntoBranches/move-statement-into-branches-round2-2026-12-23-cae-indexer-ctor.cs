// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Runtime.CompilerServices;
class G
{
    public G() { }
    public G(int v, [CallerArgumentExpression("v")] string e = "") => Console.WriteLine("ctor[" + e + "]");
    public int this[int v, [CallerArgumentExpression("v")] string e = ""]
    {
        get { Console.WriteLine("idx[" + e + "]"); return v; }
    }
}
static class X
{
    public static void Check(this int v, [CallerArgumentExpression("v")] string e = "") => Console.WriteLine("ext[" + e + "]");
}
class P
{
    static void Main()
    {
        int a = 1, b = 2;
        var g = new G();
        if (a > 0)
        {
            Console.WriteLine("pos");
        }
        else
        {
            Console.WriteLine("neg");
        }
        /*@a*/g = new(a +
            b);
        if (a > 0)
        {
            Console.WriteLine("pos");
        }
        else
        {
            Console.WriteLine("neg");
        }
        /*@b*/_ = g[a +
            b];
        if (a > 0)
        {
            Console.WriteLine("pos");
        }
        else
        {
            Console.WriteLine("neg");
        }
        /*@c*/(a +
            b).Check();
    }
}

// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
using System;
class A
{
    public int v;
    public static implicit operator A(int i) { Console.WriteLine("conv " + i); return new A { v = i }; }
    public static bool operator ==(A a, A b) { Console.WriteLine("eq " + a.v + " " + b.v); return a.v == b.v; }
    public static bool operator !=(A a, A b) => !(a == b);
    public override bool Equals(object? o) => false;
    public override int GetHashCode() => 0;
}
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static void Main()
    {
        (A, A) t = /*[a*/(F(1), F(2))/*]a*/;
        A x, y;
        (x, y) = /*[b*/(F(3), F(4))/*]b*/;
        Console.WriteLine(t == /*[c*/(F(5), F(6))/*]c*/);
        Console.WriteLine(/*[d*/(F(7), F(8))/*]d*/ == (F(9), F(10)));
        (long l, object o) = /*[e*/(F(11), "s")/*]e*/;
        Console.WriteLine(l + " " + o);
        var (p, q) = /*[f*/(F(12), F(13))/*]f*/;
        Console.WriteLine(p + q);
    }
}

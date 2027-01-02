// ATTACK a -
using System;
unsafe struct P { public static P* Saved; public int X; public int Keep() { fixed (P* a = &this) Saved = a; return 0; } }
class B { public B(int f) { } }
unsafe class C : B
{
    public C(P x) : base(x.Keep())
    {
        var y = /*@a*/Twice(x);
        Console.WriteLine(y);
    }
    static int Twice(P x) { P.Saved->X = 99; return x.X * 2; }
}
class Program { static void Main() => new C(default); }

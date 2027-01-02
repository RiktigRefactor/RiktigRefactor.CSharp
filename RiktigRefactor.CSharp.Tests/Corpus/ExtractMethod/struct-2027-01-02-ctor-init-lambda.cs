// ATTACK a Extracted
using System;
class B { public static Action? Saved; public B(Action f) { Saved = f; } }
class C : B
{
    public C(int x) : base(() => x = 99)
    {
        int y;
        /*[a*/Saved!(); y = x * 2;/*]a*/
        Console.WriteLine(y);
    }
    static int Twice(int x) { Saved!(); return x * 2; }
}
class Program { static void Main() => new C(1); }

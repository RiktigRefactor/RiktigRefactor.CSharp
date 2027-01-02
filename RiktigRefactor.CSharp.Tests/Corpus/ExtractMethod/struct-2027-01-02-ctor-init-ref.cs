// ATTACK a Extracted
using System;
class B
{
    public B(int ignored) { }
}
unsafe class C : B
{
    static int* saved;
    static int Take(ref int p) { fixed (int* a = &p) saved = a; return 0; }
    static void Poke() => *saved = 99;
    public C(int x) : base(Take(ref x))
    {
        int y;
        /*[a*/Poke(); y = x * 2;/*]a*/
        Console.WriteLine(y);
    }

    static int Twice(int x)
    {
        Poke();
        return x * 2;
    }
}
class Program
{
    static void Main() => new C(1);
}

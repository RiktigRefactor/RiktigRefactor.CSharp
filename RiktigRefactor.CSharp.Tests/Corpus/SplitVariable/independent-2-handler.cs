// ATTACK a second
// ATTACK b second
// ATTACK c second
using System;
using System.Runtime.CompilerServices;
[InterpolatedStringHandler]
ref struct Off
{
    public Off(int literalLength, int formattedCount, out bool enabled) { enabled = false; }
    public void AppendLiteral(string s) { }
    public void AppendFormatted<T>(T t) { }
}
[InterpolatedStringHandler]
ref struct Stop
{
    int n;
    public Stop(int literalLength, int formattedCount) { n = 0; }
    public bool AppendLiteral(string s) => false;
    public bool AppendFormatted<T>(T t) => false;
}
struct B3
{
    public bool V;
    public static B3 operator &(B3 a, B3 b) => new B3 { V = a.V && b.V };
    public static bool operator true(B3 a) => a.V;
    public static bool operator false(B3 a) => !a.V;
}
class P
{
    static void Log(Off h) { }
    static void Log2(Stop h) { }
    static void A()
    {
        int x = 0; Console.WriteLine(x);
        /*@a*/x = 1;
        Log($"v {x = 5}");
        Console.WriteLine(x);
    }
    static void B()
    {
        int x = 0; Console.WriteLine(x);
        /*@b*/x = 1;
        Log2($"{0}{x = 5}");
        Console.WriteLine(x);
    }
    static void C()
    {
        int x = 0; Console.WriteLine(x);
        /*@c*/x = 1;
        var r = new B3 { V = false } && new B3 { V = (x = 5) > 0 };
        Console.WriteLine(x);
    }
    static void Main() { A(); B(); C(); }
}

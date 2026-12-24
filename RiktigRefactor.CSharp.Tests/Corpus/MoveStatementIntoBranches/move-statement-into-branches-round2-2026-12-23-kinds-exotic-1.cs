// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
// ATTACK k -
// ATTACK l -
// ATTACK m -
// ATTACK n -
using System;
using System.Collections.Generic;
record R(int X, string Y);
unsafe class P
{
    static void T(object s) => Console.WriteLine(s);
    static int g = 0;
    static int[] arr = { 1, 2, 3, 4 };
    static event Action? Ev;
    static void Handler() => T("handler");
    static void If(bool c, string n) { }
    static void Run(bool c, object o)
    {
        int a = 1, b = 2;
        R r = new(1, "y");
        List<int> list = new();
        int? ni = c ? 5 : null;
        string? s = c ? "str" : null;
        if (c) { T("t");
        }
        else { T("e");
        }
        /*@a*/;
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@b*/{ }
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@c*/(a, b) = (b, a);
        T(a + "," + b);
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@d*/r = r with { X = r.X + a, Y = $"{r.Y,5}|{a:000}" };
        T(r);
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@e*/list = [a, .. arr[1..^1], b, .. list];
        T(string.Join(",", list));
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@f*/ni ??= o switch { int i when i > 0 => i, string { Length: > 2 } => -1, _ => 0 };
        T(ni);
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@g*/T(s?.Length ?? arr[^1] + sizeof(long) + nameof(P.Run).Length + typeof(List<>).Name.Length);
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@h*/fixed (int* p = arr) { *p += 1; p[1] = *p; T(p[1]); }
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@i*/Ev += Handler;
        Ev?.Invoke();
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@j*/Ev -= Handler;
        T(Ev == null);
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@k*/{ Span<int> sp = stackalloc int[2] { a, b }; ReadOnlySpan<byte> u = "hé"u8; T(sp[1] + u.Length); }
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@l*/{ delegate*<object, void> fp = &T; fp("fp"); }
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@m*/if (o is int q and > 0) T(q); else if (o is string { Length: var len }) T(len); else T("other");
        if (c)
        {
            T("t");
        }
        else
        {
            T("e");
        }
        /*@n*/switch (o)
        {
            case int i when i > 0:
                T("int " + i);
                goto default;
            case string str:
                T("str " + str);
                break;
            default:
                T("default");
                break;
        }
    }
    static void Main() { Run(true, 5); Run(false, "hello"); Run(false, 2.0); }
}

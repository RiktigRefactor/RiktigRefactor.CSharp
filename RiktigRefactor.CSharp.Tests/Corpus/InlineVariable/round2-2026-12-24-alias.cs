// ATTACK inlarr -
// ATTACK inlarr2 -
// ATTACK dtconcat -
using System;
using System.Globalization;
using System.Runtime.CompilerServices;
[InlineArray(2)] struct Buf { int e; }
static class Program
{
    static int Set(Span<int> s) { s[0] = 42; return 1; }
    static void TakeBuf(Buf b, int r) { Console.WriteLine(b[0] + " " + r); }
    static string De() { CultureInfo.CurrentCulture = new CultureInfo("de-DE"); return "!"; }
    static void Main()
    {
        var buf = new Buf();
        Span<int> sp = buf;
        var /*@inlarr*/r = Set(sp);
        TakeBuf(buf, r);
        var buf2 = new Buf();
        var /*@inlarr2*/r2 = Set(buf2);
        TakeBuf(buf2, r2);
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        decimal money = 2.5m;
        var /*@dtconcat*/suffix = De();
        Console.WriteLine(money + suffix);
    }
}

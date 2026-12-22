// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
using System;
using System.Runtime.CompilerServices;
[InterpolatedStringHandler]
struct H
{
    public H(int lit, int holes, bool on, out bool ok) { ok = on; Console.WriteLine("H " + on); }
    public H(int lit, int holes) { Console.WriteLine("H2"); }
    public void AppendLiteral(string s) { }
    public void AppendFormatted<T>(T t) { Console.WriteLine("fmt " + t); }
}
class P
{
    static int Side() { Console.WriteLine("side"); return 1; }
    static void Log(bool on, [InterpolatedStringHandlerArgument("on")] H h) { }
    static void Log(bool on, string s) { Console.WriteLine("str " + s); }
    static void L2(H h) { Console.WriteLine("L2 H"); }
    static void L2(string h) { Console.WriteLine("L2 s"); }
    static void F(IFormattable f) => Console.WriteLine("IFormattable");
    static void F(object f) => Console.WriteLine("object");
    static void G(FormattableString f) => Console.WriteLine("FS");
    static void G(string f) => Console.WriteLine("string");
    static void Main()
    {
        Log(false, /*[a*/$"x{Side()}"/*]a*/);
        Log(false, $"x{/*[b*/Side()/*]b*/}");
        L2(/*[c*/$"x{Side()}"/*]c*/);
        F(/*[d*/$"x{Side()}"/*]d*/);
        G(/*[e*/$"x{Side()}"/*]e*/);
        Log(/*[f*/Side() > 5/*]f*/, $"x{Side()}");
    }
}

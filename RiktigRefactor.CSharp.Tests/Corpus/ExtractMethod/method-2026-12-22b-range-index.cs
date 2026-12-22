// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
// ATTACK h Extracted
using System;
class C
{
    public int Length { get { Console.WriteLine("Length"); return 5; } }
    public int this[int i] { get { Console.WriteLine("idx " + i); return i; } }
    public C Slice(int a, int b) { Console.WriteLine("Slice " + a + " " + b); return this; }
}
class P
{
    static int F(int v) { Console.WriteLine("F" + v); return v; }
    static void Main()
    {
        var c = new C();
        _ = c[/*[a*/1..3/*]a*/];
        _ = c[/*[b*/^1/*]b*/];
        _ = c[/*[c*/^F(2)/*]c*/];
        _ = c[/*[d*/F(1)..F(2)/*]d*/];
        try { Console.WriteLine("abc"[/*[e*/5..6/*]e*/]); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); }
        try { Console.WriteLine("abc"[/*[f*/2..1/*]f*/]); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); }
        int[] a = { 1, 2, 3 };
        try { Console.WriteLine(a[/*[g*/^5/*]g*/]); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); }
        try { Console.WriteLine(a[/*[h*/2..1/*]h*/].Length); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); }
    }
}

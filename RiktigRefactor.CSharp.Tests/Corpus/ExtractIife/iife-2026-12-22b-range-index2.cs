// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
using System;
using System.Collections.Generic;
class C
{
    public int Length { get { Console.WriteLine("Length"); return 5; } }
    public C Slice(int a, int b) { Console.WriteLine("Slice " + a + " " + b); return this; }
}
class P
{
    static void T(Func<object> f) { try { Console.WriteLine(f()); } catch (Exception e) { Console.WriteLine(e.GetType().Name + ": " + e.Message); } }
    static void Main()
    {
        var c = new C(); C? cn = c;
        T(() => c[/*[a*/3..1/*]a*/]);
        T(() => "abc"[/*[b*/..5/*]b*/]);
        var list = new List<int> { 1, 2, 3 };
        T(() => list[/*[c*/3..1/*]c*/].Count);
        T(() => cn?[/*[d*/1..2/*]d*/]!);
        int i = 1, j = 9;
        T(() => c[/*[e*/i..j/*]e*/]);
        T(() => "abc"[/*[f*/i..j/*]f*/]);
        T(() => c[/*[g*/..^1/*]g*/]);
        T(() => c[/*[h*/../*]h*/]);
    }
}

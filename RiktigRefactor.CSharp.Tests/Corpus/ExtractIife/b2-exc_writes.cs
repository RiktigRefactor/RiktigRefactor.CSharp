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
class C { public int f; }
class P {
    static void Thrower() => throw new InvalidOperationException("boom");
    static int sf;
    static void Main() {
        int a = 0; int b = 0;
        try { /*[a*/a = 1; Thrower();/*]a*/ } catch { } Console.WriteLine(a);
        try { /*[b*/a = 2; b = 3; Thrower(); b = 4;/*]b*/ } catch { } finally { Console.WriteLine(b); } Console.WriteLine(a + " " + b);
        try { /*[c*/a = 5; Thrower();/*]c*/ } catch when (a == 5) { Console.WriteLine("filter"); }
        try { try { /*[d*/a = 6; Thrower();/*]d*/ } finally { Console.WriteLine(a); } } catch { }
        try { /*[e*/a++; int z = 0; a /= z;/*]e*/ } catch (DivideByZeroException) { Console.WriteLine(a); }
        try { /*[f*/a = checked(int.MaxValue + a);/*]f*/ } catch (OverflowException) { Console.WriteLine("ovf " + a); }
        int[] arr = new int[1];
        try { /*[g*/a = 9; arr[a] = 1;/*]g*/ } catch (IndexOutOfRangeException) { Console.WriteLine(a); }
        var c = new C();
        try { /*[h*/c.f = 9; sf = 3; Thrower();/*]h*/ } catch { Console.WriteLine(c.f + " " + sf); }
        var t = (x: 1, y: 2);
        try { /*[i*/t.x = 9; Thrower();/*]i*/ } catch { Console.WriteLine(t.x); }
        string? s = null;
        try { /*[j*/a = 77; a = s!.Length;/*]j*/ } catch (NullReferenceException) { Console.WriteLine(a); }
        try { /*[k*/a = 78; object o = "x"; a = (int)o;/*]k*/ } catch (InvalidCastException) { Console.WriteLine(a); }
        Loop();
        foreach (var v in It()) Console.WriteLine(v);
    }
    static void Loop() {
        int a = 0;
        for (int i = 0; i < 3; i++) {
            try { /*[l*/a += 10; if (i == 1) Thrower(); a += 1;/*]l*/ } catch { }
        }
        Console.WriteLine(a);
        int q = 0;
        while (q < 3) { try { /*[m*/q++; Thrower();/*]m*/ } catch { } }
        Console.WriteLine(q);
    }
    static IEnumerable<int> It() {
        int a = 0;
        try { /*[n*/a = 5; Thrower();/*]n*/ } catch { }
        yield return a;
    }
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;

// ATTACK a second
// ATTACK b second
// ATTACK c second
// ATTACK d second
// ATTACK e second
// ATTACK f second
// ATTACK g second
// ATTACK h second
// ATTACK i second
// ATTACK j second
// ATTACK k second
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static void Main()
    {
        int x = 1;
        try { /*@a*/x = 2; Throw(); /*@b*/x = 3; L(x); } catch (Exception) { L(x); }
        int y = 1;
        try { /*@c*/y = 2; L(y); } catch (Exception) { }
        L(y);
        int z = 1;
        try { /*@d*/z = 2; L(z); } finally { L("f"); }
        int w = 1;
        try { try { /*@e*/w = 2; L(w); Throw(); } finally { /*@f*/w = 3; L(w); } } catch (Exception) when (Show(w)) { L(w); }
        int v = 1;
        using (new D()) { /*@g*/v = 2; L(v); /*@h*/v = 3; }
        L(v);
        int u = 1;
        try { /*@i*/u = Fail(); L(u); } catch (Exception) { L(u); }
        int t = 1;
        try { try { /*@j*/t = 2; Throw(); /*@k*/t = 4; } finally { L("in"); } } catch (Exception) { }
        L(t);
    }
    static void Throw() => throw new InvalidOperationException();
    static int Fail() => throw new InvalidOperationException();
    static bool Show(int a) { L("w" + a); return true; }
    class D : IDisposable { public void Dispose() { } }
}

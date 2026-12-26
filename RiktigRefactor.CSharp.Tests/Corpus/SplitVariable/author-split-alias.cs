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
// ATTACK l second
// ATTACK m second
// ATTACK n second
// ATTACK o second
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void L(object o) => Console.WriteLine(o);
    static void Main()
    {
        int x = 1; ref int r = ref x; /*@a*/x = 2; r = 3; L(x);
        int y = 1; /*@b*/y = 2; Inc(ref y); L(y);
        int z = 1; /*@c*/z = 2; int.TryParse("7", out z); L(z);
        int w = 1; /*@d*/w = 2; L(In(in w));
        int v = 1; int.TryParse("9", out v); L(v); /*@e*/v = 2; L(v);
        var s = new S(); /*@f*/s = new S { A = 3 }; ref int q = ref s.A; q = 9; L(s.A);
        var h = new S(); /*@g*/h = new S { A = 3 }; h.A = 4; L(h.A); h.Bump(); L(h.A);
        var k = new C(); /*@h*/k = new C { A = 3 }; k.A = 4; L(k.A);
        int hx = 1; var hold = new H(ref hx); /*@i*/hx = 7; hold.R = 8; L(hx);
        var arr = new int[2]; /*@j*/arr = new int[3]; arr[0] = 1; arr[1]++; L(arr[0] + arr[1]);
        int m = 1; /*@k*/m = 2; m += 3; L(m);
        int n = 1; /*@l*/n = 2; n++; L(n);
        int o = 1, o2 = 2; /*@m*/o = 5; (o, o2) = (o2, o); L(o + o2);
        string c = null; /*@n*/c = null; c ??= "d"; L(c);
        int al = 1; unsafeless(); void unsafeless() { }
        var ar = new int[2]; /*@o*/ar = new int[3]; ref int e = ref ar[2]; e = 5; L(ar[2]);
    }
    static void Inc(ref int a) => a++;
    static int In(in int a) => a;
    struct S { public int A; public void Bump() => A++; }
    class C { public int A; }
    ref struct H { public ref int R; public H(ref int r) => R = ref r; }
}

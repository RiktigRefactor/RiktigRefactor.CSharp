// ATTACK inarg V
// ATTACK inloc V
// ATTACK recv V
// ATTACK recvloc V
// ATTACK recvarr V
// ATTACK mut V
// ATTACK mutarr V
// ATTACK mutf V
// ATTACK refret V
// ATTACK named V
// ATTACK namedm V
// ATTACK objinit V
// ATTACK dictinit V
// ATTACK collinit V
// ATTACK structelem V
// ATTACK nullfld V
// ATTACK refasg V
// ATTACK idxnamed V
using System;
using System.Collections.Generic;
struct Inner { public int N; public void Inc() { N++; } public readonly void Show(Action a) { a(); Console.WriteLine("show " + N); } }
class Pt { public int X, Y; public Pt() { } public Pt(int x, int y) { X = x; Y = y; } public int this[int a, int b] => a * 10 + b; }
class Hold { public Inner S; }
class Al
{
    int _x = 1; Inner _s = new Inner { N = 1 }; Inner[] _arr = new Inner[2]; Hold? _h = null;
    static int Tick(string s) { Console.WriteLine("tick " + s); return 1; }
    static void ShowIn(in int x, Action change) { change(); Console.WriteLine("in " + x); }
    static void M(int a, int b) => Console.WriteLine($"M {a} {b}");
    ref Inner Ref() => ref _arr[0];
    public void Run()
    {
        ShowIn(/*[inarg*/_x/*]inarg*/, () => _x = 9);
        var loc = 1; ShowIn(/*[inloc*/loc/*]inloc*/, () => loc = 9);
        /*[recv*/_s/*]recv*/.Show(() => _s.N = 9);
        var ls = new Inner { N = 1 }; /*[recvloc*/ls/*]recvloc*/.Show(() => ls.N = 9);
        /*[recvarr*/_arr[0]/*]recvarr*/.Show(() => _arr[0].N = 9);
        /*[mut*/ls/*]mut*/.Inc(); Console.WriteLine(ls.N);
        /*[mutarr*/_arr[1]/*]mutarr*/.Inc(); Console.WriteLine(_arr[1].N);
        /*[mutf*/_s/*]mutf*/.Inc(); Console.WriteLine(_s.N);
        /*[refret*/Ref()/*]refret*/.Inc(); Console.WriteLine(_arr[0].N);
        var p = new Pt(y: Tick("y"), x: /*[named*/Tick("x")/*]named*/);
        M(b: Tick("b"), a: /*[namedm*/Tick("a")/*]namedm*/);
        Console.WriteLine(p[b: Tick("ib"), a: /*[idxnamed*/Tick("ia")/*]idxnamed*/]);
        p = new Pt { X = Tick("ox"), Y = /*[objinit*/Tick("oy")/*]objinit*/ };
        var d = new Dictionary<int, int> { [Tick("k")] = /*[dictinit*/Tick("v")/*]dictinit*/ };
        var l = new List<int> { Tick("c1"), /*[collinit*/Tick("c2")/*]collinit*/ };
        try { _arr[5].N = /*[structelem*/Tick("se")/*]structelem*/; } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        try { _h!.S.N = /*[nullfld*/Tick("nf")/*]nullfld*/; } catch (Exception e) { Console.WriteLine(e.GetType().Name); }
        ref Inner r = ref _arr[0]; r.N = /*[refasg*/Swap()/*]refasg*/; Console.WriteLine(_arr[0].N);
    }
    int Swap() { _arr = new Inner[2]; return 4; }
    static void Main() => new Al().Run();
}

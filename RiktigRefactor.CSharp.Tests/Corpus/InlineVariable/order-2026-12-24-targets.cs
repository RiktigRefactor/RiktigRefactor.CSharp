// ATTACK nullfield -
// ATTACK nullpart -
// ATTACK arrstore -
// ATTACK arrpart -
// ATTACK arrcall -
// ATTACK decon -
// ATTACK deconarr -
// ATTACK swap -
// ATTACK swap2 -
// ATTACK deconcall -
// ATTACK indexset -
// ATTACK indexcomp -
// ATTACK indexcall -
// ATTACK indexarg -
// ATTACK reftarget -
// ATTACK outtarget -
// ATTACK refcomp -
// ATTACK ev -
// ATTACK starg -
// ATTACK stself -
// ATTACK stpeek -
// ATTACK stpure -
// ATTACK stforeach -
// ATTACK stusing -
// ATTACK inarg -
// ATTACK structnew -
// ATTACK structpart -
// ATTACK selfbump -
// ATTACK selfget -
// ATTACK refself -
// ATTACK defensive -
// ATTACK thisstruct -
// ATTACK refre -
// ATTACK refread -
// ATTACK refplain -
// ATTACK nullchain -
// ATTACK grid -
// ATTACK gridread -
using System;
using System.Collections.Generic;
class Box { public int F; public (int A, int B) P; public int[] Arr = new int[2]; public event Action Ev; public void Fire() => Ev?.Invoke(); public int this[int i] { get { Program.Log += "g" + i; return i; } set { Program.Log += "s" + i + "=" + value; } } }
struct St { public int V; public int Add(int n) { V += n; return V; } public readonly int Peek(int n) => V + n; }
static class Program
{
    public static string Log = "";
    static int N(string s) { Log += s; return s.Length; }
    static void Try(string name, Action a) { Log = ""; try { a(); Console.WriteLine(name + " ok " + Log); } catch (Exception e) { Console.WriteLine(name + " " + e.GetType().Name + " " + Log); } }
    static Box _null = null;
    static void Main()
    {
        Try("nullfield", NullField);
        Try("nullpart", NullPart);
        Try("arr", Arr);
        Try("arrpart", ArrPart);
        Try("arrcall", ArrCall);
        Try("decon", Decon);
        Try("decon2", Decon2);
        Try("index", Index);
        int o = 0;
        Try("refs", () => Refs(ref o, out _));
        Console.WriteLine(o);
        Try("ev", Ev);
        Try("st", Structs);
        Try("refreassign", RefReassign);
        Try("nullrecv", NullReceiver);
        Try("grid", Grid);
    }
    static void NullField()
    {
        Box b = null;
        var /*@nullfield*/v_nullfield = N("e");
        b.F = v_nullfield;
    }
    static void NullPart()
    {
        Box b = null;
        var /*@nullpart*/v_nullpart = N("e");
        b.P.A = v_nullpart;
    }
    static void Arr()
    {
        var a = new int[1];
        var /*@arrstore*/v_arrstore = N("e");
        a[3] = v_arrstore;
    }
    static void ArrPart()
    {
        var a = new St[1];
        int i = 3;
        var /*@arrpart*/v_arrpart = N("e");
        a[i].V = v_arrpart;
    }
    static void ArrCall()
    {
        var a = new St[1];
        int i = 3;
        var /*@arrcall*/v_arrcall = N("e");
        a[i].Add(v_arrcall);
    }
    static (int, int) Two() { Log += "two"; return (1, 2); }
    static void Decon()
    {
        int x, y;
        var /*@decon*/v_decon = Two();
        (x, y) = v_decon;
        Log += x + y;
        var a = new int[1];
        int i = 5;
        var /*@deconarr*/v_deconarr = Two();
        (a[i], y) = v_deconarr;
    }
    static void Decon2()
    {
        int x = 1, y = 2;
        var /*@swap*/v_swap = x + 10;
        (x, y) = (y, v_swap);
        Log += x + "," + y;
        var /*@swap2*/v_swap2 = y * 2;
        (x, y) = (v_swap2, x);
        Log += x + "," + y;
        var /*@deconcall*/v_deconcall = N("e");
        (var p, var q) = (N("first"), v_deconcall);
        Log += p + q;
    }
    static void Index()
    {
        var b = new Box();
        int k = 1;
        var /*@indexset*/v_indexset = N("e");
        b[k] = v_indexset;
        var /*@indexcomp*/v_indexcomp = N("e");
        b[k] += v_indexcomp;
        var /*@indexcall*/v_indexcall = N("e");
        b[N("k")] = v_indexcall;
        var /*@indexarg*/v_indexarg = N("arg");
        b[v_indexarg] = N("value");
    }
    static void Refs(ref int r, out int u)
    {
        var /*@reftarget*/v_reftarget = N("ref");
        r = v_reftarget;
        var /*@outtarget*/v_outtarget = N("outt");
        u = v_outtarget;
        var /*@refcomp*/v_refcomp = N("ref");
        r += v_refcomp;
    }
    static void Ev()
    {
        var b = new Box();
        var /*@ev*/v_ev = Handler();
        b.Ev += v_ev;
        b.Fire();
    }
    static Action Handler() { Log += "h"; return () => Log += "fired"; }
    static void Structs()
    {
        var s = new St { V = 1 };
        var /*@starg*/v_starg = N("abc");
        var r1 = s.Add(v_starg);
        var /*@stself*/v_stself = s.Add(5);
        var r2 = s.Add(v_stself);
        var /*@stpeek*/v_stpeek = s.Add(5);
        var r3 = s.Peek(v_stpeek);
        var /*@stpure*/v_stpure = s.V * 2;
        var r4 = s.Peek(v_stpure);
        Log += r1 + "," + r2 + "," + r3 + "," + r4 + "," + s.V;
        foreach (var f in new[] { s })
        {
            var /*@stforeach*/v_stforeach = N("fe");
            var r5 = f.Add(v_stforeach);
            Log += r5 + "," + f.V;
        }
        using var z = new Dis { V = 2 };
        var /*@stusing*/v_stusing = N("us");
        var r6 = z.Up(v_stusing);
        Log += r6;
        var h = new Outer();
        h.Run();
        h.Look();
        var /*@inarg*/v_inarg = h.Raise();
        var r7 = Third(in h, v_inarg);
        Log += r7;
        var arr = new St[1];
        int five = 5;
        Try("ctorinplace", () => InPlace(arr, five));
        Try("structstore", () => Store(arr, five));
        Try("fieldstore", () => new Outer().Self(null));
    }
    static int Third(in Outer o, int n) => o.V * 100 + n;
    static St Make(int n) => new St { V = n };
    static void InPlace(St[] arr, int five)
    {
        var /*@structnew*/v_structnew = Make(N("e"));
        arr[five] = v_structnew;
    }
    static void Store(St[] arr, int five)
    {
        (int, int) t = Two();
        var /*@structpart*/v_structpart = t.Item1 + 1;
        arr[five].V = v_structpart;
    }
    struct Outer
    {
        public int V;
        public int Raise() => V += 10;
        int Bump(int n) => V += n;
        readonly int Get(int n) => V * 100 + n;
        public void Run()
        {
            var /*@selfbump*/v_selfbump = Raise();
            var r = Bump(v_selfbump);
            Log += r;
            var /*@selfget*/v_selfget = Raise();
            var g = Get(v_selfget);
            Log += g;
            ref Outer me = ref this;
            var /*@refself*/v_refself = Raise();
            var k = me.Get(v_refself);
            Log += k;
        }
        static Outer _shared;
        public readonly void Look()
        {
            _shared = this;
            _shared.See(ref _shared);
        }
        public readonly void See(ref Outer alias)
        {
            var /*@defensive*/v_defensive = alias.Raise();
            var r = Bump(v_defensive);
            Log += r + ";";
            Log += alias.V;
        }
        public void Self(Box b)
        {
            var /*@thisstruct*/v_thisstruct = Raise();
            b.F = v_thisstruct;
        }
    }
    struct Dis : IDisposable { public int V; public int Up(int n) => V += n; public void Dispose() => Log += "d" + V; }
    static int One = 1, Other = 2;
    static void RefReassign()
    {
        ref int r = ref One;
        var /*@refre*/v_refre = (r = ref Other);
        r = v_refre;
        Log += One + "," + Other;
        ref int q = ref One;
        var /*@refread*/v_refread = One++;
        Show(q, v_refread);
        var /*@refplain*/v_refplain = N("four");
        q = v_refplain;
        Log += One;
    }
    static void NullReceiver()
    {
        Box b = null;
        var /*@nullchain*/v_nullchain = N("e");
        b.Arr[0] = v_nullchain;
    }
    static void Grid()
    {
        var g = new int[2, 2];
        int i = 1;
        var /*@grid*/v_grid = N("e");
        g[i, v_grid] = N("val");
        var /*@gridread*/v_gridread = N("e");
        Show(g[i, i], v_gridread);
    }
    static void Show(object a, object b) => Log += a + "|" + b;
}

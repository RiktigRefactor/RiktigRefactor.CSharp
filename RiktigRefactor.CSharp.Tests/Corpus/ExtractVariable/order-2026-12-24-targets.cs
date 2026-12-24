// ATTACK nullfield pulled
// ATTACK nullpart pulled
// ATTACK arrstore pulled
// ATTACK arrpart pulled
// ATTACK arrcall pulled
// ATTACK decon pulled
// ATTACK deconarr pulled
// ATTACK swap pulled
// ATTACK swap2 pulled
// ATTACK deconcall pulled
// ATTACK indexset pulled
// ATTACK indexcomp pulled
// ATTACK indexcall pulled
// ATTACK indexarg pulled
// ATTACK reftarget pulled
// ATTACK outtarget pulled
// ATTACK refcomp pulled
// ATTACK ev pulled
// ATTACK starg pulled
// ATTACK stself pulled
// ATTACK stpeek pulled
// ATTACK stpure pulled
// ATTACK stforeach pulled
// ATTACK stusing pulled
// ATTACK inarg pulled
// ATTACK structnew pulled
// ATTACK structpart pulled
// ATTACK selfbump pulled
// ATTACK selfget pulled
// ATTACK refself pulled
// ATTACK defensive pulled
// ATTACK thisstruct pulled
// ATTACK refre pulled
// ATTACK refread pulled
// ATTACK refplain pulled
// ATTACK nullchain pulled
// ATTACK grid pulled
// ATTACK gridread pulled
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
        b.F = /*[nullfield*/N("e")/*]nullfield*/;
    }
    static void NullPart()
    {
        Box b = null;
        b.P.A = /*[nullpart*/N("e")/*]nullpart*/;
    }
    static void Arr()
    {
        var a = new int[1];
        a[3] = /*[arrstore*/N("e")/*]arrstore*/;
    }
    static void ArrPart()
    {
        var a = new St[1];
        int i = 3;
        a[i].V = /*[arrpart*/N("e")/*]arrpart*/;
    }
    static void ArrCall()
    {
        var a = new St[1];
        int i = 3;
        a[i].Add(/*[arrcall*/N("e")/*]arrcall*/);
    }
    static (int, int) Two() { Log += "two"; return (1, 2); }
    static void Decon()
    {
        int x, y;
        (x, y) = /*[decon*/Two()/*]decon*/;
        Log += x + y;
        var a = new int[1];
        int i = 5;
        (a[i], y) = /*[deconarr*/Two()/*]deconarr*/;
    }
    static void Decon2()
    {
        int x = 1, y = 2;
        (x, y) = (y, /*[swap*/x + 10/*]swap*/);
        Log += x + "," + y;
        (x, y) = (/*[swap2*/y * 2/*]swap2*/, x);
        Log += x + "," + y;
        (var p, var q) = (N("first"), /*[deconcall*/N("e")/*]deconcall*/);
        Log += p + q;
    }
    static void Index()
    {
        var b = new Box();
        int k = 1;
        b[k] = /*[indexset*/N("e")/*]indexset*/;
        b[k] += /*[indexcomp*/N("e")/*]indexcomp*/;
        b[N("k")] = /*[indexcall*/N("e")/*]indexcall*/;
        b[/*[indexarg*/N("arg")/*]indexarg*/] = N("value");
    }
    static void Refs(ref int r, out int u)
    {
        r = /*[reftarget*/N("ref")/*]reftarget*/;
        u = /*[outtarget*/N("outt")/*]outtarget*/;
        r += /*[refcomp*/N("ref")/*]refcomp*/;
    }
    static void Ev()
    {
        var b = new Box();
        b.Ev += /*[ev*/Handler()/*]ev*/;
        b.Fire();
    }
    static Action Handler() { Log += "h"; return () => Log += "fired"; }
    static void Structs()
    {
        var s = new St { V = 1 };
        var r1 = s.Add(/*[starg*/N("abc")/*]starg*/);
        var r2 = s.Add(/*[stself*/s.Add(5)/*]stself*/);
        var r3 = s.Peek(/*[stpeek*/s.Add(5)/*]stpeek*/);
        var r4 = s.Peek(/*[stpure*/s.V * 2/*]stpure*/);
        Log += r1 + "," + r2 + "," + r3 + "," + r4 + "," + s.V;
        foreach (var f in new[] { s })
        {
            var r5 = f.Add(/*[stforeach*/N("fe")/*]stforeach*/);
            Log += r5 + "," + f.V;
        }
        using var z = new Dis { V = 2 };
        var r6 = z.Up(/*[stusing*/N("us")/*]stusing*/);
        Log += r6;
        var h = new Outer();
        h.Run();
        h.Look();
        var r7 = Third(in h, /*[inarg*/h.Raise()/*]inarg*/);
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
        arr[five] = /*[structnew*/Make(N("e"))/*]structnew*/;
    }
    static void Store(St[] arr, int five)
    {
        (int, int) t = Two();
        arr[five].V = /*[structpart*/t.Item1 + 1/*]structpart*/;
    }
    struct Outer
    {
        public int V;
        public int Raise() => V += 10;
        int Bump(int n) => V += n;
        readonly int Get(int n) => V * 100 + n;
        public void Run()
        {
            var r = Bump(/*[selfbump*/Raise()/*]selfbump*/);
            Log += r;
            var g = Get(/*[selfget*/Raise()/*]selfget*/);
            Log += g;
            ref Outer me = ref this;
            var k = me.Get(/*[refself*/Raise()/*]refself*/);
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
            var r = Bump(/*[defensive*/alias.Raise()/*]defensive*/);
            Log += r + ";";
            Log += alias.V;
        }
        public void Self(Box b)
        {
            b.F = /*[thisstruct*/Raise()/*]thisstruct*/;
        }
    }
    struct Dis : IDisposable { public int V; public int Up(int n) => V += n; public void Dispose() => Log += "d" + V; }
    static int One = 1, Other = 2;
    static void RefReassign()
    {
        ref int r = ref One;
        r = /*[refre*/(r = ref Other)/*]refre*/;
        Log += One + "," + Other;
        ref int q = ref One;
        Show(q, /*[refread*/One++/*]refread*/);
        q = /*[refplain*/N("four")/*]refplain*/;
        Log += One;
    }
    static void NullReceiver()
    {
        Box b = null;
        b.Arr[0] = /*[nullchain*/N("e")/*]nullchain*/;
    }
    static void Grid()
    {
        var g = new int[2, 2];
        int i = 1;
        g[i, /*[grid*/N("e")/*]grid*/] = N("val");
        Show(g[i, i], /*[gridread*/N("e")/*]gridread*/);
    }
    static void Show(object a, object b) => Log += a + "|" + b;
}

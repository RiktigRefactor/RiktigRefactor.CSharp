// ATTACK rank -
// ATTACK concat -
// ATTACK concat2 -
// ATTACK tupconv -
// ATTACK tparam -
// ATTACK arrstore -
// ATTACK culture -
// ATTACK block -
// ATTACK tpstable -
using System;
using System.Globalization;
interface IBump { int Bump(); int Value { get; } }
struct Counter : IBump { public int N; public int Bump() { N++; return N * 10; } public int Value => N; }
class Box { public int State; public override string ToString() => "Box" + State; }
class A { public int V; }
class B { public int V; public static int Log; public static implicit operator B(A a) { Log = Program.Global; return new B { V = a.V }; } }
static class Program
{
    public static int Global;
    static int[] arr = new int[3];
    static int idx;
    static int Tick(string s) { Console.WriteLine(s); Global++; return Global; }
    static int TouchBox(Box b) { b.State = 9; return 1; }
    static string SetCulture() { CultureInfo.CurrentCulture = new CultureInfo("de-DE"); return "x"; }
    static void Take((B, int) t, int y) { Console.WriteLine($"Take {t.Item1.V} log={B.Log} {y}"); }
    static void Use<T>(T x, int r) where T : IBump { Console.WriteLine($"Use {x.Value} {r}"); }
    static void Generic<T>(T x) where T : IBump
    {
        var /*@tparam*/r = x.Bump();
        Use(x, r);
    }
    static void Generic2<T>(T x) where T : IBump
    {
        var /*@tpstable*/y = x;
        x.Bump();
        Use(y, 0);
    }
    static int BumpIdx() { idx = 1; return 7; }
    static void Main()
    {
        var /*@rank*/b = Tick("b");
        var m2 = new int[Tick("a"), b];
        Console.WriteLine(m2.Length);
        var box = new Box();
        var /*@concat*/c = TouchBox(box).ToString();
        string s1 = box + c;
        Console.WriteLine(s1);
        var box2 = new Box();
        object ob = box2;
        var /*@concat2*/c2 = TouchBox(box2).ToString();
        string s2 = ob + c2;
        Console.WriteLine(s2);
        double dd = 1.5;
        var /*@culture*/cu = SetCulture();
        string s3 = dd + cu;
        Console.WriteLine(s3);
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        (A, int) t = (new A { V = 3 }, 4);
        Global = 100;
        var /*@tupconv*/tc = Tick("conv");
        Take(t, tc);
        Generic(new Counter());
        Generic2(new Counter());
        var /*@arrstore*/st = BumpIdx();
        arr[idx] = st;
        Console.WriteLine(string.Join(",", arr));
        var /*@block*/bl = Tick("blk");
        {
            Console.WriteLine(bl);
        }
    }
}

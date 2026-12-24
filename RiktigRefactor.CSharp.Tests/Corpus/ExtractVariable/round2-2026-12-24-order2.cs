// ATTACK tprop V
// ATTACK tplus V
// ATTACK refro2 V
// ATTACK in2 V
// ATTACK intconcat V
// ATTACK charconcat V
// ATTACK concat3 V
// ATTACK interp V
// ATTACK rank3 V
// ATTACK jag V
// ATTACK structconcat V
// ATTACK nulltup V
// ATTACK compoundconcat V
// ATTACK tupeq V
// ATTACK deconstr V
using System;
using System.Globalization;
interface IBump { int Bump(); int Value { get; set; } }
struct Counter : IBump { public int N; public int Bump() { N++; return N * 10; } public int Value { get => N; set => N = value; } public override string ToString() => "C" + N; }
class Box { public int State; public override string ToString() => "Box" + State; }
class A { public int V; }
class B { public int V; public static int Log; public static implicit operator B(A a) { Log = Program.Global; return new B { V = a.V }; } }
static class Program
{
    public static int Global;
    static int Tick(string s) { Console.WriteLine(s); Global++; return Global; }
    static int TouchBox(Box b) { b.State = 9; return 1; }
    static string SetCulture() { CultureInfo.CurrentCulture = new CultureInfo("de-DE"); return "x"; }
    static void Use<T>(T x, int r) where T : IBump { Console.WriteLine($"Use {x.Value} {r}"); }
    static void Generic<T>(T x) where T : IBump { Use(x, /*[tprop*/x.Value = 5/*]tprop*/); }
    static void Generic2<T>(T x) where T : IBump { Use(x, /*[tplus*/x.Bump() + 0/*]tplus*/); }
    static void RefRo(ref readonly int a, Action act) { act(); Console.WriteLine($"RefRo {a}"); }
    static void In2(in int a, Action act) { act(); Console.WriteLine($"In {a}"); }
    static void TakeN((B, int)? t, int y) { Console.WriteLine($"TakeN {t!.Value.Item1.V} log={B.Log} {y}"); }
    static void Main()
    {
        Generic(new Counter());
        Generic2(new Counter());
        int j = 5;
#pragma warning disable CS9192
        RefRo(/*[refro2*/j/*]refro2*/, () => j++);
#pragma warning restore CS9192
        int j2 = 5;
        In2(/*[in2*/j2/*]in2*/, () => j2++);
        int n = 1234567;
        string s0 = $"{n:N0}" + n + /*[intconcat*/SetCulture()/*]intconcat*/;
        CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;
        Console.WriteLine(s0.Length);
        char ch = 'c';
        string s1 = ch + /*[charconcat*/Tick("cc").ToString()/*]charconcat*/;
        Console.WriteLine(s1);
        var box = new Box();
        string s2 = "" + box + /*[concat3*/TouchBox(box)/*]concat3*/;
        Console.WriteLine(s2);
        var box3 = new Box();
        string s3 = $"{"lit"}{/*[interp*/TouchBox(box3)/*]interp*/}";
        Console.WriteLine(s3);
        var m3 = new int[1, Tick("r1"), /*[rank3*/Tick("r2")/*]rank3*/];
        var jag = new int[/*[jag*/Tick("j1")/*]jag*/][];
        Console.WriteLine(m3.Length + jag.Length);
        var ctr = new Counter();
        string s4 = ctr + /*[structconcat*/ctr.Bump().ToString()/*]structconcat*/;
        Console.WriteLine(s4);
        (A, int) t = (new A { V = 3 }, 4);
        Global = 100;
        TakeN(t, /*[nulltup*/Tick("conv")/*]nulltup*/);
        var box5 = new Box();
        string acc = "s";
        object o5 = box5;
        acc += o5 + /*[compoundconcat*/TouchBox(box5).ToString()/*]compoundconcat*/;
        Console.WriteLine(acc);
        (A, int) t2 = (new A { V = 3 }, 4);
        ((B, int) a, int b) nested = (t2, /*[deconstr*/Tick("d")/*]deconstr*/);
        Console.WriteLine(nested.a.Item1.V + " " + B.Log);
        Console.WriteLine(t2 == (t2.Item1, /*[tupeq*/Tick("e")/*]tupeq*/));
    }
}

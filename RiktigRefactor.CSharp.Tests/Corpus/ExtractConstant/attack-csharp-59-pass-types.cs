// ATTACK gen Fresh
// ATTACK strct Fresh
// ATTACK iface Fresh
// ATTACK rec Fresh
// ATTACK nested Fresh
// ATTACK partialp Fresh
// ATTACK constinit Fresh
// ATTACK propinit Fresh
// ATTACK cctor Fresh
// ATTACK newinit Fresh
// ATTACK baseinit Fresh
// ATTACK instinit Fresh
// ATTACK lambda Fresh
// ATTACK staticlocal Fresh
// ATTACK exprtree Fresh
// ATTACK chk Fresh
// ATTACK localconst Fresh
// ATTACK classconst Fresh
// ATTACK nameofp Fresh
// ATTACK clash Fresh
// ATTACK threadstatic Fresh
// ATTACK refstruct Fresh
// ATTACK variant Fresh
// ATTACK ext Fresh
// ATTACK fieldinit Fresh
// ATTACK decinit Fresh
// ATTACK enumnested Fresh
// ATTACK modinit Fresh
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
static class Log { public static List<string> Lines = new(); public static int Note(string s) { Console.WriteLine("init " + s); return 1; } }
class G<T> { public static string Name(int i) => /*[gen*/new[] { "zero", "one" }/*]gen*/[i] + typeof(T).Name; }
struct S { public int X; public readonly int Pick(int i) => /*[strct*/new[] { 5, 6 }/*]strct*/[i] + X; }
interface IThing { int Pick(int i) => /*[iface*/new[] { 7, 8 }/*]iface*/[i]; }
class Thing : IThing { }
record R(int A) { public int Pick(int i) => /*[rec*/new[] { 9, 10 }/*]rec*/[i] + A; }
class Outer { public class In { public static int Pick(int i) => /*[nested*/new[] { 11, 12 }/*]nested*/[i]; } }
partial class Part { public static int Pick(int i) => /*[partialp*/new[] { 13, 14 }/*]partialp*/[i]; }
partial class Part { static int other = Log.Note("part"); public static int Other => other; }
class ConstInit { static int count = 5; const string Tag = "t"; static readonly string label = "a" + "b"; public static string Pick(int i) => /*[constinit*/new[] { 15, 16 }/*]constinit*/[i] + label + count + Tag; }
class PropInit { static int Count { get; } = Log.Note("prop"); public static int Pick(int i) { Console.WriteLine("pick"); return /*[propinit*/new[] { 17, 18 }/*]propinit*/[i]; } public static int Read() => Count; }
class Cctor { static Cctor() { Log.Note("cctor"); } public static int Pick(int i) { Console.WriteLine("pick"); return /*[cctor*/new[] { 19, 20 }/*]cctor*/[i]; } }
class NewInit { static readonly object gate = new object(); public static int Pick(int i) => /*[newinit*/new[] { 21, 22 }/*]newinit*/[i]; }
class BaseT { static int b = Log.Note("base"); public static int B => b; }
class Derived : BaseT { public static int Pick(int i) { Console.WriteLine("pick"); return /*[baseinit*/new[] { 23, 24 }/*]baseinit*/[i]; } }
class InstInit { int f = /*[instinit*/new[] { 25, 26 }/*]instinit*/[1]; public int F => f; }
class Ctx
{
    static int counter;
    public static int Lam(int i) { Func<int, int> f = x => /*[lambda*/new[] { 27, 28 }/*]lambda*/[x]; return f(i); }
    public static int StaticLocal(int i) { static int Get(int x) => /*[staticlocal*/new[] { 29, 30 }/*]staticlocal*/[x]; return Get(i); }
    public static int Tree(int i) { Expression<Func<int, int>> e = x => /*[exprtree*/new[] { 31, 32 }/*]exprtree*/[x]; return e.Compile()(i); }
    public static int Chk(int i) { unchecked { return /*[chk*/new[] { int.MaxValue + 1, 2 }/*]chk*/[i]; } }
    public static int LocalConst(int i) { const int K = 40; return /*[localconst*/new[] { K, K + 1 }/*]localconst*/[i]; }
    const int CK = 50;
    public static int ClassConst(int i) => /*[classconst*/new[] { CK, CK + 1 }/*]classconst*/[i];
    public static string NameOfP(int index) => /*[nameofp*/new[] { nameof(index), "x" }/*]nameofp*/[index];
    public static int Clash(int i) { var Fresh = 3; return /*[clash*/new[] { 60, 61 }/*]clash*/[i] + Fresh; }
}
class Ts { [ThreadStatic] static int perThread; public static int Pick(int i) => /*[threadstatic*/new[] { 62, 63 }/*]threadstatic*/[i] + perThread; }
ref struct Rs { public int Pick(int i) => /*[refstruct*/new[] { 64, 65 }/*]refstruct*/[i]; }
interface IVar<out T> { int Pick(int i) => /*[variant*/new[] { 66, 67 }/*]variant*/[i]; }
class VarImpl : IVar<string> { }
static class Exts { extension(int n) { public int Pick() => /*[ext*/new[] { 68, 69 }/*]ext*/[n]; } }
class FieldInit { static int first = /*[fieldinit*/new[] { 70, 71 }/*]fieldinit*/[0]; public static int First => first; }
class DecInit { static decimal rate = 1.5m; static DateTime? when = null; public static string Pick(int i) => /*[decinit*/new[] { 72, 73 }/*]decinit*/[i] + " " + rate + when; }
class EnumHolder { enum Mode { Off, On } public static string Pick(int i) => /*[enumnested*/new[] { Mode.Off, Mode.On }/*]enumnested*/[i].ToString(); }
class ModInit { static int state; [ModuleInitializer] internal static void Init() { state = 7; } public static int Pick(int i) => /*[modinit*/new[] { 74, 75 }/*]modinit*/[i] + state; }
class P
{
    static void L(object? o) => Console.WriteLine(o ?? "null");
    static void Main()
    {
        L(G<int>.Name(0) + G<string>.Name(1)); L(new S { X = 1 }.Pick(1)); L(((IThing)new Thing()).Pick(0)); L(new R(1).Pick(1)); L(Outer.In.Pick(0));
        L(Part.Pick(1)); L(Part.Other); L(ConstInit.Pick(0)); L(PropInit.Pick(0)); L(PropInit.Read()); L(Cctor.Pick(1)); L(NewInit.Pick(0));
        L(Derived.Pick(0)); L(BaseT.B); L(new InstInit().F); L(Ctx.Lam(1)); L(Ctx.StaticLocal(0)); L(Ctx.Tree(1)); L(Ctx.Chk(0)); L(Ctx.LocalConst(1)); L(Ctx.ClassConst(1)); L(Ctx.NameOfP(0)); L(Ctx.Clash(0));
        L(Ts.Pick(0)); L(new Rs().Pick(1)); L(((IVar<string>)new VarImpl()).Pick(0)); L(1.Pick()); L(FieldInit.First); L(DecInit.Pick(0)); L(EnumHolder.Pick(1)); L(ModInit.Pick(0));
    }
}

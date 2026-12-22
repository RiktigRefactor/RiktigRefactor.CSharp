// ATTACK a T
// ATTACK b T
// ATTACK c T
// ATTACK d T
// ATTACK e T
// ATTACK f T
// ATTACK g T
// ATTACK h T
// ATTACK i T
// ATTACK j T
// ATTACK k T
// ATTACK l T
// ATTACK m T
// ATTACK n T
// ATTACK o T
// ATTACK p T
// ATTACK q T
// ATTACK r T
// ATTACK s T
// ATTACK t T
// ATTACK u T
// ATTACK v T
// ATTACK w T
// ATTACK x T
// ATTACK y T
// ATTACK z T
// ATTACK aa T
// ATTACK ab T
// ATTACK ac T
// ATTACK ad T
// ATTACK ae T
// ATTACK af T
// ATTACK ag T
// ATTACK ah T
// ATTACK ai T
// ATTACK aj T
// ATTACK ak T
// ATTACK al T
// ATTACK am T
// ATTACK an T
// ATTACK ao T
using System;
using static S;
using Al = S;
[assembly: System.Reflection.AssemblyDescription(S./*@a*/Kk)]
enum En { /*@b*/A = S.Kk2 }
record Rec(int /*@c*/Pos) { public static int /*@d*/RecStat = 1; }
class Prim(int /*@e*/prim) { public int Get() => prim; }
static class S {
    public const string /*@f*/Kk = "k"; public const int Kk2 = 2;
    static /*@g*/S() { }
    public static string /*@h*/Mm<TX>(TX /*@i*/x) where TX : notnull { string /*@j*/Local() => "l"; /*@k*/lbl: var an = new { /*@l*/Q = 1 }; Func<int, int> f = /*@m*/y => y; return Local() + nameof(/*@n*/Mm) + an.Q + f(1); }
    public static int /*@o*/this_like => 1;
    public static (int /*@p*/A, int B) Tup = (1, 2);
    public static event Action? /*@q*/Ev, Ev2;
    public static int /*@r*/A1 = 1, /*@s*/B1 = 2;
    public static S2 operator_holder = new();
    public static unsafe delegate*<int, int> /*@t*/Fp;
    [System.Runtime.InteropServices.DllImport("libc", EntryPoint = "getpid")] public static extern int /*@u*/Ext();
    /*@v*/
}
class S2 { public static S2 operator /*@w*/+(S2 a, S2 b) => a; public static implicit operator /*@x*/int(S2 a) => 1; public int /*@y*/this[int i] => i; ~/*@z*/S2() { } public /*@aa*/S2() { } public static int /*@ab*/Inst2 = 1; public int /*@ac*/InstFld = 1; public void /*@ad*/InstM() { } }
interface IFace { static abstract int /*@ae*/Abs(); static virtual int /*@af*/Virt() => 1; static int /*@ag*/Conc() => 2; const int /*@ah*/IK = 3; static int /*@ai*/IFld = 4; }
struct St : IFace { public static int /*@aj*/Abs() => 1; }
namespace /*@ak*/Ns { static class T { } class /*@al*/Ty { } }
static class T { }
static class Program { static void /*@am*/Main() { Console.WriteLine(Mm(1) + Al./*@an*/Kk + /*@ao*/Tup.A + A1 + B1 + IFace.Conc() + IFace.IK + IFace.IFld + Rec.RecStat + S2.Inst2); Ev += () => { }; Ev2 += () => { }; } }

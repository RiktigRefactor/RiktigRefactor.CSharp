// ATTACK later -
// ATTACK andalso -
// ATTACK incp -
// ATTACK clear -
// ATTACK refp -
// ATTACK bump -
// ATTACK cap -
// ATTACK paramsz -
// ATTACK named -
// ATTACK generic -
// ATTACK half -
// ATTACK big -
// ATTACK eq -
// ATTACK iface -
// ATTACK prec -
// ATTACK precarg -
// ATTACK shadow -
// ATTACK shadowstatic -
// ATTACK otherclass -
// ATTACK retconv -
// ATTACK nameofp -
// ATTACK ext -
// ATTACK deflt -
// ATTACK loopp -
// ATTACK coal -
// ATTACK neg -
using System;
using System.Linq;
interface IFoo { string M(); }
class Foo : IFoo { public string M() => "class"; string IFoo.M() => "iface"; }
struct Cnt { public int N; public int Bump() { N += 10; return N; } }
static class A
{
    public static int S = 7;
    public static int G(int p) => S + p;
}
static class B
{
    static int S = 1000;
    public static void Run()
    {
        Console.WriteLine(/*@otherclass*/A.G(1));
    }
}
static class Program
{
    static int S = 7;
    static int Tick(string s) { Console.WriteLine("tick " + s); return 1; }
    static bool Yes(string s) { Console.WriteLine("yes " + s); return true; }
    static bool No(string s) { Console.WriteLine("no " + s); return false; }
    static int Set(ref int a) { a = 9; return 1; }
    static Func<int> Later(int p) => () => p;
    static bool And(bool a, bool b) => a && b;
    static int Inc(int p) => ++p;
    static int Clear(Cnt c) => c.N = 0;
    static int RefP(int p) => Set(ref p);
    static int BumpIt(Cnt c) => c.Bump();
    static Func<int> Cap(int p) => () => p;
    static int Zero(params int[] xs) => xs[0] = 9;
    static int Sub(int a, int b) => a - b;
    static T Id<T>(T x) => x;
    static double Half(double d) => d / 2;
    static long Big(long a) => a * 1000000;
    static bool Eq(object a, object b) => a == b;
    static IFoo Make() => new Foo();
    static int Add(int a, int b) => a + b;
    static int Mul(int a, int b) => a * b;
    static int Sum(int p) => new[] { 1, 2 }.Select(x => x + p).Sum();
    static int G(int p) => S + p;
    static long L(int a) => a;
    static string Name(int count) => nameof(count);
    static int Twice(this int x) => x + x;
    static int Dflt(int a, int b = 2) => a + b;
    static int Loop(int p) => Enumerable.Range(0, 3).Sum(i => p);
    static string Coal(string? s) => s ?? "none";
    static int Neg(int a) => -a;
    static void Main()
    {
        int k = 1;
        var cnt = new Cnt();
        var later = /*@later*/Later(Tick("later"));
        Console.WriteLine("made");
        Console.WriteLine(later() + later());
        Console.WriteLine(/*@andalso*/And(No("a"), Yes("b")));
        Console.WriteLine(/*@incp*/Inc(k));
        Console.WriteLine(k);
        cnt.N = 5;
        Console.WriteLine(/*@clear*/Clear(cnt));
        Console.WriteLine(cnt.N);
        Console.WriteLine(/*@refp*/RefP(k));
        Console.WriteLine(k);
        Console.WriteLine(/*@bump*/BumpIt(cnt));
        Console.WriteLine(cnt.N);
        var cap = /*@cap*/Cap(k);
        k = 5;
        Console.WriteLine(cap());
        var arr = new[] { 1, 2 };
        Console.WriteLine(/*@paramsz*/Zero(arr));
        Console.WriteLine(arr[0]);
        Console.WriteLine(/*@named*/Sub(b: Tick("b"), a: Tick("a")));
        Console.WriteLine(/*@generic*/Id<long>(1).GetType());
        Console.WriteLine(/*@half*/Half(3));
        int million = 1000000;
        Console.WriteLine(/*@big*/Big(million));
        string s1 = new string('a', 2), s2 = new string('a', 2);
        Console.WriteLine(/*@eq*/Eq(s1, s2));
        Console.WriteLine(/*@iface*/Make().M());
        Console.WriteLine(/*@prec*/Add(1, 2) * 3);
        Console.WriteLine(/*@precarg*/Mul(k + 1, 3));
        int x = 100;
        Console.WriteLine(/*@shadow*/Sum(x));
        Console.WriteLine(Shadow());
        B.Run();
        Console.WriteLine(/*@retconv*/L(million) * million);
        Console.WriteLine(/*@nameofp*/Name(k));
        Console.WriteLine(k./*@ext*/Twice());
        Console.WriteLine(/*@deflt*/Dflt(Tick("d")));
        Console.WriteLine(/*@loopp*/Loop(Tick("loop")));
        Console.WriteLine(/*@coal*/Coal(null) + "!");
        Console.WriteLine(/*@neg*/Neg(-k));
    }
    static int Shadow()
    {
        int S = 100;
        return /*@shadowstatic*/G(S);
    }
}

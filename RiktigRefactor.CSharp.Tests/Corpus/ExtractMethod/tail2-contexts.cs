// ATTACK a Extracted9
// ATTACK b Extracted9
// ATTACK c Extracted9
// ATTACK d Extracted9
// ATTACK e Extracted9
// ATTACK f Extracted9
// ATTACK g Extracted9
// ATTACK h Extracted9
// ATTACK i Extracted9
// ATTACK j Extracted9
// ATTACK k Extracted9
// ATTACK l Extracted9
// ATTACK m Extracted9
// ATTACK o Extracted9
// ATTACK q Extracted9
// ATTACK r Extracted8
// ATTACK s Extracted8
// ATTACK t Extracted8
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
static class Ext
{
    public static int Twice(this int n) { /*[a*/if (n == 0) return 0; return n * 2;/*]a*/ }
    extension(string s)
    {
        public int Size { get { /*[b*/if (s == "") return 0; return s.Length;/*]b*/ } }
        public int Count2() { /*[c*/if (s == "") return 0; return s.Length + 1;/*]c*/ }
    }
}
interface I { int Get(int n) { /*[d*/if (n == 0) return 1; return n;/*]d*/ } }
class C : I { }
record R(int V) { public int Get(bool b) { /*[e*/if (b) return V; return (this with { V = 2 }).V;/*]e*/ } }
class K(int v)
{
    public static Func<int, int> Field = x => { /*[f*/if (x > 0) return x; return -x;/*]f*/ };
    static int B(Func<int> f) => f();
    public int Init = B(() => { /*[g*/if (Environment.TickCount > -1) return 3; return 4;/*]g*/ });
    public K() : this(B(() => { /*[h*/if (Environment.TickCount > -1) return 5; return 6;/*]h*/ })) { }
    public int V => v;
}
class P
{
    static long Chk(int x)
    {
        checked
        {
            Func<long> f = () => { /*[i*/if (x == 0) return 0; return x * x;/*]i*/ };
            try { return f(); } catch (OverflowException) { return -1; }
        }
    }
    static int Unchk(int x)
    {
        unchecked
        {
            Func<int> f = () => { /*[j*/if (x == 0) return 0; return x * x;/*]j*/ };
            return f();
        }
    }
    static object Dyn(dynamic d) { /*[k*/if (d == 0) return 0; return d + 1;/*]k*/ }
    static void DynVoid(dynamic d) { /*[l*/if (d == 0) return; Console.WriteLine((object)d);/*]l*/ }
    static int Stat(int n)
    {
        static int Helper() => 2;
        /*[m*/if (n == 0) return 0; return Helper();/*]m*/
    }
    static int Helper() => 100;
    static int Const(int n)
    {
        const long Big = 5;
        /*[o*/if (n == 0) return 0; return (int)(Big + n);/*]o*/
    }
    static int Extracted9(long n) => 1000;
    static int Over(int n) { /*[q*/if (n == 0) return 0; return Extracted9(n - 1) + 1;/*]q*/ }
    static Task Sync(bool b) { /*[r*/if (b) return Task.CompletedTask; throw new InvalidOperationException();/*]r*/ }
    static async Task<long> Conv(int n) { await Task.Yield(); /*[s*/if (n == 0) return n; return n + 1;/*]s*/ }
    static Func<int> Closure(int n) { /*[t*/int k = n; if (n == 0) return () => k; return () => ++k;/*]t*/ }
    static void Main()
    {
        Console.WriteLine(3.Twice() + "ab".Size + "ab".Count2() + ((I)new C()).Get(0) + new R(9).Get(false) + K.Field(-2) + new K().Init + new K().V);
        Console.WriteLine(Chk(100000) + " " + Unchk(100000) + " " + Dyn(1) + Stat(1) + Const(1) + Over(5));
        DynVoid(1);
        try { var t = Sync(false); Console.WriteLine("got " + t.Status); } catch (InvalidOperationException) { Console.WriteLine("sync"); }
        var f = Closure(1); Console.WriteLine(Conv(2).Result + " " + f() + f());
    }
}

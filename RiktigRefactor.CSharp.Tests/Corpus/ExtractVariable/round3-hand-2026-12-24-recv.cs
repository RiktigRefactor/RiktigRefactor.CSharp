// ATTACK rofield V
// ATTACK roprop V
// ATTACK flag V
// ATTACK cmpto V
// ATTACK rothis V
// ATTACK rothisp V
// ATTACK tostr V
// ATTACK gettype V
// ATTACK nullable V
// ATTACK rolocal V
using System;
enum Col { None = 0, Red = 1, Blue = 2 }
struct Inner { public int N; public int Get(int x) => N * 10 + x; public int Prop => N; public int this[int i] => N * 100 + i; }
struct Outer { public readonly Inner In; public Outer(int n) { In = new Inner { N = n }; } }
struct Holder
{
    public Inner In;
    public Holder(int n) { In = new Inner { N = n }; }
    public readonly int RoMethod(Func<int> change) => In.Get(/*[rothis*/change()/*]rothis*/);
    public readonly int RoIndex(Func<int> change) => In[/*[rothisp*/change()/*]rothisp*/];
}
struct Plain { public int N; }
static class Program
{
    static Holder H = new Holder(1);
    static void Main()
    {
        var o = new Outer(1);
        int Change() { o = new Outer(2); return 5; }
        Console.WriteLine(o.In.Get(/*[rofield*/Change()/*]rofield*/));
        o = new Outer(1);
        Console.WriteLine(o.In[/*[roprop*/Change()/*]roprop*/]);

        var e = Col.Red;
        Col ChangeE() { e = Col.Blue; return Col.Red; }
        Console.WriteLine(e.HasFlag(/*[flag*/ChangeE()/*]flag*/));
        e = Col.Red;
        Console.WriteLine(e.CompareTo(/*[cmpto*/(object)ChangeE()/*]cmpto*/));

        Console.WriteLine(H.RoMethod(() => { H = new Holder(7); return 1; }));
        H = new Holder(1);
        Console.WriteLine(H.RoIndex(() => { H = new Holder(7); return 1; }));

        var p = new Plain { N = 1 };
        object ChangeP() { p = new Plain { N = 2 }; return new Plain { N = 1 }; }
        Console.WriteLine(p.Equals(/*[tostr*/ChangeP()/*]tostr*/));
        p = new Plain { N = 1 };
        Console.WriteLine(object.Equals(p.GetType(), /*[gettype*/ChangeP()/*]gettype*/));

        int? q = 1;
        int ChangeQ() { q = 5; return 3; }
        Console.WriteLine(q.GetValueOrDefault(/*[nullable*/ChangeQ()/*]nullable*/));
        q = 1;
        Console.WriteLine(q.Equals(/*[rolocal*/(object)ChangeQ()/*]rolocal*/));
    }
}

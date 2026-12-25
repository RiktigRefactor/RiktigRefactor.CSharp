// ATTACK tostrfmt V
// ATTACK rothis V
// ATTACK rothisp V
// ATTACK nested V
// ATTACK compound V
// ATTACK argrecv V
// ATTACK condrecv V
// ATTACK roclass V
using System;
enum Col { None = 0, Red = 1, Blue = 2 }
struct Inner
{
    public int N;
    public int Get(int x) => N * 10 + x;
    public int this[int i] => N * 100 + i;
}
struct Mid { public readonly Inner In; public Mid(int n) { In = new Inner { N = n }; } }
struct Outer { public readonly Inner In; public Mid M; public Outer(int n) { In = new Inner { N = n }; M = new Mid(n); } }
struct Holder
{
    public Inner In;
    public Holder(int n) { In = new Inner { N = n }; }
    public readonly int RoMethod(Func<int> change)
    {
        return In.Get(/*[rothis*/change()/*]rothis*/);
    }
    public readonly int RoIndex(Func<int> change)
    {
        return In[/*[rothisp*/change()/*]rothisp*/];
    }
}
class Cl
{
    readonly Inner _in = new Inner { N = 1 };
    public static Cl? Last;
    public void Run(Func<int> change)
    {
        Console.WriteLine(_in.Get(/*[roclass*/change()/*]roclass*/));
    }
}
static class Program
{
    static Holder H = new Holder(1);
    static int Use(int a, int b) => a * 1000 + b;
    static void Main()
    {
        var e = Col.Red;
        string Fmt() { e = Col.Blue; return "G"; }
        Console.WriteLine(e.ToString(/*[tostrfmt*/Fmt()/*]tostrfmt*/));
        Console.WriteLine(H.RoMethod(() => { H = new Holder(7); return 1; }));
        H = new Holder(1);
        Console.WriteLine(H.RoIndex(() => { H = new Holder(7); return 1; }));
        var o = new Outer(1);
        int Change() { o = new Outer(2); return 5; }
        Console.WriteLine(o.M.In.Get(/*[nested*/Change()/*]nested*/));
        o = new Outer(1);
        int total = 0;
        total += o.In.Get(/*[compound*/Change()/*]compound*/);
        Console.WriteLine(total);
        o = new Outer(1);
        Console.WriteLine(Use(o.In.Get(/*[argrecv*/Change()/*]argrecv*/), 3));
        o = new Outer(1);
        Console.WriteLine(o.In.Get(/*[condrecv*/Change() > 3 ? 1 : 2/*]condrecv*/));
        new Cl().Run(() => 4);
        e = Col.Red;
        Console.WriteLine(e.GetTypeCode());
    }
}

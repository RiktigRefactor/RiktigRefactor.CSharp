// ATTACK castrecv V
// ATTACK chkrecv V
// ATTACK bangrecv V
// ATTACK parenrecv V
// ATTACK tuprecv V
// ATTACK nullrecv V
// ATTACK ifacerecv V
// ATTACK genrecv V
// ATTACK enumeq V
// ATTACK recrecv V
using System;
interface IGet { int Get(int x); }
enum Col { None = 0, Red = 1, Blue = 2 }
struct Inner : IGet
{
    public int N;
    public int Get(int x) => N * 10 + x;
}
readonly record struct RR(int N)
{
    public int Get(int x) => N * 10 + x;
}
static class Program
{
    static int Gen<T>(T t, Func<int> change) where T : struct, IGet
    {
        return t.Get(/*[genrecv*/change()/*]genrecv*/);
    }
    static void Main()
    {
        var o = new Inner { N = 1 };
        int Change() { o = new Inner { N = 2 }; return 5; }
        Console.WriteLine(((Inner)o).Get(/*[castrecv*/Change()/*]castrecv*/));
        o = new Inner { N = 1 };
        Console.WriteLine(checked(o).Get(/*[chkrecv*/Change()/*]chkrecv*/));
        o = new Inner { N = 1 };
        Console.WriteLine(o!.Get(/*[bangrecv*/Change()/*]bangrecv*/));
        o = new Inner { N = 1 };
        Console.WriteLine((o).Get(/*[parenrecv*/Change()/*]parenrecv*/));
        var t = (new Inner { N = 1 }, 0);
        int ChangeT() { t = (new Inner { N = 2 }, 0); return 5; }
        Console.WriteLine(t.Item1.Get(/*[tuprecv*/ChangeT()/*]tuprecv*/));
        Inner? n = new Inner { N = 1 };
        int ChangeN() { n = new Inner { N = 2 }; return 5; }
        Console.WriteLine(n.Value.Get(/*[nullrecv*/ChangeN()/*]nullrecv*/));
        o = new Inner { N = 1 };
        Console.WriteLine(((IGet)o).Get(/*[ifacerecv*/Change()/*]ifacerecv*/));
        o = new Inner { N = 1 };
        Console.WriteLine(Gen(o, () => 5));
        var e = Col.Red;
        object ChangeE() { e = Col.Blue; return Col.Red; }
        Console.WriteLine(e.Equals(/*[enumeq*/ChangeE()/*]enumeq*/));
        var r = new RR(1);
        int ChangeR() { r = new RR(2); return 5; }
        Console.WriteLine(r.Get(/*[recrecv*/ChangeR()/*]recrecv*/));
    }
}

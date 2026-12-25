// ATTACK rofield -
// ATTACK flag -
// ATTACK roprop -
using System;
enum Col { None = 0, Red = 1, Blue = 2 }
struct Inner
{
    public int N;
    public int Get(int x) => N * 10 + x;
    public int this[int i] => N * 100 + i;
}
struct Outer { public readonly Inner In; public Outer(int n) { In = new Inner { N = n }; } }
static class Program
{
    static void Main()
    {
        var o = new Outer(1);
        int Change() { o = new Outer(2); return 5; }
        var /*@rofield*/v = Change();
        Console.WriteLine(o.In.Get(v));
        o = new Outer(1);
        var /*@roprop*/w = Change();
        Console.WriteLine(o.In[w]);
        var e = Col.Red;
        Col ChangeE() { e = Col.Blue; return Col.Red; }
        var /*@flag*/f = ChangeE();
        Console.WriteLine(e.HasFlag(f));
    }
}

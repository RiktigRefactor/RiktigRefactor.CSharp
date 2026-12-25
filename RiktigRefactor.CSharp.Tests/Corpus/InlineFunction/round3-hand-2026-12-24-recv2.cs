// ATTACK ro -
// ATTACK rw -
// ATTACK flag -
// ATTACK swapped -
using System;
enum Col { None = 0, Red = 1, Blue = 2 }
struct Inner
{
    public int N;
    public int Get(int x) => N * 10 + x;
}
struct Outer { public readonly Inner In; public Outer(int n) { In = new Inner { N = n }; } }
struct Holder { public Inner In; public Holder(int n) { In = new Inner { N = n }; } }
static class Program
{
    static int F(Outer po, int px) => po.In.Get(px);
    static int F2(Holder ph, int px) => ph.In.Get(px);
    static bool HF(Col pe, Col px) => pe.HasFlag(px);
    static int F3(int px, Outer po) => po.In.Get(px);
    static void Main()
    {
        var o = new Outer(1);
        int Change() { o = new Outer(2); return 5; }
        Console.WriteLine(/*@ro*/F(o, Change()));
        var h = new Holder(1);
        int ChangeH() { h = new Holder(2); return 5; }
        Console.WriteLine(/*@rw*/F2(h, ChangeH()));
        var e = Col.Red;
        Col ChangeE() { e = Col.Blue; return Col.Red; }
        Console.WriteLine(/*@flag*/HF(e, ChangeE()));
        o = new Outer(1);
        Console.WriteLine(/*@swapped*/F3(Change(), o));
    }
}

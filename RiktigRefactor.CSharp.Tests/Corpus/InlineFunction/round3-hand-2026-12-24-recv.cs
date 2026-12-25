// ATTACK rofield -
// ATTACK flag -
// ATTACK rofieldb -
using System;
enum Col { None = 0, Red = 1, Blue = 2 }
struct Inner
{
    public int N;
    public int Get(int x) => N * 10 + x;
}
struct S
{
    public readonly Inner In;
    public Col E;
    public S(int n) { In = new Inner { N = n }; E = n == 1 ? Col.Red : Col.Blue; }
    int F(int x) => In.Get(x);
    int Fb(int x)
    {
        return In.Get(x);
    }
    bool H(Col x) => E.HasFlag(x);
    public int G(Func<int> change)
    {
        return /*@rofield*/F(change());
    }
    public int Gb(Func<int> change)
    {
        return /*@rofieldb*/Fb(change());
    }
    public bool G2(Func<Col> change)
    {
        return /*@flag*/H(change());
    }
}
static class Program
{
    static S V = new S(1);
    static void Main()
    {
        Console.WriteLine(V.G(() => { V = new S(2); return 5; }));
        V = new S(1);
        Console.WriteLine(V.Gb(() => { V = new S(2); return 5; }));
        V = new S(1);
        Console.WriteLine(V.G2(() => { V = new S(2); return Col.Red; }));
    }
}

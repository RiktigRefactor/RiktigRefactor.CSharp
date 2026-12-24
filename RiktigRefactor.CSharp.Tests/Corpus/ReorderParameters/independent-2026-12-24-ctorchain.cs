// ATTACK a y,x
using System;
class B
{
    public string S;
    public /*@a*/B(int x, int y) { S = x + "-" + y; }
    public B(int z) : this(z, z + 1) { }
    public B() : this(y: N(), x: N()) { }
    static int n;
    public static int N() => ++n;
}
class D : B
{
    public D() : base(N(), N()) { }
    public D(int q) : base(q, 0) { }
}
struct Sx { public string S; public Sx(int x, int y) { S = "" + x + y; } }
class P
{
    static void Main()
    {
        Console.WriteLine(new B(1).S + new B().S + new D().S + new D(4).S);
        Console.WriteLine(new B(B.N(), B.N()) { S = "i" }.S);
        B b = new(B.N(), 1);
        Console.WriteLine(b.S);
        Console.WriteLine(Activator.CreateInstance(typeof(Sx), 1, 2) is Sx s ? s.S : "");
    }
}

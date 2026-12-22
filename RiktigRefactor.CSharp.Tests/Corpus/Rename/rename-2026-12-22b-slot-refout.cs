// ATTACK a F
// ATTACK b H
// ATTACK c K
// ATTACK d M
// ATTACK e N
// ATTACK f Q
// ATTACK g R
using System;
class A
{
    public virtual string F(ref int x) => "A.F(ref)";
    public virtual string H(in int x) => "A.H(in)";
    public virtual string K(object o) => "A.K(object)";
    public virtual string M((int a, int b) t) => "A.M(a,b)";
    public virtual string N(nint n) => "A.N(nint)";
    public virtual string Q(int[] a) => "A.Q(int[])";
    public virtual string R(string? s) => "A.R(string?)";
}
class B : A
{
    public virtual string /*@a*/G1(out int x) { x = 0; return "B.G1(out)"; }
    public virtual string /*@b*/G2(ref readonly int x) => "B.G2(ref readonly)";
    public virtual string /*@c*/G3(dynamic o) => "B.G3(dynamic)";
    public virtual string /*@d*/G4((int c, int d) t) => "B.G4(c,d)";
    public virtual string /*@e*/G5(IntPtr n) => "B.G5(IntPtr)";
    public virtual string /*@f*/G6(params int[] a) => "B.G6(params)";
    public virtual string /*@g*/G7(string s) => "B.G7(string)";
}
class C : B
{
    public override string F(ref int x) => "C.F";
    public override string H(in int x) => "C.H";
    public override string K(object o) => "C.K";
    public override string M((int a, int b) t) => "C.M";
    public override string N(nint n) => "C.N";
    public override string Q(int[] a) => "C.Q";
    public override string R(string? s) => "C.R";
}
class P
{
    static void Main()
    {
        C c = new C(); A a = c; B b = c; int x = 0;
        Console.WriteLine($"{a.F(ref x)} {a.H(x)} {a.K(1)} {a.M((1, 2))} {a.N(1)} {a.Q(new int[0])} {a.R("")}");
        Console.WriteLine($"{b.G1(out x)} {b.G2(in x)} {b.G3(1)} {b.G4((1, 2))} {b.G5(1)} {b.G6()} {b.G7("")}");
    }
}

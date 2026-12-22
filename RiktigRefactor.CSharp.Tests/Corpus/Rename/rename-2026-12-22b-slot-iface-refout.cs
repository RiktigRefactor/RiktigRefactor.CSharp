// ATTACK a F
// ATTACK b H
// ATTACK c K
// ATTACK d T
// ATTACK e F
using System;
interface I { string F(ref int x); string H(in int x); string K(object o); string T<U>(U u); }
class A
{
    public virtual string F(ref int x) => "A.F(ref)";
    public virtual string H(in int x) => "A.H(in)";
    public virtual string K(object o) => "A.K(object)";
    public virtual string T<U>(U u) => "A.T<U>";
}
class B : A
{
    public virtual string /*@a*/G1(out int x) { x = 0; return "B.G1(out)"; }
    public virtual string /*@b*/G2(ref readonly int x) => "B.G2(ref readonly)";
    public virtual string /*@c*/G3(dynamic o) => "B.G3(dynamic)";
    public virtual string /*@d*/G4<V>(V u) where V : struct => "B.G4<V>";
}
class C : B, I { }
class B5 : A
{
    public string /*@e*/G1(out int x) { x = 0; return "B5.G1(out)"; }
}
class C5 : B5, I { }
class P
{
    static void Main()
    {
        I i = new C(); int x = 0;
        Console.WriteLine($"{i.F(ref x)} {i.H(x)} {i.K(1)} {i.T(1)}");
        i = new C5();
        Console.WriteLine($"{i.F(ref x)}");
    }
}

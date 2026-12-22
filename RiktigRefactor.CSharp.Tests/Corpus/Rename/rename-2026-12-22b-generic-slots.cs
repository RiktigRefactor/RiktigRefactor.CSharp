// ATTACK a F
// ATTACK b F
// ATTACK c M
// ATTACK d M
using System;
class B<T>
{
    public virtual string F(T t) => "B.F(T)";
    public virtual string /*@a*/G(int i) => "B.G(int)";
}
class D : B<int>
{
    public override string F(int t) => "D.F";
}
interface I<T, U>
{
    string M(T t);
    string /*@c*/N(U u);
}
class C : I<int, int>
{
    public string M(int t) => "C.M";
    public string /*@d*/N(int u) => "C.N";
}
class B2<T>
{
    public virtual string F(T t) => "B2.F(T)";
}
class D2 : B2<int>
{
    public virtual string /*@b*/H(int t) => "D2.H";
}
class P
{
    static void Main()
    {
        B<int> b = new D();
        Console.WriteLine(b.F(1)); Console.WriteLine(b.G(1));
        I<int, int> i = new C();
        Console.WriteLine(i.M(1)); Console.WriteLine(i.N(1));
        B2<int> b2 = new D2();
        Console.WriteLine(b2.F(1)); Console.WriteLine(((D2)b2).H(1));
    }
}

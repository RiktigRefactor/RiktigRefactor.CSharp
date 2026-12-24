// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
using System;
class B
{
    protected int Prot = 1;
    public virtual string Name() => "B";
    public string /*@a*/Hello() => "hello " + Name() + Prot;
    public string /*@b*/Typ() => GetType().Name + ToString();
    protected string /*@c*/Sec() => "sec" + Prot;
    public string CallSec() => Sec();
}
class D : B
{
    public override string Name() => "D";
    public string /*@d*/Base() => base.Name() + base.Hello();
    public string Use() => Sec() + this.Sec() + base.Sec();
    public new string Hello() => "new";
    public string /*@e*/Gen<T>(T x) where T : B => x.Name() + Name() + typeof(T).Name;
}
class G<T> { public T V; public string /*@a2*/Show() => typeof(T).Name + V; }
class P
{
    static void Main()
    {
        B b = new D();
        D d = new D();
        Console.WriteLine(b.Hello() + d.Hello() + ((B)d).Hello() + b.Typ() + d.CallSec() + d.Base() + d.Use() + d.Gen(d) + d.Gen<B>(b));
    }
}

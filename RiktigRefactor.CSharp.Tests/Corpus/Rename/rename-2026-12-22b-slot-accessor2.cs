// ATTACK a get_X
// ATTACK b set_X
// ATTACK c add_E
// ATTACK d remove_E
// ATTACK e get_Item
// ATTACK g X
using System;
using System.Runtime.CompilerServices;
class A
{
    public virtual int X { get => 1; set => Console.WriteLine("A.set"); }
    public virtual event Action E { add { Console.WriteLine("A.add"); } remove { Console.WriteLine("A.remove"); } }
    public virtual int this[int i] => 10;
}
class B : A
{
    public virtual int /*@a*/F1() => 2;
    public virtual void /*@b*/F2(int value) => Console.WriteLine("B.F2");
    public virtual void /*@c*/F3(Action value) => Console.WriteLine("B.F3");
    public virtual void /*@d*/F4(Action value) => Console.WriteLine("B.F4");
    public virtual int /*@e*/F5(int i) => 30;
}
class C : B
{
    public override int /*@g*/X { get => 3; set => Console.WriteLine("C.set"); }
    public override event Action E { add { Console.WriteLine("C.add"); } remove { Console.WriteLine("C.remove"); } }
    public override int this[int i] => 50;
}
class P
{
    static void Main()
    {
        C c = new C(); A a = c; B b = c;
        Console.WriteLine($"{a.X} {b.F1()} {c.X}");
        a.X = 1; b.F2(1); a.E += Main; a.E -= Main; b.F3(Main); b.F4(Main);
        Console.WriteLine($"{a[0]} {b.F5(0)}");
    }
}

// ATTACK a field
// ATTACK b field
// ATTACK c value
// ATTACK d field
// ATTACK e field
// ATTACK f value
using System;
class C
{
    int /*@a*/backing = 10;
    static int /*@b*/shared = 20;
    int /*@c*/v = 30;
    public int Prop { get => backing + 1; set => backing = value; }
    public int Prop2 { get { return shared; } set { shared = value + v; } }
    public int Prop3 { get { int /*@d*/loc = 5; return loc; } }
    public int Prop4 { get { Func<int, int> f = /*@e*/q => q * 2; return f(4); } }
    public int Prop5 { set { int /*@f*/loc = 5; backing = loc + value; } }
    public int Prop6 { get; set; } = 77;
    public int Sum() => backing + shared + v;
}
class P
{
    static void Main()
    {
        var c = new C();
        c.Prop = 3; c.Prop2 = 4; c.Prop5 = 1;
        Console.WriteLine($"{c.Prop} {c.Prop2} {c.Prop3} {c.Prop4} {c.Prop6} {c.Sum()}");
    }
}

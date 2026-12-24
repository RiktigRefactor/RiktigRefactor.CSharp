// ATTACK a field
// ATTACK b value
// ATTACK c @field
// ATTACK d field
// ATTACK e field
using System;
class C
{
    int /*@d*/backing = 7;
    static int /*@e*/other = 9;
    public int A { get { int /*@a*//*@b*//*@c*/tmp = 1; return tmp + field; } set { field = value; } }
    public int B { get => backing + field; set => field = value + other; }
    public int D { get { return backing; } }
}
class P
{
    static void Main()
    {
        var c = new C { A = 4, B = 5 };
        Console.WriteLine(c.A + " " + c.B + " " + c.D);
    }
}

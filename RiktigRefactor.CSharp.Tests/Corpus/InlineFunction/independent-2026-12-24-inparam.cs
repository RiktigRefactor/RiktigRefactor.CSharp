// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
class P
{
    static int sf = 1;
    static int Bump() => ++sf;
    static int F(int a) => Bump() * 100 + a;
    static int G(int a) => Bump() * 100 + a;
    static int H(int a) => Bump() * 100 + a;
    static int CallerIn(in int p)
    {
        return /*@a*/F(p);
    }
    static int CallerVal(int p)
    {
        return /*@b*/G(p);
    }
    static int CallerRef(ref int p)
    {
        return /*@c*/H(p);
    }
    static void Main()
    {
        Console.WriteLine(CallerIn(in sf));
        Console.WriteLine(CallerVal(sf));
        Console.WriteLine(CallerRef(ref sf));
    }
}

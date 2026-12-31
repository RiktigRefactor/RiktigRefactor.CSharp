// ATTACK a Q
using System;
class P
{
    public static Action /*@a*/F() => H;
    public static void H() { }
    static void Main() { Console.WriteLine(ReferenceEquals(F(), Q.G())); }
}
class Q { public static Action G() => P.H; }

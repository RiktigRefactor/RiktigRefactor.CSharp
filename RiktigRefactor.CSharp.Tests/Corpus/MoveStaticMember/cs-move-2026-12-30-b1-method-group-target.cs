// ATTACK a Q
using System;
class P
{
    public static Action /*@a*/F() => H;
    public static void H() { }
    static void Main() { Console.WriteLine(ReferenceEquals(F(), F()) + " " + (F() == (Action)H) + " " + ReferenceEquals(F(), G())); }
    static Action G() => H;
}
class Q { }

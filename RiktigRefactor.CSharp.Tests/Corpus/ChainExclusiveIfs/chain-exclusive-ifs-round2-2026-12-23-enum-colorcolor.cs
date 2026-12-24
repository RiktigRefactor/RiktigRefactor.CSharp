// ATTACK a -
using System;
enum E { A, B }
class Q { public static int n; public E A { get { Console.WriteLine("get"); return (E)(n++ % 2); } } public E B => A; }
class P
{
    Q E = new Q();
    void T(E v)
    {
        /*@a*/if (v == E.A) { Console.WriteLine("first"); }
        if (v == E.B) { Console.WriteLine("second"); }
    }
    static void Main() { new P().T(global::E.A); new P().T(global::E.B); }
}

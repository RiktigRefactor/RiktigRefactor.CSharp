// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
class C<U> where U : struct
{
    public static void Go(U a, U b, Func<U, bool> f)
    {
        /*@a*/if (f(a))
        {
            if (f(b))
            {
                Console.WriteLine("body");
            }
        }
        /*@b*/if (a is bool x)
        {
            if (b is bool y && x && y)
            {
                Console.WriteLine("body2");
            }
        }
        /*@c*/if (a is true)
            if ((bool)(object)b)
                Console.WriteLine("body3");
    }
}
class P { static void Main() { C<bool>.Go(true, true, v => { Console.WriteLine("f"); return v; }); } }

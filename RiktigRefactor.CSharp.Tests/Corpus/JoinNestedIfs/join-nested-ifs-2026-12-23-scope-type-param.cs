// ATTACK a -
using System;
interface IMake<T> { static abstract string Make(); }
struct E : IMake<E> { public static string Make() => "E.Make"; }
class C<x> where x : IMake<x>
{
    public static void Go(object o, bool a)
    {
        /*@a*/if (a)
        {
            if (o is x x)
            {
                Console.WriteLine("in");
            }
        }
        Console.WriteLine(x.Make());
        Console.WriteLine(typeof(x).Name + default(x));
    }
}
class P
{
    static void Main() => C<E>.Go(new E(), Environment.TickCount64 != -5);
}

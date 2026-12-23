// ATTACK a -
using System;
interface IMk { static abstract string Make(); }
class Mk : IMk { public static string Make() => "static"; }
class Mk2 { public string Make() => "instance"; public override string ToString() => "mk2"; }
class G<T> where T : IMk
{
    public static void Run(int k)
    {
        if (k % 2 == 0)
        {
            Mk2 T = new Mk2();
            Console.WriteLine(T);
        }
        else
        {
            Console.WriteLine("e");
        }
        /*@a*/Console.WriteLine(T.Make());
    }
}
class P
{
    static void Main()
    {
        for (int k = 0; k < 3; k++) G<Mk>.Run(k);
    }
}

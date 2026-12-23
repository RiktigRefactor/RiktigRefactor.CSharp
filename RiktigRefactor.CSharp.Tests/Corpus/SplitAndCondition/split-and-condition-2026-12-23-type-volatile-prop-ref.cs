// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
class P
{
    static volatile bool vf = true;
    static int cnt;
    static bool Prop { get { Console.WriteLine("get " + cnt); return cnt++ % 2 == 0; } }
    static bool[] arr = { true, false };
    static ref bool R(int i) { Console.WriteLine("R" + i); return ref arr[i]; }
    static bool Flip(ref bool b, out bool o) { b = !b; o = b; Console.WriteLine("flip " + b); return true; }
    static void Main()
    {
        for (var m = 0; m < 3; m++)
        {
            /*@a*/if (vf && Prop && Prop) Console.WriteLine("1");
            /*@b*/if (R(0) && Flip(ref R(1), out arr[0]) && R(1)) Console.WriteLine("2");
            bool l = m == 1;
            /*@c*/if (Flip(ref l, out var o) && l && o) Console.WriteLine("3");
            Console.WriteLine(arr[0] + " " + arr[1] + " " + l);
        }
    }
}

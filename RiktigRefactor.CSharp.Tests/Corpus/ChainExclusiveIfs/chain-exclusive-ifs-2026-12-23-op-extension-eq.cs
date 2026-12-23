// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
enum E { A = 1, B = 2 }
static class X
{
    extension(E)
    {
        public static bool operator ==(E a, int b) { Console.WriteLine("ext == " + a + " " + b); return true; }
        public static bool operator !=(E a, int b) => false;
    }
    extension(string)
    {
        public static bool operator ==(string a, int b) { Console.WriteLine("ext s== " + a + " " + b); return true; }
        public static bool operator !=(string a, int b) => false;
    }
}
class P
{
    static void M1(E v)
    {
        /*@a*/if (v == 5)
        {
            Console.WriteLine("M1 first");
        }
        if (v == 6)
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(string v)
    {
        /*@b*/if (v == 5)
        {
            Console.WriteLine("M2 first");
        }
        if (v == 6)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(E v)
    {
        /*@c*/if (v == E.A)
        {
            Console.WriteLine("M3 first");
        }
        if (v == 6)
        {
            Console.WriteLine("M3 second");
        }
    }
    static void Main()
    {
        M1(E.A); M2("x"); M3(E.A); M3(E.B);
    }
}

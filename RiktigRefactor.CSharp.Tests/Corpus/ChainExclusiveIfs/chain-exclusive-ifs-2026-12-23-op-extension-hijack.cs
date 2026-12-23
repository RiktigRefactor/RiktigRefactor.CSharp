// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
enum E { A = 1, B = 2 }
static class X
{
    extension(E)
    {
        public static bool operator ==(E a, E b) { Console.WriteLine("ext == " + a + " " + b); return true; }
        public static bool operator !=(E a, E b) => false;
    }
    extension(int)
    {
        public static bool operator ==(int a, int b) { Console.WriteLine("ext i== " + a + " " + b); return true; }
        public static bool operator !=(int a, int b) => false;
    }
    extension(string)
    {
        public static bool operator ==(string a, string b) { Console.WriteLine("ext s== " + a + " " + b); return true; }
        public static bool operator !=(string a, string b) => false;
    }
}
class P
{
    static void M1(E v)
    {
        /*@a*/if (v == E.A)
        {
            Console.WriteLine("M1 first");
        }
        if (v == E.B)
        {
            Console.WriteLine("M1 second");
        }
    }
    static void M2(int v)
    {
        /*@b*/if (v == 1)
        {
            Console.WriteLine("M2 first");
        }
        if (v == 2)
        {
            Console.WriteLine("M2 second");
        }
    }
    static void M3(string v)
    {
        /*@c*/if (v == "a")
        {
            Console.WriteLine("M3 first");
        }
        if (v == "b")
        {
            Console.WriteLine("M3 second");
        }
    }
    static void Main()
    {
        M1(E.A); M2(1); M3("a");
    }
}

// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
using System;
class P
{
    static void L2() => Console.WriteLine("method L2");
    static void L3() => Console.WriteLine("method L3");
    static void M1()
    {
        L3();
        /*[a*/void L3() => Console.WriteLine("local L3"); Console.WriteLine("x");/*]a*/
    }
    static void M2()
    {
        Action a = () => L2();
        /*[b*/void L2() => Console.WriteLine("local L2"); Console.WriteLine("y");/*]b*/
        a();
    }
    static void M3()
    {
        Action a = L2;
        /*[c*/void L2() => Console.WriteLine("local L2"); L2();/*]c*/
        a();
    }
    static void Main() { M1(); M2(); M3(); }
}

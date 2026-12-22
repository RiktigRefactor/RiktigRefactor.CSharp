// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
using System;
class P
{
    static int s = 1;
    static void Show() => Console.WriteLine("s=" + s);
    static int Bump() { s += 10; return 0; }
    static void W(ref int p)
    {
        /*[a*/p = 5; Show();/*]a*/
        Console.WriteLine(p);
    }
    static void R(ref int p)
    {
        Console.WriteLine(/*[b*/Bump() + p/*]b*/);
    }
    static void I(in int p)
    {
        Console.WriteLine(/*[c*/Bump() + p/*]c*/);
    }
    static void O(out int p)
    {
        p = 0;
        /*[d*/p = 7; Show();/*]d*/
        Console.WriteLine(p);
    }
    static void T(ref int p)
    {
        /*[e*/p = 8; if (s == 8) throw new Exception("x");/*]e*/
        Console.WriteLine(p);
    }
    static void RR(ref readonly int p)
    {
        /*[f*/Bump(); Console.WriteLine(p);/*]f*/
    }
    static void O2(out int p)
    {
        /*[g*/p = 9; Show();/*]g*/
    }
    static void Main()
    {
        W(ref s); R(ref s); I(in s); O(out s);
        try { T(ref s); } catch (Exception) { Console.WriteLine("caught " + s); }
        RR(ref s); O2(out s); Show();
    }
}

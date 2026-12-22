// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
// ATTACK h Extracted
// ATTACK i Extracted
// ATTACK j Extracted
// ATTACK k Extracted
// ATTACK l Extracted
using System;
enum E { Z, A }
class P
{
    static void M(E e) => Console.WriteLine("E");
    static void M(object o) => Console.WriteLine("object");
    static void N(short s) => Console.WriteLine("short");
    static void N(long s) => Console.WriteLine("long");
    static void U(ulong s) => Console.WriteLine("ulong");
    static void U(float s) => Console.WriteLine("float");
    static void B(byte s) => Console.WriteLine("byte");
    static void B(object s) => Console.WriteLine("object");
    static void Main()
    {
        M(/*[a*/0/*]a*/);
        N(/*[b*/1/*]b*/);
        U(/*[c*/1L/*]c*/);
        B(/*[d*/1/*]d*/);
        M(/*[e*/1 - 1/*]e*/);
        N(/*[f*/-1/*]f*/);
        uint u = uint.MaxValue;
        Console.WriteLine(u + /*[g*/1/*]g*/);
        var r = u - /*[h*/1/*]h*/;
        Console.WriteLine(r.GetType());
        Console.WriteLine((-/*[i*/2147483648/*]i*/).GetType());
        Console.WriteLine(/*[j*/1/*]j*/ + u);
        M(/*[k*/default(int)/*]k*/);
        N(/*[l*/sizeof(int)/*]l*/);
    }
}

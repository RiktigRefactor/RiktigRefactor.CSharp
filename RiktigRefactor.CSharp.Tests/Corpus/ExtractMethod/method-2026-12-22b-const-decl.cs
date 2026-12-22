// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
using System;
class P
{
    static void N(short s) => Console.WriteLine("short");
    static void N(long s) => Console.WriteLine("long");
    static void Main()
    {
        /*[a*/const int K = 3;/*]a*/
        N(K);
        /*[b*/const string S = "a"; Console.WriteLine(S);/*]b*/
        Console.WriteLine(object.ReferenceEquals(S + "b", "ab"));
        /*[c*/const int Z = 0; Console.WriteLine(Z);/*]c*/
        Console.WriteLine(Z == 0 ? "zero" : "nz");
        const int Q = 4;
        N(/*[d*/Q/*]d*/);
        N(/*[e*/Q + 1/*]e*/);
    }
}

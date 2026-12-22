// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
using System;
class P
{
    static void Main()
    {
        object o = 5;
        /*[a*/bool b = o is int k;/*]a*/
        k = 6; Console.WriteLine(b + " " + k);
        /*[b*/bool c = int.TryParse("x", out var q) && q > 0;/*]b*/
        Console.WriteLine(c + " " + q);
        /*[c*/if (o is not int m) { Console.WriteLine("no"); m = 0; }/*]c*/
        Console.WriteLine(m);
        var t = ("x", 2);
        /*[d*/var (s, _) = t; var (_, n) = t;/*]d*/
        Console.WriteLine(s + n);
    }
}

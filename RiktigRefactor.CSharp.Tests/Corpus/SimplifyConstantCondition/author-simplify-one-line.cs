// ATTACK a -
// ATTACK b -
// ATTACK c -
using System;
using System.Collections.Generic;
using System.Linq;
class P
{
    static void Main()
    {
        int a = 0; /*@a*/if (true) { a++; } a++; /*@b*/if (false) { a = 9; } a++; Console.WriteLine(a); /*@c*/if (true) { a++; /* c */ } else { a--; } Console.WriteLine(a);
    }
}

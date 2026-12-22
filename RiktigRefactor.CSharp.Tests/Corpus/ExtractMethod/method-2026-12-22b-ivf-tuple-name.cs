// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
using System;
class P
{
    static void Main()
    {
        int n = 7; string t = "abc";
        switch (n, /*[a*/t.Length/*]a*/) { case (7, var len): Console.WriteLine(len); break; }
        var u = (n, /*[b*/t.Length/*]b*/);
        Console.WriteLine(u);
        Console.WriteLine((n, /*[c*/t.Length/*]c*/) == (7, 3));
    }
}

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
class P
{
    const int MAX = int.MaxValue;
    static void Main()
    {
        Console.WriteLine(unchecked(/*[a*/MAX/*]a*/ + 1));
        Console.WriteLine(checked(/*[b*/1/*]b*/ + 1));
        Console.WriteLine(checked(/*[c*/MAX/*]c*/ - 1));
        Console.WriteLine(/*[d*/0.1f/*]d*/ + 0.2f == 0.3f);
        Console.WriteLine(/*[e*/0.1/*]e*/ + 0.2 == 0.30000000000000004);
        Console.WriteLine((/*[f*/1.10m/*]f*/ + 1).ToString(System.Globalization.CultureInfo.InvariantCulture));
        Console.WriteLine((float)/*[g*/16777217/*]g*/ == 16777216f);
        Console.WriteLine(1.0 / /*[h*/0/*]h*/);
        Console.WriteLine(/*[i*/1e308/*]i*/ * 10);
        Console.WriteLine((double)(/*[j*/0.1f/*]j*/ * 3f) == 0.30000001192092896);
        int x = 5;
        unchecked { x = /*[k*/x * MAX/*]k*/; }
        Console.WriteLine(x);
        checked { try { x = /*[l*/x * MAX/*]l*/; } catch (OverflowException) { Console.WriteLine("ovf2"); } }
        Console.WriteLine(x);
    }
}

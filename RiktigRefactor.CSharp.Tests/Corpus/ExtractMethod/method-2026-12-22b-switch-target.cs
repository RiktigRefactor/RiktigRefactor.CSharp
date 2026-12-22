// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
// ATTACK f Extracted
// ATTACK g Extracted
// ATTACK h Extracted
using System;
class P
{
    static void M(byte b) => Console.WriteLine("byte");
    static void M(long b) => Console.WriteLine("long");
    static void O(object o) => Console.WriteLine(o.GetType());
    static void Main()
    {
        int k = int.Parse("1"); bool b = k == 1; int i = 1; double d = 2.0;
        object o = /*[a*/k switch { 1 => i, _ => d }/*]a*/;
        Console.WriteLine(o.GetType());
        O(/*[b*/k switch { 1 => i, _ => d }/*]b*/);
        Console.WriteLine(((object)/*[c*/(k switch { 1 => i, _ => d })/*]c*/).GetType());
        M(/*[d*/b ? 1 : 2/*]d*/);
        M(/*[e*/k switch { 1 => 1, _ => 2 }/*]e*/);
        object o2 = /*[f*/b ? i : d/*]f*/;
        Console.WriteLine(o2.GetType());
        IComparable c = /*[g*/k switch { 1 => i, _ => d }/*]g*/;
        Console.WriteLine(c.GetType());
        double? dn = /*[h*/k switch { 1 => i, _ => d }/*]h*/;
        Console.WriteLine(dn);
    }
}

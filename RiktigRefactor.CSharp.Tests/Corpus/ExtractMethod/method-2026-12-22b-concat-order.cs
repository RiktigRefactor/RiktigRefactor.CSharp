// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
using System;
class O { string n; public O(string n) { this.n = n; } public override string ToString() { Console.WriteLine("ToString " + n); return n; } }
class P
{
    static string G() { Console.WriteLine("G"); return "g"; }
    static void Main()
    {
        var o1 = new O("1"); var o2 = new O("2");
        Console.WriteLine(/*[a*/(o1 + "x")/*]a*/ + G());
        Console.WriteLine(G() + /*[b*/(o1 + G())/*]b*/);
        Console.WriteLine("s" + /*[c*/("" + o1 + o2)/*]c*/ + G());
        object ob = o2;
        Console.WriteLine(/*[d*/(ob + "x")/*]d*/ + G() + o1);
    }
}

// ATTACK a Extracted
// ATTACK b Extracted
// ATTACK c Extracted
// ATTACK d Extracted
// ATTACK e Extracted
using System;
class D : IDisposable { string n; public D(string n) { this.n = n; } public void Dispose() => Console.WriteLine("dispose " + n); }
class P
{
    static void Main()
    {
        {
            /*[a*/using var d = new D("a"); Console.WriteLine("in a");/*]a*/
            Console.WriteLine("after a");
        }
        {
            /*[b*/using var d = new D("b");/*]b*/
            Console.WriteLine("after b");
        }
        {
            /*[c*/using (var d = new D("c")) { Console.WriteLine("in c"); }/*]c*/
            Console.WriteLine("after c");
        }
        {
            using var d = /*[d*/new D("d")/*]d*/;
            Console.WriteLine("after d");
        }
        {
            /*[e*/Console.WriteLine("in e"); using var d = new D("e");/*]e*/
        }
    }
}

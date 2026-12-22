// ATTACK a -
// ATTACK b -
// ATTACK c -
// ATTACK d -
// ATTACK e -
// ATTACK f -
// ATTACK g -
// ATTACK h -
// ATTACK i -
// ATTACK j -
class D : IDisposable { string n; public D(string n) { this.n = n; Console.WriteLine("new " + n); } public void Dispose() => Console.WriteLine("dispose " + n); }
struct DS : IDisposable { public int x; public void Dispose() { x++; Console.WriteLine("ds " + x); } }
class P {
    static void Main() {
        { /*[a*/using var d = new D("a"); Console.WriteLine("use a");/*]a*/ Console.WriteLine("after a"); }
        { /*[b*/using var d = new D("b"); Console.WriteLine("use b");/*]b*/ }
        { Console.WriteLine("pre"); /*[c*/using (var d = new D("c")) { Console.WriteLine("use c"); }/*]c*/ Console.WriteLine("after c"); }
        { using var d = new D("d"); /*[d*/Console.WriteLine("use d " + d);/*]d*/ Console.WriteLine("after d"); }
        { var ds = new DS(); /*[e*/using (ds) { }/*]e*/ Console.WriteLine(ds.x); }
        { using var ds = new DS(); /*[f*/ds.Dispose();/*]f*/ Console.WriteLine(ds.x); }
        foreach (var s in new[] { new DS() }) { /*[g*/s.Dispose();/*]g*/ Console.WriteLine(s.x); }
        { /*[h*/using var d = new D("h");/*]h*/ }
        { /*[i*/var d = new D("i"); using (d) { }/*]i*/ }
        if (true) { /*[j*/using var d1 = new D("j1"); using var d2 = new D("j2"); Console.WriteLine("use j");/*]j*/ }
        Console.WriteLine("end");
    }
}
//// FILE GlobalUsings.cs
global using System;
global using System.Collections.Generic;
global using System.IO;
global using System.Linq;
global using System.Net.Http;
global using System.Threading;
global using System.Threading.Tasks;

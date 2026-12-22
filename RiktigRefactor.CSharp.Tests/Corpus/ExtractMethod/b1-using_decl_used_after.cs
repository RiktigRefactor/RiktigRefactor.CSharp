// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
class D : IDisposable { public string n; public D(string n) { this.n = n; Console.WriteLine("open " + n); } public void Dispose() { Console.WriteLine("close " + n); } }
class P {
    static void Main() { /*[sel*/using var d = new D("a"); Console.WriteLine("work");/*]sel*/ Console.WriteLine("after " + d.n); }
}

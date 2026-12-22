// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class D : IDisposable { string n; List<string> l; public D(string n, List<string> l) { this.n = n; this.l = l; l.Add("+" + n); } public void Dispose() { l.Add("-" + n); } }
class P { static object gate = new(); static void Main() { var l = new List<string>(); int a = 0; string s = "";
   /*[sel*/using (var d1 = new D("a", l)) { try { lock (gate) { a++; using var d2 = new D("b", l); l.Add("in"); } } finally { l.Add("fin"); s = string.Join("", l); } } l.Add("post");/*]sel*/
   Console.WriteLine(a + s + string.Join("", l)); } }

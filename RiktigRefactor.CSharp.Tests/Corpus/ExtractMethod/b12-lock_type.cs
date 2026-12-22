// ATTACK sel Extracted
using System;
using System.Threading;
class P { static void Main() { Lock l = new(); int n = 0; /*[sel*/lock (l) { n++; Console.WriteLine(l.IsHeldByCurrentThread); }/*]sel*/ Console.WriteLine(n + " " + l.IsHeldByCurrentThread); } }

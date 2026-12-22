// ATTACK sel Extracted
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
class P { static void Main() { var l = new List<string>(); int a = 0;
   /*[sel*/try { try { a = 1; throw new InvalidOperationException("x"); } finally { l.Add("f1"); a += 10; } } catch (InvalidOperationException e) when (a > 5) { l.Add("c" + e.Message); a += 100; } finally { l.Add("f2"); }/*]sel*/
   Console.WriteLine(a + string.Join("", l)); } }

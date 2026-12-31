// ATTACK a Total
using System;
class C { public int /*@a*/Count => 3; }
class P { static void Main() { dynamic e = new System.Dynamic.ExpandoObject(); e.Total = 1; Console.WriteLine(e.Total + new C().Count); } }

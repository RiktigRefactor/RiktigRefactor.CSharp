// ATTACK a size
using System;
class C { public C(object /*@a*/count, int k = 1) => Console.WriteLine(count); }
class P { static void Main() { dynamic d = 1; new C(k: 2, count: d); } }

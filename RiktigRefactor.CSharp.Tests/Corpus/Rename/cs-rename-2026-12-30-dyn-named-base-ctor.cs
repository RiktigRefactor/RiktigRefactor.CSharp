// ATTACK a b
using System;
class C { public C(int /*@a*/a) => Console.WriteLine("int"); public C(object b, int c = 0) => Console.WriteLine("obj"); }
class P { static void Main() { dynamic d = 1; new C(c: 1, b: d); new C(1); } }

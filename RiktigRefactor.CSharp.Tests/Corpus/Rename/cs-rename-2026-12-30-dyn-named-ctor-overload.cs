// ATTACK a b
using System;
class C { public C(int /*@a*/a) => Console.WriteLine("int " + a); public C(object b) => Console.WriteLine("obj " + b); }
class P { static void Main() { dynamic d = 1; new C(b: d); } }

// ATTACK a b
using System;
class C { public int this[int /*@a*/a] => 1; public int this[object b] => 2; }
class P { static void Main() { dynamic d = 1; Console.WriteLine(new C()[b: d]); } }

// ATTACK a b
using System;
delegate void D(object /*@a*/a);
class P { static void Main() { dynamic d = 1; D f = x => Console.WriteLine(x); f(a: d); } }

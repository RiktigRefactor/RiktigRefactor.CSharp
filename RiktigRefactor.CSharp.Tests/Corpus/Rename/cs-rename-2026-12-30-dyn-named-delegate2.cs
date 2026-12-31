// ATTACK a b
using System;
delegate void D(object /*@a*/a);
class P { static void Main() { D f = x => Console.WriteLine(x); dynamic d = f; d(a: 1); } }

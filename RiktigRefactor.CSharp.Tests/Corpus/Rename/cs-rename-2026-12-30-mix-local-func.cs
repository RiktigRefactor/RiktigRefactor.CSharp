// ATTACK a F
// ATTACK b F
using System;
class P { static void F(int i) => Console.WriteLine("P"); static void Main() { void /*@a*/L(object o) => Console.WriteLine("L"); F(1); L(1); { int /*@b*/q = 1; Console.WriteLine(q); } } }

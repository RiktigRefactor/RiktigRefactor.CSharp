// ATTACK a Spot
using System;
class P { static void Main() { U u = new Cat("t"); Console.WriteLine(u.Value); } }
record /*@a*/Cat(string N); record Dog(string N);
union U(Cat, Dog);

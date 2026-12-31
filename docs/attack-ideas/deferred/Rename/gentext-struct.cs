// ATTACK b Spot
using System;
class P { static void Main() { Console.WriteLine($"{new Point()}"); } }
struct /*@b*/Point { }

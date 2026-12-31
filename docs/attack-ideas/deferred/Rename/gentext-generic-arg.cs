// ATTACK b Spot
using System;
class P { static void Main() { Console.WriteLine(new Box<A>()); } }
class Box<T> { } class /*@b*/A { }

// ATTACK a T
using System;
class C { public int /*@a*/V; public int U; } class P { static void Main() { C? c = new C(); c?.V = 5; c?.V += 2; Console.WriteLine(c.V); } }

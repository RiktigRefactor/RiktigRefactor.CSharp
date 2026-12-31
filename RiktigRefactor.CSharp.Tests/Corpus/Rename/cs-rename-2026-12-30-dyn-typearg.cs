// ATTACK a U
using System;
class P { static void F</*@a*/T>(T t) => Console.WriteLine(typeof(T)); static void Main() { dynamic d = 1; F(d); } }

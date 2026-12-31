// ATTACK a Select
// ATTACK b Where
// ATTACK c Cast
using System;
class A { public A Select(Func<int, object> f) { Console.WriteLine("o"); return this; } public A /*@a*/S(Func<int, int> f) { Console.WriteLine("i"); return this; } public A Where(Func<int, object> f) => this; public A /*@b*/W(Func<int, bool> f) { Console.WriteLine("w"); return this; } public A /*@c*/K<T>() => this; }
class P { static void Main() { _ = from x in new A() where x > 1 select x + 1; } }

// ATTACK a n
// ATTACK b o
// ATTACK c Count
// ATTACK d Big
using System;
class P { const int Big = 100; const int /*@d*/Lim = 5; int Count = 3; static void Main() { object /*@b*/obj = 7; int n = 1; if (obj is int /*@a*/m && m > n) Console.WriteLine(m + n);
  Console.WriteLine(obj switch { int o when o > 5 => "big" + o, Lim => "lim", Big => "big", _ => "x" }); var p = new P(); if (p is { Count: var /*@c*/c }) Console.WriteLine(c + p.Count); Console.WriteLine(5 is Lim); } }

// ATTACK a y
// ATTACK b x
using System;
class P { int y = 5; void G() { int /*@a*/x = 1; Func<int> f = () => x + y; Console.WriteLine(f()); } void H(int x) { foreach (var /*@b*/z in new[] { 1 }) { Action a = () => Console.WriteLine(z); a(); } Console.WriteLine(x); } static void Main() { new P().G(); new P().H(3); } }

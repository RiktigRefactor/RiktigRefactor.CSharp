// ATTACK a Count
// ATTACK b Add
// ATTACK c Capacity
// ATTACK d Items
using System;
using System.Collections.Generic;
class A : List<int> { public int /*@a*/N => 42; public void /*@b*/M(int i) => base.Add(i * 2); public int /*@c*/K = 1; int /*@d*/J => 3; public int S() => Count + J; }
class P { static void Main() { var a = new A { 1, 2 }; a.M(3); Console.WriteLine(a.Count + a.N + a.S()); Console.WriteLine(string.Join(",", a)); List<int> b = a; Console.WriteLine(b.Count + a[^1]); } }

// ATTACK a Add
// ATTACK b Add
using System;
using System.Collections.Generic;
class A : System.Collections.IEnumerable { public void Add(object o) => Console.WriteLine("o"); public void /*@a*/B(int o) => Console.WriteLine("i"); public System.Collections.IEnumerator GetEnumerator() => null!; } static class X { public static void /*@b*/Z(this A a, int i, int j) => Console.WriteLine("ij"); }
class P { static void Main() { _ = new A { 1, "a" }; A b = [2]; } }

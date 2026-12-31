// ATTACK a Add
// ATTACK b Total
using System;
using System.Collections.Generic;
class C { public void /*@a*/M(int i) => Console.WriteLine(i); public int /*@b*/Sum => 4; } class P { static void Main() { dynamic l = new List<int>(); l.Add(3); Console.WriteLine(l.Count); new C().M(1); Console.WriteLine(new C().Sum); } }

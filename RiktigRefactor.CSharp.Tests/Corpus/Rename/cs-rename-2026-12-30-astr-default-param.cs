// ATTACK a Chk
using System;
using System.Reflection;
class A { public int /*@a*/Total => 1; }
class P { static bool F(string n = "Total") => typeof(A).GetProperty(n) != null; static void Main() { Console.WriteLine(F()); } }

// ATTACK a Chk
using System;
using System.Reflection;
class A { public int /*@a*/Total => 1; }
class P { static void Main() { var n = "Total"; Console.WriteLine(typeof(A).GetProperty(n) != null); } }

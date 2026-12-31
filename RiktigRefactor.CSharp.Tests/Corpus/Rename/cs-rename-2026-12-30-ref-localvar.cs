// ATTACK a T1
using System;
using System.Reflection;
class C { public int /*@a*/Total => 1; }
class P { static void Main() { foreach (var n in new[] { "Total" }) Console.WriteLine(typeof(C).GetProperty(n) != null); } }

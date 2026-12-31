// ATTACK a Chk
using System;
using System.Reflection;
class A { public int /*@a*/get_Total => 1; public void SetTotal(int i) { } }
class P { static void Main() { Console.WriteLine(typeof(A).GetProperty("get_" + "Total") != null); foreach (var s in new[] { "Set" }) Console.WriteLine(typeof(A).GetMethod(s + "Total") != null); } }

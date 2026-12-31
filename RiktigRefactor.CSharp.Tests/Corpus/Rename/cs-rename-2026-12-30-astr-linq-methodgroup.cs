// ATTACK a Chk
using System;
using System.Reflection;
using System.Linq;
class A { public int /*@a*/Total => 1; }
class P { static void Main() { Func<string, PropertyInfo?> f = typeof(A).GetProperty; Console.WriteLine(f("Total") != null); } }

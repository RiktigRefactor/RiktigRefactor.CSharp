// ATTACK a T1
using System;
using System.Reflection;
class P { public int /*@a*/Total => 1; static bool Has(string n) => typeof(P).GetProperty(n) != null; static void Main() { Console.WriteLine(Has("Total")); } }

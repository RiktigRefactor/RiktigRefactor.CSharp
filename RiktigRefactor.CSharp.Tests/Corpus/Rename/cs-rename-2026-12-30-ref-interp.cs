// ATTACK a T1
using System;
using System.Reflection;
class C { public int /*@a*/Total => 1; }
class P { const string A = "To"; const string N = $"{A}tal"; static void Main() { string n = N; Console.WriteLine(typeof(C).GetProperty(n) != null); } }

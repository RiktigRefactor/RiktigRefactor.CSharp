// ATTACK a Chk
using System;
using System.Reflection;
class A { public int /*@a*/Total => 1; public int Other => 2; }
class P { static void Main() { string? n = Environment.GetEnvironmentVariable("nope_x"); Console.WriteLine(typeof(A).GetProperty(n ?? "Total") != null); Console.WriteLine(typeof(A).GetProperty((n ?? ("Total"))!) != null); } }

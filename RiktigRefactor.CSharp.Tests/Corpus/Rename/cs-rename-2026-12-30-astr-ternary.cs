// ATTACK a Chk
using System;
using System.Reflection;
class A { public int /*@a*/Total => 1; public int Other => 2; }
class P { static void Main() { bool b = DateTime.Now.Year > 1; Console.WriteLine(typeof(A).GetProperty(b ? "Total" : "Other") != null); } }

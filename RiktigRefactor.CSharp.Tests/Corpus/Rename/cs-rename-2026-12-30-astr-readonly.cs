// ATTACK a Chk
using System;
using System.Reflection;
class A { public int /*@a*/Total => 1; }
class P { static readonly string N = "Total"; static void Main() { Console.WriteLine(typeof(A).GetProperty(N) != null); } }

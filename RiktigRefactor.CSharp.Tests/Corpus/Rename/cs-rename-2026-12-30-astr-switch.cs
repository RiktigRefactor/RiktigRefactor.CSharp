// ATTACK a Chk
using System;
using System.Reflection;
class A { public int /*@a*/Total => 1; public int Other => 2; }
class P { static void Main() { int b = Environment.ProcessorCount > 0 ? 1 : 0; Console.WriteLine(typeof(A).GetProperty(b switch { 1 => "Total", _ => "Other" }) != null); } }

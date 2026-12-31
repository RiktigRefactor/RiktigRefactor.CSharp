// ATTACK a Chk
using System;
using System.Reflection;
class A { public int /*@a*/Total => 1; }
class P { static void Main() { Console.WriteLine(typeof(A).GetProperty(bindingAttr: BindingFlags.Instance | BindingFlags.Public, name: "Total") != null); } }

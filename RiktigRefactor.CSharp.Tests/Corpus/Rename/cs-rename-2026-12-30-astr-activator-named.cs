// ATTACK a b
using System;
using System.Reflection;
class A { public A(int /*@a*/a = 3) { Console.WriteLine(a); } }
class P { static void Main() { Activator.CreateInstance(typeof(A), BindingFlags.OptionalParamBinding | BindingFlags.CreateInstance | BindingFlags.Public | BindingFlags.Instance, null, new object[] { Type.Missing }, null); } }

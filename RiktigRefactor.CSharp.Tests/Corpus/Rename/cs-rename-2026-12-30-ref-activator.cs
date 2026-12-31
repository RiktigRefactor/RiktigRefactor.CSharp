// ATTACK b B1
using System;
using System.Reflection;
class /*@b*/Bob { }
class P { static void Main() { Console.WriteLine(typeof(P).Assembly.CreateInstance("Bob") != null); Console.WriteLine(typeof(P).Module.GetType("Bob") != null); } }

// ATTACK b B1
using System;
using System.Reflection;
class /*@b*/Bob { }
class P { static void Main() { Console.WriteLine(Type.GetType("bob", false, true) != null); } }

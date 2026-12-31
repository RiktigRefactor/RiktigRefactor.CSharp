// ATTACK b B1
using System;
using System.Reflection;
class /*@b*/B { }
class P { static void Main() { Console.WriteLine(Type.GetType("System.Collections.Generic.List`1[B]") != null); } }

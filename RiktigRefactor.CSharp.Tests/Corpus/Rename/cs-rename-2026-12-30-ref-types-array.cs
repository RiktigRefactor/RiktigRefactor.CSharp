// ATTACK b B1
using System;
using System.Reflection;
class /*@b*/B { public class D { } }
class P { static void Main() { Console.WriteLine(Type.GetType("B[]") != null); } }

// ATTACK b B1
using System;
using System.Reflection;
class /*@b*/Bob { }
class P { static void Main() { try { Console.WriteLine(Activator.CreateInstance(typeof(P).Assembly.FullName!, "Bob") != null); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }

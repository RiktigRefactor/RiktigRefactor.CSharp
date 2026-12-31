// ATTACK a Chk
using System;
using System.Reflection;
class A { public static readonly string /*@a*/Empty = "x"; public static int Parse(string s) => 3; }
class P { static void Main() { Console.WriteLine(typeof(A).GetField("empty", BindingFlags.IgnoreCase | BindingFlags.Static | BindingFlags.Public) != null); } }

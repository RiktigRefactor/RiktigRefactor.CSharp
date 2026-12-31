// ATTACK a Kind
using System;
using System.Reflection;
[DefaultMember("Kind")] public class A { public int /*@a*/Q { get; set; } }
class P { static void Main() { Console.WriteLine(typeof(A).GetDefaultMembers().Length); } }

// ATTACK a Chk
using System;
using System.Reflection;
[DefaultMember("Kind")] public class A { public int /*@a*/Kind { get; set; } }
class P { static void Main() { Console.WriteLine(typeof(A).GetDefaultMembers().Length); } }

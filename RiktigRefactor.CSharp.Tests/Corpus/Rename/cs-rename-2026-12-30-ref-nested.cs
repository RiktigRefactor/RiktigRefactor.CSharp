// ATTACK a J1
using System;
using System.Reflection;
class P { public class /*@a*/Inner { } static void Main() { Console.WriteLine(typeof(P).GetNestedType("Inner") != null); Console.WriteLine(typeof(P).GetMember("Inner").Length); } }

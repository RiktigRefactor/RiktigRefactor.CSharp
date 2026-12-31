// ATTACK a b
using System;
using System.Reflection;
class P { public static void M(int /*@a*/a, int c) => Console.WriteLine(a * 10 + c); static void Main() { typeof(P).InvokeMember("M", BindingFlags.InvokeMethod | BindingFlags.Static | BindingFlags.Public, null, null, new object[] { 1, 2 }, null, null, new[] { "c", "a" }); } }

// ATTACK a M1
using System;
using System.Reflection;
class P { public static void /*@a*/M() => Console.WriteLine("m"); static void Main() { typeof(P).InvokeMember("M", BindingFlags.InvokeMethod | BindingFlags.Static | BindingFlags.Public, null, null, null); } }

// ATTACK a M1
// ATTACK b T1
using System;
using System.Reflection;
class P { public static void /*@a*/M() { } public int /*@b*/T => 1; static void Main() { Console.WriteLine(typeof(P).GetRuntimeMethod("M", Type.EmptyTypes) != null); Console.WriteLine(typeof(P).GetTypeInfo().GetDeclaredProperty("T") != null); Console.WriteLine(typeof(P).GetRuntimeProperty("T") != null); } }

// ATTACK a Tt
// ATTACK b Mm
using System;
using System.Reflection;
class A { public static void /*@b*/M</*@a*/T>() => Console.WriteLine(typeof(T)); }
class P { static void Main() { typeof(A).GetMethod("M", 1, Type.EmptyTypes)!.MakeGenericMethod(typeof(int)).Invoke(null, null); } }

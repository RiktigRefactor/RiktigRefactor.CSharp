// ATTACK a J
// ATTACK b W
using System;
using System.Reflection;
interface /*@a*/I { void /*@b*/M(); } class C : I { void I.M() => Console.WriteLine("m"); }
class P { static void Main() { Console.WriteLine(typeof(C).GetMethod("I.M", (BindingFlags)52) != null); } }

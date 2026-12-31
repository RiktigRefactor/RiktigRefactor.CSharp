// ATTACK a M
using System;
using System.Reflection;
class B { public static int M = 1; } class P : B { public new static int /*@a*/N = 2; static void Main() { Console.WriteLine(typeof(P).GetField("M", (BindingFlags)92)!.GetValue(null)); } }

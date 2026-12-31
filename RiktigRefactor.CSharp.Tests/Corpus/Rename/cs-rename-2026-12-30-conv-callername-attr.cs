// ATTACK a Tot
using System;
using System.Runtime.CompilerServices;
using System.Reflection;
class AAttribute : Attribute { public string S; public AAttribute([CallerMemberName] string s = "") => S = s; }
class P { [A] public static int /*@a*/T => 1; static void Main() => Console.WriteLine(typeof(P).GetProperties(BindingFlags.Static | BindingFlags.Public)[0].GetCustomAttribute<AAttribute>()!.S); }

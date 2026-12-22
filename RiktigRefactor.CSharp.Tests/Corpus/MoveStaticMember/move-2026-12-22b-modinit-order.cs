// ATTACK a Q
// ATTACK b A
using System;
using System.Runtime.CompilerServices;
class A { }
class P
{
    [ModuleInitializer] internal static void /*@a*/Init1() => T.Add("1");
}
class R
{
    [ModuleInitializer] internal static void /*@b*/Init2() => T.Add("2");
}
class Q { }
static class T { public static string s = ""; public static void Add(string x) => s += x; }
class Prog { static void Main() { Console.WriteLine(T.s); } }

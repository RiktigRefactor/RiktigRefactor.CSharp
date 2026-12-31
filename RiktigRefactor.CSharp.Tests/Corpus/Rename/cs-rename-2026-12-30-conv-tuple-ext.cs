// ATTACK a zz
using System;
static class X { public static string a(this (int, int) t) => "ext"; } class P { static void Main() { Func<string> /*@a*/a = () => "elem"; var t = (a, 1); Console.WriteLine(t.a()); } }

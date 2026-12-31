// ATTACK a F
using System;
namespace N { static class X { public static void /*@a*/G(this string s) => Console.WriteLine("inner"); } class P { static void Main() { "a".F(); "a".G(); } } } static class Y { public static void F(this string s) => Console.WriteLine("outer"); }

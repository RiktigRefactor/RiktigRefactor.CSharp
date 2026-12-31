// ATTACK a Main
// ATTACK b Main
using System;
class P { static void Main() { Console.WriteLine(1); } } class Q<T> { public static void /*@a*/G() => Console.WriteLine(3); } class R { public static void /*@b*/G<T>() => Console.WriteLine(3); }

// ATTACK a R`1
// ATTACK b Q
using System;
class P { public static void /*@a*/F() { Console.WriteLine("F"); } static void Main() { F(); G<int>.H(); } }
class R<T> { static R() { Console.WriteLine(typeof(T)); } }
class G<T> { static G() { Console.WriteLine(typeof(T)); } public static void /*@b*/H() { } }
class Q { }

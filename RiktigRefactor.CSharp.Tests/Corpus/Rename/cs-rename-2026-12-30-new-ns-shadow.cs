// ATTACK a Console
// ATTACK b System
using System;
namespace N { class /*@a*/C { public static void WriteLine(string s) { } } class P { static void Main() { Console.WriteLine("x"); global::System.Console.WriteLine("y"); } } }
namespace N./*@b*/M { }

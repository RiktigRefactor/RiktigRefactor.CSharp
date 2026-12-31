// ATTACK a M
using System;
using System.Reflection;
class P { public static void M() { } public static void /*@a*/N(int i) { } static void Main() { try { Console.WriteLine(typeof(P).GetMethod("M")); } catch (Exception e) { Console.WriteLine(e.GetType()); } } }

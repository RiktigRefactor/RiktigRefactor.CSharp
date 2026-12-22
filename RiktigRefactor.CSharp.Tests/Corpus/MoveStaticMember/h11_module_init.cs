// ATTACK 1 T
// ATTACK 2 T
// ATTACK 3 A0
using System;
using System.Runtime.CompilerServices;
static class A0 { }
static class S { [ModuleInitializer] public static void /*@1*/InitA() => Console.WriteLine("A");
   #pragma warning disable CA2255
   [ModuleInitializerAttribute] internal static void /*@2*/InitC() => Console.WriteLine("C"); }
static class T { [ModuleInitializer] public static void InitB() => Console.WriteLine("B"); }
static class Z { [ModuleInitializer] public static void /*@3*/InitZ() => Console.WriteLine("Z"); }
static class Program { static void Main() { Console.WriteLine("main"); } }

// ATTACK a Q
using System; using N;
class P { static void Main() { Q.T(); F(); } public static void /*@a*/F() => "a".M(); }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE Q.cs
using System; using O;
class Q { public static void T() { async System.Threading.Tasks.Task A() { await new C2(); } A().Wait(); } }
//// FILE N.cs
using System;
namespace O { static class OX { public static System.Runtime.CompilerServices.TaskAwaiter GetAwaiter(this B2 c) { Console.WriteLine("O"); return System.Threading.Tasks.Task.CompletedTask.GetAwaiter(); } } }
namespace N { static class NM { public static void M(this string s) => Console.WriteLine("M"); } static class NX { public static System.Runtime.CompilerServices.TaskAwaiter GetAwaiter(this C2 c) { Console.WriteLine("N"); return System.Threading.Tasks.Task.CompletedTask.GetAwaiter(); } } }

// ATTACK a N.Q
using System; using O;
class P { static void Main() { S.T(); "a".M(); } }
class S { public static void T() { async System.Threading.Tasks.Task A() { await new C2(); } A().Wait(); } }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE S.cs
using System;
namespace O { static class OX { public static System.Runtime.CompilerServices.TaskAwaiter GetAwaiter(this B2 c) { Console.WriteLine("O"); return System.Threading.Tasks.Task.CompletedTask.GetAwaiter(); } } static class Src { public static void /*@a*/M(this string s) => Console.WriteLine("M"); } }
//// FILE Q.cs
using System;
namespace N { static class Q { } static class NX { public static System.Runtime.CompilerServices.TaskAwaiter GetAwaiter(this C2 c) { Console.WriteLine("N"); return System.Threading.Tasks.Task.CompletedTask.GetAwaiter(); } } }

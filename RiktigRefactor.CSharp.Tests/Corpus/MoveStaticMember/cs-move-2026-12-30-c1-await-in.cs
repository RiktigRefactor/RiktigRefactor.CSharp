// ATTACK a A.B.Q
using System; using O;
class P { static void Main() { F(); A.B.Q.T(); } public static void /*@a*/F() { async System.Threading.Tasks.Task A() { await new C2(); } A().Wait(); } }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE Q.cs
using System; using O;
namespace A.B { class Q { public static void T() { async System.Threading.Tasks.Task A() { await new C2(); } A().Wait(); } } }
//// FILE N.cs
using System;
namespace O { static class OX { public static System.Runtime.CompilerServices.TaskAwaiter GetAwaiter(this B2 c) { Console.WriteLine("O"); return System.Threading.Tasks.Task.CompletedTask.GetAwaiter(); } } }
namespace A { static class NX { public static System.Runtime.CompilerServices.TaskAwaiter GetAwaiter(this C2 c) { Console.WriteLine("N"); return System.Threading.Tasks.Task.CompletedTask.GetAwaiter(); } } }

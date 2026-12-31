// ATTACK a A.B.Q
using System; using O;
class P { static void Main() { F(); A.B.Q.T(); } public static void /*@a*/F() { foreach (var (x, y) in new[] { new C() }) { } } }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE Q.cs
using System; using O;
namespace A.B { class Q { public static void T() { foreach (var (x, y) in new[] { new C() }) { } } } }
//// FILE N.cs
using System;
namespace O { static class OX { public static void Deconstruct(this B c, out int a, out int b) { a = b = 1; Console.WriteLine("O"); } } }
namespace A { static class NX { public static void Deconstruct(this C c, out int a, out int b) { a = b = 1; Console.WriteLine("N"); } } }

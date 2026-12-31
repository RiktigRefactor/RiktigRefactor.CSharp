// ATTACK a N.Q
using System; using O;
class P { static void Main() { S.T(); "a".M(); } }
class S { public static void T() { foreach (var (x, y) in new[] { new C() }) { } } }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE S.cs
using System;
namespace O { static class OX { public static void Deconstruct(this B c, out int a, out int b) { a = b = 1; Console.WriteLine("O"); } } static class Src { public static void /*@a*/M(this string s) => Console.WriteLine("M"); } }
//// FILE Q.cs
using System;
namespace N { static class Q { } static class NX { public static void Deconstruct(this C c, out int a, out int b) { a = b = 1; Console.WriteLine("N"); } } }

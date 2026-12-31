// ATTACK a N.Q
using System; using O;
class P { static void Main() { S.T(); "a".M(); } }
class S { public static void T() { _ = (new C2(), 1) == (new C2(), 1); } }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE S.cs
using System;
namespace O { static class OX { extension(B2) { public static bool operator ==(B2 a, B2 b) { Console.WriteLine("O"); return true; } public static bool operator !=(B2 a, B2 b) => false; } } static class Src { public static void /*@a*/M(this string s) => Console.WriteLine("M"); } }
//// FILE Q.cs
using System;
namespace N { static class Q { } static class NX { extension(C2) { public static bool operator ==(C2 a, C2 b) { Console.WriteLine("N"); return true; } public static bool operator !=(C2 a, C2 b) => false; } } }

// ATTACK a N.Q
using System; using O;
class P { static void Main() { S.T(); "a".M(); } }
class S { public static void T() { unsafe { fixed (int* p = new C2()) { } } } }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE S.cs
using System;
namespace O { static class OX { static int z; public static ref int GetPinnableReference(this B2 c) { Console.WriteLine("O"); return ref z; } } static class Src { public static void /*@a*/M(this string s) => Console.WriteLine("M"); } }
//// FILE Q.cs
using System;
namespace N { static class Q { } static class NX { static int z; public static ref int GetPinnableReference(this C2 c) { Console.WriteLine("N"); return ref z; } } }

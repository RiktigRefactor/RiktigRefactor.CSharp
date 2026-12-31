// ATTACK a Q
using System; using N;
class P { static void Main() { Q.T(); F(); } public static void /*@a*/F() => "a".M(); }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE Q.cs
using System; using O;
class Q { public static void T() { unsafe { fixed (int* p = new C2()) { } } } }
//// FILE N.cs
using System;
namespace O { static class OX { static int z; public static ref int GetPinnableReference(this B2 c) { Console.WriteLine("O"); return ref z; } } }
namespace N { static class NM { public static void M(this string s) => Console.WriteLine("M"); } static class NX { static int z; public static ref int GetPinnableReference(this C2 c) { Console.WriteLine("N"); return ref z; } } }

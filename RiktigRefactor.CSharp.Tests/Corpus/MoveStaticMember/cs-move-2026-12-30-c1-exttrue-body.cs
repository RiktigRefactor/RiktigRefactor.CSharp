// ATTACK a Q
using System; using N;
class P { static void Main() { Q.T(); F(); } public static void /*@a*/F() => "a".M(); }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE Q.cs
using System; using O;
class Q { public static void T() { if (new C2()) { } } }
//// FILE N.cs
using System;
namespace O { static class OX { extension(B2 c) { public static bool operator true(B2 a) { Console.WriteLine("O"); return true; } public static bool operator false(B2 a) => false; } } }
namespace N { static class NM { public static void M(this string s) => Console.WriteLine("M"); } static class NX { extension(C2 c) { public static bool operator true(C2 a) { Console.WriteLine("N"); return true; } public static bool operator false(C2 a) => false; } } }

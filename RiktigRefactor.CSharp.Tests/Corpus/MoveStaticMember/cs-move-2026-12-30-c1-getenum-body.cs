// ATTACK a Q
using System; using N;
class P { static void Main() { Q.T(); F(); } public static void /*@a*/F() => "a".M(); }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE Q.cs
using System; using O;
class Q { public static void T() { foreach (var x in new C2()) { } } }
//// FILE N.cs
using System;
namespace O { static class OX { public static System.Collections.Generic.IEnumerator<int> GetEnumerator(this B2 c) { Console.WriteLine("O"); yield break; } } }
namespace N { static class NM { public static void M(this string s) => Console.WriteLine("M"); } static class NX { public static System.Collections.Generic.IEnumerator<int> GetEnumerator(this C2 c) { Console.WriteLine("N"); yield break; } } }

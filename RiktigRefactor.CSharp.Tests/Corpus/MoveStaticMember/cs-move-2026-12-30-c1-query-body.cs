// ATTACK a Q
using System; using N;
class P { static void Main() { Q.T(); F(); } public static void /*@a*/F() => "a".M(); }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE Q.cs
using System; using O;
class Q { public static void T() { _ = from x in new C2() select x; } }
//// FILE N.cs
using System;
namespace O { static class OX { public static int[] Select(this B2 c, Func<int, int> f) { Console.WriteLine("O"); return []; } } }
namespace N { static class NM { public static void M(this string s) => Console.WriteLine("M"); } static class NX { public static int[] Select(this C2 c, Func<int, int> f) { Console.WriteLine("N"); return []; } } }

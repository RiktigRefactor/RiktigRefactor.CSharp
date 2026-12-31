// ATTACK a N.Q
using System; using O;
class P { static void Main() { S.T(); "a".M(); } }
class S { public static void T() { _ = from x in new C2() select x; } }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE S.cs
using System;
namespace O { static class OX { public static int[] Select(this B2 c, Func<int, int> f) { Console.WriteLine("O"); return []; } } static class Src { public static void /*@a*/M(this string s) => Console.WriteLine("M"); } }
//// FILE Q.cs
using System;
namespace N { static class Q { } static class NX { public static int[] Select(this C2 c, Func<int, int> f) { Console.WriteLine("N"); return []; } } }

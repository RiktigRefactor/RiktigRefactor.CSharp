// ATTACK a A.B.Q
using System; using O;
class P { static void Main() { F(); A.B.Q.T(); } public static void /*@a*/F() { _ = from x in new C2() select x; } }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE Q.cs
using System; using O;
namespace A.B { class Q { public static void T() { _ = from x in new C2() select x; } } }
//// FILE N.cs
using System;
namespace O { static class OX { public static int[] Select(this B2 c, Func<int, int> f) { Console.WriteLine("O"); return []; } } }
namespace A { static class NX { public static int[] Select(this C2 c, Func<int, int> f) { Console.WriteLine("N"); return []; } } }

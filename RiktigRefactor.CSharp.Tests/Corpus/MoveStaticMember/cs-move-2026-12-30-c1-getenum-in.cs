// ATTACK a A.B.Q
using System; using O;
class P { static void Main() { F(); A.B.Q.T(); } public static void /*@a*/F() { foreach (var x in new C2()) { } } }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE Q.cs
using System; using O;
namespace A.B { class Q { public static void T() { foreach (var x in new C2()) { } } } }
//// FILE N.cs
using System;
namespace O { static class OX { public static System.Collections.Generic.IEnumerator<int> GetEnumerator(this B2 c) { Console.WriteLine("O"); yield break; } } }
namespace A { static class NX { public static System.Collections.Generic.IEnumerator<int> GetEnumerator(this C2 c) { Console.WriteLine("N"); yield break; } } }

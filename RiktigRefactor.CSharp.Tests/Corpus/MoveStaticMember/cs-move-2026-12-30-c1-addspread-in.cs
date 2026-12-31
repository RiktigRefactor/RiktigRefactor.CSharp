// ATTACK a A.B.Q
using System; using O;
class P { static void Main() { F(); A.B.Q.T(); } public static void /*@a*/F() { int[] a = [1]; C c = [..a]; } }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE Q.cs
using System; using O;
namespace A.B { class Q { public static void T() { int[] a = [1]; C c = [..a]; } } }
//// FILE N.cs
using System;
namespace O { static class OX { public static void Add(this C c, object i) { Console.WriteLine("O"); } } }
namespace A { static class NX { public static void Add(this C c, int i) { Console.WriteLine("N"); } } }

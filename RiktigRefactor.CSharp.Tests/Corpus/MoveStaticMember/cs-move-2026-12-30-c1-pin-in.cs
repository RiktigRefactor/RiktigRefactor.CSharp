// ATTACK a A.B.Q
using System; using O;
class P { static void Main() { F(); A.B.Q.T(); } public static void /*@a*/F() { unsafe { fixed (int* p = new C2()) { } } } }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE Q.cs
using System; using O;
namespace A.B { class Q { public static void T() { unsafe { fixed (int* p = new C2()) { } } } } }
//// FILE N.cs
using System;
namespace O { static class OX { static int z; public static ref int GetPinnableReference(this B2 c) { Console.WriteLine("O"); return ref z; } } }
namespace A { static class NX { static int z; public static ref int GetPinnableReference(this C2 c) { Console.WriteLine("N"); return ref z; } } }

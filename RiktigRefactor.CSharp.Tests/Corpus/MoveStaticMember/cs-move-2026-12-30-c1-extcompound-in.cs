// ATTACK a A.B.Q
using System; using O;
class P { static void Main() { F(); A.B.Q.T(); } public static void /*@a*/F() { var c = new C2(); c += 1; } }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE Q.cs
using System; using O;
namespace A.B { class Q { public static void T() { var c = new C2(); c += 1; } } }
//// FILE N.cs
using System;
namespace O { static class OX { extension(B2 c) { public void operator +=(int b) { Console.WriteLine("O"); } } } }
namespace A { static class NX { extension(C2 c) { public void operator +=(int b) { Console.WriteLine("N"); } } } }

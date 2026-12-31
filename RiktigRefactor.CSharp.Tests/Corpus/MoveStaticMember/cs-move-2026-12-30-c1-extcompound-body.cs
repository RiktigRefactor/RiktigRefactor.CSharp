// ATTACK a Q
using System; using N;
class P { static void Main() { Q.T(); F(); } public static void /*@a*/F() => "a".M(); }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE Q.cs
using System; using O;
class Q { public static void T() { var c = new C2(); c += 1; } }
//// FILE N.cs
using System;
namespace O { static class OX { extension(B2 c) { public void operator +=(int b) { Console.WriteLine("O"); } } } }
namespace N { static class NM { public static void M(this string s) => Console.WriteLine("M"); } static class NX { extension(C2 c) { public void operator +=(int b) { Console.WriteLine("N"); } } } }

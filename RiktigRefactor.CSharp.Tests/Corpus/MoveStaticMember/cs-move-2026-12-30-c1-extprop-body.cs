// ATTACK a Q
using System; using N;
class P { static void Main() { Q.T(); F(); } public static void /*@a*/F() => "a".M(); }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE Q.cs
using System; using O;
class Q { public static void T() { _ = new C2() is { Pr: 1 }; } }
//// FILE N.cs
using System;
namespace O { static class OX { extension(B2 c) { public int Pr { get { Console.WriteLine("O"); return 1; } } } } }
namespace N { static class NM { public static void M(this string s) => Console.WriteLine("M"); } static class NX { extension(C2 c) { public int Pr { get { Console.WriteLine("N"); return 1; } } } } }

// ATTACK a N.Q
using System; using O;
class P { static void Main() { S.T(); "a".M(); } }
class S { public static void T() { _ = new C2() is { Pr: 1 }; } }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE S.cs
using System;
namespace O { static class OX { extension(B2 c) { public int Pr { get { Console.WriteLine("O"); return 1; } } } } static class Src { public static void /*@a*/M(this string s) => Console.WriteLine("M"); } }
//// FILE Q.cs
using System;
namespace N { static class Q { } static class NX { extension(C2 c) { public int Pr { get { Console.WriteLine("N"); return 1; } } } } }

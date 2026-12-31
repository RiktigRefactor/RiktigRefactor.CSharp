// ATTACK a N.Q
using System; using O;
class P { static void Main() { S.T(); "a".M(); } }
class S { public static void T() { int[] a = [1]; C c = [..a]; } }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE S.cs
using System;
namespace O { static class OX { public static void Add(this C c, object i) { Console.WriteLine("O"); } } static class Src { public static void /*@a*/M(this string s) => Console.WriteLine("M"); } }
//// FILE Q.cs
using System;
namespace N { static class Q { } static class NX { public static void Add(this C c, int i) { Console.WriteLine("N"); } } }

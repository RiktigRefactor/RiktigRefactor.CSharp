// ATTACK a Q
using System; using N;
class P { static void Main() { Q.T(); F(); } public static void /*@a*/F() => "a".M(); }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE Q.cs
using System; using O;
class Q { public static void T() { int[] a = [1]; C c = [..a]; } }
//// FILE N.cs
using System;
namespace O { static class OX { public static void Add(this C c, object i) { Console.WriteLine("O"); } } }
namespace N { static class NM { public static void M(this string s) => Console.WriteLine("M"); } static class NX { public static void Add(this C c, int i) { Console.WriteLine("N"); } } }

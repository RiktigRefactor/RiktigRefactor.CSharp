// ATTACK a Q
using System; using N;
class P { static void Main() { Q.T(); F(); } public static void /*@a*/F() => "a".M(); }
struct C2 { }
//// FILE Q.cs
using System; using O;
class Q { public static void T() { Console.WriteLine(new C2() == new C2()); Console.WriteLine((new C2(), 1) == (new C2(), 1)); } }
//// FILE N.cs
using System;
namespace O { static class OX { extension<T>(T) where T : struct { public static bool operator ==(T a, T b) { Console.WriteLine("O"); return true; } public static bool operator !=(T a, T b) => false; } } }
namespace N { static class NM { public static void M(this string s) => Console.WriteLine("M"); } static class NX { extension(C2) { public static bool operator ==(C2 a, C2 b) { Console.WriteLine("N"); return true; } public static bool operator !=(C2 a, C2 b) => false; } } }

// ATTACK a A.B.Q
using System; using O;
class P { static void Main() { F(); G(); } public static void /*@a*/F() { Console.WriteLine((new C2(), 1) == (new C2(), 1)); } static void G() { } }
struct C2 { }
//// FILE Q.cs
namespace A.B { class Q { } }
//// FILE N.cs
using System;
namespace O { static class OX { extension<T>(T) where T : struct { public static bool operator ==(T a, T b) { Console.WriteLine("O"); return true; } public static bool operator !=(T a, T b) => false; } } }
namespace A { static class NX { extension(C2) { public static bool operator ==(C2 a, C2 b) { Console.WriteLine("N"); return true; } public static bool operator !=(C2 a, C2 b) => false; } } }

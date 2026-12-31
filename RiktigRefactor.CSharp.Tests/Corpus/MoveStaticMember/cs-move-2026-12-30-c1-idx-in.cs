// ATTACK a A.B.Q
using System; using O;
class P { static void Main() { F(); A.B.Q.T(); } public static void /*@a*/F() { _ = new C2() is { Length: 3 }; } }
class B { } class C : B, System.Collections.IEnumerable { public System.Collections.IEnumerator GetEnumerator() => null!; } class B2 { } class C2 : B2 { }

//// FILE Q.cs
using System; using O;
namespace A.B { class Q { public static void T() { _ = new C2() is { Length: 3 }; } } }
//// FILE N.cs
using System;
namespace O { static class OX { extension(B2 c) { public int Length => 3; }  } }
namespace A { static class NX { extension(C2 c) { public int Length => 3; }  } }

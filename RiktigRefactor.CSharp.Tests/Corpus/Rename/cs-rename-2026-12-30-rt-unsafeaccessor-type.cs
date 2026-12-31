// ATTACK a Q
// ATTACK b Mm
using System;
using System.Runtime.CompilerServices;
namespace /*@b*/N { class C { private class /*@a*/D { } object F = "f"; private D G() => new D(); } }
class P { [UnsafeAccessor(UnsafeAccessorKind.Method, Name = "G")] [return: UnsafeAccessorType("N.C+D")] static extern object X(N.C c); static void Main() { Console.WriteLine(X(new N.C()) != null); } }

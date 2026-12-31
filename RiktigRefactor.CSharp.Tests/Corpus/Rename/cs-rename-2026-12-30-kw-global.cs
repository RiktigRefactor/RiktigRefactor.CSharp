// ATTACK a global
// ATTACK b global
// ATTACK c assembly
using System;
class /*@a*/A { public static int V = 1; } namespace /*@b*/N { class B { public static int V = 2; } } class /*@c*/M : Attribute { }
[M] class P { static void Main() { Console.WriteLine(A.V + N.B.V + global::A.V); } }

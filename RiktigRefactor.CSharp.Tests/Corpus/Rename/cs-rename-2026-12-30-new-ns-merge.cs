// ATTACK a B
// ATTACK b System
using System;
namespace /*@a*/A { class X { public static string V = "ax"; } } namespace B { class Y { public static string V = "by"; } } namespace /*@b*/Q { class Z { } }
class P { static void Main() { Console.WriteLine(A.X.V + B.Y.V); } }

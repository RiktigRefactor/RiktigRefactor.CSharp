// ATTACK a Q
// ATTACK b Q
using System;
struct S { int v; public void Inc() => v++; public override string ToString() => "S" + v; }
class P { public static readonly S /*@a*/R = default; public static S /*@b*/W = default; static void Main() { R.Inc(); R.Inc(); W.Inc(); Console.WriteLine(R + "" + W); } }
class Q { }

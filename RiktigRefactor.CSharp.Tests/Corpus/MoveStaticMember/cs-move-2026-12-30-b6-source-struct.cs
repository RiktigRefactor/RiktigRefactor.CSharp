// ATTACK a Q
// ATTACK b Q
// ATTACK c Q
using System;
struct S { int v; public static S /*@a*/Zero => default; public static S /*@b*/Mk(int v) => new S { v = v }; public static S /*@c*/One; public void Inc() => v++; public override string ToString() => "S" + v; }
class P { static void Main() { S.One.Inc(); S.One.Inc(); S.Zero.Inc(); Console.WriteLine(S.One + "" + S.Zero); } }
class Q { }

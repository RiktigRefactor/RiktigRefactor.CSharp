// ATTACK a Vv
// ATTACK b get_Q
// ATTACK c P1
using System;
class C { public int /*@a*/V; public C /*@c*/N; public int this[int i] { get => V; set => V = value + i; } public int /*@b*/Gg() => 4; public int R => 5; }
class P { static void Main() { C c = new C(); c?.V = 3; c?.N?.V = 9; c?[2] = 5; Console.WriteLine(c.V + c.Gg() + c.R); } }

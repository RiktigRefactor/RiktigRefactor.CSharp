// ATTACK a Total
using System;
class C { public C /*@a*/Next => this; public int V = 2; public override string ToString() => "C"; } class P { static void Main() { C c = new C(); var d = new { c.Next.Next, c.V }; Console.WriteLine(d); } }

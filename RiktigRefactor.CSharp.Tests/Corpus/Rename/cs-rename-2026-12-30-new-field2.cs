// ATTACK a field
using System;
static class Q { public static int /*@a*/f = 3; }
class C { public int A => Q.f; public Func<int> B => () => Q.f; public object D => new { Q.f }; }
class P { static void Main() { var c = new C(); Console.WriteLine(c.A + c.B()); Console.WriteLine(c.D); } }
